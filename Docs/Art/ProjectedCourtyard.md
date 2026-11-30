# Projected courtyard geometry

## Ground and screen convention

All numbers below are in the existing 360×640 logical portrait canvas before safe-area scaling. The simulation still uses its original Cartesian yard coordinates (x right, y down), 32-unit cells and 8×4 grid starting at (52,274). `CourtyardProjection` is the runtime source of truth.

```
P(x,y) = (279 + 0.55*(x-y), 129 + 0.40*(x+y))
P(tile) = P((52,274) + 32*tile)
basis per tile: (+17.6,+12.8), (-17.6,+12.8)
height z: P(x,y) - (0,z)
```

This is a symmetric orthographic three-quarter projection with ground axes ±36.0° from horizontal (approximately 46.7° elevation at 45° azimuth), not strict 2:1 isometric. Both ground axes use the same metric. Screen-vertical edges are never sheared. The inverse uses half sums/differences of the screen delta divided by 0.55 and 0.40. `GroundMatrix` renders the grid with exactly that affine mapping. Pointer positions are first expressed in the safe-area canvas, then inverse-projected; half-cell selection regions around the 21 valid footprint centers do not overlap. A blocked target is selectable for the existing clearance explanation, but only Model validation can confirm it. HUD taps are outside these regions.

No tile coordinates, anchor indices, save fields, v1 migration, costs, speeds or timings changed. The Sort interaction endpoint is localized from plot center+(37,40) to +(37,4), just beyond the right footprint edge, so the projected reach stays below the face. The same approach-lane routing reaches it. Runtime navigation, front lane and gate route remain in world space. This is a view transform, not a new grid or camera-driven simulation. The existing Unity camera stays orthographic; the current prototype renders its projected world through the fixed portrait IMGUI canvas.

## Editable art and pivots

`ProjectedFurnishings.svg` exports at 4× to `RaccoonRowProjectedFurnishings.png` (2048×1536). It is a 4×3 atlas of 128-unit cells, each with local ground anchor (64,80). UVs use full cells including alpha padding. Slots: 0 Stash, 1 Sort, 2 Nest floor/back/ends, 3 upgraded rear canopy, 4–6 blankets, 7 ground shadow, 8 gate post/lantern, 9 Nest front lip. Old furnishing/scenery resources remain recoverable and the original cookie/washer and gate-leaf art are reused. PNG metadata uses alpha transparency, clamp, no mipmaps and no power-of-two rescale. Re-export the exact SVG dimensions with transparent padding; do not trim bounds or change pivots independently.

`ProjectedScenery.svg` now exports at 2× to a 1280×2048 registered full-bleed background. Its SVG viewBox is `-140 -200 640 1024`, matching `CourtyardProjection.SceneryBounds`. Ground points still use P directly. New terrain continues through the foreground/display edges; the same fence arms at logical x=8 and y≈252 continue beyond the crop, with the gate opening between x=138/222 unchanged. Grouped trees and low shrubs shelter the city-facing fence and cropped foreground edges. Separate grouped city buildings with varied heights, widths and visible front/side windows recede beyond a deeper continuous wooded buffer. Narrow negative spaces distinguish the buildings without returning to evenly spaced identical cubes. The gate exit corridor stays visibly open. Irregular muted patches and few-strand weeds remain disconnected and decorative; no permanent path or extra buildable land is implied. Scenery and furnishings are original Raccoon Row vectors; no third-party screenshot pixels are included.

The environment is drawn before the HUD's 360×640 GUI clip. `CanvasViewport` uses the original safe-area scale/offset to express the entire physical display in logical coordinates; UVs select the matching part of the overscan artwork at the same scale. The artwork is extended, not enlarged to fill or used to zoom the gameplay crop. The HUD and every interactive/world anchor keep their prior transform. Standard, tall/narrow, notched-phone and wider portrait coverage are checked against the authored bounds. The existing clamp metadata provides a last-edge fallback for extreme aspect ratios beyond the supported artwork; normal tested portraits use actual authored terrain. Ground dressing never expands the logical grid, collision map or save format.

## Contact and depth

