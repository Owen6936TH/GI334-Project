# GI334-Project | New World

## What the game is

New World is the title on the main menu of a single-player, 2D, turn-based strategy prototype built in Unity and C#. The course manual describes it as a simplified, Colonization-inspired serious-game for learning about exploring the period's history, geography, and cultures. The game starts in 1600. The player chooses England, France, Spain, the Netherlands, or Portugal and leads an expedition across a generated hex map populated by rival European expeditions and Indigenous nations.

The core loop is to explore the coastline, land a crew, found a settlement, assign workers to produce goods, and ship those goods to Europe. Gold buys ships, trained units, and supplies. Exploration brings contact with other factions and can lead to peace or combat. The opening royal order asks the player to found colonies and sell sugar, tobacco, and cotton. The current code presents this as dialogue. Objective tracking, victory, defeat, and a results screen are still open design and implementation work.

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
| `Backspace` | End the player turn. The year advances, Europe transit ticks, and AI factions act. |
| `I` | Toggle hex debug labels. |

### First-session walkthrough

1. Sail the starting Caravel west from the eastern ocean, one adjacent hex at a time. The Caravel carries Veteran Soldiers and Hardy Pioneers. Follow the discovery and first-landfall prompts. Use `Tab` to select the pioneer and right-click adjacent land to disembark.
2. Clear forest with `P` if needed, then found a settlement with `B`. End a turn after each order and wait for control to return.
3. Open the colony, drag a worker from the outside area onto an available neighboring terrain slot, and choose a yield. End a turn to add the yield to the warehouse. Dock a ship at the coastal colony and drag warehouse goods into its hold.
4. Sail to the easternmost ocean column and confirm the voyage to Europe. The current trip takes three turn advances each way. In the Europe panel, drag cargo to a market stock slot to sell and drag market stock to the hold to buy. Use **Purchase** or **Train** as needed. Right-click a waiting unit and choose **Board the next ship**, then drag a ship in port to the New World departure area to send it back.

## Systems and code map

Paths below are relative to `Assets/Scripts/` unless specified.

| Area | Where to look | Current behavior |
| --- | --- | --- |
| Scene flow and input | `Scenes/`, `Static/Settings.cs`, `CameraController.cs`, `Assets/InputSystem_Actions.inputactions` | The chosen faction ID passes between scenes. Map clicks use pointer handlers and several gameplay shortcuts are read directly in controller scripts. |
| Map, fog, and turn order | `GameManager.cs`, `Hexes/Hex.cs`, `Static/HexCalculator.cs`, `AIManager.cs` | Generates a 50 × 60 hex map with latitude-based biomes and an eastern ocean, spawns factions, tracks discovery and visibility, resets movement, resolves queued pioneer orders, runs AI moves, and updates the economy each turn. |
| Units, factions, and combat | `Units/`, `Factions/`, `GameManager.cs`, `DialogManager.cs` | Land and naval units use movement points and terrain rules. Ships transport cargo and people. Unit combat compares strength and breaks ties randomly. First contact, peace, and war use faction flags and dialogue. AI has basic movement and attacks. The foreign-town right-click branch in `Towns/Town.cs` is a stub. |
| Settlements and production | `Towns/Town.cs`, `UI/UIManager.cs`, `UI/TerrainSlot.cs`, `UI/UnitDrag.cs` | Colonies have a center and up to six neighboring work tiles. Terrain determines yields and relevant specialists can double a yield. Production accumulates in a 16-product warehouse. The working production loop centers on terrain yields. |
| Europe and cargo | `EuropeManager.cs`, `Product/`, `UI/StockDrag.cs`, `UI/StockSlot.cs`, `UI/CargoSlot.cs`, `UI/ToNewWorldSlot.cs` | Separate lists track docked and transiting ships. Markets have bid and ask prices affected by stock. Europe supports purchases, training, periodic immigration, and passenger departures. |
| UI and data | `UI/PlayerHUD.cs`, `UI/UIManager.cs`, `DialogManager.cs`, the `*SO/` directories, `Assets/Prefabs/`, `Assets/Scenes/` | The map HUD shows time, gold, unit state, and context-sensitive controls. ScriptableObjects define factions, terrain, units, products, and dialogue. Scene Inspector arrays and prefab references connect much of the runtime. Check serialized indices and callbacks before changing data order or signatures. |

