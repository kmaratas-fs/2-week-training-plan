
# Short MD Activity

- when any leaks in, what it costs, and what to use instead

## Where `any` Leaks In
- Untyped function params (no annotation, can't be inferred)
- Untyped 3rd-party JS libraries (no `.d.ts`)
- `JSON.parse()` results
- `as any` casts
- Spreads to anything that touches the `any` value afterward

## What It Costs
- No compiler checks (typos, wrong types, wrong arg counts all pass)
- No autocomplete/IntelliSense
- Refactors silently break (renames don't get flagged)
- Defeats the point of using TypeScript

## What to Use Instead
- **`unknown`**: safe version of `any`; must be narrowed (`typeof`, `instanceof`) before use
- **Real type annotations** on params/returns
- **`strict` / `noImplicitAny`**: turns implicit `any` into a compile error
- **`@types/...`**: packages for untyped JS libraries
- **Generics (`<T>`)**: for code that works across types but should stay type-safe
- **Union types** (`string | number`): when only a few known types are valid
