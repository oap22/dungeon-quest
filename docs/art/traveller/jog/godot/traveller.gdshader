shader_type canvas_item;
uniform vec2 lamp_delta;
uniform float sheet_scale = 1.0;
varying vec2 local_point;
void vertex() {
    local_point = VERTEX * sheet_scale;
}
void fragment() {
    vec2 ray = lamp_delta - local_point;
    float warm = exp(-dot(ray,ray)/27000.0);
    vec2 step_uv = TEXTURE_PIXEL_SIZE * sign(ray);
    float edge = 1.0 - min(texture(TEXTURE,UV+vec2(step_uv.x,0.0)).a,
                          texture(TEXTURE,UV+vec2(0.0,step_uv.y)).a);
    vec3 cool = COLOR.rgb * vec3(0.71,0.78,0.99);
    vec3 lit = COLOR.rgb * vec3(1.3,1.07,0.83) + vec3(0.12,0.055,0.01);
    COLOR.rgb = mix(cool,lit,warm) + edge*warm*vec3(0.96,0.55,0.13);
}
