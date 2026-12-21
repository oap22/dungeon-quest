// Build with Node 22+ and a C++17 compiler, from this folder.
import {execFileSync} from 'node:child_process'
import {tmpdir} from 'node:os'
import {join} from 'node:path'
import {writeFileSync} from 'node:fs'
import {pixelPose} from './palette.mjs'
import {canvas} from './pixels.mjs'
import {gif} from './art.mjs'
const binary=join(tmpdir(),'dq-keykeeper-'+process.pid)
execFileSync('c++',['-std=c++17','-O3','merchant.cpp','-o',binary])
const size=128*176
const sampled=[]
for(let stage=0;stage<8;stage++){
 const data=execFileSync(binary,[String(stage)],{maxBuffer:80*1024*1024})
 if(data.length!==size*768*4)throw Error('Incomplete poses')
 const raw=new Uint32Array(data.buffer,data.byteOffset,size*768)
 const cells=Array.from({length:768},(_,n)=>pixelPose(raw.subarray(n*size,(n+1)*size)))
 const pose=(dir,clip,t)=>cells[96*dir+48*clip+t]
 for(let clip=0;clip<2;clip++){
  const sheet=canvas(1536,1408)
  for(let dir=0;dir<8;dir++)for(let t=0;t<48;t++)
   sheet.stamp(pose(dir,clip,t),64*(t%24),88*(dir*2+(t>=24?1:0)))
  sheet.save('merchant-'+stage+'-'+clip)
 }
 if([0,2,5,7].includes(stage))sampled.push(pose)
 console.log('Stage',stage,'complete')
}
function preview(name,frames){
 writeFileSync(name+'.gif',gif(frames,6))
 frames[15].save(name)
}
const stone=canvas(160,96)
let seed=727
const rand=n=>Math.floor((seed=seed*16807%2147483647)/2147483647*n)
stone.data.fill(0x101a30)
for(let y=0;y<96;y+=12)for(let x=-rand(20);x<160;){
 const w=17+rand(14),c=0x1a2944+0x010101*rand(10)
 stone.box(x+1,y+1,x+w-2,y+10,c-0x060604)
 stone.box(x+2,y,x+w-3,y+8,c)
 stone.box(x+3,y,x+w-5,y,c+0x091019)
 for(let i=0;i<7;i++)stone.dot(x+rand(w),y+rand(9),c+0x060709)
 x+=w
}
stone.stamp(stone,0,48)
stone.save('paving')
const alphabet={A:'699f99',L:'88888f',R:'e99ea9',I:'722227',V:'999996',T:'f44444',U:'999996',E:'f8e88f',N:'9ddbb9',2:'69148f',5:'f8e196',7:'f11244'}
function label(b,word,x,y){
 for(const char of word){
  if(char!==' ')for(let j=0;j<6;j++)for(let k=0;k<4;k++)if(parseInt(alphabet[char][j],16)&(8>>k))b.box(x+2*k,y+2*j,x+2*k+1,y+2*j+1,0xf9cf86)
  x+=12
 }
}
const boards=[],turns=[]
for(let t=0;t<48;t++){
 const board=canvas(884,600);board.data.fill(0x0d1526)
 for(const [index,pose] of sampled.entries()){
  const xx=index%2*448,yy=(index>>1)*304
  label(board,['ARRIVAL','RETURN 2','RETURN 5','RETURN 7'][index],xx+172,yy+8)
  for(let clip=0;clip<2;clip++){
   const patch=canvas(72,88)
   for(let y=-96;y<=192;y+=96)patch.stamp(stone,0,y-clip*t)
   patch.oval(38,75,20,6,0x121c30);patch.oval(36,74,14,4,0x0a1021)
   patch.stamp(pose(0,clip,t),4,0)
   board.stamp(patch,xx+clip*220,yy+28,3)
  }
 }
 boards.push(board)
 const line=canvas(768,528);line.data.fill(0x162239)
 for(let i=0;i<8;i++)line.stamp(sampled[i<4?0:3](i,1,t),192*(i%4),264*(i>>2),3)
 turns.push(line)
}
preview('greeting',boards)
preview('facings',turns)