- Residents remain upright billboards, uniformly 0.88 times the preceding view size. Project each logical foot anchor once. Preserve approved texture cells/pivots, body proportions, four equal walk holds and action timing. Facing follows projected horizontal velocity; motion with no horizontal component retains its last facing. Natural pose foreshortening remains in the approved artwork.
- Furnishing geometry uses the same ground basis and screen-vertical height. Nest ground floor is centered at world (114,479); blankets use the unchanged three `NestSpot` points. Floor/canopy/blankets draw before actors; its shallow front lip is a separate foreground piece. No pose is flattened to the ground projection.
- Ordinary structures and residents are stably sorted by projected ground Y. The gate uses its center datum, individual props remain with their parent furnishing, and the Nest front lip uses the front-right depth. This is a small-slice painter’s ordering, not a general 3D depth buffer; future large/overlapping structures should split their occluding faces rather than change navigation to hide ordering errors.
- Gate leaf lower edges rotate 90° toward the alley in the logical ground plane around (138,256)/(222,256). Leaf heights are 48 canvas units and posts use the same hinges. Open/hold/cross/close choreography stays in the model. The gate is clear before the traveler crosses in either direction.
- Cookie tray target is world plot center+(-3,22), height18. The same projected target drives the stocked cookie and handoff. Sorting stance is center+(37,4), outside the right footprint; trays are center+(±13,24), height14; the existing screen-vertical lift and single-washer held interval remain continuous into the alternating next cycle. The reaching paw uses that exact projected washer point.

## Validation and follow-up

Keep tests/fixtures/captures outside the checkout except the existing smoke suite. Validate all 21 placement centers and footprint corners, valid/blocked/cancel/move controls, actual portrait input, fresh/restored save entry, staggered rest, snack, sort, and both gate crossings. Rendering must not alter locked rewards or replay a return grant. Retain the 60 fps mobile target. Physical-device frame-time, power/thermal and OS-eviction acceptance remain separate from editor/emulator checks. A future production renderer may replace IMGUI while preserving these world/save coordinates and anchor contracts.

## Previous city-edge hideout refinement — November 29, 2026 (connected roofs superseded)

The preceding pass answered the request for a fuller city with touching/overlapping low-rise roofs. John subsequently found that read as a slum village. The wooded-city-buffer direction below supersedes the connected-roof treatment; retain its existing full-bleed registration and protected interactive center.

Compose greenery as asymmetric groups of layered canopies and connected low shrubs: a sheltered transition along the exterior fence, plus cropped planting at foreground edges. Keep the center open and the gate passage obvious. Exterior shrub bases are clipped to the existing fence ground boundary so they cannot show through underneath the boards; foreground edge groups are separate. No trails, new collision or playable land. Preserve the 1280×2048 texture, viewBox `-140 -200 640 1024`, its existing GUID/import settings, the established full-bleed rendering and all anchors/shadows. This refinement changes only the editable scenery and its exported bitmap; code, HUD, animals and game behavior remain unchanged.

Validation: actual Courtyard Play Mode at 360×640 and 360×840, including Build/select/cancel and a confirmed placement, plus departure/return with one rewarded trip. Isolated smoke passed, including four portrait/safe-area viewport cases and 84 tap mappings. PNG dimensions, opaque coverage, import metadata and all pixels within the buildable-ground polygon are unchanged. Matched actual before/after captures and gate evidence are kept outside the checkout under the handoff folder’s `outputs/city-edge-hideout`. This art-only refinement was not rebuilt or tested on mobile hardware.

## Wooded city buffer — November 29, 2026

John requested height variety, small gaps that expose windows, and more forest between the city and hideout. The active direction is a low-density district in intentional groups: clearly separate building silhouettes and footprints, short broad buildings, medium blocks and occasional narrow taller accents. Front/side walls carry sparse readable windows on their projected planes. Quiet, slightly lighter farther facades recede behind the HUD. No touching roof carpet; do not fill every negative space.

The nearest city frontage is set farther back. A wider woodland floor and three staggered canopy depths occupy the intervening space: pale distant crowns, muted middle trees, darker nearer groups and a connected shrub understory. Roots and crown sizes vary rather than forming one equally spaced boundary row. Preserve the small clear gate approach/return opening, without drawing a permanent trail. The playable ground, foreground border planting, fence, shadows, existing projection, 1280×2048 export, viewBox, full-bleed mapping and Unity metadata are unchanged. All buildings/trees are original editable vectors; no new runtime or save behavior.

Validation: actual Courtyard Play Mode at 360×640 and 360×840, with the HUD visible, shows separated buildings/windows and the wider layered forest. Build/select/cancel at both sizes and confirm at standard size passed; a complete gate trip granted exactly one haul, with departure and returning stills. Isolated smoke passed, including four viewport cases and 84 physical placement mappings. All yard/foreground and buildable-ground pixels remain unchanged, as do runtime code and import metadata. Matched game-only evidence is outside the checkout in the handoff folder’s `outputs/wooded-city-buffer`. No new mobile runtime or hardware acceptance for this art-only revision.
