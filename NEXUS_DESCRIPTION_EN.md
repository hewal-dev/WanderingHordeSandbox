Wandering Horde Sandbox

[heading][color=#e8892a]Short description[/color][/heading]

[quote]Adds four sandbox options for wandering hordes: on or off, size, strength and frequency. They appear in the World tab, right next to the Blood Moon settings.[/quote]

[line]

[heading][color=#e8892a]What does the mod do?[/color][/heading]

7 Days to Die gives the Blood Moon its own sandbox settings, but wandering hordes are fixed in the game code. They come or they do not, always with the same size and always with the same mix of zombies. A vanilla wandering horde holds 2 to 11 zombies.

Wandering Horde Sandbox adds four options for wandering hordes to the sandbox menu under [b]World[/b], directly in front of the Blood Moon settings. With the default values the game behaves exactly as it does without the mod.

[line]

[heading][color=#e8892a]Features[/color][/heading]

[list]
[*][b]Wandering hordes:[/b] On or off
[*][b]Size:[/b] 100, 150, 200, 300, 400, 500, 750 or 1000 percent - 100 percent is vanilla with 2 to 11 zombies
[*][b]Strength:[/b] Light, Normal, Strong, Very strong or Extreme - Normal is vanilla
[*][b]Frequency:[/b] 50, 100, 200, 300 or 400 percent - 100 percent is vanilla, about every 12 to 24 in-game hours
[*]The vanilla value is marked [b](Default)[/b] on every option
[*]Your settings are kept in your own presets and inside the sandbox code
[*]English and German texts
[/list]

[line]

[heading][color=#e8892a]How strength works[/color][/heading]

Normal is the vanilla horde. The three higher levels mix feral, radiated and elite zombies into the wandering horde, and their share grows with your game stage: early on you meet few of them, later more.

Share of harder zombies in the horde, as an example:

[code]
Game stage    Strong    Very strong    Extreme
10            0 %       0 %            9 %
50            3 %       34 %           74 %
100           40 %      78 %           86 %
[/code]

[list]
[*][b]Light[/b] only uses the early horde stages
[*]Your maximum enemy type setting still applies - the strength option adds zombie variants, it does not raise the enemy type cap
[*]Pure animal hordes (dogs, wolves, vultures, bears) do not get harder variants
[/list]

[line]

[heading][color=#e8892a]How to use[/color][/heading]

The mod works through the sandbox options, there is nothing to press in game.

[list=1]
[*]Create a new world and open the sandbox options.
[*]Open the [b]World[/b] tab. The four wandering horde options sit directly above the Blood Moon settings.
[*]Set the values you want and save them in your own preset if you like. The values are stored with the sandbox code of the world and loaded again with it.
[/list]

If wandering hordes are set to [b]No[/b], the other three options are locked in the menu.

[b]Note:[/b] Setting wandering hordes to [b]No[/b] only switches off the automatic hordes. The console command [b]spawnwandering h[/b] still works and spawns a horde, then in normal size.

[line]

[heading][color=#e8892a]Installation[/color][/heading]

[list=1]
[*]Download and extract the archive.
[*]Copy the complete [b]WanderingHordeSandbox[/b] folder into the [b]Mods[/b] folder of your 7 Days to Die installation.
[*]Disable Easy Anti-Cheat.
[*]Fully restart the game.
[/list]

The resulting path should look similar to this:

[code]7 Days To Die/Mods/WanderingHordeSandbox/ModInfo.xml[/code]

[line]

[heading][color=#e8892a]Requirements[/color][/heading]

[list]
[*]7 Days to Die V3.5 (b16). Other game versions have not been tested
[*]Easy Anti-Cheat must be disabled
[*]No additional dependency download is required
[*]Harmony is provided by the game itself in [b]Mods/0_TFP_Harmony[/b]. This package contains [b]no[/b] Harmony DLL, and it must not be added manually
[/list]

[line]

[heading][color=#e8892a]Multiplayer[/color][/heading]

The mod works on the server or on the host of the game, and it has to be installed there. If you want to change the options in the menu, install it on your own machine as well. Whether players who do not have the mod installed can join without issues has not been tested.

[line]

[heading][color=#e8892a]Compatibility[/color][/heading]

Blood Moon hordes are not changed by this mod.

Mods that change the size of wandering hordes themselves, for example [b]Bigger Hordes[/b], multiply with the size option. Use only one of the two if you want predictable horde sizes. Universal compatibility with every spawn or overhaul mod is not guaranteed.

[line]

[heading][color=#e8892a]Known limitations[/color][/heading]

[list]
[*][b]Game stage 50, 100, 150 and so on:[/b] at exactly these values no wandering horde spawns. That is vanilla behaviour, not a side effect of the mod
[*][b]Living zombie cap:[/b] when the cap of simultaneously living zombies is reached (normally 64), the rest of the horde follows as soon as there is room again
[*][b]Loot:[/b] bigger hordes bring more loot, because the vanilla loot chance still applies to every third wandering horde zombie
[*][b]Animals:[/b] animal-only hordes keep their vanilla strength
[*][b]Untested:[/b] players joining without the mod, and game versions other than V3.5
[/list]

[line]

[heading][color=#e8892a]Uninstallation[/color][/heading]

Close the game and delete the [b]WanderingHordeSandbox[/b] folder from your [b]Mods[/b] directory. Saved presets stay usable and wandering hordes run like they do in vanilla again. That is tested with a saved preset and a new world; continuing an existing world after removing the mod has not been tested. As always, back up your save first.

[line]

[heading][color=#e8892a]Bug reports[/color][/heading]

Please report problems through the [b]Bugs[/b] tab on this mod page and include the following information:

[list]
[*]Your 7 Days to Die version and build number
[*]Your Wandering Horde Sandbox version
[*]Single-player or multiplayer, including host, server or client role
[*]The four option values you set
[*]Clear reproduction steps and what you expected to happen
[*]Any other installed spawn, horde or overhaul mods
[*]A screenshot of the sandbox options and of the horde if possible
[*]The relevant section of the client or server log
[/list]

[line]

[heading][color=#e8892a]Credits[/color][/heading]

Developed by [b]Eltern vs Zombies[/b]

[url=https://www.youtube.com/@ElternVSZombies]Eltern vs Zombies on YouTube[/url]

Wandering Horde Sandbox uses Harmony to add the options to the sandbox menu, which 7 Days to Die ships with the game itself. The zombie outfits in the horde screenshot come from the separate mod Colorful Vanilla Zombies.

[line]

[heading][color=#e8892a]Permissions[/color][/heading]

You may modify this mod and include it in other projects, such as overhauls, as long as [b]Eltern vs Zombies[/b] is credited as the original author of the mod.

Source code: [url=https://github.com/hewal-dev/WanderingHordeSandbox]github.com/hewal-dev/WanderingHordeSandbox[/url]
