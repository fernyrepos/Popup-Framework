using HarmonyLib;
using RimWorld;
using System;
using System.Reflection;
using Verse;

namespace PopupFramework
{
	[HarmonyPatch(typeof(UIRoot_Entry), nameof(UIRoot_Entry.Init))]
	public static class UIRoot_Entry_Init_Patch
	{
		public static void Postfix()
		{
			PopupUtility.TryShowPopupByTrigger(PopupTrigger.OnGameStartup);
		}
	}

	[HarmonyPatch(typeof(WindowStack), nameof(WindowStack.Notify_GameStartDialogClosed))]
	public static class WindowStack_Notify_GameStartDialogClosed_Patch
	{
		public static void Postfix()
		{
			PopupUtility.TryShowPopupByTrigger(PopupTrigger.OnColonyStartup);
		}
	}

	[HarmonyPatch(typeof(Page_SelectStoryteller), nameof(Page_SelectStoryteller.CanDoNext))]
	public static class Page_SelectStoryteller_CanDoNext_Patch
	{
		public static void Postfix(bool __result)
		{
			if (__result)
			{
				PopupUtility.TryShowPopup(Current.Game.storyteller.def);
			}
		}
	}

	[HarmonyPatch(typeof(Page_ModsConfig), nameof(Page_ModsConfig.PreOpen))]
	public static class Page_ModsConfig_PreOpen_Patch
	{
		public static void Postfix()
		{
			PopupUtility.TryShowPopupByTrigger(PopupTrigger.OnModsButton);
		}
	}

	[HarmonyPatch(typeof(Window), nameof(Window.PreOpen))]
	public static class Window_PreOpen_Patch
	{
		public static void Postfix(Window __instance)
		{
			if (__instance is Dialog_Options)
			{
				PopupUtility.TryShowPopupByTrigger(PopupTrigger.OnOptionsButton);
			}
		}
	}

	[HarmonyPatch(typeof(Page_CreateWorldParams), nameof(Page_CreateWorldParams.PreOpen))]
	public static class Page_CreateWorldParams_PreOpen_Patch
	{
		public static void Postfix()
		{
			PopupUtility.TryShowPopupByTrigger(PopupTrigger.OnCreateWorld);
		}
	}

	[HarmonyPatch(typeof(Zone), nameof(Zone.PostRegister))]
	public static class Zone_PostRegister_Patch
	{
		public static void Postfix(Zone __instance)
		{
			if (__instance is Zone_Growing)
			{
				PopupUtility.TryShowPopupByTrigger(PopupTrigger.OnGrowingZonePlaced);
			}
		}
	}

	[HarmonyPatch(typeof(Frame), nameof(Frame.CompleteConstruction))]
	public static class Frame_CompleteConstruction_Patch
	{
		public static void Postfix(Frame __instance)
		{
			PopupUtility.TryShowPopup(__instance.def.entityDefToBuild);
		}
	}

	[HarmonyPatch(typeof(Selector), nameof(Selector.Select))]
	public static class Selector_Select_Patch
	{
		public static void Postfix(object obj)
		{
			if (obj is Thing t)
			{
				PopupUtility.TryShowPopup(t.def);
			}
		}
	}

	[HarmonyPatch(typeof(ResearchManager), nameof(ResearchManager.FinishProject))]
	public static class ResearchManager_FinishProject_Patch
	{
		public static void Prefix(ResearchProjectDef proj, ref bool doCompletionDialog)
		{
			if (proj.HasModExtension<ShowPopupExtension>())
			{
				PopupUtility.lastFinishedProjectWithPopup = proj;

				if (!ModsConfig.IsActive("ferny.TriumphantResearch"))
				{
					PopupUtility.TryShowPopup(PopupUtility.lastFinishedProjectWithPopup);
					PopupUtility.lastFinishedProjectWithPopup = null;
				}
			}
		}
	}

	[HarmonyPatch]
	public static class TriumphantResearch_PostClose_Patch
	{
		public static bool Prepare() => ModsConfig.IsActive("ferny.TriumphantResearch");

