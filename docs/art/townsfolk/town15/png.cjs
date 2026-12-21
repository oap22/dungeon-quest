// Lossless texture I/O for the non-interlaced RGB turnaround and RGBA frames.
const z = require('node:zlib');
const fs = require('node:fs');
const signature = Buffer.from('89504e470d0a1a0a','hex');
function read(file) {
  const src = fs.readFileSync(file), parts = [];
  const w=src.readUInt32BE(16), h=src.readUInt32BE(20), channels=src[25]===2 ? 3 : 4;
  if (!signature.equals(src.subarray(0,8)) || src[24]!==8 || ![2,6].includes(src[25]) || src[28])
    throw Error('Expected RGB or RGBA 8-bit PNG');
  for(let i=8; i<src.length;) {
    const length=src.readUInt32BE(i);
    if(src.toString('ascii',i+4,i+8)==='IDAT') parts.push(src.subarray(i+8,i+8+length));
    i+=12+length;
  }
  const data=z.inflateSync(Buffer.concat(parts)), stride=w*channels;
  const out=Buffer.alloc(h*stride);
  let pos=0,i=0;
  for(let y=0;y<h;y++) {
    const filter=data[pos++];
    for(let j=0;j<stride;j++,i++) {
      let a=j>=channels?out[i-channels]:0, b=out[i-stride]||0, c=j>=channels?out[i-stride-channels]||0:0;
      if(filter===4){
        const p=a+b-c, A=Math.abs(p-a),B=Math.abs(p-b),C=Math.abs(p-c);
        out[i]=data[pos++]+(A<=B && A<=C?a:B<=C?b:c);
      } else out[i]=data[pos++]+[0,a,b,(a+b)>>1][filter];
    }
  }
  if(pos!==data.length)throw Error('Bad scanline length');
  return {w,h,out,channels};
}
function word(n){const b=Buffer.alloc(4); b.writeUInt32BE(n);return b}
function chunk(tag,bytes){
  const data=Buffer.concat([Buffer.from(tag),Buffer.from(bytes)]);
  return Buffer.concat([word(bytes.length),data,word(z.crc32(data))]);
}
function write(path,w,h,images,rate=12){
  const parts=[signature,chunk('IHDR',[...word(w),...word(h),8,6,0,0,0])];
  let seq=0;
  if(images.length>1)parts.push(chunk('acTL',[...word(images.length),...word(0)]));
  const raw=Buffer.alloc((4*w+1)*h);
  for(const [index,rgba] of images.entries()){
    if(rgba.length!==4*w*h)throw Error('Frame size mismatch');
    if(images.length>1)parts.push(chunk('fcTL',[...word(seq++),...word(w),...word(h),...word(0),...word(0),0,1,0,rate,0,index?1:0]));
    for(let j=0;j<h;j++)rgba.copy(raw,j*(w*4+1)+1,j*w*4,(j+1)*w*4);
    // Preview buffers are opaque. Skip unchanged pixels with APNG OVER.
    if(images.length>1) {
      const previous=images[index-1];
      for(let i=0;i<rgba.length;i+=4){
        if(rgba[i+3]!==255)throw Error('Expected opaque animation preview');
        if(previous && previous.readUInt32LE(i)===rgba.readUInt32LE(i))
          raw.writeUInt32LE(0,i+1+Math.floor(i/(4*w)));
      }
    }
    const compressed=z.deflateSync(raw,{level:5});
    parts.push(index?chunk('fdAT',Buffer.concat([word(seq++),compressed])):chunk('IDAT',compressed));
  }
  fs.writeFileSync(path,Buffer.concat([...parts,chunk('IEND',[])]));
}
module.exports={read,write};
