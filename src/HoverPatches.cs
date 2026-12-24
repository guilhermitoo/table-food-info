using System;
using HarmonyLib;
using UnityEngine;

namespace TableFoodInfo
{
    [HarmonyPatch(typeof(Feast), nameof(Feast.GetHoverText))]
    internal static class FeastHoverPatch
    {
        [HarmonyPostfix]
        [HarmonyPriority(Priority.Low)]
        private static void Postfix(Feast __instance, ref string __result)
        {
            if (!Settings.Enabled.Value || !Settings.Feasts.Value || string.IsNullOrEmpty(__result))
                return;

            try
            {
                Player player = Player.m_localPlayer;
                if (!player || !__instance.m_foodItem || __instance.GetStack() <= 0)
                    return;

                // Longe demais: o jogo mostra só "Muito longe".
                if (Vector3.Distance(player.transform.position, __instance.transform.position) >= __instance.m_useDistance)
                    return;

                __result += FoodInfo.For(__instance.m_foodItem);
            }
            catch (Exception ex)
            {
                HoverErrors.Report(ex);
            }
        }
    }

    [HarmonyPatch(typeof(ItemDrop), nameof(ItemDrop.GetHoverText))]
    internal static class ItemDropHoverPatch
    {
        [HarmonyPostfix]
        [HarmonyPriority(Priority.Low)]
        private static void Postfix(ItemDrop __instance, ref string __result)
        {
            if (!Settings.Enabled.Value)
                return;

            // Roda para qualquer item sob a mira, comida ou não: a saída rápida vem antes de tudo.
            bool wanted = __instance.IsPiece() ? Settings.SimpleFoods.Value : Settings.DroppedFoods.Value;
            if (!wanted || string.IsNullOrEmpty(__result))
                return;

            try
            {
                if (Player.m_localPlayer)
                    __result += FoodInfo.For(__instance);
            }
            catch (Exception ex)
            {
                HoverErrors.Report(ex);
            }
        }
    }

    /// <summary>O hover é lido a cada frame, então um erro repetido vai ao log uma vez só.</summary>
    internal static class HoverErrors
    {
        private static string _last;

        internal static void Report(Exception ex)
        {
            string id = ex.GetType().Name + ex.Message;
            if (id == _last)
                return;
            _last = id;
            Plugin.Log.LogWarning($"Food attributes skipped: {ex}");
        }
    }
}
