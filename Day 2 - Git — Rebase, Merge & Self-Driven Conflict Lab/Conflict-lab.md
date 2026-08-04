# Conflict Lab

Two branches (`feat/rebase-branch`, `feat/merge-branch`) created off the same commit, each changing the same line in `test.txt` differently.

**Before**
![before](./images/imagee.png)

**Merge branch into master**
![merge](./images/imagee-1.png)

**Rebase branch onto master - conflict**
![rebase conflict](./images/imagee-2.png)
![rebase conflict detail](./images/imagee-3.png)

**After resolving**
![resolved](./images/imagee-4.png)
![resolved history](./images/imagee-5.png)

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
