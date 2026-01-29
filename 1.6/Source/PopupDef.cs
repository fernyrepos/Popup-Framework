using UnityEngine;
using Verse;
using Verse.Sound;

namespace PopupFramework
{
	public enum PopupOrientation
	{
		Center,
		Left,
		Right
	}

	public enum PopupTrigger
	{
		None,
		OnGameStartup,
		OnColonyStartup,
		OnNewColonyButton,
		OnModsButton,
		OnOptionsButton,
		OnModOptions,
		OnCreateWorld,
		OnWorldPreset,
		OnGrowingZonePlaced
	}

	public class PopupDef : Def
	{
		[MustTranslate]
		public string title;

		[MustTranslate]
		public new string description;

		public Vector2 dimensions = new Vector2(600f, 400f);

		public PopupOrientation orientationStyle = PopupOrientation.Center;

		[MustTranslate]
		public string customButtonLabel;

		[NoTranslate]
		public string customButtonWebLink;

		public PopupDef customButtonPopupDefLink;

		public PopupDef nextPopupDef;

		public PopupDef previousPopupDef;

		public bool oneTime = true;

		public bool closeable = true;

		public bool saveToClient;

		public PopupTrigger trigger = PopupTrigger.None;

		public int delay;
		
		public SoundDef sound;

		[NoTranslate]
		public string iconPath;

		public float imageRatio = 0.5f;

		private Texture2D cachedIcon;

		public Texture2D Icon
		{
			get
			{
				if (cachedIcon == null && !iconPath.NullOrEmpty())
				{
					cachedIcon = ContentFinder<Texture2D>.Get(iconPath, reportFailure: true);
				}
				return cachedIcon;
			}
		}
	}
}