# POBUMO animation source

`CandyBurst.blend` is the editable Blender scene for the burst. `candy_burst.py` regenerates the original candy shapes, lighting, and animation. In Unity, the burst plays on BOOM and level clears.

From the repository root, render the 12 transparent frames with Blender 5.3 and assemble the atlas using ImageMagick:

```sh
scratch="$(mktemp -d)"
blender --background --python art/candy_burst.py -- "$scratch"
magick montage "$scratch"/burst_*.png -tile 4x3 -geometry +0+0 -background none \
  PNG32:Unity/Assets/POBUMO/Resources/CandyBurst.png
```
