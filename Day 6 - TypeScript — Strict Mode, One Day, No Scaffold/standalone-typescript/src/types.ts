// Domain types for the paginated tasks API.
// Mirrors the shape of TaskBoard.Api's PaginatedApiResponse<TaskItemResponse>,
// but models status as a discriminated union instead of a flat enum so each
// state can carry the data that only makes sense for that state.

export type TaskPriority = "low" | "medium" | "high";

export type TaskStatus =
  | { kind: "todo" }
  | { kind: "in_progress"; startedAt: string }
  | { kind: "done"; completedAt: string };

export type ResponseStatus =
  | "Success"
  | "Created"
  | "NoContent"
  | "NotFound"
  | "BadRequest"
  | "Conflict"
  | "Error";

export interface Task {
  id: number;
  title: string;
  description: string | null;
  status: TaskStatus;
  priority: TaskPriority;
  dueDate: string | null;
  createdAt: string;
  updatedAt: string | null;
}

export interface PaginationMeta {
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface PaginatedTasksEnvelope {
  success: boolean;
  status: ResponseStatus;
  message: string | null;
  errors: readonly string[] | null;
  data: readonly Task[];
  pagination: PaginationMeta;
}

// Exhaustiveness helper for switch statements over TaskStatus.kind.
export function assertNever(value: never): never {
  throw new Error(`Unhandled TaskStatus.kind: ${JSON.stringify(value)}`);
}

// Example of consuming the discriminated union — kept here so the
// exhaustiveness check lives next to the type it protects.
export function describeStatus(status: TaskStatus): string {
  switch (status.kind) {
    case "todo":
      return "Not started";
    case "in_progress":
      return `In progress since ${status.startedAt}`;
    case "done":
      return `Completed ${status.completedAt}`;
    default:
      return assertNever(status);
  }
}
