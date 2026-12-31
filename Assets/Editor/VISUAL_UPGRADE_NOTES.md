# Visual upgrade notes

The mountain scene generator now adds warning chevrons on roadside posts and lightweight roadside boulders. The procedural sports car base includes additional styling details: carbon-look splitter and diffuser, grille, spoiler, mirrors, side skirts, emissive headlamps and tail lamps. The garage generator recolors the body and hood parts for the ten variants.

## Regeneration order
If the scene and prefabs have already been generated in Unity, regenerate them to include these new source changes:
1. Speed Legends → Build Mountain Drive Scene
2. Speed Legends → Build 10 Car Garage
3. Speed Legends → Install Main Menu and Garage UI
4. Speed Legends → Install Race Event

Rebuilding the scene replaces the generated scene and base prefab, so do this before manually editing those generated assets.

## Honest status
These remain procedural placeholder meshes, not finished scanned or artist-made vehicle models. Review mesh proportions, material/shader compatibility, lighting, sign placement and collision behavior in Unity. No Unity compilation, visual preview, or Android device test has been performed in this environment.
