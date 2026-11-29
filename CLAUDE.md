# CLAUDE.md

## Project Context
This is a Unity **Universal 3D (URP)** procedural cloud generation project built around a strict separation between **sky simulation/data** and **visual rendering styles** (starting with Low Poly, designed to expand into Toon and Volumetric renderers without altering simulation logic).

Always read `SPEC.md` before starting a new phase or architectural change.

---

## Non-Negotiable Red Lines
1. **Never edit Unity YAML or metadata files by hand.** Do not directly modify `.meta`, `.unity`, `.prefab`, `.mat`, or `ProjectSettings/*.asset` files unless explicitly instructed. Use Unity MCP tools to manipulate scenes, GameObjects, components, and Editor state.
2. **Never couple simulation logic to rendering.** Core sky math, noise sampling, cloud placement, wind drift, and lifecycle state must live in pure C# (no `UnityEngine.Rendering`, `MeshFilter`, or shader dependencies in the simulation layer).
3. **Never allocate per frame in hot paths.** Do not allocate arrays, `List<T>`, `Mesh` instances, or LINQ queries inside `Update()`, `LateUpdate()`, or per-frame simulation ticks. Use pre-allocated buffers, object pooling, and reusable `Mesh` instances.
4. **Always clean up procedural resources.** Every runtime-created `Mesh` or `Material` instance must be explicitly released (`Destroy` in Play Mode, `DestroyImmediate` in Edit Mode) when pooled objects or generators are torn down. Never leak procedural meshes on domain reload or scene unload.
5. **Never skip compilation and console verification.** After every C# or shader edit, trigger compilation/refresh via Unity MCP and inspect the Unity Console for compiler errors and warnings before declaring a task complete.
6. **Never widen scope silently.** Only implement the currently active phase in `SPEC.md`. Do not refactor unrelated systems, install extra UPM packages, or jump ahead to future cloud styles without explicit approval.
7. **Never fake visual verification.** Do not claim a procedural cloud "looks good" without either inspecting Editor state/screenshots via MCP or asking the user to confirm in Scene/Game View.

---

## Code Readability & Engineering Standards
- **Single Responsibility:** Each class must have one clear job (e.g., density field sampling, icosphere generation, mesh splitting, pool management, or style rendering—never a monolithic `CloudManager` god class).
- **Explicit Naming:** Prefer descriptive, domain-accurate names (`condensationBaseAltitude`, `puffScatterRadius`, `flatShadedTriangles`) over cryptic abbreviations (`cBase`, `rad`, `tris2`).
- **No Magic Numbers:** Expose tunable visual/simulation values via `ScriptableObject` profile assets with `[Range]`, `[Tooltip]`, and `[Header]` attributes. Keep internal constants explicitly named (`private const float`).
- **Explain Non-Obvious Math:** Add concise inline comments explaining *why* a math formula, noise octave weighting, normal split, or coordinate remap exists. Do not write comments that merely restate C# syntax.
- **Keep Methods Short & Flat:** Aim for small, composable methods with early returns rather than deeply nested conditionals. Avoid unnecessary `try/catch` blocks in procedural generation or update loops; validate inputs explicitly at boundaries (e.g., clamping seeds, counts, and subdivisions).
- **Determinism First:** All procedural placement and mesh variation must be driven by an explicit `int seed` and deterministic PRNG (never scatter unseeded `UnityEngine.Random.value` calls inside generators).
- **Inspector Hygiene:** Serialize private fields with `[SerializeField]` instead of exposing mutable `public` fields. Separate runtime debug telemetry from authorable settings.
- **Consistent C# Conventions:** Use namespaces mirroring the folder structure (`ProceduralClouds.Core`, `ProceduralClouds.Rendering`, `ProceduralClouds.Runtime`, `ProceduralClouds.Editor`), XML doc comments on public interfaces, and explicit access modifiers on all members.

---

## Tooling & Workflow Rules
- **Prefer Graphify Before Broad Grep:** When orienting in the codebase, tracing callers, or checking impact across assemblies, query the Graphify knowledge graph first before scanning multiple files manually. Fall back to direct file reads to verify exact lines before editing.
- **Prefer Unity MCP Over Manual Editor Steps:** When creating test scenes, attaching components, checking compile logs, or running EditMode tests, use Unity MCP tools instead of asking the user to click through the Inspector—unless manual visual inspection is required.
- **Small, Verifiable Steps:** Implement one logical unit at a time, verify compilation via Unity Console, run relevant EditMode tests, and summarize what changed.
- **Phase Transitions:** Before moving to the next phase in `SPEC.md`, confirm all Exit Criteria for the current phase are met and remind the user to commit and refresh the Graphify index.

---

## Git Workflow
- **No direct commits or pushes to `main`.** Work on a topic branch (`<type>/<short-description>`), keep commits small and descriptive, push, open a PR with **Summary** and **Test plan** sections, merge after CI passes, then delete the branch.
- **Commit Messages:** Use Conventional Commits (`<type>(scope): <imperative summary>`). Commit messages and PR text are written in English.
- **Merge Method:** **Rebase-merge** (linear history, small atomic commits preserved). Use squash-merge only when a PR's commits are messy or WIP, and keep the squash message in the same format. Never create plain merge commits.