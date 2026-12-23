<p align="center"><img src="build/logo/icon-256.png" width="110" alt="DriveBay"></p>

<h1 align="center">DriveBay</h1>

<p align="center"><strong>Set your parked cars to front, all or rear-wheel drive.</strong><br>
For your own GTA VI story save, from a PS5, an Xbox Series or a PC.</p>

<h3 align="center"><a href="https://github.com/ImWeeabooTrash/DriveBay/releases/latest/download/DriveBay.exe">Download DriveBay.exe</a></h3>

<p align="center">For Windows 10 and 11. One file, nothing to install.</p>

> **DriveBay is a modified version of Save Garage, not the official one.** NotHGM didn't make or check it and doesn't
> support it, so please don't ask the Save Garage team for help with it.
>
> Based on Save Garage by NotHGM (https://github.com/NotHGM/save-garage)

![The slider: 0% is front-wheel drive, 50% half and half, 100% rear-wheel drive](pictures/slider.jpg)

## Start it

1. Download `DriveBay.exe` and double-click it.
2. Windows may say "Windows protected your PC", because the file isn't signed. Click **More info**, then **Run anyway**.
3. A small window opens. It sets everything up by itself (a few seconds, only the first time) and opens the page in your
   browser. Keep the small window open while you use the page.

![The small window: Open the page, Close DriveBay](pictures/window.png)

Done for today? Close the small window.

## Change a car

1. Open your save. The page takes you through it step by step, the same way as Save Garage.
2. Go to **Cars and garages** and turn on **Experimental**.
3. Pick a parked car, open **Change this car**, then **Drive: front, all or rear**, and move the slider.
4. Save your edits and send the save back.
5. In the game, open the pause menu, then **Game**, then **Load Game**, and pick that save. **Continue** loads the autosave,
   not your edit.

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
