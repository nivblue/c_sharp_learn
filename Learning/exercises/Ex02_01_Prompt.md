# Exercise 02: Search, Filter & Stream-Read Files (Prompt & Requirements)

## Goal
1. Seed a nested folder tree containing `.log`, `.csv`, and `.tmp` files (`SeedSampleFilesAsync`).
2. Recursively find all `.log` and `.csv` files under `dataDir` (ignoring `.tmp` files) using `Directory.EnumerateFiles`.
3. Filter to include **only** files larger than **500 bytes** using `FileInfo`.
4. Stream-read each matching file line-by-line asynchronously (`File.ReadLinesAsync` / `StreamReader.ReadLineAsync`), count lines containing `"ERROR"`, and write an aggregated summary report to `search_report.txt`.
5. Print the final report to the console.

## Expected Result
- `tiny.log` skipped (< 500 bytes)
- `ignore.tmp` skipped (disallowed extension)
- `service.log` (10 errors) + `metrics.csv` (10 errors) = `20` total `ERROR` lines
