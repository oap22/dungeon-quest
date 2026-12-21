// Encode a lossless animation and check that no rendered frame was skipped.
const {read,write}=require('./png.cjs'), path=require('node:path'), z=require('node:zlib');
const frames=Array.from({length:48},(_,i)=>{
  const file=path.join(process.argv[2],'frame_'+String(i).padStart(2,'0')+'.png');
  const {w,h,channels,out}=read(file);
  if(w!==960||h!==480||channels!==4)throw Error('Unexpected capture dimensions or format');
  return out;
});
if(new Set(frames.map(f=>z.crc32(f))).size!==48)throw Error('Duplicate frame in Godot capture');
write(path.join(__dirname,'in-engine.png'),960,480,frames,12);
