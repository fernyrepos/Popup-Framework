using System.Collections.Generic;
using RimWorld;
using Verse;

namespace PopupFramework
{
	public class PopupFrameworkSettings : ModSettings
	{
		public bool enablePopups = true;

		private HashSet<string> clientViewedPopups = new HashSet<string>();
		public override void ExposeData()
		{
			base.ExposeData();
			Scribe_Values.Look(ref enablePopups, "enablePopups", defaultValue: true);
			Scribe_Collections.Look(ref clientViewedPopups, "clientViewedPopups", LookMode.Value);
			if (Scribe.mode == LoadSaveMode.PostLoadInit)
			{
				clientViewedPopups ??= new HashSet<string>();
			}
		}

		public void MarkViewed(string defName)
		{
			clientViewedPopups.Add(defName);
			Write();
		}

		public bool HasBeenViewed(string defName)
		{
			return clientViewedPopups.Contains(defName);
		}

		public void ResetViewed()
		{
			clientViewedPopups.Clear();
			Write();
			Messages.Message("PF_PopupKnowledgeReset".Translate(), MessageTypeDefOf.TaskCompletion);
		}
	}
}
