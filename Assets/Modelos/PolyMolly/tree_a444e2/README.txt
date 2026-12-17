Poly Molly — Tree (recipe tree · Poly Molly core 0.2.1)
hash sha256:a444e201d854752db3cc73c89b0cee12b873e3d17221198c08226603cb33d6f5
size 2.1058 x 5.003 x 2.2644 m (W x H x D) · 196 triangles
units: 1 unit = 1 metre · +Y up · front +Z · pivot on the ground (y = 0)
receipt: tree_a444e2.pm.json records the recipe, settings, seed and a hash of them
license: Poly Molly Free License — free for commercial use, no credit required; do not resell the files or use them to train AI. https://polymolly.dev/license

Unity 6 (the exporter is tested with 6000.4, Built-in and URP)
  1. Unzip into your project's Assets/ folder (keeps PolyMolly/Editor and PolyMolly/tree_a444e2 together).
  2. Unity imports tree_a444e2.fbx; PolyMolly/Editor/PolyMollyPostprocessor.cs then builds tree_a444e2.prefab next to it:
     the palette material (point filter, no mipmaps), 1 collider(s), 2 socket transform(s), 1 unit = 1 m.
  3. If the prefab is missing (scripts compiled after the model), use the menu Tools › Poly Molly › Rebuild prefabs.
