PORTRAIT TOOL (Madden 27 coach / player portraits)
==================================================
Cuts the background out of a photo, sizes the head to match the game's portraits, and exports
512 x 512 PNG or DDS files named by portrait ID, ready to import in the Frosty editor.

START
  1. Unzip the whole "Portrait Tool" folder anywhere (keep all the files together).
  2. Double-click "Portrait Tool.exe".
     - Windows may say "Windows protected your PC" (the program isn't signed):
       click "More info", then "Run anyway".
     - It needs the Microsoft Edge WebView2 Runtime, which Windows 10/11 already have.
  3. Optional: right-click Portrait Tool.exe > Send to > Desktop (create shortcut).
  Internet is needed the first time you remove a background and the first time it finds a face
  (it downloads the AI models once and keeps them).

HOW TO USE
  1. Make a project (top bar) and add slots: "ID Name POS" per line, e.g.  3434 Antonio Pierce HC
  2. Click a slot, then paste (Ctrl+V) or drop a photo onto the frame.
  3. Remove background (automatic after you add a photo, if that box is ticked).
  4. Head height:
       Player reference / Coach reference: shrinks the photo (never moves or enlarges it) so the
       forehead lines up with the reference portrait. Hair can go over the line.
       Use the PLAYER buttons only for players and the COACH buttons only for coaches.
       "Shrink all" does every slot, or only the ones you selected (Ctrl/Shift-click).
  5. Place: Fit photo to frame / Fit all to frame, Move, Transform (Ctrl+T), Undo (Ctrl+Z).
  6. Export portraits: PNG or DDS, one file per slot named by its ID (e.g. 3434.dds).
  Copy names: the "Selected slot" box at the bottom (Copy name / ID / all), the copy icon on each
  slot, or Ctrl+Shift+C.
  Save (top bar) keeps your project to come back to later.

UPDATES
  Portrait Tool updates itself. Each time you open it, it checks for a newer version
  (github.com/xand3rrrrrr/Portrait-Tool) and downloads it before it starts. No internet? It just
  opens the version you have. Your projects and settings are not touched by updates.

REBUILDING THE EXE (not needed)
  "Build Portrait Tool.bat" rebuilds Portrait Tool.exe from PortraitToolLauncher.cs.
