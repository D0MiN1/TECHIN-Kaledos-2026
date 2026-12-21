#ifndef TECHIN_BOOT_SHADOW
#define TECHIN_BOOT_SHADOW
float4 _TravellerFoot;
half3 BootShadow(float3 world, half upward)
{
    float3 offset = world - _TravellerFoot.xyz;
    offset.y *= 2.6;
    half distanceSq = dot(offset,offset);
    half occlusion = .34 * saturate(1 - distanceSq*2.7) + .27 * saturate(1 - distanceSq*10);
    return 1 - half3(1,.89,.73) * (occlusion * _TravellerFoot.w * saturate(upward));
}
#endif
