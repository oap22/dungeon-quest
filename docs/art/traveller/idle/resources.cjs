// Serialize portable resources with paths relative to their owning file.
const fs = require('node:fs');
module.exports = function resources(names, width, height, count, fps, cols, action="idle") {
  for (const scale of action==="jog"?[1,2,4]:[1,2]) {
    const dir=scale===1?'godot/full/':scale===2?'godot/play/':'godot/pixel/';
    const w=width/scale, h=height/scale;
    const lines=['[gd_resource type="SpriteFrames" load_steps='+(1+names.length*(count+1))+' format=3]',''];
    for (const name of names) lines.push('[ext_resource type="Texture2D" path="'+name+'.png" id="atlas_'+name+'"]');
    const clips=[];
    for (const name of names) {
      const frames=[];
      for (let i=0;i<count;i++) {
        const id=name+'_'+i;
        lines.push('','[sub_resource type="AtlasTexture" id="'+id+'"]',
          'atlas = ExtResource("atlas_'+name+'")',
          'region = Rect2('+[i%cols*w,Math.floor(i/cols)*h,w,h].join(', ')+')',
          'filter_clip = true');
        frames.push('{"duration": 1.0, "texture": SubResource("'+id+'")}');
      }
      clips.push('{\n"frames": [\n'+frames.join(',\n')+'\n],\n"loop": true,\n"name": &"' + action + '_'+name+'",\n"speed": '+fps+'.0\n}');
    }
    lines.push('','[resource]','animations = ['+clips.join(', ')+']','');
    fs.writeFileSync(dir+action+'.tres',lines.join('\n'));
    fs.writeFileSync(dir+'traveller.tscn',[
      '[gd_scene load_steps=2 format=3]','',
      '[ext_resource type="SpriteFrames" path="'+action+'.tres" id="1_idle"]','',
      '[node name="Traveller" type="AnimatedSprite2D"]',
      'texture_filter = 1','sprite_frames = ExtResource("1_idle")',
      'animation = &"'+action+'_n"','autoplay = "'+action+'_n"','centered = false',
      'offset = Vector2('+(-w/2)+', '+(-380/scale)+')',''
    ].join('\n'));
  }
};
