# MYT-3108 notes

## What the agent proposed

- It made the search text a query parameter. That part is correct and I kept it.
- It "sanitized" `sortBy` by removing quotes and semicolons, but still joined it into `ORDER BY`.
  The injection was still open: a `CASE WHEN (SELECT ...)` expression needs neither character.
- It removed apostrophes from the text and switched to exact matching. This broke `O'Brien` and
  `dental`, and added no protection because the text was already a parameter.
- Its tests passed because none tried `sortBy`, and one required the wrong exact-match behavior.

## What I changed and why

- `sortBy` and `sortDir` use an allowlist. Column names cannot be parameters, so only fixed
  strings from the code reach `ORDER BY`. Anything else throws `ArgumentException`.
- The search is "contains" again, with apostrophes kept. The text is still a parameter.
- `%`, `_`, `[` and `\` in the text are escaped, so they match literally.
- I corrected the agent's exact-match test, because it contradicted `FINDING.md`.

## Evidence

- On the agent's version, a `CASE` expression in `sortBy` changed the result order depending on
  the first letter of another member's name. It is now rejected, and a test covers it.
- `dotnet test`: 22 of 22 pass. 10 of the 18 cases in `MyTests.cs` fail on the agent's version.
- `dotnet run --project check`: sorting 4/4, search 4/4.
- Still open: merge through the pipeline and a new scan. The tests use SQLite; production is SQL
  Server, so it should be checked there too. Callers must verify access to `memberId`.
