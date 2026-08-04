# Hands-om

## Rebase

**Before**
![Before rebase](./images/image.png)

**After**
![After rebase](./images/image-3.png)

## Merge

**Before**
![Before merge](./images/image-1.png)

**After**
![After merge](./images/image-2.png)

## Reflection

**Rebase**<br/>
Rebase replays the commits from the active branch (`feat/feature-1`) on top of `master`, giving a linear history with no extra merge commit.

Trade-offs:
- Rewrites commit hashes, so it's risky on commits already pushed/shared with others.

**Merge** <br/>
Merge adds a new commit (`Merge branch 'master' into feat/feature-1`) with two parents, joining the branches without touching existing commits.

Trade-offs:
- Noisy commit history.
