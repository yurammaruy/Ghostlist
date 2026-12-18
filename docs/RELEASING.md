# Releasing

**Tags are append-only.** We never delete, move or re-create an existing tag. If a release
fails, fix the code and publish the next version (v0.1.1 failed -> v0.1.2).

1. Bump `<Version>` in `Ghostlist/Ghostlist.csproj` and `AssemblyVersion` in `repo.json`.
2. Commit and push to `main`; wait for the **Build** workflow to pass.
3. Create a NEW tag `vX.Y.Z` (never reuse one) and push it; the **Release** workflow attaches `latest.zip`.
