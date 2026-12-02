# Lilly.StandableBuildings

RimWorld 1.7 mod that changes building definitions with `PassThroughOnly` passability to `Standable` during startup.

The implementation edits loaded `ThingDef` values at startup; it does not install a Harmony method patch because changing this Def property does not require one.

## Build

Run `Build.bat` from the repository root. It uses the RimWorld ModBase relative paths and outputs the assembly to `Assemblies/Lilly.StandableBuildings.dll`.

The build expects .NET SDK 10, RimWorld installed two levels above this mod folder, and Harmony 3.0 for RimWorld 1.7 in the default Workshop-relative location. Do not replace these paths with machine-specific absolute paths.