		public static MethodBase TargetMethod() =>
			AccessTools.Method("TriumphantResearch.Window_ResearchComplete:PostClose");

		public static void Postfix()
		{
			if (PopupUtility.lastFinishedProjectWithPopup != null)
			{
				PopupUtility.TryShowPopup(PopupUtility.lastFinishedProjectWithPopup);
				PopupUtility.lastFinishedProjectWithPopup = null;
			}
		}
	}

	[HarmonyPatch]
	public static class Worldbuilder_Popup_Patch
	{
		public static bool Prepare() => ModsConfig.IsActive("ferny.Worldbuilder");

		public static MethodBase TargetMethod() =>
			AccessTools.Method("Worldbuilder.World_FinalizeInit_Patch:Postfix");

		public static void Postfix(bool fromLoad)
		{
			if (!fromLoad)
			{
				PopupUtility.TryShowPopupByTrigger(PopupTrigger.OnWorldPreset);
			}
		}
	}

	[HarmonyPatch(typeof(IncidentWorker), nameof(IncidentWorker.TryExecute))]
	public static class IncidentWorker_TryExecute_Patch
	{
		public static void Postfix(IncidentWorker __instance)
		{
			PopupUtility.TryShowPopup(__instance.def);
		}
	}

	[HarmonyPatch(typeof(MainButtonWorker), nameof(MainButtonWorker.InterfaceTryActivate))]
	public static class MainButtonWorker_InterfaceTryActivate_Patch
	{
		public static void Postfix(MainButtonWorker __instance)
		{
			PopupUtility.TryShowPopup(__instance.def);
		}
	}

	[HarmonyPatch(typeof(WindowStack), nameof(WindowStack.Add))]
	public static class WindowStack_Add_Patch
	{
		public static void Postfix(Window window)
		{
			if (PopupUtility.DiscoveriesActive && window.GetType() == PopupUtility.DiscoveryWindowType)
			{
				var openPopup = Find.WindowStack.WindowOfType<Dialog_Popup>();
				if (openPopup != null)
				{
					openPopup.wasDeferred = true;
					openPopup.Close(false);
					PopupUtility.Requeue(openPopup.popupDef);
				}
			}
		}
	}

	[HarmonyPatch(typeof(Window), nameof(Window.PostClose))]
	public static class Window_PostClose_Patch
	{
		public static void Postfix(Window __instance)
		{
			if (PopupUtility.DiscoveriesActive && __instance.GetType() == PopupUtility.DiscoveryWindowType)
			{
				PopupUtility.ShowNextPopup();
			}
		}
	}

	[HarmonyPatch(typeof(Dialog_Options), nameof(Dialog_Options.DoCategoryRow))]
	public static class Dialog_Options_DoCategoryRow_Patch
	{
		private static OptionCategoryDef lastCategory;
		public static void Postfix(Dialog_Options __instance)
		{
			if (__instance.selectedCategory == OptionCategoryDefOf.Mods && lastCategory != OptionCategoryDefOf.Mods)
			{
				PopupUtility.TryShowPopupByTrigger(PopupTrigger.OnModOptions);
			}
			lastCategory = __instance.selectedCategory;
		}
	}

	[HarmonyPatch(typeof(Scenario), nameof(Scenario.PreConfigure))]
	public static class Scenario_PreConfigure_Patch
	{
		public static void Postfix(Scenario __instance)
		{
			foreach (var scenarioDef in DefDatabase<ScenarioDef>.AllDefs)
			{
			    if (__instance == scenarioDef.scenario)
			    {
					PopupUtility.TryShowPopup(scenarioDef);
					break;
				}
			}
		}
	}

	[HarmonyPatch(typeof(ListableOption), MethodType.Constructor, new Type[] { typeof(string), typeof(Action), typeof(string) })]
	public static class ListableOption_Constructor_Patch
	{
		public static void Postfix(ListableOption __instance, string label)
		{
			if (label == "NewColony".Translate())
			{
				Action originalAction = __instance.action;
				__instance.action = delegate
				{
					originalAction();
					PopupUtility.TryShowPopupByTrigger(PopupTrigger.OnNewColonyButton);
				};
			}
		}
	}
}
