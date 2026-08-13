# Safety net (stretch)

## Current commits
![Commit history before the reset, with dd89a70 on master](./images/reflog-before-reset.png)

## Removing a commit
![git reset --hard HEAD~1 drops dd89a70 from the log](./images/reflog-commit-dropped.png)

`git reset --hard HEAD~1` moved `master` back one commit, so `dd89a70 feat: add lost-commit.txt` disappeared from `git log` and `lost-commit.txt` was gone from the working tree.

## Finding the lost commit
![git reflog listing dd89a70 at HEAD@{1}](./images/reflog-found-lost-commit.png)

`git reset` only moved the branch pointer — the commit object itself was still in the repository, just unreachable, so `git log` had no way to show it.

`git reflog` records every movement of `HEAD` (commits, checkouts, resets, rebases) in the local repo, which gives a way back to commits no branch points at anymore. Reading the list from the top: `HEAD@{0}` is the reset I had just done, and `HEAD@{1}` is `dd89a70 commit: feat: add lost-commit.txt` — the commit I dropped.

## Restoring a commit
![master back at dd89a70 after git reset --hard dd89a70](./images/reflog-commit-restored.png)

`git reset --hard dd89a70` pointed `master` back at that commit, restoring both the log entry and `lost-commit.txt`. `HEAD@{1}` would have worked in place of the hash.

`git reset --hard` was the right tool here because I wanted the branch tip back where it was. If the commit belonged somewhere else — say I wanted it on a different branch — `git cherry-pick dd89a70` would copy it over instead of moving the pointer.

Worth knowing: reflog is local-only (it isn't pushed or cloned) and entries expire, by default after 90 days for reachable commits and 30 for unreachable ones.
