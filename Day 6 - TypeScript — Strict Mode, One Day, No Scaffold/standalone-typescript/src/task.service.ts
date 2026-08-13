import { isPaginatedTasksEnvelope } from "./guards.js";
import type { PaginatedTasksEnvelope } from "./types.js";


// Fetch layer: the network response is `unknown` until it passes
// isPaginatedTasksEnvelope. Nothing downstream ever sees raw JSON.

export class ApiError extends Error {
  constructor(
    message: string,
    public override readonly cause?: unknown,
  ) {
    super(message);
    this.name = "ApiError";
  }
}

export interface FetchTasksOptions {
  pageNumber?: number;
  pageSize?: number;
}

export async function fetchPaginatedTasks(baseUrl: string, options: FetchTasksOptions = {} ): Promise<PaginatedTasksEnvelope> {
  const url = new URL("/api/tasks", baseUrl);

  if (options.pageNumber !== undefined) {
    url.searchParams.set("pageNumber", String(options.pageNumber));
  }

  if (options.pageSize !== undefined) {
    url.searchParams.set("pageSize", String(options.pageSize));
  }

  let response: Response;

  try {
    response = await fetch(url);
  } catch (cause) {
    throw new ApiError(`Network request to ${url} failed`, cause);
  }

  if (!response.ok) {
    throw new ApiError(`Tasks API responded with ${response.status} ${response.statusText}`);
  }

  let body: unknown;
  try {
    body = await response.json();
  } catch (cause) {
    throw new ApiError("Tasks API response was not valid JSON", cause);
  }

  if (!isPaginatedTasksEnvelope(body)) {
    throw new ApiError("Tasks API response did not match the expected envelope shape");
  }

  return body;
}
