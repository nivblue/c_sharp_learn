# Exercise 01: Review Notes & Takeaways for Interview

## What Was Done Well
- **Stream disposal timing:** Wrapping `StreamWriter` in a dedicated `using (...) { ... }` block before calling `SummarizeLogs` guarantees the buffer is flushed and closed so `fileInfo.Length` reports the exact final byte size.
- **Zero-allocation enum sampling:** Caching `Enum.GetValues<LogLevel>()` in a `private static readonly` array avoids repeated allocations inside a 50,000-iteration loop.
- **Environment configuration:** Fallback defaults via `Environment.GetEnvironmentVariable(...) ?? ...`.

## Key Reminders for Wednesday (Dec 2, 2026)
- Always pass separate segments into `Path.Combine(baseDir, currentYear, "logs")` rather than `"$"{currentYear}/logs""` so Windows uses `\` natively.
- Avoid marking `Main` as `async Task` unless `await` is actually used inside (prevents compiler warning `CS1998`).
