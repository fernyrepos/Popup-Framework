using Verse;

namespace PopupFramework
{
	public static class PopupUtility
	{
		public static ResearchProjectDef lastFinishedProjectWithPopup;

		private static bool ShouldShowPopup(PopupDef popupDef)
		{
			if (!popupDef.oneTime)
			{
				return true;
			}
			if (popupDef.saveToClient)
			{
				return !PopupFrameworkMod.settings.HasBeenViewed(popupDef.defName);
			}
			return !WorldComponent_PopupManager.Instance.HasBeenViewed(popupDef.defName);
		}

		private static void ShowPopup(PopupDef popupDef, int tickDelay = 0)
		{
			if (tickDelay > 0)
			{
				WorldComponent_PopupManager.Instance.QueuePopup(popupDef, tickDelay);
			}
			else
			{
				Find.WindowStack.Add(new Dialog_Popup(popupDef));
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
