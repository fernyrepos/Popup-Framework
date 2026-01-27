using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Verse;
using RimWorld;

namespace PopupFramework
{
	public static class PopupUtility
	{
		public static readonly Type DiscoveryWindowType;
		public static readonly bool DiscoveriesActive;

		public static ResearchProjectDef lastFinishedProjectWithPopup;
		private static Queue<PopupDef> popupQueue = new Queue<PopupDef>();

		static PopupUtility()
		{
			DiscoveriesActive = ModsConfig.IsActive("ferny.Discoveries");
			DiscoveryWindowType = DiscoveriesActive ? AccessTools.TypeByName("Discoveries.Window_Discovery") : null;
		}

		public static void Requeue(PopupDef def)
		{
			if (!popupQueue.Contains(def))
			{
				popupQueue.Enqueue(def);
			}
		}

		private static bool ShouldShowPopup(PopupDef popupDef)
		{
			if (popupDef.saveToClient)
			{
				return !PopupFrameworkMod.settings.HasBeenViewed(popupDef.defName);
			}
			if (WorldComponent_PopupManager.Instance == null)
			{
				return true;
			}
			return !WorldComponent_PopupManager.Instance.HasBeenViewed(popupDef.defName);
		}

		private static void ShowPopup(PopupDef popupDef, int tickDelay = 0)
		{
			int finalDelay = tickDelay + popupDef.delay;
			if (finalDelay > 0)
			{
				WorldComponent_PopupManager.Instance.QueuePopup(popupDef, finalDelay);
				return;
			}

			if (popupQueue.Contains(popupDef))
			{
				return;
			}

			var currentWindow = Find.WindowStack.WindowOfType<Dialog_Popup>();
			if (currentWindow != null && currentWindow.popupDef == popupDef)
			{
				return;
			}

			bool isDiscoveryOpen = DiscoveriesActive && Find.WindowStack.Windows.Any(w => w.GetType() == DiscoveryWindowType);

			if (isDiscoveryOpen || Find.WindowStack.IsOpen<Dialog_Popup>())
			{
				popupQueue.Enqueue(popupDef);
			}
			else
			{
				Find.WindowStack.Add(new Dialog_Popup(popupDef));
			}
		}

		public static void ShowNextPopup()
		{
			if (DiscoveriesActive && Find.WindowStack.Windows.Any(w => w.GetType() == DiscoveryWindowType))
			{
				return;
			}

			if (popupQueue.Count > 0 && !Find.WindowStack.IsOpen<Dialog_Popup>())
			{
				PopupDef nextPopup = popupQueue.Dequeue();
				Find.WindowStack.Add(new Dialog_Popup(nextPopup));
			}
		}

		public static void TryShowPopup(Def sourceDef)
		{
			if (!PopupFrameworkMod.settings.enablePopups)
			{
				return;
			}
			ShowPopupExtension ext = sourceDef?.GetModExtension<ShowPopupExtension>();
			if (ext?.popupDef == null)
			{
				return;
			}
			
			if (!ShouldShowPopup(ext.popupDef))
			{
				return;
			}
			ShowPopup(ext.popupDef, ext.tickDelay);
		}

		public static void TryShowPopupByTrigger(PopupTrigger trigger)
		{
			if (!PopupFrameworkMod.settings.enablePopups)
			{
				return;
			}

			foreach (PopupDef popupDef in DefDatabase<PopupDef>.AllDefs)
			{
				if (popupDef.trigger == trigger && ShouldShowPopup(popupDef))
				{
					ShowPopup(popupDef);
				}
			}
		}
	}
}
