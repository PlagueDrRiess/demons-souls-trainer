# Demon's Souls Remake Trainer for Regaliant (PC)

Single-player trainer for the Demon's Souls remake 1.007 running in Regaliant on Windows. C#, one program, no network code.

## Build

On 64-bit Windows 10 or 11, run `build.bat`. It uses the C# compiler that ships with Windows (.NET Framework 4), so there is nothing to install. The result is `Demons Souls Trainer.exe`.

## Files

- `Main.cs`: window, cheats, item list, sounds
- `Game.cs`: finds the game, checks its version, reads and writes its memory
- `Theme.cs`: buttons and colors
- `items.txt`: item names and IDs
- `IconMaker.cs`: draws `icon.ico`
- `StubTest.cs`: test for the item giver code
- `vgmstream.zip`: official `vgmstream-win64.zip`, release r2168, unchanged

## What it does that a scanner may notice

- Opens the `regaliant` process and changes its memory. That is how the cheats work. It touches no other process.
- Giving an item places a small piece of code in the game, which is removed when the trainer closes.
- On first use it unpacks vgmstream into `%LOCALAPPDATA%\Demons Souls Trainer sounds\converter`, runs it to convert 12 sounds from the player's own game, then deletes the converter.
- Reads the number pad for hotkeys. They only act while the game is in front.
- It does not ask for administrator rights, install anything, start with Windows, or go online.

vgmstream.zip SHA-256: `692d45070852a35c1fa42726aa3c9de528e44eec925d37d99b1074256b99a229`
Source: https://github.com/vgmstream/vgmstream/releases/tag/r2168

Made with Claude (AI). vgmstream has its own license, see `vgmstream license.txt`.
