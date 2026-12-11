# Fork Changes

Changes maintained in this fork on top of upstream [`mrc4tt/MatchZy`](https://github.com/mrc4tt/MatchZy):

- **New:** Practice: `matchzy_practice_xray_default` (default `true`) controls whether `.xray` turns on automatically when practice mode starts. Players can still toggle it with `.xray`.
- **New:** Practice: `.damageinfo [detailed|simple|off]` and `matchzy_practice_damage_chat` (default `detailed`) add hitgroup, armor damage, and distance to practice bot damage chat readouts, with per-player mode toggling.
- **New:** Practice: `.spray` / `.recoil` and `matchzy_practice_spray_default` (default `false`) print a live spray accuracy, hit-distribution, total damage, and TTK summary after each burst on a practice bot.
- **New:** Practice: `matchzy_practice_bot_respawn_delay` (default `0.1`, clamped to `0.1-60s`) exposes the delay before dead practice bots respawn when `.botrespawn` is on (keeps upstream's `0.1s` default).
- **Fixed:** Practice: `bot_kick`, `bot_quota 0`, and `.nobots` now remove bots normally in practice mode (`CstvKickGuard` only blocks team bot kicks during the `.bot` spawn window).
- **Fixed:** Practice: `.botgun` no longer crashes when replacing a bot's held weapon (holsters to knife, defers `GiveNamedItem` to `Server.NextFrame` after `Kill`, and uses `SwitchWeaponNative`/`EquipWeaponByName` instead of `ExecuteClientCommandFromServer`).