Button prompt sprite assets for keyboard, PlayStation, and Xbox are in `Assets/Resources/Icon/`. TextMesh Pro supports these icons inline through `<sprite>` tags. The project's TextMesh Pro settings use `KeyboardPromptTmpIcon.asset` as the default sprite asset.

The project includes the Feel package by More Mountains in `Assets/Feel/`. Use as tool for making game feel more easily.



## Work remaining before a public demo

This backlog reflects source and scene inspection on December 11, 2026. Runtime behavior and standalone builds still need verification. The priorities below are proposed for a short, self-contained demo.

1. **Stabilize the core loop.** Play through the opening from `MainMenu` and complete the colony-to-Europe trade loop across several random maps and faction choices. Regress the reported `MissingReferenceException` by sinking a ship with passengers, then pressing `Tab`, selecting stacked units, and ending a turn. Recent working-tree changes touch cleanup and selection. Keep faction rosters, hex occupancy, passenger lists, and current selection synchronized across death, boarding, disembarking, and travel. Also check modal input and end-turn behavior while moves or combat are resolving.
2. **Verify Europe transactions and arrivals.** Check that a purchased non-Caravel returns as the same ship with its cargo and passengers. `GameManager.CheckToGenerateShipFromEurope` currently falls back to spawning a Caravel for ships missing from the player roster. Check that partial or rejected cargo drops charge only the accepted quantity, and that cargo and passengers respect shared hold capacity on every route.
3. **Give the session a complete objective.** Use the king's existing request as a basis for an agreed demo goal, track progress in the UI, and show a result with a way to restart or return to the menu. Decide how to handle losing the expedition or running out of the means to progress. A short, achievable objective such as founding a colony and completing a sale in Europe is a proposed demo scope.
4. **Make the interface ready for first-time players.** Walk through the intro, landfall, pioneer orders, worker assignment, and shipping with someone unfamiliar with the project. Check prompts, failed-action feedback, scaling below 1920 × 1080, and modifier-free access to core controls. The main menu's **Load Game** and **Option** buttons and the nation picker’s **Back** button lack working handlers. Wire them up or hide unavailable actions for the demo. If save/load is in scope, implement and verify persistence before exposing it.
5. **Set the scope for a fuller game.** Decide whether to ship settlement buildings and processing, town capture, stronger rival AI, and deeper diplomacy. Expand and balance those systems only if they support the agreed objective. Review the use of historical names, portrayals, and wording with the educational goals in mind.
6. **Package and verify a standalone build.** Check that the runtime compiles for the target player, including the `UnityEditor.Experimental.GraphView` import in `GameManager.cs`. Check permissions and credits for assets used in the distributed build, especially the educational asset packs referenced in the manual. Validate the final build on another machine from a clean launch through the result screen and exit, with no blocking errors.

A demo is ready when a new player can start from the menu, land, establish a settlement, produce and sell goods, reach the stated objective, and restart or exit in the distributed build without developer help.

## Production manual reference

`(V.2) Colonization-Game Production Manual.pdf` is a 582-page classroom walkthrough for building the prototype. Use the current code and scene wiring for exact behavior. Open only the relevant manual pages when historical setup or Inspector details are needed.

| PDF pages | Topic |
| --- | --- |
| 1–2, 13–78 | Course intent, UI target, camera, hex map, biomes, faction and town setup. |
| 79–236 | Units, boarding and landing, pioneering, turns, colony UI, and yields. |
| 237–409 | Menus and nation selection, warehouses, cargo, European voyages and trade. |
| 410–549 | Combat and dialogue, ship purchases, unit training, passengers, AI movement, opening flow, and specialist yields. |
| 550–581 | War prompts, discovery and landfall events, price changes, and immigration. |
