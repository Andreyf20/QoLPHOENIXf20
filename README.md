# Terraria_Mods

Mods i've made for Terraria

# Setup

This needs dotnet SDK 10 installed `paru dotnet-sdk-10.0`. Make sure to restart terraria so it detects the version.

# Server config

The server-side config is saved in:

`ModConfigs/QoLPHOENIXf20_QoLPHOENIXf20Config.json`

Default config:

```json
{
  "TerraprismaBagDrop": true
}
```

## Config options

### `TerraprismaBagDrop`

Controls how Terraprisma drops from the Empress of Light. This is a server-side setting synced to clients in multiplayer.

- `true` (default): In Expert and Master mode, Terraprisma is added to the treasure bag's weapon pool as one of five options, giving it a 20% drop chance. Classic mode keeps the vanilla raw daytime drop.
- `false`: Restores vanilla behavior. Terraprisma drops directly when all damage to the Empress is dealt during the day, and it is not added to the treasure bag pool.

# Goals (In no particular order)

- Bring back the double obsidian bridge from fargo's mutant mod.
- Add more funny images and memes.
- Add summons for rare spawns, less waiting, it might be too overpowered?
- Unnerf the The Ancient Master's Map of the Lost King's Great Ancestors (Map Viewer) from fargo's mutant mod

## Nvim lsp

- csharp_ls needs latest version of dotnet sdk + the dotnet for tmodloader installed `$ yay dotnet-sdk`.
- chasrpier

