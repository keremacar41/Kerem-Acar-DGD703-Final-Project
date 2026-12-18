# Crystal Catcher

> Catch the falling crystals in a purple night valley and dodge the shadow orbs before time runs out.

Name: Kerem Acar · Student No: 240404056 · GitHub: keremacar41  
Unity version: 6000.6.7f1  
Figma board: https://www.figma.com/design/OFFy17XEeLSqjh4nLyL58c/Crystal-Catcher---UI-Board?node-id=0-1&p=f&t=R4ZZkhlKuXZGnb6D-0  
Gameplay video: `Video/Kerem-Acar-Gameplay.mp4`  

## 1. Concept
Crystal Catcher is a simple 2D arcade catching game set in a purple night valley with 1000 progressively harder levels. I move a glowing catcher left and right along the ground to collect falling crystals while avoiding dark shadow orbs. Each level scales up crystal goals, fall speed, spawn rate, hazard density, and wind sway, while keeping the focus on clean UI/UX, readable HUD feedback, and bouncy menu animations across all six screens.

## 2. Core Mechanic
- The player: moves the catcher left and right along the bottom of the screen to catch falling crystals and avoid shadow orbs (-1 life each) across 1000 progressive levels (every 10th level is a 2x-score Rush level, and Level 15+ adds horizontal wind sway).
- Win when: the current level's target crystals (scaling from 8 on Level 1 up to 67 on Level 1000) are collected before time or lives run out, unlocking the next level.
- Lose when: all 3 lives reach 0, or the level timer runs out.

## 3. Controls
| Key / Input | Action |
|---------------|----------|
| A / D or Left / Right | Move catcher |
| ESC | Pause or Resume (also closes Settings) |
| Mouse Click | Interact with UI buttons and controls |

## 4. UI Vision
- The UI should feel cozy, soft, and a bit bouncy against the dark night valley background.
- Inspirations: I took clean readable menus from Celeste, the dark calm palette and minimal HUD from Hollow Knight, friendly chunky buttons from Stardew Valley, clear pause and result overlays from Hades, and corner-anchored HUD layout from Dead Cells.
- At a glance: lives sit at the top-left, the timer sits top-center and turns pink when under 10 seconds, and the crystal goal plus score sit at the top-right next to the pause button.

## 5. Style Guide
| Element | Spec |
|---|---|
| Font(s) | Lilita One (titles, headers, buttons), Nunito (body, HUD labels) |
| Colours | #1E1A4D (panels/dark indigo), #8A5CF6 (crystal purple/secondary), #FFC94A (star gold/primary & score), #FF5D8F (orb pink/danger & hearts), #F5F3FF (moon white text) |
| Button style | Rounded (radius 32 px), 9-sliced, chunky darker bottom lip, white or dark Lilita label |
| Reference resolution | 1920 x 1080, Match 0.5 |

## 6. Project Structure
```text
Assets/
  Scenes/     Splash, MainMenu, Game
  Scripts/    Runtime C# scripts + Editor/ generators
  Art/UI/     Background, rounded 9-slice sprites, icons, catcher
  Fonts/      LilitaOne, Nunito TTF and TMP SDF assets
  Prefabs/    StyledButton, SettingsPanel, Crystal, ShadowOrb
  Audio/      Click, Collect, Hit, Win, Lose, Countdown, Music_Loop
  Plugins/    Demigiant/DOTween
Video/        Kerem-Acar-Gameplay.mp4
```

- Scenes in Build order: 0 Splash · 1 MainMenu · 2 Game
- Naming: PascalCase, no spaces, no Turkish characters (e.g. `UI_Button_Rounded.png`, `PauseMenu.cs`)

## 7. Screen List
| # | Screen | What's on it | Goes to | Status |
|---|------------------|------------|----------|----------|
| 1 | Splash | Game title, crystal icons, progress bar, loading percentage | Main Menu (auto) | Done |
| 2 | Main Menu | Breathing title, 1000-level selector (`<< < > >>`), goal & best score, Play, Settings, Quit | Game Play, Settings | Done |
| 3 | Settings | Volume slider, music toggle, quality dropdown, Back | Main Menu / Pause | Done |
| 4 | Game Play | Hearts, level & timer, crystal goal, score, Pause button | Pause, Game Over / Win | Done |
| 5 | Pause | Resume, Settings, Main Menu | Game Play, Settings, Main Menu | Done |
| 6 | Game Over / Win | Level clear / game over title, score count-up, best score, Next Level / Retry, Menu | Game Play, Main Menu | Done |

Status: Planned / Wireframed / In Unity / Done

## 8. Juice List
| # | Where | Effect | Trigger | DOTween | Status |
|---|----------|---------|-----------|---------------|----------|
| 1 | Menu and panel buttons | Punch scale on click | Click | DOPunchScale | Done |
| 2 | Main Menu title | Breathing scale and slight sway | Always (loop) | DOScale + DORotate Yoyo | Done |
| 3 | All UI buttons | Grow on hover | Pointer enter / exit | DOScale | Done |
| 4 | Main Menu buttons | Staggered slide and pop in | Scene start | DOLocalMove + DOScale | Done |
| 5 | Splash bar and logo | Fill bar then punch | Scene start | DOTween.To + DOPunchScale | Done |
| 6 | Modal panels | Scale in and fade | Open / close | DOScale + DOTween.To | Done |
| 7 | Score group | Pop scale | Crystal caught | DOPunchScale | Done |
| 8 | Hearts and GameArea | Heart shrink and screen shake | Shadow orb hit | DOPunchScale + DOShakePosition | Done |
| 9 | Timer text | Pink pulse | 10 seconds or less left | DOScale loop | Done |
| 10 | Countdown text | Pop in | Round start | DOScale OutBack | Done |
| 11 | Final score text | Number count up | Game ends | DOTween.To | Done |
| 12 | Scene transitions | Black screen fade | LoadScene | DOTween.To alpha | Done |

## 9. Playtest
- Tester: Classmate (in-class playtest on 17 December)
- What confused them: The hazard orb was pinkish so it did not look dangerous, the player catcher and score counter shared the same yellow color, the crystal icon was too far from the counter number, and the splash loading bar had square corners sticking outside its rounded frame while filling.
- What they liked: The bouncy DOTween button animations, smooth scene fades, sound effects, and the 1000-level progression selector.
- What I changed after the test:
  - Changed the hazard orb color and silhouette to a fiery crimson/orange spiky hazard with an X core so it clearly reads as dangerous.
  - Separated the player catcher color (bright cyan `#22D3EE`) from the gold score/crystal counter (`#FFC94A`).
  - Moved the crystal icon right next to the crystal counter number in the HUD.
  - Added a rounded UI Mask inside the splash loading bar so the fill stays cleanly inside the pill border without overflowing.

## 10. AI Use
- Antigravity / Gemini: help with C# scripts, DOTween UI animations, and simple procedural UI/audio assets.

## 11. Credits & Licences
- Lilita One font by Juan Montoreano (SIL Open Font License 1.1): https://fonts.google.com/specimen/Lilita+One
- Nunito font by Vernon Adams et al. (SIL Open Font License 1.1): https://fonts.google.com/specimen/Nunito
- DOTween by Demigiant (free version): https://dotween.demigiant.com/
- Valley background image (`UI_Background_Valley.png`): from my Week 9 Main Menu assignment.
- Moodboard reference images in `Docs/Figma/Moodboard/` (Steam store headers, copyright their respective owners, used for reference only and not included in the game build)
- UI sprites and audio clips generated by me using the Editor scripts in `Assets/Scripts/Editor/`
