using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace TableFoodInfo
{
    [BepInPlugin(Guid, Name, Version)]
    public sealed class Plugin : BaseUnityPlugin
    {
        public const string Guid = "mastermaxine.tablefoodinfo";
        public const string Name = "TableFoodInfo";
        public const string Version = "1.0.0";

        internal static ManualLogSource Log;

        private void Awake()
        {
            Log = Logger;
            Settings.Bind(Config);

            // Um patch por vez: se uma atualização do jogo quebrar um, o outro continua funcionando.
            var harmony = new Harmony(Guid);
            Apply(harmony, typeof(FeastHoverPatch));
            Apply(harmony, typeof(ItemDropHoverPatch));
        }

        private static void Apply(Harmony harmony, Type patch)
        {
            try
            {
                harmony.CreateClassProcessor(patch).Patch();
            }
            catch (Exception ex)
            {
                Log.LogError($"{patch.Name} could not be applied: {ex}");
            }
        }
    }
}
