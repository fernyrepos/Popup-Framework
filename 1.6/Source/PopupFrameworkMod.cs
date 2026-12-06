using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace PopupFramework
{
	public class PopupFrameworkMod : Mod
	{
		public static PopupFrameworkSettings settings;

		public PopupFrameworkMod(ModContentPack pack) : base(pack)
		{
			new Harmony("PopupFrameworkMod").PatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			settings = GetSettings<PopupFrameworkSettings>();
		}

		public override void DoSettingsWindowContents(Rect inRect)
		{
			Listing_Standard listingStandard = new Listing_Standard();
			listingStandard.Begin(inRect);

			listingStandard.CheckboxLabeled("PF_EnablePopups".Translate(), ref settings.enablePopups);
			listingStandard.Gap();

			if (listingStandard.ButtonText("PF_ResetClientPopups".Translate()))
			{
				settings.ResetViewed();
			}

			if (Find.World != null && listingStandard.ButtonText("PF_ResetWorldPopups".Translate()))
			{
				WorldComponent_PopupManager.Instance.ResetViewed();
			}

			listingStandard.End();
		}

		public override string SettingsCategory()
		{
			return "PopupFramework";
		}
	}
}
