# STORY — Xeno Swarm: Last Light (draft 3, 2026-12-04)

Single-player Story mode (adventure, several maps). The wave game stays as a separate Survival mode.
Dialogue: on-screen text and radio logs, no voice. Cutscenes: real-time (Timeline + Cinemachine).

## Premise
Kai Moreno, a cargo pilot, flies alone to the alien planet Veyra-9 to find his wife Lyra, a xenobiologist whose
research outpost went silent three weeks ago. A storm, something huge in the clouds, a crash.
Kai crosses the planet chasing Lyra's signal. Every time he gets close, she slips away. Some sightings are tricks of
the hive ("it shows the dead what they want most"); some are the real Lyra, who is searching for his crashed ship.
Twist: Kai died in the crash. The signal he follows is his own ship's emergency beacon.

## Maps
1. Crash Crater (existing CrashSite)
2. Whispering Canyon
3. Spore Marsh
4. Glass Desert
5. Hive Tunnels
6. Ice Outpost (Lyra's research base)
7. Sunken Lab
8. Heart of the Crater (back to the crater, then beneath it)

## Aliens
| Alien | Behaviour | First seen |
|---|---|---|
| Crawler | Swarm chaser | Ch1 |
| Spitter | Ranged acid, backs off when approached | Ch2 |
| Burrower | Hides underground, ambushes from below | Ch2 |
| Sporeling | Small flying swarm in fog, bursts into poison | Ch3 |
| Stalker | Fast, semi-transparent, visible only when lunging | Ch4 |
| Carapace | Armoured front, weak spot on the back (roll behind it) | Ch5 |
| Mimic | Disguises itself as Lyra's silhouette, transforms when approached | Ch6 |
| Hollow | Pale, blind cave alien that hunts by sound | Ch7 |

## Bosses
| Boss | Chapter | Core of the fight |
|---|---|---|
| Brood Titan | Ch2 | Stomp, acid spit, summons crawlers (exists) |
| Myco Mother (giant fungus) | Ch3 | Fight inside fog, hides its core |
| Dune Leviathan (glass worm) | Ch4 | Chase sequence, then a fight in ruins |
| Hive Warden | Ch5 | Phase 2 in a collapsing tunnel |
| The Rememberer (mimic queen) | Ch7 | Wears Lyra's face and voice |
| Heart of the Hive | Ch8 | Under Kai's ship; it has been feeding on his body |

## Chapters
- **Prolog "Signal"** (cutscene): flying through the storm, Lyra's broken message
  ("...if anyone hears this... the hive... they remember..."), something huge hits the ship, white.
- **Ch1 "Wreck"** (Crash Crater): tutorial (move, shoot, roll), blaster from the emergency kit. The cockpit is jammed.
  The radio picks up a looping beacon; Kai believes it is Lyra. Crawlers swarm the ship; Kai's log blames the leaking
  reactor ("they're drawn to the core"). Suit screen: "BIO-MONITOR OFFLINE: crash damage", shown once among other
  damage warnings (hull, comms, nav) so it reads as one broken system of many.
  First sighting: a woman's silhouette on the crater rim turns and vanishes in a dust storm.
- **Ch2 "Whispering Canyon"**: power cells for drones and bridges, Spitters and Burrowers. Drone log:
  "Specimens strip the wrecks first... metal, fuel, whatever's left inside...". Fresh footprints of Lyra lead to a dead end. Boss: Brood Titan.
- **Ch3 "Spore Marsh"**: thick fog, Sporelings, Lyra's voice calling from shifting directions. Kai finds Lyra's
  wedding ring hanging on a fungus. Boss: Myco Mother. The fog parts: the real Lyra with a flashlight across the lake;
  Kai shouts, she can't hear him.
- **Ch4 "Glass Desert"** (chase chapter): the Dune Leviathan bursts out; forward-scrolling run, roll through crystal
  spray, jump cracks, shoot obstacles. Final fight in old ship ruins. In the ruins, an old wrecked ship with a
  skeleton still strapped in the pilot seat: Kai salutes it ("poor guy never got out"). Read as atmosphere; in hindsight it mirrors him.
- **Ch5 "Hive Tunnels"**: Carapace and Stalker. Lyra's helmet. Lyra's log: "The hive keeps what it eats. It
  remembers them." (the player now fears Lyra was taken). Boss: Hive Warden; phase 2 in a collapsing tunnel.
- **Ch6 "Ice Outpost"**: Lyra's base is empty. A Mimic appears as Lyra; Kai finally holds her, and she turns into a
  monster (lowest point). Lyra's real journal, last entry: "A ship came down in the crater. I know that ship. I'm going to bring him home."
  Kai reads it as hope: she knows he is here and is coming for him. Outpost computer: "Rescue team dispatched:
  crater sector." The door scanner logs "0 personnel" when Kai walks in, but every scanner in the base is shown
  malfunctioning (doors stuck, turrets idle, lights flickering).
- **Ch7 "Sunken Lab"**: blind Hollows that hunt by sound (stay quiet, or roll past them). CCTV, heavy static: a rescue team at a wreck lifting a body bag; Kai (and the player) assume it is
  Lyra's team recovering one of their own, or Lyra herself. Boss: The Rememberer, with Lyra's face and voice,
  whispering "She's not coming back for you." (heard as: Lyra is dead; true meaning: she came back for his body).
- **Ch8 "Last Light"** (Heart of the Crater): the crater full of every alien type, the longest survival stretch.
  Beneath the ship, final boss Heart of the Hive with roots wrapped around the cockpit. Then silence, and the reveal:
  1. The cockpit opens: Kai's body in the pilot seat, holding Lyra's photo.
  2. The HUD heart flatlines; the HUD fades away.
  3. Searchlights: Lyra arrives with a rescue team, runs straight through Kai, kneels at the cockpit, calls his name.
  4. She turns around for a moment, as if she felt something.
  5. White fade back to the Prolog cockpit shot with Lyra's photo on the dashboard. Credits.
  6. After credits, radio static: "...I'll take you home, Kai."
- Payoff: the crater silhouette (Ch1), the footprints (Ch2) and the flashlight across the lake (Ch3) were the real
  Lyra, searching for Kai on the same planet; they kept crossing paths without ever meeting.

## Hiding the twist
Rule: the twist must not be guessable, only obvious in hindsight. Every clue has a natural cover story inside the
game, and the story actively points suspicion somewhere else.
- Misdirection: the whole game makes the player fear that LYRA is dead and that the Lyra he sees is a hive copy
  (Mimic in Ch6, The Rememberer in Ch7, the body bag on CCTV, the "it remembers them" log). The expected twist is
  "Lyra is dead"; the real one is "Kai is".
- Kai looks and plays like a normal living hero: shadow, footprints, a beating HUD heart, healing, hurt sounds.
  Nothing on screen marks him as a ghost.
- Fair clues, each with a cover:
  - BIO-MONITOR OFFLINE in Ch1: one of many crash-damage warnings.
  - Cockpit door jammed in Ch1 and Ch8: crash damage; Kai says he got out through the cargo hatch.
  - Crawlers swarm the ship: Kai blames the reactor core.
  - Lyra can't hear him across the lake: wind, fog, distance.
  - "0 personnel" door log at the outpost: every scanner there is broken.
  - "I'm going to bring him home": read as rescue, means recovering his body.
  - "She's not coming back for you": read as Lyra being dead.
  - Nobody ever answers Kai on the radio; the planet's comms are shown jammed by the storm from the Prolog on.
- Never use: missing shadow/reflection, enemies ignoring Kai, "vital signs 0", dialogue that says he is dead before
  the reveal.

## Progression (Story mode)
- **Scrap** (crates, drones, wreckage, aliens) buys weapon upgrades at **workbenches** (also checkpoint and save).
- **Ember** (bosses, hidden secrets, Lyra memory collectibles) unlocks the **skill tree**. After the reveal, Ember is
  understood as what is left of Kai's soul ("Last Light").
- Skill tree, three branches of about 6 nodes plus a capstone:
  - Gunner: heat capacity, faster cooling, crit, pierce, bonus shot after a roll. Capstone Overdrive (5 s no heat).
  - Survivor: max HP, regen out of combat, double roll, longer roll, longer invulnerability. Capstone Last Breath
    (on death, time slows and Kai recovers once per checkpoint).
  - Instinct: reveal Stalkers and Burrowers, slow-mo after a perfect dodge, Scrap pull radius. Capstone Echo
    (hologram decoy).
- One equipped active skill on a second HUD button (Shockwave or Echo), with cooldown.
- Weapons, each with 3 upgrade tiers: Plasma Blaster (Ch1, heat), Shotgun (Ch2, close range, knockback),
  Laser (Ch4, piercing beam, heats fast), Rocket (Ch6, area blast, limited ammo).
- Survival mode keeps the random level-up cards and its own progress.

Estimated playtime: 3 to 5 hours (8 chapters, 20 to 35 minutes each).
