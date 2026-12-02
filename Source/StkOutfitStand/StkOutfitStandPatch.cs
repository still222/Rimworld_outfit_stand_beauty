using HarmonyLib;
using Verse;
using RimWorld;
using UnityEngine;

namespace StkOutfitStand;
[HarmonyPatch(typeof(Building_OutfitStand), nameof(Building_OutfitStand.BeautyOffset), MethodType.Getter)]
public static class Patch_Building_OutfitStand_BeautyOffset
{
	public static float GetStandBeautyValue(this Thing item, bool outdoors)
	{
		if (item is Apparel apparel)
		{
			// Check if apparel is tainted or tattered (less than 50% HP)
			bool isTainted = apparel.WornByCorpse;
			bool isTattered = apparel.HitPoints < apparel.MaxHitPoints * 0.5f;

			if (isTainted)
				return -12f;
			if (isTattered)
				return -6f;
		}

		// For the rest of items that has quality Market/400*quality (normal/no quality = 2)
		int qualityInt = item.TryGetQuality(out QualityCategory quality) ? (int)quality : 2;
		float tempBeauty = qualityInt * item.MarketValue / 400f;

		// Ensure that larger vanilla value stays
		if (item.GetBeauty(outdoors) > tempBeauty )
			tempBeauty = item.GetBeauty(outdoors);

		return tempBeauty;
	}

	[HarmonyPrefix]
	public static bool Prefix(Building_OutfitStand __instance, ref float __result)
	{
		// Should be exactly -1f only on cache reset
		if (__instance.cachedBeauty != -1f)
		{
			__result = __instance.cachedBeauty;
			return false;
		}

		// If no items are held, set beauty to 0
		if (__instance.HeldItems.EnumerableNullOrEmpty())
		{
			__instance.cachedBeauty = 0f;
			__result = __instance.cachedBeauty;
			return false;
		}


		// Cabal of modders says linq is super bad, but vanilla literally uses linq here
		float beauty = 0f;
		bool outdoors = __instance.GetRoom().PsychologicallyOutdoors;
		foreach (Thing item in __instance.HeldItems)
			beauty += item.GetStandBeautyValue(outdoors);

		__instance.cachedBeauty = Mathf.Round(beauty);
		__instance.cachedBeauty -= 0.001f;
		__result = __instance.cachedBeauty;
		return false;
	}

}
