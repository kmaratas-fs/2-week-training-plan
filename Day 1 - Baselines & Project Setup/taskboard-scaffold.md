# Task-board Application

## Structure

```bash
├───Common                  # Shared response wrappers
├───Controllers             # HTTP endpoints
├───Data
│   ├───db  
│   ├───Migrations  
│   ├───Models              # Entities
│   └───Repositories        # DB communication
│       └───BaseRepository  # Generic CRUD repository
├───Dtos                    # Request/response DTOs
├───Extensions              # Mapping helpers
├───Properties       
└───Services                # Business logic(TaskItemService)
```

## Scaffold
1. SQLite database with EF Core, seeded on startup via `DbSeeder`.
2. Swagger/OpenAPI enabled in development for interactive API docs.
3. Task-board CRUD endpoints with filtering (status, priority) and pagination.
4. Reusable building blocks shared across the API: `ApiResponse`/`PaginatedApiResponse` for consistent response shapes.
5. `BaseRepository`/`BaseController` for common data-access and response-handling logic.
