# Issue tracker: OpenSpec changes

This repo has no issue tracker. Work is planned and tracked as OpenSpec changes, and `docs/workflow.md` is the roadmap. One developer commits straight to `main`.

## Where things are

- **Roadmap**: the Phase 3 table in `docs/workflow.md`. Its order and its Must/Should/Could split decide what comes next.
- **A work item**: one change folder, `openspec/changes/<change>/`, with `proposal.md`, `design.md`, `tasks.md` and delta specs in `specs/`.
- **A ticket inside a change**: one checkbox in that change's `tasks.md`.
- **Finished work**: `openspec/changes/archive/<date>-<change>/`. Merged specs live in `openspec/specs/`.

## Conventions

- **List open changes**: `openspec list`. **Show one**: `openspec show <change>`. **Artifact status**: `openspec status --change <change>`.
- **Create a change**: `/openspec-propose <change>`. Don't hand-write the folder.
- **Revise a change**: `/openspec-update-change`.
- **Record a decision or comment**: in the change's `design.md` (decisions) or `proposal.md` (scope).
- **Triage state**: a `Status: <label>` line at the top of the change's `proposal.md`, using the labels in `docs/agents/triage-labels.md`.
- **Close**: `/openspec-archive-change <change>`, then tick its row in `docs/workflow.md` and commit.

## When a skill says "publish to the issue tracker"

If the work belongs to an existing change, add tasks to its `tasks.md`. Otherwise propose a new change with `/openspec-propose`. Ask the user before adding or reordering rows in the `docs/workflow.md` roadmap.

## When a skill says "fetch the relevant ticket"

Read `openspec/changes/<change>/`: proposal, design, tasks and delta specs. For a code review, that folder is the spec.

## Pull requests

None. There is no PR triage surface.

## Wayfinding operations

Not used. The `docs/workflow.md` roadmap is the map, and each change is a ticket.
