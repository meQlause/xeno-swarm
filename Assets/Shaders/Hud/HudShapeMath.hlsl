float PlateDistance(float2 p, float2 halfSize, float cut)
{
    float2 q = abs(p) - halfSize;
    float box = max(q.x, q.y);
    float corner = (q.x + q.y + cut) * 0.70710678;
    float outside = length(max(q, 0.0));
    return max(box > 0.0 && corner < 0.0 ? outside : box, corner);
}

float2 PlateNormal(float2 p, float2 halfSize, float cut)
{
    float2 q = abs(p) - halfSize;
    float corner = (q.x + q.y + cut) * 0.70710678;
    float2 face = q.x > q.y ? float2(1.0, 0.0) : float2(0.0, 1.0);
    float2 n = corner > max(q.x, q.y) ? float2(0.70710678, 0.70710678) : face;
    return n * float2(p.x < 0.0 ? -1.0 : 1.0, p.y < 0.0 ? -1.0 : 1.0);
}

float EdgeCover(float d)
{
    return saturate(0.5 - d / max(length(float2(ddx(d), ddy(d))), 0.0001));
}

float4 Over(float4 under, float3 color, float alpha)
{
    float a = alpha + under.a * (1.0 - alpha);
    return float4(color * alpha + under.rgb * (1.0 - alpha), a);
}

float4 PaintGlass(float2 p, float2 halfSize, float cut, float3 accent, float sweep, float pulse, float body)
{
    const float2 toLight = float2(-0.5, 0.8660254);
    const float lineHalf = 2.6;
    float d = PlateDistance(p, halfSize, cut);
    float edge = d + lineHalf;
    float2 n = PlateNormal(p, halfSize, cut);

    float under = abs(PlateDistance(p - float2(4.0, -7.0), halfSize, cut) + lineHalf) - lineHalf;
    float4 color = float4(0.0, 0.0, 0.0, 0.38 * (1.0 - smoothstep(-1.0, 6.0, under)));

    float height = saturate(0.5 + p.y / (halfSize.y * 2.0));
    float3 tint = float3(0.004, 0.010, 0.014) + accent * 0.035 * height;
    float sheen = p.x + p.y * 0.8;
    tint += float3(0.05, 0.07, 0.08) * smoothstep(20.0, 0.0, abs(sheen + halfSize.x * 0.45)) * height;
    float band = abs(sheen - lerp(-1.5, 1.5, sweep) * (halfSize.x + halfSize.y));
    float glint = exp(-band * band / 200.0) * step(0.001, sweep) * step(sweep, 0.999);
    color = Over(color, tint + accent * 0.5 * glint, EdgeCover(d) * saturate(body + 0.35 * glint));

    float glow = exp(-max(abs(edge) - lineHalf, 0.0) * 0.24) * (0.30 + 0.50 * pulse);
    color = Over(color, accent, saturate(glow) * 0.75);

    float across = edge / lineHalf;
    float dome = sqrt(saturate(1.0 - across * across));
    float lift = dot(n, toLight) * across;
    float3 tube = accent * (0.35 + 0.55 * dome) + float3(0.75, 0.85, 0.88) * smoothstep(0.45, 0.0, abs(lift - 0.35)) * dome * 0.7;
    float2 side = abs(p);
    float tick = max(min(abs(p.x), abs(p.y)) - 2.0, abs(edge) - 7.0);
    tick = max(tick, side.x < side.y ? side.x - 2.0 : side.y - 2.0);
    float shape = min(abs(edge) - lineHalf, tick);
    color = Over(color, tube * (0.9 + 0.8 * pulse) + 0.02, EdgeCover(shape) * 0.86);

    float inner = abs(PlateDistance(p, halfSize - 11.0, cut - 4.5)) - 0.35;
    return Over(color, accent * 0.8, EdgeCover(inner) * 0.28);
}

float4 PaintGauge(float2 p, float2 halfSize, float fill, float cells, float3 accent)
{
    float pitch = 2.0 * halfSize.x / cells;
    float along = p.x + halfSize.x + (p.y + halfSize.y) * 0.35;
    float index = floor(along / pitch);
    float2 local = float2((frac(along / pitch) - 0.5) * pitch, p.y);
    float2 cell = float2(pitch * 0.5 - 2.4, halfSize.y);
    float2 q = abs(local) - cell;
    float d = max(max(q.x, q.y), max(-index - 0.5, index - cells + 0.5));
    float lit = saturate(fill * cells - index);
    float across = local.y / halfSize.y;
    float4 color = float4(0.0, 0.0, 0.0, 0.55 * (1.0 - smoothstep(0.0, 4.0, d)));
    float3 empty = float3(0.006, 0.011, 0.015) + float3(0.10, 0.14, 0.16) * smoothstep(-0.75, -1.0, across);
    float dome = sqrt(saturate(1.0 - across * across * 0.85));
    float3 full = accent * (0.22 + 0.80 * dome) + 0.65 * smoothstep(0.28, 0.0, abs(across - 0.42)) * float3(1.0, 1.0, 1.0);
    full *= 0.72 + 0.28 * smoothstep(-cell.x, cell.x, local.x);
    float reach = EdgeCover(local.x - (lit * 2.0 - 1.0) * cell.x);
    color = Over(color, lerp(empty, full, reach * step(0.001, lit)), EdgeCover(d));
    float halo = exp(-max(d, 0.0) * 0.55) * step(0.0, d) * step(0.001, lit) * 0.35;
    return Over(color, accent, saturate(halo));
}

float4 PaintPicture(sampler2D picture, float2 p, float2 halfSize)
{
    float2 spot = p / halfSize;
    float inside = step(max(abs(spot.x), abs(spot.y)), 1.0);
    return tex2Dlod(picture, float4(spot * 0.5 + 0.5, 0.0, 0.0)) * inside;
}

float4 PaintShadow(sampler2D picture, float2 p, float2 halfSize, float blur)
{
    float covered = 0.0;
    for (int i = 0; i < 12; i++)
    {
        float turn = i * 0.5235988;
        covered += PaintPicture(picture, p + float2(cos(turn), sin(turn)) * blur, halfSize).a;
    }
    return float4(0.0, 0.0, 0.0, covered / 12.0 * 0.62);
}
