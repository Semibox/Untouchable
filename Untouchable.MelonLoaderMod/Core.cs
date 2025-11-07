using HarmonyLib;
using Il2Cpp;
using Il2CppAssets.Scripts._Data.Tomes;
using Il2CppAssets.Scripts.Actors.Player;
using Il2CppAssets.Scripts.Inventory__Items__Pickups;
using Il2CppAssets.Scripts.Inventory__Items__Pickups.Stats;
using Il2CppAssets.Scripts.Menu.Shop;
using MelonLoader;

[assembly: MelonInfo(typeof(Untouchable.MelonLoaderMod.Core), "Untouchable", "1.0.0", "Slimaeus", null)]
[assembly: MelonGame("Ved", "Megabonk")]

namespace Untouchable.MelonLoaderMod
{
    public class Core : MelonMod
    {
        [HarmonyPatch(typeof(MyPlayer))]
        public static class PlayerPatches
        {
            [HarmonyPatch(nameof(MyPlayer.Spawn))]
            [HarmonyPostfix]
            public static void Spawn_Postfix(MyPlayer __instance)
            {
                var evasionTome = DataManager.Instance.tomeData[ETome.Evasion];
                var evasionStatModifiers = new Il2CppSystem.Collections.Generic.List<StatModifier>();
                evasionStatModifiers.Add(new StatModifier
                {
                    stat = EStat.Evasion,
                    modification = 250,
                    modifyType = EStatModifyType.Flat
                });

                __instance.inventory.tomeInventory.AddTome(evasionTome, evasionStatModifiers, ERarity.New);

                for (int i = 0; i < 98; i++)
                {
                    __instance.inventory.tomeInventory.AddTome(evasionTome, new Il2CppSystem.Collections.Generic.List<StatModifier>(), ERarity.Legendary);
                }
            }
        }
    }
}