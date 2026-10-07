# Last Block Out — Credits & Asset Sources

Fill in a row **at the moment you download or create an asset**, not later.
Thirty seconds now saves an evening of detective work before release.

Keep this file in the project root and commit it with the asset.

---

## Licence key

| Code | Licence | Attribution required? | Commercial use (e.g. Steam)? |
|---|---|---|---|
| `CC0` | Creative Commons Zero / Public Domain | No | Yes |
| `CC-BY` | Creative Commons Attribution 4.0 | **Yes** | Yes |
| `CC-BY-SA` | Attribution-ShareAlike | **Yes**, and derivatives must share alike | Yes, with care |
| `CC-BY-NC` | Attribution-NonCommercial | **Yes** | **No** — fine for a free itch release only |
| `OFL` | SIL Open Font License 1.1 | No (keep licence with font files) | Yes |
| `MIT` | MIT License (code) | Keep licence text with the code | Yes |
| `SYNTY` | Synty Store licence (bought direct from syntystore.com) | Not required (verify against your licence) | Yes, in a built game |
| `ASSET-STORE` | Unity Asset Store EULA | No | Yes, in a built game |
| `PAID` | Purchased elsewhere, royalty-free | Check the receipt / store terms | Usually yes |
| `ORIGINAL` | Made by me | — | Yes |
| `AI` | Generated with an AI tool | — | Disclose on itch / Steam |
| `UNKNOWN` | Source lost | — | **Replace before release** |

**CC-BY attribution format** (Title, Author, Source, Licence, Changes):

> "Wooden Barrel Impact" by *username* (freesound.org/s/12345), CC BY 4.0 — trimmed and normalized.

**Synty note:** use `SYNTY` or `ASSET-STORE` depending on where each pack was bought.
The licence follows the store, not the pack. Neither allows redistributing the raw
assets (e.g. committing them to a public repo), only shipping them inside a built game.

---

## Audio — Sound effects

| File in project | Original name | Source / URL | Author | Licence | Modifications | Added |
|---|---|---|---|---|---|---|
| | | | | | | |

## Audio — Music

| File in project | Title | Source / URL | Composer | Licence | Modifications | Added |
|---|---|---|---|---|---|---|
| | | | | | | |

---

## 3D models & packs

Credit packs as a whole rather than every mesh.

| Pack | Author | Source / URL | Licence | Used for | Added |
|---|---|---|---|---|---|
| POLYGON Sci-Fi City | Synty Studios | *store URL* | *`SYNTY` / `ASSET-STORE`* | Streets, roads, sidewalks, city buildings, vehicles | *date* |
| POLYGON Construction | Synty Studios | *store URL* | *`SYNTY` / `ASSET-STORE`* | Construction site section: cranes, scaffolding, barriers, beams | *date* |
| POLYGON Kaiju | Synty Studios | *store URL* | *`SYNTY` / `ASSET-STORE`* | Kaiju, kaiju destruction / debris | *date* |
| POLYGON Mech Pack | Synty Studios | *store URL* | *`SYNTY` / `ASSET-STORE`* | Mech fighting the kaiju | *date* |

Add a row here the moment any other pack is imported (e.g. a Simple pack for lane hazards, or
a character pack if the civilians come from somewhere else).

## Characters

Civilian variants are randomized at spawn. Record which pack each base model comes from,
so the pack table stays accurate.

| Prefab in project | Source pack | Notes | Added |
|---|---|---|---|
| `SK_Character_*` | *pack name* | Base civilian models for randomized spawns | *date* |

## Original models

| File in project | Tool | Notes | Added |
|---|---|---|---|
| | | | |

---

## Textures & materials

| File in project | Source / URL | Author | Licence | Modifications | Added |
|---|---|---|---|---|---|
| `M_Water` *(planned)* | Original (URP Shader Graph) | Mike Taylor | `ORIGINAL` | Scrolling UV water for the docks | *date* |

## Shaders

| File in project | Source / URL | Author | Licence | Notes | Added |
|---|---|---|---|---|---|
| | | | | | |

## VFX

| File in project | Source / URL | Author | Licence | Notes | Added |
|---|---|---|---|---|---|
| | | | | | |

## UI images & sprites

| File in project | Source | Author | Licence | Notes | Added |
|---|---|---|---|---|---|
| | | | | | |

---

## Fonts

Keep each font's licence file in the same folder as the font.

| Font | Author / Foundry | Source / URL | Licence | Used for |
|---|---|---|---|---|
| | | | | |

---

## Third-party code & packages

Unity's own packages (Cinemachine, Input System, URP, Newtonsoft JSON via Unity) don't need crediting.
Anything from GitHub, the Asset Store or a tutorial repo does.

| Package / code | Author | Source / URL | Licence | Used for |
|---|---|---|---|---|
| PrimeTween | Kyrylo Kuzyk | *Asset Store / GitHub URL* | *verify* | Tweens: player hop, UI animation |

---

## AI-generated assets (disclosure)

Track these even after replacing them, so the itch / Steam disclosure is accurate.

| File in project | Tool | Type | Status |
|---|---|---|---|
| Code | Claude | Code | Written with AI assistance |
| Steam capsule / key art *(if generated)* | *tool name* | Graphics | *Replaced / Kept* |

---

## Tools (optional acknowledgements)

Unity 6 (6000.3 LTS) · VS Code · Figma · Audacity

---

## Player-facing credits

The short version for the itch page and an in-game credits screen.
Every `CC-BY` asset **must** appear here.

```
LAST BLOCK OUT
A False North Games production

Design & code — Mike Taylor

3D assets — Synty Studios (syntystudios.com)
  POLYGON Sci-Fi City, POLYGON Construction,
  POLYGON Kaiju, POLYGON Mech Pack

Sound effects —
  "Title" by Author, CC BY 4.0

Music —
  "Title" by Composer

Made with Unity
```

---

## Before release checklist

- [ ] No rows marked `UNKNOWN`
- [ ] Every Synty pack row has its licence set to `SYNTY` or `ASSET-STORE`
- [ ] Every `CC-BY` asset listed in player-facing credits
- [ ] No `CC-BY-NC` assets if the build is going anywhere commercial
- [ ] Font licence files included alongside font files
- [ ] AI disclosure section matches the itch / Steam disclosure form
- [ ] Unused assets and packs deleted, so they're not in the build or the credits
- [ ] Synty source files not committed to any public repo
