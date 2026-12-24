# Compilar

Precisa do SDK do .NET 8 ou mais novo, do Valheim e do BepInExPack Valheim instalados.

1. Abra `Valheim.props` e ajuste `ValheimPath` e `BepInExPath`. Com r2modman, `BepInExPath` é a pasta `BepInEx` do perfil.
2. Com o jogo fechado, compile e instale:

       dotnet build -c Release -p:Deploy=true

A DLL vai para `BepInEx/plugins/TableFoodInfo`. O pacote do Thunderstore fica em `dist/`.
Sem `-p:Deploy=true`, só compila e empacota.

Ao mudar a versão, altere os três lugares: `TableFoodInfo.csproj`, `src/Plugin.cs` e `Thunderstore/manifest.json`.
