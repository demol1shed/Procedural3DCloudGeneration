# SPEC.md — Procedural Cloud Generation System (Unity URP)

## 1. Vision & Scope
Build a modular, deterministic **procedural cloud generation system** in Unity (**Universal 3D / URP**) designed for both real-time gameplay skies and live interactive demos (short-form "building a mechanic today" showcases).

### Core Design Principle
**Decouple Sky Simulation (Data) from Cloud Visualization (Rendering).**
A single deterministic simulation layer manages cloud positions, cluster shapes, density distribution, wind drift, and birth/death lifecycle. Swapping visual styles (Low Poly → Toon → Volumetric) changes only the renderer module while preserving the exact same sky state and flow.

---

## 2. Target Capabilities
- **Deterministic Generation:** Reproducible skies and cloud silhouettes from a single `seed`.
- **Synergistic Sky Behavior:** Clouds act as a unified atmospheric layer rather than isolated props:
  - Shared 2D/3D procedural density field creating natural cloud bands and clear corridors.
  - Well-spaced placement (Poisson-disc or jittered grid filtering) to prevent ugly mesh collisions.
  - Unified wind vector with smooth boundary fade-in/fade-out and object pooling.
  - Shared condensation base plane (flattened cloud bottoms) and directional sunlight tinting.
- **Multi-Style Architecture:** Hot-swappable renderer strategies driven by `ScriptableObject` presets:
  1. **Low Poly (MVP — Phase 2):** Procedural merged puff meshes, noise-displaced vertices, flat-shaded facets, subtle altitude/sun vertex coloring.
  2. **Toon / Stylized (Phase 3):** Soft clustered spheres or layered shapes with stepped cel-shading, rim lighting, and painterly color ramps in URP.
  3. **Volumetric / Soft Atmospheric (Phase 4):** Simulation density, cluster bounds, and wind data bridged into a custom URP volumetric/raymarched or layered billboard cloud shader.
- **Live Interactive Controls:** Real-time Inspector sliders (Seed, Density, Clustering, Puff Scale, Wind Speed, Style Preset) with immediate, hitch-free visual feedback.

---

## 3. Architecture & Assembly Boundaries
Use Unity **Assembly Definitions (`.asmdef`)** to enforce clean separation and fast EditMode test execution:

