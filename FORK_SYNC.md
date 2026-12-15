# Fork Sync & Release Guide

This fork tracks [`mrc4tt/MatchZy`](https://github.com/mrc4tt/MatchZy) releases automatically via [`.github/workflows/sync-upstream.yml`](.github/workflows/sync-upstream.yml).

## Branch layout

- **`main`**: Exact mirror of `mrc4tt/MatchZy` at the latest published release tag (0 commits ahead/behind).
- **`fork-patches`** *(default branch)*: Latest published upstream release tag + fork patches + fork CI workflows/docs.

## Normal upstream release (no conflicts)

Nothing manual is needed. Every day at **06:00 UTC**, `Sync Upstream` automatically:

1. Checks the latest non-draft, non-prerelease tag on `mrc4tt/MatchZy`.
2. Checks whether `origin/main` points to that exact tag commit and whether the tag is already an ancestor of `origin/fork-patches`.
3. Rebases `fork-patches` onto the upstream release tag (`--empty=drop` auto-removes any patches absorbed by upstream).
4. Updates `main` to the exact upstream release tag commit and pushes `fork-patches`.
5. Triggers `Build and Release` on `fork-patches` to publish `MatchZy-<version>.<N>.zip` if `fork-patches` changed, no `<version>.*` release exists yet, or `force_build` is checked.

To sync immediately without waiting for **06:00 UTC**, run **Actions → Sync Upstream → Run workflow** on GitHub.

## If a rebase conflict happens

If `Sync Upstream` hits a conflict, neither `main` nor `fork-patches` is modified. Open the failed **Sync Upstream** run's **Summary** tab to see the conflicting commit and files, then resolve locally:

```bash
git fetch upstream --tags
git checkout fork-patches
git rebase --empty=drop <UPSTREAM_TAG>
# resolve conflicts, then:
git push --force-with-lease origin fork-patches
```

Pushing `fork-patches` triggers `Build and Release` automatically. You can then run **Actions → Sync Upstream → Run workflow** once (or wait for the next **06:00 UTC** run) to update `main`.

## Notes

- [`FORK_CHANGES.md`](FORK_CHANGES.md) on `fork-patches` is appended to each GitHub release body; keep it updated if you add or drop fork patches.
