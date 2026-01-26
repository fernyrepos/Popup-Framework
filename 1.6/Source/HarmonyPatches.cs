using HarmonyLib;
using RimWorld;
using System.Reflection;
using Verse;

namespace PopupFramework
{
	[HarmonyPatch(typeof(Game), nameof(Game.InitNewGame))]
	public static class Game_InitNewGame_Patch
	{
		public static void Postfix()
		{
			PopupUtility.TryShowPopupByTrigger(PopupTrigger.OnGameStartup);
		}
	}

	[HarmonyPatch(typeof(Page_SelectScenario), nameof(Page_SelectScenario.PreOpen))]
	public static class Page_SelectScenario_PreOpen_Patch
	{
		public static void Postfix()
		{
			PopupUtility.TryShowPopupByTrigger(PopupTrigger.OnNewColonyButton);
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

	[HarmonyPatch(typeof(Thing), nameof(Thing.SpawnSetup))]
	public static class Thing_SpawnSetup_Patch
	{
		public static void Postfix(Thing __instance, bool respawningAfterLoad)
		{
			if (!respawningAfterLoad)
			{
				PopupUtility.TryShowPopup(__instance.def);
			}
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
}
