#ifndef TECHIN_POLAR_LIGHT
#define TECHIN_POLAR_LIGHT
float4 _ToonWeather; // night, wind, optional effects and cloud cover

// Warm edge light on the selected object. Retain painted detail and the
// existing light levels on glass, lit lanterns and puzzle indicators.
half3 InteractionRim(half3 rgb, half3 normal, half3 view, half strength)
{
    half edge = 1 - saturate(dot(normal,view));
    half band = smoothstep(.40h,.68h,edge);
    return rgb + strength * (half3(.095h,.059h,.012h) + band * half3(.61h,.365h,.084h));
}

// Side light from the last strip of daylight, blue bounce on the far edge.
// The threshold follows the surface, never a screen-space noise overlay.
half3 PolarLight(half3 color, half3 n, half3 view, half3 pigment, half sun)
{
    half sunset = (1 - _ToonWeather.x) * (1 - .84h * _ToonWeather.w);
    half west = saturate(dot(n,half3(-.84h,.39h,.37h)));
    half edge = 1 - saturate(dot(view,n));
    half velvet = smoothstep(.49h,.86h,edge) * saturate(n.y+.46h);
    half3 contour = lerp(half3(.035h,.095h,.163h),half3(.285h,.129h,.047h),west*sunset);
    half3 indirect = lerp(half3(.031h,.049h,.095h),half3(.075h,.046h,.093h),saturate(n.y));
    color += indirect * pigment * (1-sun) * saturate(1.05h-abs(n.y)*.65h);
    color += sunset * west * sun * pigment * half3(.12h,.029h,.002h);
    return color + contour * velvet * _ToonWeather.z * (.34h + .66h * pigment);
}

// Sparse ice crystals, anchored in metres. Fade below pixel size and in storms.
half SnowCrystal(float3 world, half upward)
{
    float2 cell=world.xz*2.35;
    float3 h=frac(floor(cell).xyx*float3(.1031,.11369,.13787));
    h+=dot(h,h.yzx+19.19);
    float3 seed=frac((h.xxy+h.yzz)*h.zyx);
    float2 d=abs(frac(cell)-(.14+.72*seed.xy));
    half pulse=saturate(9*frac(_Time.y*.29+seed.z*5)-8);
    pulse=4*pulse*(1-pulse);
    half sizeFade=1-smoothstep(.04,.137,length(fwidth(cell)));
    half sparkle=(1-smoothstep(.007,.036,min(d.x,d.y)))*(1-smoothstep(.012,.115,max(d.x,d.y)));
    return sparkle*sizeFade*smoothstep(.58,.93,upward)*pulse*(1-_ToonWeather.w);
}
#endif
