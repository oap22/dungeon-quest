// Plant the footings and existing seams, keeping the shop paths open.
const {read,write}=require(process.argv[2])
const {out,w,h}=read(process.argv[3])
let seed=5382
const roll=n=>((seed=Math.imul(seed,1664525)+1013904223>>>0)>>>8)%n
const plot=(x,y,c)=>{if(x>=0&&x<w&&y>=145&&y<h)out.writeUIntBE(c,(y*w+x)*4,3)}
const line=(x,y,n,c)=>{for(let i=0;i<n;i++)plot(x+i,y,c)}
const ink=0x152733
function moss(x,y,len){
 for(let i=0;i<len;){
  const size=2+roll(6),row=y+roll(3)-1
  const top=roll(3)
  line(x+i-1,row+2,size+2,ink)
  line(x+i,row+1,size,0x244333)
  line(x+i,row,size,roll(2)?0x43653f:0x385842)
  line(x+i+1,row-1,size-1,top?0x527346:0x345636)
  if(top===2)line(x+i+1,row-2,2,0x829752)
  i+=size+roll(4)-1
 }
}
function tuft(x,y,height){
 line(x-5,y+1,11,ink)
 for(let j=-2;j<=2;j++){
   const tall=Math.max(3,height-roll(4)-Math.abs(j)*2)
   for(let k=0;k<tall;k++){
     const u=x+Math.round(j*(.5+2.6*(k/tall)**2))
     plot(u+1,y-k,ink)
     plot(u,y-k,k<2?0x305232:k<tall*.7?0x588347:0x95aa54)
     if(k===tall-2&&j!==0)plot(u+Math.sign(j),y-k,0x739149)
   }
 }
}
for(const [x,y,len] of [[1,162,33],[58,161,17],[117,162,16],[126,171,14],[134,176,31],[186,176,22],[289,176,24],[327,176,32],[378,175,30],[453,176,27],[3,184,16],[81,188,10],[306,198,12],[450,190,19],[132,231,8],[406,255,15],[15,242,8]])moss(x,y,len)
for(const [x,y,h] of [[12,162,14],[21,163,7],[71,161,8],[128,166,12],[140,176,9],[193,177,6],[301,176,7],[336,177,13],[345,176,8],[404,176,10],[462,177,12],[472,176,7],[85,190,6],[312,200,5],[135,229,5],[411,255,5],[19,243,6]])tuft(x,y,h)
const autumn=[[0x804427,0xc47033,0xf0ab4f],[0x70412c,0xa9502a,0xdf8141],[0x67602a,0xa39336,0xdac259]]
function leaf(x,y){
 const [edge,body,tip]=autumn[roll(3)],side=roll(2)?1:-1
 line(x-2,y+2,5,0x182331)
 line(x-2,y+1,4,edge)
 line(x-1,y,3,body)
 plot(x+2*side,y-1,body)
 plot(x+side,y-1,tip)
 plot(x-side*3,y+1,0x82502b)
}
for(const [x,y] of [[32,168],[48,173],[76,180],[113,185],[155,179],[164,183],[204,191],[268,185],[321,182],[363,183],[393,191],[456,184],[466,187],[24,215],[99,234],[178,204],[210,255],[334,227],[357,248],[441,207],[460,239]])leaf(x,y)
write(process.argv[4],w,h,[out])