1. **`ProceduralClouds.Core` (Pure C# Simulation & Math)**
   - Owns sky bounds, seed/PRNG utility, noise/density field sampling, Poisson/spaced placement, `CloudData` / `PuffData` structs, wind drift, and lifecycle fading.
   - **Zero dependencies** on rendering, shaders, or `MonoBehaviour` scene hierarchy.
2. **`ProceduralClouds.Rendering` (Style Renderers & Mesh Builders)**
   - References `ProceduralClouds.Core`.
   - Defines `ICloudStyleRenderer` contract and style-specific implementations (Low Poly mesh builder, Toon renderer, Volumetric adapter).
   - Manages mesh pooling, vertex-color/normal processing, and runtime resource cleanup.
3. **`ProceduralClouds.Runtime` (Unity Orchestration & Profiles)**
   - References `Core` and `Rendering`.
   - Holds `CloudSkyController` (`MonoBehaviour`), `CloudSkyConfig` & `CloudStyleProfile` (`ScriptableObject` assets), and live showcase triggers.
4. **`ProceduralClouds.Editor` (Editor-Only Helpers)**
   - Custom Inspector buttons ("Regenerate Seed", "Swap Style", "Clear Pooled Meshes") and Scene View gizmos for sky bounds, wind direction, and condensation plane.
5. **`ProceduralClouds.Tests.EditMode` (Automated Verification)**
   - Deterministic unit tests for noise consistency, spacing constraints, wind wrap/lifecycle math, and mesh topology validity (no NaNs, valid triangle indices, flat-bottom clamping).

---

## 4. Directory Layout

```text
Assets/
└── ProceduralClouds/
    ├── Core/
    │   ├── ProceduralClouds.Core.asmdef
    │   ├── Data/               # CloudData, PuffData, SkyBounds, WindState
    │   ├── Math/               # DeterministicRng, NoiseField, PoissonSampler
    │   ├── Simulation/         # CloudSkySimulation, LifecycleUpdater
    │   └── Environment/        # EnvironmentSettings, TerrainHeightField, EnvironmentLayout
    ├── Rendering/
    │   ├── ProceduralClouds.Rendering.asmdef
    │   ├── Abstractions/       # ICloudStyleRenderer, CloudRenderContext
    │   ├── Pooling/            # CloudObjectPool, ProceduralMeshCache
    │   ├── LowPoly/            # IcosphereBuilder, LowPolyCloudMeshBuilder, LowPolyCloudRenderer
    │   ├── Environment/        # EnvironmentRenderer, terrain/tree/rock mesh builders
    │   ├── Toon/               # ToonCloudRenderer, URP Toon shaders/materials
    │   └── Volumetric/         # VolumetricCloudRenderer, URP volumetric shaders/configs
    ├── Runtime/
    │   ├── ProceduralClouds.Runtime.asmdef
    │   ├── Config/             # CloudSkyConfig, CloudStyleProfile (ScriptableObjects)
    │   └── Controllers/        # CloudSkyController, DemoShowcaseController
    ├── Editor/
    │   ├── ProceduralClouds.Editor.asmdef
    │   └── Inspectors/         # CloudSkyControllerEditor, SkyBoundsGizmo
    ├── Content/
    │   ├── Materials/
    │   ├── Profiles/           # Preset ScriptableObjects (LowPoly_Default, Toon_Stylized, Volumetric_Soft)
    │   └── Scenes/             # CloudShowcase.unity
    └── Tests/
        └── EditMode/
            ├── ProceduralClouds.Tests.EditMode.asmdef
            └── ...             # Determinism, Placement, Lifecycle, MeshBuilder tests
```

---

## 5. Phased Development Plan

### Phase 0 — Project Bootstrap & Guardrails
**Goal:** Establish a clean, testable Unity URP workspace ready for MCP + Graphify workflows.
- Verify the project is initialized with the **Universal 3D (URP)** template and active URP Pipeline Asset.
- Create folder hierarchy and `.asmdef` files with strict dependency arrows (`Core` ← `Rendering` ← `Runtime`).
- Configure a clean `CloudShowcase.unity` scene with a directional sun light, atmospheric sky gradient, and showcase camera.
- Add `.graphifyignore` and verify Unity MCP console inspection and EditMode Test Runner integration.
- **Exit Criteria:** Clean compile with zero warnings; dummy EditMode test passes via Test Runner.

### Phase 1 — Deterministic Sky Simulation (Core Layer)
**Goal:** Build the headless sky simulation that governs where clouds live and how they move.
- Implement deterministic RNG and 2D/3D noise density field.
- Implement spaced cloud placement respecting minimum separation and density thresholds.
- Generate cluster blueprints (`CloudData` containing 5–10 relative `PuffData` spheres with bottom-plane alignment).
- Implement continuous wind drift with smooth edge fade-in/fade-out and seamless boundary recycling.
- Visualize clouds in Scene View using Editor Gizmos (spheres + wind arrow + sky box bounds) before building any mesh.
- **Exit Criteria:** Same seed always yields identical cloud blueprints; Gizmos show cohesive drifting clusters with zero pop-in; EditMode tests pass for determinism, spacing, and wrap math.

### Phase 2 — Low Poly Procedural Cloud Renderer (MVP / Video #1)
**Goal:** Ship a visually striking, social-media-ready Low Poly procedural cloud system.
- Implement procedural low-subdivision icosphere generator and multi-puff cluster combiner.
- Apply deterministic vertex displacement (3D noise) and smooth bottom flattening along the condensation altitude.
- Split shared vertices and recalculate flat face normals for crisp low-poly shading.
- Apply subtle vertical/sun-facing vertex color gradients (bright warm tops, cool soft undersides) compatible with URP Lit/SimpleLit or a lightweight custom URP vertex-color shader.
- Wire object pooling and reusable `Mesh` instances so live Inspector slider drags run smoothly without GC spikes or leaks.
- Create default `LowPoly_Default` profile and tune lighting/skybox in `CloudShowcase.unity`.
- **Exit Criteria:** Adjusting Seed, Density, Clustering, and Wind Speed in Play Mode updates clouds smoothly at stable frame rate; EditMode mesh validation tests pass; zero memory leaks on repeated regeneration.

### Phase 2.5 — Low Poly Showcase Environment
**Goal:** Give the showcase a low poly world beneath the clouds: open plains, a ring of mountains, tree groves and scattered rocks.
- Generate a seeded, flat-shaded terrain height field: a flat central valley under the sky bounds, rising into ridged mountains beyond it.
- Scatter trees (clustered by a forest mask, limited by tree line and slope) and rocks with spaced placement, seated on the faceted terrain surface.
- Build terrain, trees and rocks into one reusable mesh drawn with the existing low poly vertex-colour shader; regenerate only when the `Environment_Default` profile changes.
- Keep environment math in `ProceduralClouds.Core.Environment` and mesh building in `ProceduralClouds.Rendering.Environment`; the sky simulation stays untouched.
- **Exit Criteria:** The same seed always yields an identical layout; trees and rocks sit on the faceted surface, neither floating nor sunk; profile edits regenerate the environment in Edit and Play Mode; the environment mesh/object count is unchanged after leaving Play Mode and after a domain reload; EditMode tests pass; zero console errors and warnings.

### Phase 3 — Style Abstraction & Toon / Stylized Renderer (Video #2)
**Goal:** Prove the decoupled architecture by hot-swapping visual styles mid-simulation.
- Finalize `ICloudStyleRenderer` lifecycle (initialize, sync from `CloudData`, dispose) and runtime style-switching on `CloudSkyController`.
- Build Toon/Stylized cloud renderer using smooth puff geometry or blended clusters with a custom URP HLSL/Shader Graph stepped-shading + rim-light shader.
- Author `Toon_Stylized` profile with tunable shadow steps, highlight tint, and warm/cool shadow colors.
- **Exit Criteria:** Switching between `LowPoly` and `Toon` at runtime keeps exact cloud positions, sizes, and wind momentum intact with zero console errors.

### Phase 4 — URP Volumetric / Soft Cloud Renderer (Video #3)
**Goal:** Connect the same simulation parameters to a soft, atmospheric volumetric look within URP.
- Implement `VolumetricCloudRenderer` feeding cloud bounds, density, clustering, altitude, and wind vector from `CloudSkySimulation` into a custom URP volumetric shader (bounded raymarching per cloud volume or depth-faded layered volumetric shells/billboards with directional light scattering).
- Keep shader cost controllable via step-count and resolution parameters in `Volumetric_Soft` profile.
- **Exit Criteria:** Changing simulation wind, seed, and density visibly drives volumetric cloud motion and coverage seamlessly alongside the Low Poly and Toon styles.

### Phase 5 — Showcase Polish & Recording Rig
**Goal:** Make the system effortless to record for short-form devlogs.
- Add minimal on-screen or Inspector-driven demo controls: one-click Seed Randomize, Style Switcher, Wind/Density sliders, and smooth orbit/flythrough camera presets.
- Verify clean scene startup and zero warnings in Console.