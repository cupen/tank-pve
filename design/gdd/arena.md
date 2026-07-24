# Arena

> **Status**: In Design
> **Author**: cupen + Claude (design-system skill)
> **Last Updated**: 2026-07-22
> **Implements Pillar**: Pillar 2 (公平可学 / Fair, learnable telegraphs — the arena edge is combat-relevant and must be readable); stage for Pillar 1 (合作即核心 — two tanks, one screen)

## Overview

The Arena is the game's single bounded stage: a square play space of half-extent **16 world units** (32×32) that owns the spatial contract every other system enforces against. It has four responsibilities: **bounds** — the playable limits that player tanks and the boss cannot exit (position clamps flush with the wall; no bounce, no damage); **spawn points** — the fixed locations where players and the boss enter at run start and on every retry; **despawn margin** — the region just past the walls (+4 units) where projectiles die, so boss patterns end at the arena's edge rather than on a timer; and **spatial anchors** — the reference points (center, walls, corners) that the fit-camera frames against and boss attack patterns are authored against.

Players interact with the Arena passively but constantly: it is why "don't get cornered" is a core-loop skill, and its prototype-validated size (grown from 9→16 when 9 felt cramped) is what makes dodging tense-but-fair. Without it the core loop collapses — infinite space makes every boss pattern trivially out-runnable, killing Pillar 3's mastery — and the camera, spawns, and bullet lifetimes would each invent their own private geometry. The Arena is the single source of spatial truth for the whole game.

## Player Fantasy

**"One room, nowhere to hide — and you know every inch of it."** The player never thinks about the Arena as a system; they feel it as *pressure and permission*. Permission: 32 units of validated dodging room — enough that a well-read telegraph always has an escape line, so every death is owned. Pressure: the boss's patterns herd, and the player who stops watching their *position* feels the wall loom — not as a surprise, but as a debt they ran up themselves, dodge by dodge. That is Pillar 2 applied to space: the wall is always where you last saw it, readable at a glance, and getting cornered is a fair loss, never a cheap one. Over a session the room stops being a box and becomes a *known* space — players develop home positions, escape lanes, and corner-avoidance habits without being told. The Arena's fantasy is the quiet confidence of fighting in a room you have memorized, against a boss who is trying to take that room away from you.

## Detailed Design

### Core Rules

[To be designed]

### States and Transitions

[To be designed]

### Interactions with Other Systems

[To be designed]

## Formulas

[To be designed]

## Edge Cases

[To be designed]

## Dependencies

[To be designed]

## Tuning Knobs

[To be designed]

## Visual/Audio Requirements

[To be designed]

## UI Requirements

[To be designed]

## Acceptance Criteria

[To be designed]

## Open Questions

[To be designed]
