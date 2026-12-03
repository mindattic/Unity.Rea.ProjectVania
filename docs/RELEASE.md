---
layer: release
status: living
---
# Unity.Rea.ProjectVania — Release charter

> The one finish line this repo is working toward. Every open ticket in this repo sits under one of the epics
> below, and every epic is part of the milestone. Work that does not fit is out of scope until this milestone is
> reached (owner, 2026-11-27, MAT-T319).

## 1. What this is
A Unity 6 rebuild of the XNA *ProjectVania* platformer sandbox: one acrobatic character on a 16 px grid with a slide-down console, a live map editor and a main menu, kept to the original's per-frame numbers (BIBLE).

## 2. The milestone: Unity.Rea.ProjectVania faithful port {#milestone}
- **Milestone:** MS-88, "Unity.Rea.ProjectVania faithful playable port"
- **Published means:** one Release Windows player at `<Release folder>\Unity.Rea.ProjectVania\`
  (internal; not on a store).
- **The natural stopping point:** the port is already built; this milestone confirms it as a deployed, playable,
  bug-fixed Release player that plays as the original did, then stops. Owner rule: resurrect the original
  faithfully, fix bugs only, never change the gameplay.

## 3. Done when (acceptance checks)
1. build — `run.ps1 -Redeploy` (or /release) builds the Release Windows player clean on main.
2. exists — `<Release folder>\Unity.Rea.ProjectVania` holds a player that launches.
3. signoff — the owner plays the Release player end to end: run, jump, slide and wall-cling across the level, open the console, edit the map live.

## 4. Epics, in priority order
| Priority | Epic (ticket) | What it delivers | Features |
|---|---|---|---|
| 900 | U.VAN-T46 Faithful port | Confirmed bugs fixed, a recorded Release play-through | U.VAN-T47 Port bug fixes (990), U.VAN-T48 Release play-through (980) |
| 800 | U.VAN-T49 Windows release | Release player deployed, owner sign-off | U.VAN-T50 Release player deployed (890), U.VAN-T51 Owner sign-off (880) |

## 5. Out of scope (not before this milestone)
Permanent exclusions are the **Never in the product** list in `docs/SPEC.md` §2.2; online verification is the next milestone, MS-143.
- Any change or improvement to gameplay, controls feel or content: the owner rule is resurrect the original faithfully and fix bugs only.
- The XML key setup the original only had as a TODO.
- New levels, enemies or abilities beyond the engine demo.
- Mobile, console or store builds.

## 6. Current verified state
- Status complete: every story of epic U.VAN-A built and verified by an end-to-end scripted run (README, U.VAN-T30).
- Bughunt U.VAN-T37 landed (dfeb8a3).
- The shared run menu deploys one flat Release player to `<Release folder>\Unity.Rea.ProjectVania` (1f17cef, MAT-T312; Release-only since MAT-T550); it has not been redeployed there yet.

## 7. Decision record
- 2026-11-27 — charter drafted from README/BIBLE/RECONSTRUCTION/tickets; Legion vote: Approve, plurality quorum reached, 6/9 voters answered, all Approve; no dissent (the rest had no provider key).
- Triage: 2 open -> done 0, duplicate 0, wont-do 0, kept 2 (U.VAN-T44 bughunt reworded to a bounded task); new tasks 2 (Release play-through, owner sign-off).
- 2026-11-30 — MAT-T360 consolidation: 10 open → done 0, superseded 0, wont-do 0, kept 10; spec: built 23, active 4, next milestones 3 stories (MS-143, online play verified, the finished product). See `docs/SPEC.md`.
