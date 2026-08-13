# TypeScript 5 Fundamentals - Course Notes

Source: *TypeScript 5 Fundamentals* (Pluralsight), Brice Wilson

## Table of Contents

1. [Getting Started](#1-getting-started)
2. [Basic Syntax & Data Types](#2-basic-syntax--data-types)
   - [Variable Declarations](#variable-declarations)
   - [Type Annotations vs. Inference](#type-annotations-vs-inference)
   - [Primitive & Built-in Types](#primitive--built-in-types)
   - [Union Types](#union-types)
   - [strictNullChecks](#strictnullchecks)
   - [Arrays](#arrays)
   - [Control Flow](#control-flow)
   - [Control Flow Type Analysis](#control-flow-type-analysis)
3. [Creating and Calling Functions](#3-creating-and-calling-functions)
   - [Type Annotations on Functions](#type-annotations-on-functions)
   - [Parameters (Optional, Default, Rest)](#parameters-optional-default-rest)
   - [Arrow Functions](#arrow-functions)
   - [Function Overloads](#function-overloads)
   - [Function Types](#function-types)
4. [Interfaces](#4-interfaces)
   - [Declaring Interfaces](#declaring-interfaces)
   - [Duck Typing](#duck-typing)
   - [Function Type Interfaces](#function-type-interfaces)
   - [Extending Interfaces](#extending-interfaces)
   - [Implementing Interfaces with Classes](#implementing-interfaces-with-classes)
5. [Classes](#5-classes)
   - [Class Members](#class-members)
   - [Inheritance](#inheritance)
   - [Abstract Classes](#abstract-classes)
   - [Class Expressions](#class-expressions)
6. [Modules](#6-modules)
   - [Export](#export)
   - [Import](#import)
   - [Module Resolution](#module-resolution)
   - [Organizing Code Across Files](#organizing-code-across-files)
7. [Asynchronous Code](#7-asynchronous-code)
   - [Promises](#promises)
   - [async/await](#asyncawait)
8. [Generics](#8-generics)
   - [Generic Functions](#generic-functions)
   - [Generic Interfaces & Classes](#generic-interfaces--classes)
   - [Generic Constraints](#generic-constraints)
9. [Type Declaration Files](#9-type-declaration-files)
   - [Finding & Installing Declaration Files](#finding--installing-declaration-files)
10. [Decorators](#10-decorators)
    - [Decorating a Method](#decorating-a-method)
11. [Debugging](#11-debugging)
    - [Debugging with VS Code](#debugging-with-vs-code)
    - [Debugging with Chrome DevTools](#debugging-with-chrome-devtools)

---

## 1. Getting Started

- TypeScript = a **superset of JavaScript** + static typing. Compiles down to plain, readable JavaScript that runs anywhere JS runs.
- **Setup**: editor (VS Code) + Node.js + TypeScript (`npm install -g typescript`).
- **Compile**: `tsc app.ts` → outputs `app.js`. Useful flags:
  - `tsc --outDir js app.ts` — put output in a folder
  - `tsc --watch` — auto-recompile on save
- **Project config**: `tsc --init` creates `tsconfig.json` so you don't retype compiler flags. Run `tsc` alone to use it.
- **VS Code workflow**: `tasks.json` (compile task) + `launch.json` (`preLaunchTask` + run with Node) lets you hit **F5** to compile & run.
- Official docs: [typescriptlang.org](https://www.typescriptlang.org) → Handbook is the best reference.

---

## 2. Basic Syntax & Data Types

### Variable Declarations
Use `let`/`const`, not `var` (avoids hoisting confusion). Prefer `const` by default.

### Type Annotations vs. Inference
```ts
let x: string = "hi";   // explicit annotation
let y = "hi";           // inferred as string automatically
```
Annotations aren't required, but improve readability (especially for function return values).

### Primitive & Built-in Types
`boolean`, `number`, `string` (+ template strings via backticks), `array`, `enum`, `void`, `null`, `undefined`, `never` (functions that never return), `any` (opts out of type checking — avoid it).

### Union Types
A variable can hold one of several types:
```ts
let someValue: number | string;
```

### strictNullChecks
With this compiler option on, `null`/`undefined` are NOT assignable to other types by default. To allow them, add to a union: `string | null | undefined`.

### Arrays
```ts
let names: string[] = ["a", "b"];
let names2: Array<string> = ["a", "b"]; // generic syntax, same result
let mixed: any[] = [1, true, "x"];      // avoid — loses type safety
```

### Control Flow
Standard `for`, `while`, `if/else`, `switch`.

### Control Flow Type Analysis
TypeScript narrows a union type inside conditional branches (e.g., inside `if (typeof x === "string")`, `x` is treated as `string` only).

---

## 3. Creating and Calling Functions

### Type Annotations on Functions
```ts
function funFunc(score: number, message: string): string { ... }
```
`--noImplicitAny` (included in `strict`) forces you to annotate parameters — TypeScript can't infer them.

### Parameters (Optional, Default, Rest)
- **Optional**: `age?: number` (must come after required params)
- **Default**: `title: string = "Untitled"` (effectively optional)
- **Rest**: `...bookIDs: number[]` (must be last param)

### Arrow Functions
```ts
const squareIt = (x: number) => x * x;       // implicit return, 1 param → parens optional (unless typed)
const add = (a: number, b: number) => a + b; // multiple params need parens
const noop = () => { /* ... */ };             // zero params need parens
```
Multi-line bodies need `{}` and an explicit `return`.

### Function Overloads
Declare multiple signatures, one implementation using `any` + type guards:
```ts
function GetTitles(director: string): string[];
function GetTitles(director: string, streaming: boolean): string[];
function GetTitles(director: string, streaming?: boolean): string[] {
  // single implementation handles both cases
}
```

### Function Types
Functions have types too, defined by parameter + return types:
```ts
let idGenerator: (a: string, b: number) => string;
idGenerator = CreateMovieID; // assignable since types match
```

---

## 4. Interfaces

### Declaring Interfaces
An interface is a **contract** defining the *shape* of an object (properties + method signatures, no implementation). Compiles to nothing in JS — compile-time only.

```ts
interface Movie {
  title: string;
  director: string;
  yearReleased: number;
  streaming: boolean;
  length?: number;              // optional property
  logReview?: (review: string) => void; // optional method
}
```

### Duck Typing
If an object has the required shape, it can be used as that type even without explicitly declaring it. Extra properties are fine *unless* the variable is explicitly typed as the interface (then only known properties are allowed).

```ts
interface Duck {
  walk(): void;
  swim(): void;
  quack(): void;
}

// Never declared as type Duck, but has the same shape
const probablyADuck = {
  walk: () => console.log("walking"),
  swim: () => console.log("swimming"),
  quack: () => console.log("quack!"),
};

function flyOverWater(d: Duck) {
  d.swim();
}

flyOverWater(probablyADuck); // works — it has everything a Duck needs
```

```ts
interface Movie {
  title: string;
  director: string;
  yearReleased: number;
  streaming: boolean;
}

// Not typed as Movie, but matches the shape (plus an extra prop)
const myMovie = {
  title: "A New Hope",
  director: "George Lucas",
  yearReleased: 1977,
  streaming: true,
  genre: "Sci-Fi",          // extra prop — still fine here
};

function printMovieInfo(movie: Movie) {
  console.log(movie.title);
}

printMovieInfo(myMovie); // no error — duck typing
```
> Note: if a variable is explicitly annotated with `: Movie`, TypeScript's excess property check kicks in and extra properties like `genre` are no longer allowed.

### Function Type Interfaces
Give a name to a function type:
```ts
interface StringGenerator {
  (id: string, num: number): string; // note: colon, not arrow
}
```

### Extending Interfaces
Composition of smaller interfaces into larger ones:
```ts
interface Person { name: string; email: string; }
interface Director extends Person { numMoviesDirected: number; }
```

### Implementing Interfaces with Classes
```ts
class Performer implements CastMember { ... }
```

---

## 5. Classes

Template for creating objects with shared properties/methods.

```ts
class Video {
  title: string = "";
  private year: number;          // access modifier
  static medium = "Audio/Visual"; // belongs to class, not instances

  constructor(title: string, year: number) {
    this.title = title;
    this.year = year;
  }

  printItem(): void { console.log(`${this.title} (${this.year})`); }
}
```

### Class Members
- **Constructors**: one per class, named `constructor`. Use optional params for flexibility.
- **Parameter properties** — shortcut to declare + assign in one step:
  ```ts
  constructor(public title: string, private year: number) {}
  ```
- **Accessors**: `get`/`set` for custom property logic (getter: no args, optional return type; setter: exactly one arg, no return type).
- **Access modifiers**: `public` (default), `private` (class only), `protected` (class + subclasses). Newer JS `#field` syntax gives true runtime privacy.

### Inheritance
```ts
class Documentary extends Video {
  constructor(title: string, year: number, public subject: string) {
    super(title, year); // required if subclass has its own constructor
  }
  override printItem(): void {
    super.printItem();  // call parent version
    console.log(this.subject);
  }
}
```

### Abstract Classes
Can't be instantiated directly; may mix implemented members with `abstract` (unimplemented) methods that subclasses must implement:
```ts
abstract class Video {
  abstract printCredits(): void; // no body — subclasses must implement
}
```

### Class Expressions
Anonymous class definitions assignable to a variable, usable anywhere a class is expected.

---

## 6. Modules

Splits code into files; each file with `import`/`export` is a module. Benefits: encapsulation, reusability, higher-level code organization.

### Export
```ts
export interface Person { ... }         // inline export
export default class Employee { ... }   // default export (one per module)

// or as a statement:
export { Person, Employee as StaffMember };
```

### Import
```ts
import { Person, Employee } from "./person";
import Worker from "./person";              // default import, any name
import { Employee as CoWorker } from "./person"; // aliased import
import * as HR from "./person";             // import everything under a namespace
```

### Module Resolution
Relative paths (`./`, `../`) point to your own files; non-relative paths (`lodash`) are resolved via `node_modules` (Node strategy) or directory-walking (Classic strategy), set via `moduleResolution` compiler option. `module` compiler option controls output format (commonjs, ES2015, etc.).

### Organizing Code Across Files
Split a monolithic `app.ts` into `interfaces.ts`, `classes.ts`, `functions.ts`, each exporting what other modules need.

---

## 7. Asynchronous Code

JavaScript is single-threaded — synchronous slow tasks (network calls, file reads) block everything. Async code keeps the app responsive.

### Promises
Represent the eventual result of async work. Need `target: ES2015+`.
```ts
function getMoviesByDirector(director: string): Promise<string[]> {
  return new Promise<string[]>((resolve, reject) => {
    setTimeout(() => {
      const titles = GetTitles(director);
      if (titles.length > 0) resolve(titles);
      else reject("No movies found");
    }, 2000);
  });
}

getMoviesByDirector("George Lucas")
  .then(titles => console.log(titles))
  .catch(reason => console.log(reason));
```
`then`/`catch` both return Promises → chainable. `then` can take a 2nd callback for rejection instead of `catch`.

### async/await
Cleaner, linear syntax built on Promises:
```ts
async function logSearchResults(director: string) {
  const foundMovies = await getMoviesByDirector(director); // pauses here, doesn't block app
  console.log(foundMovies);
}

logSearchResults("Nobody").catch(reason => console.log(reason));
```
- Functions with `await` must be marked `async`.
- `async` functions always return a `Promise`.
- Errors: wrap in `try/catch`, or chain `.catch()` on the call.

---

## 8. Generics

Write functions/classes/interfaces that work across multiple types via **type parameters** (conventionally `T`), specified in `<angle brackets>`.

Built-in example: `Array<T>` — e.g. `Array<Book>` is same as `Book[]`.

### Generic Functions
```ts
function LogAndReturn<T>(item: T): T {
  console.log(item);
  return item;
}
LogAndReturn<string>("hi");  // or let TS infer: LogAndReturn("hi")
```

### Generic Interfaces & Classes
```ts
interface Inventory<T> {
  getNewestItem(): T;
  addItem(item: T): void;
  getAllItems(): T[];
}

class Favorites<T> {
  private items: Array<T> = [];
  add(item: T): void { this.items.push(item); }
  getFirst(): T { return this.items[0]; }
}

const favoriteMovies = new Favorites<Movie>();
```

### Generic Constraints
Restrict which types are valid using `extends`:
```ts
interface FavoriteItem { title: string; }
class Favorites<T extends FavoriteItem> {
  find(title: string): T | undefined { ... } // can now safely access .title
}
```
Constraints are what make generics genuinely useful beyond trivial cases.

---

## 9. Type Declaration Files

`.d.ts` files describe the types in a plain JavaScript library so TypeScript can type-check your usage of it. They don't replace the library — you still install/ship the real JS.

### Finding & Installing Declaration Files
- Check npm for the TypeScript logo, or install separately from the `@types` org:
  ```
  npm install lodash
  npm install @types/lodash
  ```
- Community-maintained declarations live in the **DefinitelyTyped** GitHub repo (may occasionally lag behind the library's actual version).
- Usage:
  ```ts
  import * as _ from "lodash";
  console.log(_.snakeCase(movie.title));
  ```

---

## 10. Decorators

A decorator is a function that modifies/wraps a class, method, property, or accessor — a form of metaprogramming (similar to C# attributes / Java annotations).

**TypeScript 5** implements the new (stage 3) JS decorator proposal — **not compatible** with older `--experimentalDecorators` syntax from earlier TS versions. Applied with `@decoratorName` directly above the declaration.

### Decorating a Method
```ts
function logMethodInfo(originalMethod: any, context: ClassMethodDecoratorContext) {
  function replacementMethod(this: any, ...args: any[]) {
    console.log(context.kind, context.name);
    return originalMethod.call(this, ...args);
  }
  return replacementMethod;
}

class Documentary extends Video {
  @logMethodInfo
  printItem(): void { ... }
}
```
Niche skill mostly used by library/framework authors, but useful to recognize.

---

## 11. Debugging

Source maps (`sourceMap: true` in `tsconfig.json`) map compiled JS back to your original `.ts` files — required for meaningful breakpoints/stepping. Recompile after enabling.

### Debugging with VS Code
- Set breakpoints in the margin, then either:
  - Run via a **JavaScript Debug Terminal** (`node app.js`) — auto-attaches debugger, or
  - Add a `launch.json` config (`Node.js: Launch Program`) and run via the Debug panel.
  - Use Step Over / Continue, inspect the Variables pane, add Watch expressions.

### Debugging with Chrome DevTools
- For browser apps: open `Sources` panel, Chrome auto-loads `.ts` source via the source map, set breakpoints directly in the TypeScript file.
- Prefer this over `console.log` debugging for anything non-trivial.
