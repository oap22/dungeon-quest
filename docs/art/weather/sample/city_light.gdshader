shader_type canvas_item;
uniform vec2 lamps[6];
varying vec2 local_point;
void vertex(){
    local_point = VERTEX;
}
void fragment(){
    float warm = 0.0;
    float rim = 0.0;
    for(int i=0;i<6;i++){
        vec2 ray = lamps[i]-local_point;
        float power = exp(-dot(ray,ray)/3700.0);
        vec2 d = TEXTURE_PIXEL_SIZE * sign(ray);
        float edge = 1.0-min(texture(TEXTURE,UV+vec2(d.x,0.0)).a,
                             texture(TEXTURE,UV+vec2(0.0,d.y)).a);
        rim += power*edge;
        warm += power;
    }
    vec3 cool = COLOR.rgb*vec3(0.78,0.82,1.02);
    vec3 lit = COLOR.rgb*vec3(1.36,1.12,0.87)+vec3(0.13,0.06,0.01);
    COLOR.rgb = mix(cool,lit,1.0-exp(-1.5*warm))+min(rim,1.0)*vec3(0.96,0.55,0.13);
}
