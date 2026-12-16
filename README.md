# Slot Machine (Unity WebGL)

A simple 3-reel slot machine made in Unity 6 (2D) and built for WebGL. Pull the lever and try to get from 100 points to 500 before you run out.

## How to play

1. Click the lever.
2. The three reels spin, then stop one by one from left to right. The last one stops after 6 seconds.
3. Only the middle row counts.
4. Your points update, and the result is shown at the bottom of the screen.

## Rules

| Middle row     | Points paid |
|----------------|-------------|
| Three cherries | 10          |
| Three bells    | 50          |
| Three sevens   | 100         |
| Anything else  | 0           |

- You start with 100 points.
- Each spin costs 20 points.
- You win at 500 points or more.
- You lose when you have fewer than 20 points.
- After winning or losing, the Restart button starts a new game.
- If you lose 4 spins in a row, the next spin gives three bells. This happens once per game. (This is done in order to have a proper gameplay loop feedback system.)

## Setup

You need Unity 6 with the Web Build Support module.

1. Clone the repository:

   ```bash
   git clone https://github.com/JKevin08/slot-machine0.git
   ```

2. In Unity Hub, add the cloned folder as a project and open it.
3. Open `Assets/Scenes/SampleScene`.
4. Press Play.

## Building for WebGL

1. Go to File > Build Profiles and select Web.
2. In Player Settings > Publishing Settings, set Compression Format to Disabled.
3. Click Build and choose `Build/WebGL`.

## Running the build locally

Opening `index.html` directly will not work, because browsers block WebGL builds loaded from the file system. Run a local server instead:

```bash
cd Build/WebGL
python -m http.server 8000
```

Then open `http://localhost:8000`.

## How the code works

There are three scripts.

### Reel.cs

Controls one reel. A reel is a column of symbol sprites (its child objects).

- On start, it spaces the symbols evenly using the height of the tallest sprite plus a small gap, so they do not overlap.
- While spinning, every symbol moves down. A symbol that drops off the bottom jumps back to the top, so the column loops.
- `StopSpin()` picks a random symbol and shifts the column so that symbol sits in the middle.
- `StopSpinOn(name)` does the same for a specific symbol. It is used for the guaranteed bells.
- `GetCenterSymbolName()` returns the sprite name of the middle symbol.

A sprite mask keeps the symbols visible only inside the reel windows.

### Lever.cs

Handles the lever. When clicked, it calls `Spin()` on the slot machine. `PullDown()` and `ReleaseUp()` move it smoothly using a coroutine.

### SlotMachine.cs

Runs the game.

- `Spin()` checks that a spin is allowed, takes 20 points and starts the spin.
- `SpinRoutine()` pulls the lever, starts the reels, stops them in order, reads the result and pays out.
- `GetPayout()` holds the win rules.
- `CheckGameEnd()` checks for a win or loss.
- `OnGUI()` draws the points, total won, messages and the end screen, so no Canvas is needed.

The points, cost, payouts, win target, spin time and losing streak length are public fields, so you can change them in the Inspector.

## Project structure

```
Assets/
  scripts/    Reel.cs, Lever.cs, SlotMachine.cs
  sprites/    machine, symbols, background
  Scenes/     SampleScene
Packages/
ProjectSettings/
Build/
  WebGL/
    index.html  page that runs the game
    Build/      compiled game files
```

## Notes

- Unity names sliced sprites with a suffix (for example `slot-symbol1_0`), so the code checks whether the name contains `symbol1`, `symbol2` or `symbol3`.
- The original art has a BAR symbol. It is not used, to keep the rules simple.

## Possible improvements

- Slow the reels down before they stop.
- Add sound effects.
- Balance how often each symbol appears.

## Credits

- Art: underpin service
- Engine: Unity 6
