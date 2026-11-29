# Exercise 01: Create Directories & Write Files (Prompt & Requirements)

## Goal
1. Create a nested output folder: `./data/output/2026/logs` (or `./data/<year>/logs`).
2. Write a config file (`config.txt`) using `File.WriteAllText` / `File.WriteAllTextAsync`.
3. Generate **50,000 log lines** into `app.log` using `StreamWriter` (do **not** build a 50k-line string in memory).
   - Format: `2026-11-26T18:00:00Z | LEVEL | Message #N`
4. Create a summary file (`manifest.txt`) listing the exact byte size of `app.log` using `FileInfo`.

## Key Concepts Practiced
- `Path.Combine(...)` for cross-platform macOS/Windows paths
- `Directory.CreateDirectory(...)`
- `StreamWriter` with explicit `using` scope to flush/release file locks before `FileInfo.Length`
- Caching `Enum.GetValues<LogLevel>()` and using `Random.Shared`
