Poly Molly — New character (recipe new · Poly Molly core 0.2.1)
hash sha256:b4178dd0833b377b51311d668de9247333f8b6f4d891a7e9cbaa95cffc26e288
size 1.3297 x 1.8087 x 0.5413 m (W x H x D) · 3578 triangles
units: 1 unit = 1 metre · +Y up · front +Z · pivot on the ground (y = 0)
receipt: character_dchyal.pm.json records the recipe, settings, seed and a hash of them
license: Poly Molly Free License — free for commercial use, no credit required; do not resell the files or use them to train AI. https://polymolly.dev/license

Unity 6 (the exporter is tested with 6000.4, Built-in and URP)
  1. Unzip into your project's Assets/ folder (keeps PolyMolly/Editor and PolyMolly/character_dchyal together).
  2. Unity imports character_dchyal.fbx; PolyMolly/Editor/PolyMollyPostprocessor.cs then builds character_dchyal.prefab next to it:
     the palette material (point filter, no mipmaps), 1 collider(s), 0 socket transform(s), 1 unit = 1 m.
  3. If the prefab is missing (scripts compiled after the model), use the menu Tools › Poly Molly › Rebuild prefabs.
  Rig: 25 bones, names Mixamo (prefix "mixamorig:"), T-pose bind. The postprocessor sets Rig › Animation Type = Humanoid with an avatar
     mapped from character_dchyal.pm.json (25 of Unity's human bones) and imports the test clips (tpose, relaxed, idle, wave, walk, run, sit, carry, chop, drink, eat, sit_drink, sit_eat, sit_desk, drive_low, sit_low, idle_alt, hold_torch, hold_lantern, arms_folded, lean_rail, call_from_rail, tread_water, sit_alt, sit_talk, talk, phone_call, yes, no, hold_out, dance, interact, pick_up, open_chest, drive, chop_tree, water, punch_jab, punch_cross, hit_chest, hit_head, sword_idle, shield_idle, shield_break, shield_bash, pistol_idle, pistol_shoot, pistol_reload, spell_start, spell_hold, spell_cast, spell_end, zombie_idle). Humanoid clips (for example
     Mixamo "FBX for Unity, without skin") then play on it with no manual mapping.
