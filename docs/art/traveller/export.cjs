const fs=require('node:fs'),z=require('node:zlib'),{frame,colors,dirs,actions,N}=require('./traveller.js');
const rgb=colors.map(s=>[0,2,4].map(i=>parseInt(s.slice(i,i+2),16)));
function png(path,w,h,idx){
 function word(n){let b=Buffer.alloc(4);b.writeUInt32BE(n>>>0);return b}
 function chunk(k,v){let dat=Buffer.concat([Buffer.from(k),Buffer.from(v)]),crc=-1;
 for(let c of dat){crc^=c;for(let i=0;i<8;i++)crc=crc&1?0xedb88320^(crc>>>1):crc>>>1}
 return Buffer.concat([word(v.length),dat,word(~crc)])}
 let raw=Buffer.alloc(h*(w+1));for(let y=0;y<h;y++)raw.set(idx.subarray(y*w,y*w+w),y*(w+1)+1);
 fs.writeFileSync(path,Buffer.concat([Buffer.from('89504e470d0a1a0a','hex'),chunk('IHDR',[...word(w),...word(h),8,3,0,0,0]),chunk('PLTE',rgb.flat()),chunk('tRNS',[0]),chunk('IDAT',z.deflateSync(raw)),chunk('IEND',[])]))}
const w=24*N,h=8*N,atlas=new Uint8Array(w*h),preview=new Uint8Array(4*120*2*108);
fs.mkdirSync('sprites',{recursive:true});
for(const action of actions){
 for(let d=0;d<8;d++){
 let hashes=new Set();
 for(let f=0;f<24;f++){
 let {pixels,clipped}=frame(action,d,f/24);
 if(clipped||!pixels.some(Boolean))throw Error(action+' '+d+' '+f);
 hashes.add(z.crc32(pixels));
 for(let j=0;j<N;j++)atlas.set(pixels.subarray(j*N,j*N+N),(d*N+j)*w+f*N);
 }
 if(hashes.size<6)throw Error(action+' static '+d);
 }
 png('sprites/'+action.replace(' ','-')+'.png',w,h,atlas);
}
console.log('Rendered '+actions.length*192+' frames without clipping or empty poses.');
// A compact looping GIF for inline review. GIF LZW, 6-bit palette.
let gif=[],put=(...a)=>gif.push(...a),word=n=>put(n&255,n>>8);
put(...Buffer.from('GIF89a'));word(480);word(216);put(245,0,0,...rgb.flat(),...Array(3*(64-rgb.length)).fill(0),33,255,11,...Buffer.from('NETSCAPE2.0'),3,1,0,0,0);
for(let f=0;f<48;f++){
 preview.fill(36);
 for(let d=0;d<8;d++){
 let pose=frame('Idle',d,f/48).pixels,ox=d%4*120,oy=(d>>2)*108;
 for(let y=0;y<108;y++)for(let x=0;x<120;x++){
 let bg=(x-60)**2+16*(y-84)**2<450?38:36;
 preview[(oy+y)*480+ox+x]=pose[(y+18)*N+x+20]||bg;
 }}
 put(33,249,4,4,8,0,0,0,44,0,0,0,0);word(480);word(216);put(0,6);
 let codes=[],bits=0,buf=0,size=7,dict=new Map(),next=66;
 function emit(c){buf|=c<<bits;bits+=size;while(bits>=8){codes.push(buf&255);bits-=8;buf>>>=8}}
 emit(64);let v=preview[0];
 for(let i=1;i<preview.length;i++){let b=preview[i],k=v*64+b;
 if(dict.has(k)){v=dict.get(k);continue}emit(v);
 if(next===1<<size&&size<12)size++;
 if(next<4095)dict.set(k,next++);else{emit(64);dict.clear();size=7;next=66}
 v=b}emit(v);if(next===1<<size&&size<12)size++;emit(65);if(bits)codes.push(buf);
 for(let i=0;i<codes.length;i+=255){let part=codes.slice(i,i+255);put(part.length,...part)}put(0);
}
put(59);fs.writeFileSync('idle.gif',Buffer.from(gif));
fs.writeFileSync('studies.html',fs.readFileSync('viewer.template','utf8').replace('/*RIG*/',()=>fs.readFileSync('traveller.js','utf8')))
