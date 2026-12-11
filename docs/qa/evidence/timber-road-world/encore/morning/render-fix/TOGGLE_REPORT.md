# Timber Road render toggle diagnosis

Fixed camera: bridge mid (33,33) zoom 12. HUD + fog on.

| Toggle off | Expected defect change |
|------------|------------------------|
| cloud-shadow (ambient soft disc + grades cloud shade) | gray meadow rectangle |
| mill apron chips + gate gravel | orange squares beneath timber props |
| river ripples | bright flicker / white highlight on water |
| river foam | white foam tongues at bends |
| pebble shallows | wider bank tint / pale river edge |
| deep channel | white river strip body + segment joins |

## Materials / shader notes
- Grade overlays: opaque atlas pads converted to soft-alpha; Sprites/Default fade.
- River: flat Quads (not Cubes) with overlapped spans; Sprites/Default; gloss removed.
- Ambient cloud: soft radial disc at ground plane (no solid gray rectangle).
- Bridge: zero extra yaw (StoneBridge already isometric for strategy camera; river Atan2≈96° was the twist).
- Illustrated props: TimberRoadCutout cutout shader.
- GPU: NVIDIA GeForce GTX 1080 · 1600x900
