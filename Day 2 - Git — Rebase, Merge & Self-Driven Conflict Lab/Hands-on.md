# Hands-on

## Rebase

**Before**
![Before rebase](./images/hands-on-rebase-before.png)

**After**
![After rebase](./images/hands-on-rebase-after.png)

## Merge

**Before**
![Before merge](./images/hands-on-merge-before.png)

**After**
![After merge](./images/hands-on-merge-after.png)

## Reflection

**Rebase**<br/>
Rebase replays the commits from the active branch (`feat/feature-1`) on top of `master`, giving a linear history with no extra merge commit.

Trade-offs:
- Rewrites commit hashes, so it's risky on commits already pushed/shared with others.

**Merge** <br/>
Merge adds a new commit (`Merge branch 'master' into feat/feature-1`) with two parents, joining the branches without touching existing commits.

Trade-offs:
- Noisy commit history.

## When to use which

- **Rebase when the branch is private** - still local, or pushed but nobody else is working on it. Rebasing before opening the PR cleans the history into a straight line that reviewers can read commit by commit, and it drops the merge commits that carry no information.
- **Merge when the branch is already shared** - if someone else has pulled the branch, merge `master` into it instead. Merge only adds a commit, so their local copy still fast-forwards.
- **Merge when the shape of the history matters** - a merge commit records that a set of commits was developed together and integrated as a unit. Rebase flattens that away.
- **Never rebase commits others have already pulled.** Rebase creates new commits with new hashes; the old ones stay in the other person's clone. When they pull, git sees two unrelated lines of history and they get duplicate commits or a conflict-filled merge to untangle.

The rule of thumb I used: rebase to tidy up my own work before sharing it, merge once it's shared.

On this day's exercise I used **rebase** for `feat/feature-1` - the branch was local and unpushed, and I wanted the linear history shown in the "After rebase" screenshot. I did the merge as a side-by-side comparison, not because the branch needed it.
