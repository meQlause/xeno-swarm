float Softbox(float3 r, float3 centre, float size, float soft)
{
    return smoothstep(size - soft, size + soft, dot(r, normalize(centre)));
}

float3 Studio(float3 r)
{
    float3 sky = lerp(float3(0.018, 0.026, 0.036), float3(0.16, 0.21, 0.26), saturate(r.y * 0.5 + 0.5));
    sky += float3(2.6, 2.7, 2.75) * Softbox(r, float3(-0.45, 0.80, 0.42), 0.86, 0.05);
    sky += float3(0.30, 0.95, 1.15) * Softbox(r, float3(0.90, 0.10, 0.05), 0.80, 0.09);
    sky += float3(1.15, 0.55, 0.20) * 0.55 * Softbox(r, float3(-0.75, -0.55, 0.25), 0.82, 0.10);
    return sky;
}

float3 ShadeWeapon(float3 albedo, float3 emission, float metallic, float3 n, float3 v, float3 rim)
{
    float nv = saturate(dot(n, v));
    float3 key = normalize(float3(-0.45, 0.80, 0.42));
    float diffuse = saturate(dot(n, key)) * 1.35 + saturate(dot(n, float3(0.8, 0.1, 0.55))) * 0.30;
    float ambient = 0.20 + 0.16 * n.y;
    float3 f0 = lerp(float3(0.045, 0.045, 0.045), albedo, metallic);
    float grazing = pow(1.0 - nv, 5.0);
    float3 fresnel = f0 + (1.0 - f0) * grazing;
    float3 lit = albedo * (diffuse + ambient) * (1.0 - metallic * 0.55);
    lit += Studio(reflect(-v, n)) * fresnel;
    lit += rim * pow(1.0 - nv, 4.0) * 1.1;
    return lit + emission;
}
