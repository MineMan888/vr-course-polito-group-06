# Worn Terrazzo Floor – PBR texture set (Unity)

Procedural, seamless, 2048×2048 px. One texture = **2×2 tiles** with joints.
*Assumption (unconfirmed): real tile ≈ 30×30 cm → one texture repeat ≈ 0.6 m.*

| File | Content | Import settings |
|---|---|---|
| Terrazzo_Albedo.png | Base color | sRGB ON |
| Terrazzo_Normal.png | Normal, OpenGL (+Y) | Texture Type = Normal map |
| Terrazzo_MetallicSmoothness.png | R = Metallic (0), A = Smoothness | sRGB OFF, Alpha Source = Input Texture Alpha |
| Terrazzo_AO.png | Ambient occlusion | sRGB OFF |
| Terrazzo_Height.png | Height / parallax | sRGB OFF (Single Channel, Red optional) |
| Terrazzo_MaskMap_HDRP.png | HDRP only: R Metallic, G AO, B Detail, A Smoothness | sRGB OFF |

Common: Wrap Mode = Repeat, Filter = Trilinear, Aniso 8–16 (floor seen at grazing angles in VR), Generate Mip Maps ON, Max Size 2048 (1024 for Quest/standalone).

## URP Lit (default assumption)
- Workflow: Metallic, Surface: Opaque
- Base Map: Albedo, color white
- Metallic Map: MetallicSmoothness; Smoothness = 1.0 (scales map), Source = Metallic Alpha
- Normal Map: Normal, strength 1.0 (0.6–1.2 to taste)
- Height Map: Height, 0.005–0.01 (optional, costs perf; skip on Quest)
- Occlusion Map: AO, strength 1.0
- Tiling: (surface size in m) / 0.6 → Plane 10×10 m ≈ 16.7; Quad 1×1 m ≈ 1.67

## Built-in Standard
Same maps: Albedo, Metallic (MetallicSmoothness, Smoothness = 1, Source = Metallic Alpha), Normal 1.0, Height 0.005, Occlusion 1.0.

## Regenerate / tweak
`python3 terrazzo.py <out_dir>` (numpy, scipy, Pillow). Seeds, palette, grime and joint width are at the top of the script.
