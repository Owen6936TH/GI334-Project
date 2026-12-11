# GI334-Project | New World

## What the game is

New World is the title on the main menu of a single-player, 2D, turn-based strategy prototype built in Unity and C#. The course manual describes it as a simplified, Colonization-inspired serious-game for learning about exploring the period's history, geography, and cultures. The game starts in 1600. The player chooses England, France, Spain, the Netherlands, or Portugal and leads an expedition across a generated hex map populated by rival European expeditions and Indigenous nations.

The core loop is to explore the coastline, land a crew, found a settlement, assign workers to produce goods, and ship those goods to Europe. Gold buys ships, trained units, and supplies. Exploration brings contact with other factions and can lead to peace or combat. The opening commission asks the player to found colonies and sell sugar, tobacco, and cotton. It is presented through dialogue. Objective tracking, victory, defeat, and a results screen are pending.

## Current status

**Internal playtest prototype. Public demo release is pending.** The December 12, 2026 review covered source, scene wiring, and an editor-target compilation of the game scripts in revision `4d39314`. The compilation passed using Unity's generated compiler arguments. Full Play Mode sessions and a standalone player build still need verification.

- The title screen exposes **New Game** and **Exit**. The nation picker shows faction crests and explorer profiles, links **Back** to the title, and leads into an illustrated prologue with alternate commission artwork for England.
- The map HUD shows year, gold, the active unit and its movement points, contextual actions, and a **Controls** panel. Visible neighboring tiles show movement, boarding, or disembarkation costs even when the unit is short on points. Forest adds one point to the underlying terrain cost. Clearing the forest restores the base cost, which is one point on typical flat land.
- The revised colony and Europe panels show worker yields, stock, buy and sell prices, and feedback for cargo transfers and trades. European recruits and immigrants wait off-map until transported. Cargo purchases charge for the amount accepted by the hold. Worker assignment now searches for its parent button even while the yield panel is inactive, and all eight label-to-button links are present in `Map01`.

## Run and play

Open the repository in **Unity 6000.3.9f1** using Unity Hub. This project uses **URP 2D**, the **Input System**, and **TextMesh Pro**. Open `Assets/Scenes/MainMenu.unity` and press Play. The full scene flow is `MainMenu` → `SelectNation` → `Map01`. Choose **New Game**, select a nation, and follow the intro panels to **Start Game**. Use `Map01` directly for a quick gameplay check. It reads the static `Settings.playerNationId`, which defaults to England in a fresh session. The manual's UI reference resolution is 1920 × 1080.

| Input | Action |
| --- | --- |
| Left-click a friendly unit or `Tab` | Select a unit or cycle the roster, including passengers. |
| Right-click an adjacent hex or unit | Move, board a friendly ship, disembark onto land, or attack when applicable. Attacking a faction at peace prompts a declaration of war. |
| `WASD` or arrow keys | Pan the camera. |
| Mouse wheel or `Z` / `X` | Zoom. |
| `P` / `B` | With a Hardy Pioneer selected, clear eligible forest or build a settlement. Each order costs 20 tools and completes on the turn transition. Founding requires eligible clear land and space from neighboring towns. |
| Left-click an owned town or press `Enter` with an eligible unit there | Open the town panel. |
| `E` | Toggle the Europe panel. A ship must reach Europe to use its hold in the market. |
| `Esc` | Close the active order menu, Europe purchase or training panel, Europe panel, or colony panel when no dialogue or yield choice blocks it. |
| `Backspace` | End the player turn. The year advances, Europe transit ticks, and AI factions act. |
| `I` | Toggle hex debug labels. |

### First-session walkthrough

1. Sail the starting Caravel west from the eastern ocean, one adjacent hex at a time. The Caravel carries Veteran Soldiers and Hardy Pioneers. Follow the discovery and first-landfall prompts. Use `Tab` to select the pioneer and right-click adjacent land to disembark.
2. Clear forest with `P` if needed, then found a settlement with `B`. End a turn after each order and wait for control to return.
3. Open the colony, drag a worker from the outside area onto an available neighboring terrain slot, and choose a yield. End a turn to add the yield to the warehouse. Dock a ship at the coastal colony and drag warehouse goods into its hold.
4. Sail to the easternmost ocean column and confirm the voyage to Europe. The current trip takes three turn advances each way. In the Europe panel, select a ship in port. Drag cargo to its matching market product to sell, or drag market stock to a free or matching hold slot to buy. Use the ship purchase or worker training panel as needed. Right-click a waiting unit and choose **Board the next ship**, then drag a ship in port to the New World departure area to send it back.

## Systems and code map

Paths below are relative to `Assets/Scripts/` unless specified.

