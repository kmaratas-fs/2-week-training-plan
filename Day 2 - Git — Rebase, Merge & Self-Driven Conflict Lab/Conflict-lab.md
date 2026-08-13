# Conflict Lab

Two branches (`feat/rebase-branch`, `feat/merge-branch`) created off the same commit, each changing the same line in `test.txt` differently.

**Before**
![Both branches diverged from docs: add test.txt](./images/conflict-branches-diverged.png)

**Merge branch into master**
![git merge feat/merge-branch fast-forwards master](./images/conflict-merge-fast-forward.png)

**Rebase branch onto master - conflict**
![git rebase feat/rebase-branch reports CONFLICT in test.txt](./images/conflict-rebase-conflict.png)
![Conflict markers in test.txt](./images/conflict-markers-in-file.png)

**After resolving**
![test.txt with both lines kept](./images/conflict-resolved-file.png)
![History after the rebase completes](./images/conflict-resolved-history.png)

## Explanation

- `feat/merge-branch` added the line `merge branch line` to `test.txt`.
- `feat/rebase-branch` added the line `rebase text` to the same spot in `test.txt`.

`feat/merge-branch` was merged into `master` first, so its line landed cleanly. Rebasing `feat/rebase-branch` onto the new `master` replayed its commit on top of that change, and both branches touching the same line caused a conflict.

Both sides were adding their own note to the file, not replacing the other's. Instead of picking one side, the resolution keeps both lines:

```
rebase text
merge branch line
```

This preserves both intents, nothing from either branch is lost.
