const {read}=require(process.argv[2])
for(const file of process.argv.slice(3)){
 const {out,w,h}=read(file)
 if(w!==480||h!==270)throw Error("wrong dimensions")
 let groups=0,flat=0
 const colors=new Set()
 const channels=out.length/(w*h)
 const px=(x,y)=>out.readUIntBE((y*w+x)*channels,3)
 for(let y=0;y<174;y+=2)for(let x=10;x<470;x+=2){
   const a=px(x,y)
   groups++
   if(a===px(x+1,y)&&a===px(x,y+1)&&a===px(x+1,y+1))flat++
   colors.add(a)
 }
 console.log(file,Math.round(1000*flat/groups)/10+'% uniform 2x2 blocks',colors.size,'sampled colors')
}
