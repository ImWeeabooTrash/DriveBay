<p align="center"><img src="build/logo/icon-256.png" width="110" alt="DriveBay"></p>

<h1 align="center">DriveBay</h1>

<p align="center"><strong>Set your parked cars to front, all or rear-wheel drive.</strong><br>
For your own GTA VI story save, from a PS5, an Xbox Series or a PC.</p>

<h3 align="center"><a href="https://github.com/ImWeeabooTrash/DriveBay/releases/latest/download/DriveBay.exe">Download DriveBay.exe</a></h3>

<p align="center">For Windows 10 and 11. One file, nothing to install. <a href="#full-guide">Full guide</a></p>

> **DriveBay is a modified version of Save Garage, not the official one.** NotHGM didn't make or check it and doesn't
> support it, so please don't ask the Save Garage team for help with it.
>
> Based on Save Garage by NotHGM (https://github.com/NotHGM/save-garage)

![The slider: 0% is front-wheel drive, 50% half and half, 100% rear-wheel drive](pictures/slider.jpg)

## Full guide

You need a PC with Windows 10 or 11. It doesn't run on a phone, a Mac or the console itself.

**[1. Download](#1-download-it) · [2. Start](#2-start-it) · [3. Get your save](#3-get-your-save) ·
[4. Set the drive](#4-set-the-drive) · [5. Send it back](#5-send-it-back) · [6. Play](#6-play)**

### 1. Download it

1. Click [**Download DriveBay.exe**](https://github.com/ImWeeabooTrash/DriveBay/releases/latest/download/DriveBay.exe). It's
   the only file you need. (The green **Code** button is something else, that's the source code.)
2. If your browser warns you, keep the file. In Edge: the three dots next to the file, **Keep**, **Show more**,
   **Keep anyway**. In Chrome: the arrow next to the file, then **Keep**.

### 2. Start it

1. Open your Downloads folder and double-click `DriveBay.exe`. There is nothing to install.
2. Windows may say "Windows protected your PC", because the file isn't signed. Click **More info**, then **Run anyway**.
3. A small window opens. It sets everything up by itself (a few seconds, only the first time) and opens the page in your
   browser. Keep the small window open while you use the page.
4. If Windows asks whether Python may use the network, allow it for **private networks**. A PS5 needs that to reach your PC.

![The small window: Open the page, Close DriveBay](pictures/window.png)

Done for today? Close the small window.

### 3. Get your save

**From a PS5**

1. In the game, save to a manual slot: pause menu, **Game**, **Save**. Then close the game. The PS5 and the PC have to be in the
   same home network.
2. On the page choose **PS5**, click **Find my PS5**, then **Use this PS5**.
3. Click **Sign in to GarlicSaves** and follow the page. GarlicSaves is the service that unlocks PS5 saves, and you need your
   own account there. Only once.
4. Click **Start pairing**. On the PS5 go to **Settings**, **System**, **System Software**, **Data Transfer** and pick
   **DriveBay Pairing**. The PS5 then says it can't transfer data. That's normal, the pairing has already happened. Only once.
5. Click **Download save**. When the page asks for it, press the power button on the PS5 for about one second and let go. The
   PS5 restarts into transfer mode, and once more at the end.

**From an Xbox Series X or S** (the slider isn't tested there yet)

1. On the Xbox, save, close the game and wait until it has synced.
2. On the PC, sign in to the Xbox app with the account you play on.
3. On the page choose **Xbox Series X|S**, then **Check Xbox account**, **Use this account**, **Download saves** and
   **Open editor**. The first time, the page offers to download a small key file. It's needed to read Xbox saves.

**A save file that is already on your PC:** click **Open a save on this computer** on the first page.

### 4. Set the drive

1. Pick your save. Take a manual save, not the autosave, and open **Cars and garages**.
2. Turn on **Experimental** at the top.
3. Find your parked car, click **Change this car**, go to **Drive: front, all or rear** and move the knob.
4. Click **Save edits to this save**.

### 5. Send it back

**To a PS5**

1. Go to **Send back** and wait until the page says your save is ready. Don't delete anything on the PS5 before that.
2. Now delete the old save on the PS5: **Settings**, **Saved Data and Game/App Settings**, **Saved Data (PS5)**, **Upload or
   Delete from Console Storage**, **Delete**, **Grand Theft Auto VI**. The PS5 only takes your save back when the old one is gone.
   Your original stays on your PC.
3. Click **Send save to PS5**. On the PS5 open **Data Transfer** again, pick **DriveBay**, then **Start Transfer**. This time
   leave the power button alone, even if the PS5 mentions it.

**To an Xbox:** close the game on the Xbox and click **Send to Xbox**.

### 6. Play

1. In the game open the pause menu, then **Game**, then **Load Game**, and pick the save you changed. **Continue** loads the
   autosave, not your edit.
2. Look if your car is in its garage, and take it for a drive.

**The save doesn't load?** On a PS5: click **Put the originals back** on the Send back step, delete the save on the PS5 again and
send once more. On an Xbox: **Restore backup**.

Keep a backup of your save, for example a copy in PS Plus cloud storage on a PS5.

## What the slider does

| Slider | Which wheels drive |
| --- | --- |
| 0% | The front wheels |
| 50% | All four, half and half |
| 50 to 100% | All four, more and more to the rear |
| 100% | The rear wheels |

- A save can't hold a free number for this. The slider gives your car the complete setup of another car in the game, so
  weight, engine, gears, grip and brakes change a little too. The page shows how much before you save.
- It only stops where the game has a setup that fits your car. Most cars have several stops, a few have none.
- There is nothing between 0% and 50%, because no car in the game is set up like that (apart from one electric van).
- Paint, looks and parts stay as they are, and you can always go back to the car's own drive.

![A Sugoi on half and half: smoke from the front and the back wheels](pictures/half-and-half.jpg)

*A Sugoi, normally front-wheel drive, on half and half. All four wheels spin.*

## What is tested

| Where | Result |
| --- | --- |
| PC | A Sugoi on half and half drives all four wheels |
| PS5 | The same car loads, drives and parks, and the game keeps the change |
| Xbox Series | Not tested yet. Tried it? Please [tell me how it went](https://github.com/ImWeeabooTrash/DriveBay/issues) |

## Something doesn't work?

| Problem | What helps |
| --- | --- |
| Windows or an antivirus stops the file | The file is new and not signed, so some programs don't trust it yet. Only use the one from this page. To be sure, compare its SHA-256 with `SHA256SUMS.txt` on the [release page](https://github.com/ImWeeabooTrash/DriveBay/releases/latest), or [build it yourself](#build-it-yourself). If Smart App Control is on, Windows 11 doesn't run unsigned programs at all. |
| The page didn't open | Click **Open the page** in the small window. |
| It says it couldn't start | Close it and start it again: it puts missing files back by itself. |
| The PS5 isn't found | The PS5 and the PC have to be in the same home network. When Windows asks if Python may use the network, allow it for private networks. |
| There is no slider | Turn on **Experimental** at the top of Cars and garages. The car has to be parked in a garage of the save you opened. A car you just added has to go to the game and back once. |
| The car drives like before | Load your save with **Load Game**. Continue loads the autosave. |
| The car isn't in its garage | Load your backup, and please [open an issue](https://github.com/ImWeeabooTrash/DriveBay/issues) with the car and the setting. |
| Something else | [Open an issue](https://github.com/ImWeeabooTrash/DriveBay/issues). **Copy details** on the page gives you the text for it. Never attach a save, because it holds your PlayStation account ID. |

## Questions

**Is this for GTA Online?** No, only for story mode.

**Do I need a jailbreak, or Save Garage as well?** No. Everything is in this one file. If you have Save Garage, it stays as it
is: DriveBay has its own folder, so you sign in and pair once more.

**Why are the 3D views off?** They are only for official Save Garage releases.

**What leaves my computer?** The same as with Save Garage. A PS5 save is locked, so it goes to
[GarlicSaves](https://garlicsaves.com) to be unlocked and locked again, or to the Velocity service when GarlicSaves is busy. The
save holds your PlayStation account ID. Xbox saves only go to Microsoft. Nothing else about you or your saves is sent.

**How do I update it?** Close DriveBay, download the new file from this page and double-click it. Your saves and settings stay.

**How do I remove it?** Close it, then delete `DriveBay.exe` and the folder `%LOCALAPPDATA%\DriveBay`. The backups of your saves
are in that folder too.

## Build it yourself

Click the green **Code** button, then **Download ZIP**. Unzip it and double-click **BUILD.cmd**. It builds `DriveBay.exe` by
itself, with what Windows already has and the official Python, and it checks every part it gets.

The file on the release page is made the same way: GitHub builds it from this source on a clean Windows PC and
[tries it there](https://github.com/ImWeeabooTrash/DriveBay/actions) before it goes online.

## Thanks and licence

Save Garage is made by NotHGM and [everyone in its credits](CREDITS.md). If you like it, please
[support the original](https://savegarage.dev/support).

DriveBay is by ImWeeabooTrash, under the GNU GPL v3 ([LICENSE](LICENSE)) with the additional terms in [NOTICE](NOTICE), like the
original. What is different from Save Garage 1.68.0 is in [this project's history](https://github.com/ImWeeabooTrash/DriveBay/commits/main).

A fan-made tool, not made, approved or endorsed by Rockstar Games or Take-Two Interactive.
