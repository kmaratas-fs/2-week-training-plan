import type {
  PaginatedTasksEnvelope,
  PaginationMeta,
  ResponseStatus,
  Task,
  TaskPriority,
  TaskStatus,
} from "./types.js";

// Type guards that narrow `unknown` JSON into the domain types from types.ts.
// Nothing past the fetch boundary is trusted until it passes one of these.

const RESPONSE_STATUSES: readonly ResponseStatus[] = [
  "Success",
  "Created",
  "NoContent",
  "NotFound",
  "BadRequest",
  "Conflict",
  "Error",
];


function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === "object" && value !== null && !Array.isArray(value);
}

function isString(value: unknown): value is string {
  return typeof value === "string";
}

function isNullableString(value: unknown): value is string | null {
  return value === null || isString(value);
}

function isNumber(value: unknown): value is number {
  return typeof value === "number" && Number.isFinite(value);
}

function isBoolean(value: unknown): value is boolean {
  return typeof value === "boolean";
}

function isResponseStatus(value: unknown): value is ResponseStatus {
  return isString(value) && (RESPONSE_STATUSES as readonly string[]).includes(value);
}

const TASK_PRIORITIES: readonly TaskPriority[] = ["low", "medium", "high"];

function isTaskPriority(value: unknown): value is TaskPriority {
  return isString(value) && (TASK_PRIORITIES as readonly string[]).includes(value);
}

export function isTaskStatus(value: unknown): value is TaskStatus {
  if (!isRecord(value) || !isString(value["kind"])) return false;

  switch (value["kind"]) {
    case "todo":
      return true;
    case "in_progress":
      return isString(value["startedAt"]);
    case "done":
      return isString(value["completedAt"]);
    default:
      return false;
  }
}

export function isTask(value: unknown): value is Task {
  if (!isRecord(value)) return false;

  return (
    isNumber(value["id"]) &&
    isString(value["title"]) &&
    isNullableString(value["description"]) &&
    isTaskStatus(value["status"]) &&
    isTaskPriority(value["priority"]) &&
    isNullableString(value["dueDate"]) &&
    isString(value["createdAt"]) &&
    isNullableString(value["updatedAt"])
  );
}

function isPaginationMeta(value: unknown): value is PaginationMeta {
  if (!isRecord(value)) return false;

  return (
    isNumber(value["pageNumber"]) &&
    isNumber(value["pageSize"]) &&
    isNumber(value["totalCount"]) &&
    isNumber(value["totalPages"])
  );
}

export function isPaginatedTasksEnvelope(value: unknown): value is PaginatedTasksEnvelope {
  if (!isRecord(value)) return false;

  const errors = value["errors"];
  const errorsOk = errors === null || (Array.isArray(errors) && errors.every(isString));

  return (
    errorsOk &&
    Array.isArray(value["data"]) &&
    value["data"].every(isTask) &&
    isBoolean(value["success"]) &&
    isResponseStatus(value["status"]) &&
    isNullableString(value["message"]) &&
    isPaginationMeta(value["pagination"])
  );
}
