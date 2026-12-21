module.exports=({pixels,w,paint,shade})=>{
// Recessed dormer over the tavern entrance. All coordinates on the 240-wide grid.
const readPaint=(x,y)=>pixels.readUIntBE(4*(y*2*w+x*2),3)
const line=(x,y,n,col)=>{for(let i=0;i<n;i++)paint(x+i,y,col)}
const center=121
// Restore the roof behind the old lower gable.
for(let y=23;y<=46;y++)for(let x=103;x<=139;x++){
 if(y<43)paint(x,y,readPaint(76+(x-103)%24,y))
 else paint(x,y,readPaint(94,y))
}
// Soft stepped shadow on the field of tiles and below the sill.
for(let y=17;y<=44;y++){
 let width=Math.min(23,y-15)
 for(let x=center-width;x<=center+width+2;x++)
   paint(x,y,shade(readPaint(x,y),y>41?.56:.67))
}
// The front triangle has its own bargeboards and a window set into the wall.
for(let y=27;y<=42;y++){
 const width=Math.min(18,Math.floor((y-27)*1.4))
 for(let x=-width;x<=width;x++)
   paint(center+x,y,x<0?(y%4===0?0x58404a:0x73524b):(y%4===0?0x745147:0x936950))
}
for(let side of [-1,1]){
 for(let i=0;i<=21;i++){
   let x=center+i*side, y0=14+Math.floor(i*1.22), y1=26+Math.floor(i*.72)
   for(let y=y0;y<=y1;y++){
     const v=y-y0,u=i+Math.floor(v/4)*3
     const col=(u%7===0||v%5===4)?0x472e3b:v%5===3?0xc38263:u%7>=5?0x804651:0xa55c50
     paint(x,y,shade(col,side<0?.72:1.03))
   }
   paint(x,y0,side<0?0x4d3541:0xcb8d6c)
   paint(x,y1-1,side<0?0x85504a:0xca8863)
   paint(x,y1,0x392936)
   paint(x,y1+1,0x231e30)
 }
}
for(let y=14;y<26;y++) paint(center,y,0xce8667)
for(let y=32;y<=42;y++){
 line(116,y,11,0x382736)
 if(y>=33&&y<=40){
   line(117,y,9,y<36?0x995439:0xeea150)
   paint(center,y,0x603a34)
   if(y===36)line(117,y,9,0x754335)
   if(y===40){line(118,y,3,0xffdc85);line(122,y,3,0xffdc85)}
 }
}
line(110,42,23,0x402c37);line(114,41,15,0xba8058)
line(116,43,11,0x2a1f30)
for(const [x,y] of [[110,30],[111,31],[111,32],[133,31],[132,32],[132,33]])paint(x,y,0x392335)
// Hairline fractures with a lighter fractured edge, and local exposed brick.
function fracture(x,y,steps){
 for(let k=0;k<steps.length;k++){
  x+=steps[k]
  if(k%3!==1)paint(x+1,y,0x897779)
  paint(x,y,0x30283a)
  if(k===2){paint(x-1,y,0x403749);paint(x-2,y+1,0x403749)}
  y++
 }
}
for(const [x,y] of [[21,40],[12,62],[41,48],[78,68],[115,49],[163,74],[195,47],[231,73],[103,17]])
 fracture(x,y,[[0,-1,0,1,0,-1,-1],[0,1,1,0],[1,0,-1,-1,0],[0,-1,-1,0,1,0]][(x+2*y)%4])
for(const [x,y] of [[14,48],[31,56],[73,76],[122,54],[158,79],[189,56]]){
 line(x,y,6,0x382e40);line(x+1,y-1,4,0x785451)
 if(x%2===0)continue
 line(x+3,y+2,5,0x30293a);line(x+3,y+1,4,0x9a705a)
 paint(x+3,y,0x403445)
}
}
