# TaskBoard.Api.Tests — File Tree

```bash
Day 7 - Testing — Graded Suite (Moq as Reference)/
├── TaskBoard.Api/                          # Application
└── TaskBoard.Api.Tests/                    # Testing
    ├── TaskBoard.Api.Tests.csproj          
    ├── Factory/
    │   └── TaskItemFactory.cs              # Deterministic TaskItem builders
    └── Unit/
        ├── Controllers/
        │   └── TaskItemsControllerTests.cs # Pagination Unit tests 
        └── Services/
            ├── ApproveTaskServiceTests.cs  # Approval rules + save verification
            └── TaskItemServiceTests.cs     # Pagination, filters, ordering
```

## Test doubles

Every test uses `Mock<T>` with `MockBehavior.Strict`, so any call that was not explicitly
set up fails the test rather than silently returning a default.

`MockQueryable.Moq` exists for one reason: pagination is composed as an `IQueryable<T>` and
executed by EF's `CountAsync`/`ToListAsync`. A plain `List.AsQueryable()` has no
`IAsyncQueryProvider` and throws at runtime, so `BuildMock()` supplies a queryable that
supports async execution. 

No database is involved.
