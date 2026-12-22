// Bake the fixed jaw in head-local coordinates on the original medium strips.
const path=require('node:path')
const src=path.resolve(process.argv[2])
const {read,write}=require(path.join(src,'../idle/png.cjs'))
const {colors}=require(path.join(src,'bake.cjs'))
const mirror=rows=>rows.map(s=>[...s].reverse().join(''))
const jaw={
  e:['..akdettsu.','..kkketst..','..aakdttk..','..mmmrmm...'],
  se:['..adttsssts','..akdtssst.','..makdttk..','..mmmrmm...'],
  s:['..ttsssst..','..ktttttk..','..rktttkr..','..mmmrmmm..']
}
jaw.w=mirror(jaw.e)
jaw.sw=mirror(jaw.se)
for (const [dir,rows] of Object.entries(jaw)) {
  for (const action of ['run','idle']) {
    const file=action+'-'+dir+'.png'
    const {out,w,h}=read(path.join(src,file))
    const faces=new Set()
    for(let i=0;i<w/48;i++){
      const px=(x,y)=>4*(y*w+i*48+x)
      let y=0
      while(y<h && !out.slice(px(0,y),px(48,y)).some(Boolean)) y++
      let x=0
      while(x<48 && !out[px(x,y+3)+3]) x++
      if(x>=37 || y>12) throw Error(file)
      const put=(j,k,c)=>out.set(c==='.'?[0,0,0,0]:[...colors[c],255],px(x+j,y+k))
      rows.forEach((row,k)=>[...row].forEach((c,j)=>{
        if(c!=='.' || (dir==='sw'&&j<2&&k<3) || (dir==='se'&&j>8&&k<3) || (dir==='e'&&j>=8)||(dir==='w'&&j<=2)) put(j,k+7,c)
      }))
      const pin=dir==='s'?8:dir.includes('w')?3:7
      put(pin,10,'m')
      put(pin,12,'g')
      const first=dir==='w'?0:dir==='sw'?0:dir==='s'?2:4
      const last=dir==='w'?7:dir==='sw'?7:dir==='s'?9:11
      faces.add([4,5,6,7,8,9].map(k=>out.slice(px(x+first,y+k),px(x+last,y+k)).toString('hex')).join(''))
    }
    console.log(file,faces.size,'face patterns')
    write('game/art/'+file,w,h,[out])
  }
}
