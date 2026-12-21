const {read}=require('../idle/png.cjs'),assert=require('node:assert/strict');
const config=require('./medium.json'),paths=require('../jog/contacts.json').travel;
let count=0,stances=0,lower=0,worst=0;
const sizes=[];
for(const d of ['s','se','e','ne','n','nw','w','sw'])for(const action of ['run','idle']){
  const {out,w,h,channels}=read(__dirname+'/'+action+'-'+d+'.png');
  const run=action==='run',n=run?24:48;
  const src=read(__dirname+'/../'+(run?'jog':'idle')+'/godot/play/'+d+'.png');
  const cols=run?6:8,H=run?216:200;
  const {x:dx,y:dy}=config.run.stride[d];
  let foot=null;
  assert.deepEqual([w,h,channels],[n*48,54,4]);
  for(let i=0;i<n;i++){
    let top=h,bottom=0;
    const alpha=(x,y)=>out[4*(w*y+48*i+x)+3];
    for(let y=0;y<h;y++)for(let x=0;x<48;x++){
      const a=alpha(x,y);
      if(a){
        assert(a===255&&x>0&&x<47&&y>0&&y<53);
        top=Math.min(y,top);bottom=Math.max(y,bottom);
      }
      if(y<30)continue;
      // Independent coverage reference from original artwork, before torso lean.
      let coverage=0;
      for(let j=0;j<4;j++)for(let k=0;k<4;k++){
        const u=80+(x-24)*4+k,v=190+(y-47)*4+j;
        if(u>=0&&u<160&&v<H)coverage+=src.out[4*((Math.floor(i/cols)*H+v)*src.w+160*(i%cols)+u)+3];
      }
      assert.equal(a,coverage>=255*16*.39?255:0);
      lower++;
    }
    assert(bottom-top>=38);
    sizes.push(bottom-top+1);count++;
    const contact=run&&paths[d].contacts[i];
    if(!contact){foot=null;continue}
    const [x,y]=contact.map((p,k)=>Math.round(p/8-(k?.5:0)));
    // A covered sole immediately above the source floor, including foreshortening.
    assert([1,2,3].some(offset=>alpha(x+4,y-offset)),d+' pose '+i+' contact');
    const world=[x+i*dx/24,y+i*dy/24];
    foot??=world;
    worst=Math.max(worst,Math.abs(world[0]-foot[0]),Math.abs(world[1]-foot[1]));
    stances++;
  }
}
assert(worst<=1.001&&stances===144&&count===576);
console.log('16 RGBA strips;',count,'poses; binary alpha and clear borders; visible height',Math.min(...sizes),Math.max(...sizes));
console.log(lower,'lower-body alpha checks;',stances,'contacts; worst projected offset from stance start',worst.toFixed(3),'native pixels per axis');
