# Standalone TypeScript Activity

Goal: type a paginated tasks API, model status as a discriminated union, and never trust raw JSON — no framework, just `tsc`.

## File Structure

```
standalone-typescript/
├── tsconfig.json               # strict mode, on from line one
└── src/
    ├── types.ts                # the shapes: envelope, Task, TaskStatus union
    ├── guards.ts               # functions that check unknown JSON against those shapes
    ├── task.service.ts         # tasklist api communication, fetch + guard, throws if the shape is wrong
    └── index.ts                # small demo that calls client.ts and prints results
```


## Why It's Built This Way

- **`unknown` instead of `any`** at the fetch boundary, nothing gets used
  until it's proven to match the shape.
- **Discriminated union for status**: can't accidentally read `completedAt`
  off a task that's still `todo`; the compiler blocks it.
- **Strict mode from the start**: `tsconfig.json` turns on `strict` plus
  extra checks (`noUncheckedIndexedAccess`, `exactOptionalPropertyTypes`,
  etc.) so mistakes are caught at compile time, not runtime.