| Area | Where to look | Current behavior |
| --- | --- | --- |
| Scene flow and input | `Scenes/`, `Static/Settings.cs`, `CameraController.cs`, `Assets/InputSystem_Actions.inputactions` | The chosen faction ID passes between scenes. Map clicks use pointer handlers and several gameplay shortcuts are read directly in controller scripts. |
| Map, fog, and turn order | `GameManager.cs`, `Hexes/Hex.cs`, `Static/HexCalculator.cs`, `AIManager.cs` | Generates a 50 × 60 hex map with latitude-based biomes and an eastern ocean, spawns factions, tracks discovery and visibility, resets movement, resolves queued pioneer orders, runs AI moves, and updates the economy each turn. |
| Units, factions, and combat | `Units/`, `Factions/`, `GameManager.cs`, `DialogManager.cs` | Land and naval units use movement points and terrain rules. Ships transport cargo and people. Unit combat compares strength and breaks ties randomly. First contact, peace, and war use faction flags and dialogue. AI has basic movement and attacks. Town capture is pending. |
| Settlements and production | `Towns/Town.cs`, `UI/UIManager.cs`, `UI/TerrainSlot.cs`, `UI/UnitDrag.cs` | Colonies have a center and up to six neighboring work tiles. Terrain determines yields and relevant specialists can double a yield. Production accumulates in a 16-product warehouse. The working production loop centers on terrain yields. |
| Europe and cargo | `EuropeManager.cs`, `Product/`, `Units/NavalUnit.cs`, `UI/StockDrag.cs`, `UI/StockSlot.cs`, `UI/CargoSlot.cs`, `UI/ToNewWorldSlot.cs` | Separate lists track docked and transiting ships. Markets have bid and ask prices affected by stock. Purchases and immigration populate the port. Cargo loading and port boarding account for shared hold capacity, with a limit of 100 items per cargo stack. |
| UI and data | `UI/PlayerHUD.cs`, `UI/UIManager.cs`, `DialogManager.cs`, the `*SO/` directories, `Assets/Prefabs/`, `Assets/Scenes/` | The map HUD shows time, gold, unit state, and context-sensitive controls. ScriptableObjects define factions, terrain, units, products, and dialogue. Scene Inspector arrays and prefab references connect much of the runtime. Check serialized indices and callbacks before changing data order or signatures. |

Button prompt sprite assets for keyboard, PlayStation, and Xbox are in `Assets/Resources/Icon/`. TextMesh Pro supports these icons inline through `<sprite>` tags. The project's TextMesh Pro settings use `KeyboardPromptTmpIcon.asset` as the default sprite asset.

The project includes the Feel package by More Mountains in `Assets/Feel/` for game feedback and presentation.

## Work remaining before a public demo

1. **Fix boarding capacity and verify ship arrivals.** Direct map boarding checks passenger count alone in `GameManager.CheckIfHexHasOurShipToBoard`. Include cargo stacks in that check, as European port boarding already does. `GenerateHiddenShip` adds purchased ships to the player roster, so a purchased ship follows the existing-ship branch on arrival. `MoveEuropeanShip` sets the ship's position and adds passengers to the arrival hex. Register the ship itself in `UnitsInHex` so other units can find it on that tile. Verify immediate boarding and combat on arrival and confirm a purchased Merchantman or Galleon keeps its type, cargo, and passengers.
2. **Verify the playable loop across maps and nations.** Start from `MainMenu`, land, found a colony, assign a worker, produce goods, and complete a sale. Retest the reported yield-picker exception and the ship-sinking selection exception after passenger cleanup. Exercise `Tab`, stacked units, modal input, and ending turns during movement and combat. Check full or mismatched cargo drops, partial purchases, and recruitment at the European port. Have a first-time player try the same flow at 1920 × 1080 and a smaller window.
3. **Give the demo an objective and an ending.** One proposed scope is to found a colony and sell a locally produced good in Europe. Agree on the goal, align it with the opening commission, show progress and the result, and offer a restart or return to the title. Give the player a recovery or restart path if the expedition can no longer progress.
4. **Verify and package the release.** Build for the chosen target and test the packaged game on another machine from a clean launch through the result screen and exit. Review licenses and credits for distributed art, fonts, and third-party packages, including the course asset packs. Review the historical framing, names, and portrayals against the educational goal.

Save/load, production buildings and processing, town capture, stronger rival AI, and deeper diplomacy can be scoped after the short demo.

A demo is ready when a first-time player can launch the distributed build, land, establish a settlement, produce and sell goods, reach the stated objective, and restart or exit without developer help.

## Production manual reference

`(V.2) Colonization-Game Production Manual.pdf` is a 582-page classroom walkthrough for building the prototype. Use the current code and scene wiring for exact behavior. Open only the relevant manual pages when historical setup or Inspector details are needed.

| PDF pages | Topic |
| --- | --- |
| 1–2, 13–78 | Course intent, UI target, camera, hex map, biomes, faction and town setup. |
| 79–236 | Units, boarding and landing, pioneering, turns, colony UI, and yields. |
| 237–409 | Menus and nation selection, warehouses, cargo, European voyages and trade. |
| 410–549 | Combat and dialogue, ship purchases, unit training, passengers, AI movement, opening flow, and specialist yields. |
| 550–581 | War prompts, discovery and landfall events, price changes, and immigration. |
