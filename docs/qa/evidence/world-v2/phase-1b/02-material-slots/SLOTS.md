# Material slot check

27 catalog files. The Unity importer passed all 27, then deleted the diagnostic PNGs before the player build. See `import-matrix.json`.

The player roundtrip loaded a 32×32 diagnostic PNG for every slot in memory. UV corner and shoulder alpha passed. Those textures were not assigned to the valley. See `runtime-matrix.json`.

Live play used 16 temporary tiles (0 authored). Repeat wrap is on the tiling slots. Clamp is on the chart, foundation, contacts, yards, bridge plates, and understory. sRGB, mipmaps, bilinear, and aniso 8 matched the importer.

Dropping `Resources/Art/WorldV2/<catalog name>.png` replaces that slot. No per-file code change. The art importer applies the catalog’s wrap and alpha. Missing files stay temporary.

The sample named `meadow` in the runtime matrix is 12 units north of the bridge, which is still inside the river bow, so its bed weight is 1. The road-approach sample is outside the channel and its bed weight is 0.
