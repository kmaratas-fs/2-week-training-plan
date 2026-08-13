# Week 1 Summary

What I've done so far: Day 1 through Day 4.

## Day 1 – Baselines & Project Setup
- Took the TypeScript, Git, and SQL pluralsight baseline tests
- Recorded a 1-minute self-intro video
- Built the starting Task Board API (ASP.NET Core + EF Core + SQLite)
- Set up the GitHub repo with a protected main branch (no direct pushes, PRs only)

## Day 2 – Git: Rebase, Merge & Conflict Lab
- Updated a branch two ways: once with rebase, once with merge, and compared the results
- Rebase = replays commits on top, clean straight-line history, but rewrites history
- Merge = adds a join commit, keeps history as-is, but messier to read
- Caused a conflict on purpose (two branches editing the same line) and fixed it by keeping both changes instead of picking one
- Recovered a deleted commit using `git reflog`

## Day 3 – SQL I: Joins & the Zero-Task Query
- Wrote a query that lists every user with their task count, including users with zero tasks
- Used `LEFT JOIN` so users with no tasks still show up (a normal `JOIN` would have hidden them)
- Checked the results against the seeded database to confirm the numbers were right
- Added User Table at Day 1's Task

## Day 4 – SQL II: Indexes
- Seeded 300,000 test tasks across 1,000 users, deliberately skewed so a couple of users hold most of the rows
- Timed a filtered query before adding an index, then again after
- Compared the before/after query plans in pgAdmin with `EXPLAIN (ANALYZE, BUFFERS)` to confirm the index was actually being used: `Parallel Seq Scan` became `Bitmap Index Scan`, 79ms to 2ms
- Learned the harder lesson from a first attempt that measured nothing useful — the query has to be a selective equality filter, and the plan (not the stopwatch) is the evidence
- Finished Day 1 SQL Baseline Recorded Take-Home Pre-Assessment.