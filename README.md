<p align="center"><img src=".github/logo.png" width="160" alt=""></p>

<h1 align="center">Liquid Glass</h1> 
<p align="center">An implementation of Liquid Glass for Among Us.</p>

<p align="center"> 
<a href="https://starlight.allofus.dev/mods/com.callofcreator.liquidglass"><img alt="Liquid Glass on Starlight" src="https://raw.githubusercontent.com/All-Of-Us-Mods/allofus.dev/refs/heads/master/static/images/starlight-badge.svg"></a> 
</p> 

<p align="center"> 
<a href="https://github.com/CallOfCreator/LiquidGlassMod/stargazers"><img alt="Stars" src="https://img.shields.io/github/stars/CallOfCreator/LiquidGlassMod?labelColor=152535&amp;color=81DBD3"></a> 
<a href="https://github.com/CallOfCreator/LiquidGlassMod/releases"><img alt="Downloads" src="https://img.shields.io/github/downloads/CallOfCreator/LiquidGlassMod/total?labelColor=152535&amp;color=90BDF8"></a> 
<a href="https://starlight.allofus.dev/mods/com.callofcreator.liquidglass"><img alt="Downloads on Starlight" src="https://img.shields.io/badge/dynamic/json?url=https%3A%2F%2Fstarlight.allofus.dev%2Fapi%2Fv3%2Fmods%2Fcom.callofcreator.liquidglass&amp;query=%24.downloads&amp;label=Starlight&amp;suffix=%20downloads&amp;labelColor=152535&amp;color=81DBD3"></a> 
<a href="https://github.com/CallOfCreator/LiquidGlassMod/network/members"><img alt="Forks" src="https://img.shields.io/github/forks/CallOfCreator/LiquidGlassMod?labelColor=152535&amp;color=B9B4FC"></a> 
</p> 

This is a client-side only mod which only alters aspects of the UI.

![Main menu with Liquid Glass applied](.github/MainMenu.png) 

## Features 

- Nebula background 
- Buttons with reflection effect that moves as your mouse does
- Various animations on panels, tabs, drop-down lists, toggles, and more
- Chat messages, all Quick Chats, and Friends List UI all have a glassy appearance

Announcements and the Cosmetics menu appears normal

[Video of the full effects of this mod](https://vimeo.com/1254944381)

## Installation 

1. Get the most recent version of `LiquidGlassMod.dll` from the [releases](https://github.com/CallOfCreator/LiquidGlassMod/releases) tab.
2. If you don't already have BepInEx set up, download and unzip the [latest release](https://builds.bepinex.dev/projects/bepinex_be/735/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.735%2B5fef357.zip) to where your copy of Among Us is installed. Run the game once to allow it to initialize BepInEx. It will take slightly longer to start up the first time. Exit back to the main menu.
3. Copy `LiquidGlassMod.dll` to `BepInEx/Plugins` folder
4. Run the game. 

> [!NOTE] 
> There are currently some issues with MiraAPI.\
> As of v1.0.1, Liquid Glass no longer requires Reactor, meaning you can use the mod in vanilla lobbies!

## Credits 

- [WanderingPix](https://github.com/WanderingPix): Easing methods found in `Utilities.cs`, as well as the `BoolConfigOption` class. He also had the idea of having the button reflections move with the cursor
- [Soluna Software](https://opengameart.org/content/space-backgrounds-with-stars-and-nubular) for the nebula image used in MainMenu. 

## License and disclaimer 

Licensed under the [GNU GPL v3.0](LICENSE).

This mod is not affiliated with Among Us or Innersloth LLC, and the content contained within it is not endorsed or sponsored by Innersloth LLC. Portions of the materials contained herein are the property of Innersloth LLC.
