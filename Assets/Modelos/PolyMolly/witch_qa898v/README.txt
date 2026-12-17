Poly Molly — Witch (recipe witch · Poly Molly core 0.2.1)
hash sha256:c2fcb7bcb2598216b2dfcf5ce70f7a656596e2651b9c2a0cfe1baad2a4f54942
size 1.3993 x 1.854 x 1.1455 m (W x H x D) · 4312 triangles
units: 1 unit = 1 metre · +Y up · front +Z · pivot on the ground (y = 0)
receipt: witch_qa898v.pm.json records the recipe, settings, seed and a hash of them
license: Poly Molly Free License — free for commercial use, no credit required; do not resell the files or use them to train AI. https://polymolly.dev/license

Unity 6 (the exporter is tested with 6000.4, Built-in and URP)
  1. Unzip into your project's Assets/ folder (keeps PolyMolly/Editor and PolyMolly/witch_qa898v together).
  2. Unity imports witch_qa898v.fbx; PolyMolly/Editor/PolyMollyPostprocessor.cs then builds witch_qa898v.prefab next to it:
     the palette material (point filter, no mipmaps), 1 collider(s), 0 socket transform(s), 1 unit = 1 m.
  3. If the prefab is missing (scripts compiled after the model), use the menu Tools › Poly Molly › Rebuild prefabs.
  Rig: 25 bones, names Mixamo (prefix "mixamorig:"), T-pose bind. The postprocessor sets Rig › Animation Type = Humanoid with an avatar
     mapped from witch_qa898v.pm.json (25 of Unity's human bones) and imports the test clips (tpose, relaxed, idle, walk, run, sit, sit_low, idle_alt, hold_torch, hold_lantern, arms_folded, lean_rail, call_from_rail, tread_water, sit_alt, sit_talk, talk, phone_call, yes, no, hold_out, dance, interact, pick_up, open_chest, drive, chop_tree, water, punch_jab, punch_cross, hit_chest, hit_head, sword_idle, shield_idle, shield_break, shield_bash, pistol_idle, pistol_shoot, pistol_reload, spell_start, spell_hold, spell_cast, spell_end, zombie_idle, zombie_walk). Humanoid clips (for example
     Mixamo "FBX for Unity, without skin") then play on it with no manual mapping.
