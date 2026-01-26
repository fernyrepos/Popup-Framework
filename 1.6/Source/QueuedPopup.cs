using Verse;

namespace PopupFramework
{
    public class QueuedPopup : IExposable
    {
        public PopupDef popupDef;

        public int ticksRemaining;

        public QueuedPopup()
        {
        }

        public QueuedPopup(PopupDef def, int delay)
        {
            popupDef = def;
            ticksRemaining = delay;
        }

        public void ExposeData()
        {
            Scribe_Defs.Look(ref popupDef, "popupDef");
            Scribe_Values.Look(ref ticksRemaining, "ticksRemaining");
        }
    }
}
