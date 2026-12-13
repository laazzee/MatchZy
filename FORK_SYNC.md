# Fork Sync & Release Guide

This fork tracks [`mrc4tt/MatchZy`](https://github.com/mrc4tt/MatchZy) releases automatically via [`.github/workflows/sync-upstream.yml`](.github/workflows/sync-upstream.yml).

## Normal upstream release (no conflicts)

Nothing manual is needed. Every day at **06:00 UTC**, `Sync Upstream` automatically:

1. Checks the latest non-draft, non-prerelease tag on `mrc4tt/MatchZy`.
2. Exits early if this fork already has a `<version>.*` release for it.
3. Rebases `fork-patches` onto the upstream release tag (`--empty=drop` auto-removes any patches absorbed by upstream).
4. Merges the tag into `main` and pushes both `main` and `fork-patches`.
5. Triggers `Build and Release` on `fork-patches` to publish `MatchZy-<version>.<N>.zip`.

To sync immediately without waiting for **06:00 UTC**, run **Actions → Sync Upstream → Run workflow** on GitHub.

## If a rebase conflict happens

If `Sync Upstream` hits a conflict, neither `main` nor `fork-patches` is modified, and GitHub opens a single **`sync-conflict`** issue with the conflicting commit and files.

Resolve it locally:

```bash
git fetch upstream --tags
git checkout fork-patches
git rebase --empty=drop <UPSTREAM_TAG>
# resolve conflicts, then:
git push --force-with-lease origin fork-patches
```

Pushing `fork-patches` triggers `Build and Release` automatically. You can then run **Actions → Sync Upstream → Run workflow** once (or wait for the next scheduled run) to sync `main` and auto-close the `sync-conflict` issue.

## Notes

- [`FORK_CHANGES.md`](FORK_CHANGES.md) on `fork-patches` is appended to each GitHub release body; keep it updated if you add or drop fork patches.
