using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace PopupFramework
{
	public class WorldComponent_PopupManager : WorldComponent
	{
		public static WorldComponent_PopupManager Instance;
		private HashSet<string> viewedPopups = new HashSet<string>();
		private List<QueuedPopup> queuedPopups = new List<QueuedPopup>();
		public WorldComponent_PopupManager(World world)
			: base(world)
		{
			Instance = this;
		}

		public override void ExposeData()
		{
			Instance = this;
			base.ExposeData();
			Scribe_Collections.Look(ref viewedPopups, "viewedPopups", LookMode.Value);
			Scribe_Collections.Look(ref queuedPopups, "queuedPopups", LookMode.Deep);
			if (Scribe.mode == LoadSaveMode.PostLoadInit)
			{
				viewedPopups ??= new HashSet<string>();
				queuedPopups ??= new List<QueuedPopup>();
			}
		}

		public override void WorldComponentTick()
		{
			base.WorldComponentTick();

			if (queuedPopups.Count == 0)
			{
				return;
			}
			
			for (int i = queuedPopups.Count - 1; i >= 0; i--)
			{
				queuedPopups[i].ticksRemaining--;
				if (queuedPopups[i].ticksRemaining <= 0)
				{
					Find.WindowStack.Add(new Dialog_Popup(queuedPopups[i].popupDef));
					queuedPopups.RemoveAt(i);
				}
			}
		}

		public void QueuePopup(PopupDef popupDef, int tickDelay)
		{
			queuedPopups.Add(new QueuedPopup(popupDef, tickDelay));
		}

		public void MarkViewed(string defName)
		{
			viewedPopups.Add(defName);
		}

		public bool HasBeenViewed(string defName)
		{
			return viewedPopups.Contains(defName);
		}

		public void ResetViewed()
		{
			viewedPopups.Clear();
			Messages.Message("PF_PopupKnowledgeResetWorld".Translate(), MessageTypeDefOf.TaskCompletion);
		}
	}
}
