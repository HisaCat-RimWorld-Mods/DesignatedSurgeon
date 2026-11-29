# <img src="./About/ModIcon.png" style="height: 1em;" /> Designated Surgeon

![Preview](./About/Preview.png)  
[English](./README.md) | [한국어](./README.ko.md)

A RimWorld QoL mod that lets you assign a surgeon to individual surgery bills.

Unlike global auto-assignment mods, unassigned surgeries and ordinary medical care keep vanilla behavior. Only surgeries with an assigned surgeon are restricted to that doctor.

## Features

- Assign a surgeon per surgery bill (`Surgeon: Anyone` / `Surgeon: Name (Medical N)`).
- The candidate menu lists colonists with Doctor work enabled, including medical skill.
- You can change or clear the surgeon after the bill is created.
- Compatible with [Nice Health Tab](https://steamcommunity.com/sharedfiles/filedetails/?id=3328729902)
- Mod settings:
  - Sort surgeon candidates by medical skill (on by default).
  - Cancel designated surgeries if the surgeon dies (on by default; when off, only clears the assignment).

## Supported RimWorld versions

- `1.4`, `1.5`, `1.6`, `1.7`

## Requirements

- [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077)

## Compatible mods (optional)

- [Nice Health Tab](https://steamcommunity.com/sharedfiles/filedetails/?id=3328729902)

## Compatibility

Should be compatible with most mods.
However, this mod uses a Harmony Transpiler on `Bill.DoInterface` to adjust surgery bill card height, so it may conflict with mods that patch the same method (surgery bill UI).

## Save compatibility

This mod does not modify save files, so you can add or remove it at any time.

If you remove the mod, any surgeon restrictions already set remain in place. Without this mod’s UI there is no way to clear them, so cancel those surgeries and register them again.

## License

- MIT

## AI Usage Disclosure

This mod was independently planned, designed, and its core functionality implemented by the author.
AI was used to assist with analyzing the game's internal logic and certain repetitive tasks. All code and work results were personally reviewed and verified by the author.

The Workshop preview image and icon were generated using AI.
