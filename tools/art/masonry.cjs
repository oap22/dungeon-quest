// Pixel art pass on the native 240-wide building grid. Leave the street untouched.
const {read,write}=require(process.argv[2])
const {w,h,out}=read(process.argv[3]),channels=out.length/(w*h)
const pixels=Buffer.alloc(w*h*4,255)
for(let i=0;i<w*h;i++)out.copy(pixels,i*4,i*channels,i*channels+3)
const base=(x,y)=>out.readUIntBE((y*w+x)*2*channels,3)
const shade=(c,k)=>[16,8,0].reduce((a,b)=>a*256+Math.min(255,Math.round(((c>>b)&255)*k)),0)
function paint(x,y,c){
 for(let i=0;i<2;i++)for(let j=0;j<2;j++)
    pixels.writeUIntBE(c,4*((y*2+j)*w+x*2+i),3)
}
let seed=3218
const roll=n=>((seed=Math.imul(seed,1664525)+1013904223>>>0)>>>9)%n
const fields=[
 [6,68,3,17,0x323b4f,0x414f65,0x536880],
 [6,68,21,33,0x304759,0x4a687c,0x6d8794],
 [69,170,9,19,0x423340,0x68444e,0x845660],
 [68,170,23,42,0x533748,0x935b53,0xb27763],
 [171,231,10,19,0x374454,0x4e5f70,0x607686],
 [171,235,20,41,0x34494c,0x57716b,0x748d7c]
]
for(const [l,r,top,bottom,dark,body,light] of fields){
 for(let row=top;row<=bottom;row+=5){
   for(let x=l-roll(6);x<=r;){
    const width=6+roll(6), split=roll(6)===0, notch=2+roll(width-4)
    const lift=roll(5)===0?-1:0, tint=[.8,.92,1,1.08,1.16][roll(5)]
    for(let u=0;u<width;u++)for(let v=0;v<5;v++){
      let a=x+u,b=row+v
      if(a<l||a>r||b>bottom||![dark,body,light].includes(base(a,b))) continue
      const edge=4+lift-(u===width-1||u===0?1:0)
      const chip=split&&v>=2&&u===notch+(v===2?1:0)
      let c=v>=edge||u===width-1 ? shade(dark,.78):
        v===0||u>=width-2?shade(body,.77):
        v===edge-1&&u<=width/2?light:body
      if(chip)c=0x282332
      else if(split&&u===notch-1&&v===2)c=light
      if((a>=57&&a<63&&b>9&&b<19)||(a>=153&&a<=161&&b>=15&&b<=26)||
        (a>=224&&a<=230&&b>=15&&b<23)||(b>28&&a>120&&a<126+(b-28)))c=shade(c,.64)
      paint(a,b,shade(c,tint))
    }
    x+=width
   }
 }
}
// Deep reveals and stone clusters. Only shade the plaster, stone and timber colors.
const surfaces=new Set([0x63716b,0x555968,0x3d4558,0x777984,0x575e65,0x786053,0x795443,0x4d3740,0x62483f,0x444258,0x686571,0x6c4d45])
for(let y=36;y<86;y++)for(let x=7;x<235;x++){
 const c=base(x,y)
 if(!surfaces.has(c)||y< (x<68?37:x<171?46:43))continue
 const course=Math.floor(y/4),stone=Math.floor((x+course%2*4)/9)
 let value=[.8,.9,1,1.06,.94][(stone*17+course*13+stone*course)%5]
 if(y%4===0)value*=.85
 if((x+course%2*4)%9===0)value*=.82
 if(x<11||x>=65&&x<72||x>=167&&x<176||x>=230)value*=.65
 for(const [left,top,right,bottom] of [[27,41,39,51],[50,41,60,51],[44,59,60,76],[78,46,89,57],[97,46,108,57],[139,46,150,57],[153,46,164,57],[85,65,102,79],[141,65,156,79],[176,45,192,55],[207,45,224,55],[211,68,227,85]]){
   if(x>=left&&x<=right&&y>=top&&y<top+3)value*=.63
   if(x>right&&x<=right+2&&y>top&&y<bottom+3)value*=.7
   if(y>bottom&&y<=bottom+2&&x>=left&&x<=right)value*=.59
 }
 paint(x,y,shade(c,value))
}
require("./dormer.cjs")({pixels,w,paint,shade})
write(process.argv[4],w,h,[pixels])
