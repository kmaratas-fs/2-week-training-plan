import { fetchPaginatedTasks, ApiError } from "./task.service.js";
import { describeStatus } from "./types.js";

async function main(): Promise<void> {
  try {
    const envelope = await fetchPaginatedTasks("http://localhost:5000", {
      pageNumber: 1,
      pageSize: 20,
    });

    for (const task of envelope.data) {
      console.log(`#${task.id} ${task.title} — ${describeStatus(task.status)}`);
    }

    console.log(
      `Page ${envelope.pagination.pageNumber} of ${envelope.pagination.totalPages} ` +
        `(${envelope.pagination.totalCount} total)`,
    );
  } catch (error) {
    if (error instanceof ApiError) {
      console.error(`Failed to load tasks: ${error.message}`);
      return;
    }
    throw error;
  }
}

main();
