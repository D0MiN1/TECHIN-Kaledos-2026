# Changelog

## Unreleased
- Choose a manual save or autosave on the title and defeat screens. Each card shows the saved region, shard count and time left before midnight. After defeat, the newest playable save is selected by default.
- Autosave after each new star shard or completed Grinch challenge. Manual and automatic saves have independent backups.
- Give the traveller a stagger and a braced fall. Fade the scene to black before revealing [a tip for the fatal hit](docs/World/DefeatHint.png). Midnight has a separate message that accounts for the workshop clock. After defeat, resume a saved journey, start again on the current difficulty or return to the main menu. Starting again leaves the previous save intact.
- Fit the mailbox, signboards, log stacks, clocks and pilgrim bells to their visible shapes. Move the decorative clock away from the clockmaker's steps. The doorway test now passes in both directions at all 12 chalets.
- Keep logs and stone rings visible at all eight fire pits when the flame is off. Highlight both sliding door leaves and preserve the original colours of interactive props.
- Correct the lighting on nine sculpted models and import the story illustration at its native 1254 × 1254 resolution. [Unity camera frames](docs/World/FixtureReview.png) show the fire pit unlit, selected and lit, the two bridge approaches, the cave arch, the spring, the gorge and the forest.
- Add the official four-page Lithuanian and English ending to MainWorld. Link the coal clue, the workshop photograph and the cave letter. Pause the clock while reading, retain the journal entry across saves and show the full ending even if the player skipped the box.
- Refine 91 remaining MainWorld mesh assets and add 40 baked trail meshes. Uncover the two forest arches, distinguish the six cabin trades and join each blizzard barrier into one contoured surface.
- Refresh the cel-shaded courier, 12 motion clips, wildlife, sentries and quest props. Share baked sculpture meshes between moving parts and keep interaction anchors fixed.
- Reshape woodland and mountain scenery, 17 paths and all 12 star rewards. Add polar lighting, ice reflections, drifting flakes, moving fire and collection effects. See the [Game View comparison](ART_DIRECTION.md).
- Refine all 21 encounters across seven regions. The hound can lose the scent, tracks work from either shore and the first summit ascent unlocks the return lift after opening the village.
- Add three optional music boxes, short narrative clues and echo guidance for unfinished objectives.
- Reveal two walkable fog routes by lantern light. The final guardian now calls the hound after the ice, coal and mist attacks, opening the opportunity to offer the photograph.
- Open a forest route from the four singing firs to Mirror Lake. Follow fox prints to the old tree. The eastern ridge now has a timber-lined passage between the lake and workshop.
- Thin repeated set dressing across all seven areas, delay optional hints until after discovery and make the bell compass trace walkable turns.
- Give the firs individual notes, stagger the eastern frost attack, fire coals from the forge and let the penguins lead players who share a gift.
- Generate evolving stereo wind with shelter and weather response. Time 24 snow, ice, timber and stone footfalls to the animation and leave quiet intervals between bell phrases.
- Keep the same hound on the trail from camp to the final encounter. It accelerates, navigates around obstacles, waits after returning a boot and persists across saves. Show its direction and let a visible, reachable boot take priority in a crowd.
- Align solid scenery, door approaches and the defeat pose with the ground. Keep the camera clear of fir branches and preserve its heading when returning from a menu.
- Clarify the lake tracks, penguins, reversed sign, decoy, blizzard banks and memory lights. Move prompts clear of the traveller, show the current area in the pause menu and soften storm clouds.
- Award challenge 09 on a safe crossing of either cave path. Contact with the moving mist still sends the player back to camp, even after completing the objective.
- Separate the optional courier conversation from the required village letter and mark shard requirements as mandatory in the MainWorld journal.
- Added challenges 17–21 to MainWorld and the bilingual journal. Dodge rolling ornaments, recover a boot, repair the fast clock, chase a stolen shard and bring the old photograph to the cave warden.
- Furnished all twelve chalets for six trades. Pocket doors open from either side, reverse when obstructed and retain their state across saves.
- Rebuilt the workshop dials, celestial paving and shared village clocks. The sun recoils after one time cost. The moon locks in place after reading the letter and restores its alignment on load.
- Closed the gaps under chalet roofs, aligned stair collision with the threshold, cleared all twelve entrances and kept the orbit camera out of the front trim.
- Removed the repeated diagonal brush texture. Added curved, vertex-shaded snow, a layered skyline, slate courses along the village wall and separate elevations for the Frostwood paths and brook.
- Reduced MainWorld mesh triangles by 38.1% at the same saved position, adjusted the traveller's boot height and shaped the footprints.
- Replaced the title illustration with a view of the first bell in MainWorld. Reworked the firs, lodges, bells, signs, lanterns and HUD.
- Removed survival upkeep and sprint limits. The clock, weather and earlier challenges remain active. Lighting the stove reveals the ember shard immediately.
- Added a red impact flash, persistent screen edges at 30% health or less and one-time healing at each bell. A first aid kit restores up to 45% health.
- Checkpoint V3 reads V1 and V2 journeys and skips retired food, water and clothing items.

## 2026-12-01
Integrated the existing market, bilingual UI, persistent vendor rewards and animated d20. Migrated the explorer to camera-relative isometric movement, added stamina and visibility-aware interaction, and introduced an orthographic camera, test scene and foundation tests.

Added gamepad locomotion, jumping, clearance-aware crouching, a camera-independent movement basis, and a compact traversal course with physics regression tests.

## 2026-12-02
Added the winter supply camp, camera-independent world interactions, bilingual inventory actions, weight-limited stacks and two-way container transfers.

## 2026-12-03
Integrated winter exposure, needs, weather, difficulty, campfire fuel, cabin rest and the midnight clock with the existing controller and inventory.
