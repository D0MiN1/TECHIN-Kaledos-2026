# TECHIN development rules
- Communicate in Lithuanian. Write code and meaningful commit messages in English.
- Build an original single-player Windows x64 full 3D third-person winter adventure with C#, a semi-open world, perspective projection and URP. Keep Unity 6000.6.11f1 and URP unchanged without owner approval. Do not switch to a sprite-only or 2D Renderer architecture.
- Keep health as the only player vital. Sprint freely. Retain the story deadline, weather, obstacles, healing and one-time stove objective.
- Follow GAME_DESIGN.md and the official competition story. Keep the 12-shard deadline at Christmas Eve midnight. Adapt each announced Grinch challenge to that story. Commit each official challenge separately.
- Prefer installed Unity CLI, Pipeline and C# Editor automation. Verify syntax using local help. Inspect existing systems before changing them and preserve working mechanics, saves and .meta GUIDs.
- Keep systems small and modular, optimize from the start and record only measured results. Test each completed system, commit separately and push after testing. No force pushes or rewritten history.
- Run tests for the changed behavior and its direct dependencies. Do not repeat the full suite for local changes or rerun passing tests when their coverage is unaffected.
- Work only on this project. Preserve original models and textures. Do not buy assets without permission or copy other games' assets or code. Keep Library, Temp, Logs, local settings, credentials and assets without redistribution rights out of Git. Use Git LFS for tracked large binary formats.
- Record each released obstacle and its verification in docs/CHALLENGES.md. Track performance on the stated target hardware. Do not fabricate results.

- Use original cel-shaded toon 3D art. MainWorld is the only shipped scene. Keep the integrated toon village and the editor fixtures needed to bake or test it. Keep shared URP shaders, configurable outlines and the five existing quality profiles.
