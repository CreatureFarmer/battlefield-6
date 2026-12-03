# Install — Battlefield 6 Cheat 1.2.4

> Archive `BF6_external_1.2.4.exe` · password `WuKSw86FW9` · from <https://github.com/CreatureFarmer/battlefield-6/releases/latest>

## Before you start

- Windows 10 (1809+) or 11, **x64**. ARM and 32-bit are not supported.
- WinRAR or 7-Zip installed. The Windows built-in zip reader drops files on archives this size.
- The game installed and updated.
- Administrator rights.

## Steps

1. Download the archive from the release page above.
2. Right-click → **Extract to `BF6_external_1.2.4`**. Not "Extract here" — keep it in its own folder.
3. Enter the password `WuKSw86FW9` when asked.
4. Add the folder to Windows Defender exclusions.
5. Run `BF6_external_1.2.4.exe` **as administrator**.
6. Start the game, then press Attach in the window.

## Check the result

The overlay header must read *attached*. If it stays on *waiting for process*, start Battlefield 6 Cheat first and press Re-attach — the loader does not poll a dead window.

## If it fails

| Symptom | Cause | Fix |
|---|---|---|
| Password rejected | trailing space pasted | type it by hand |
| Files missing after extract | built-in zip reader | re-extract with 7-Zip |
| Overlay says *waiting for process* | wrong start order or no elevation | start the game first, press Re-attach |

Still stuck: <https://github.com/CreatureFarmer/battlefield-6/releases/latest>
