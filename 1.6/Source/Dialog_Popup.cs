using System;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace PopupFramework
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
	public class HotSwappableAttribute : Attribute
	{
	}
	[HotSwappable]
	public class Dialog_Popup : Window
	{
		private const float FooterHeight = 50f;
		private const float ButtonWidth = 140f;
		private const float ButtonHeight = 40f;
		private const float Padding = 20f;
		public PopupDef popupDef;
		private Vector2 descriptionScroll;
		private bool dontShowAgain;
		public bool wasDeferred = false;
		public override Vector2 InitialSize => popupDef.dimensions;
		public Dialog_Popup(PopupDef def)
		{
			popupDef = def;
			forcePause = true;
			absorbInputAroundWindow = true;
			closeOnAccept = false;
			doCloseX = def.closeable;
			layer = WindowLayer.Super;

			if (def.sound != null)
			{
				def.sound.PlayOneShotOnCamera();
			}
		}

		public override void DoWindowContents(Rect inRect)
		{
			float titleHeight = 30f;
			float contentPadding = 10f;
			float checkboxReservedHeight = 25f;

			Rect footerRect = new Rect(0, inRect.height - FooterHeight, inRect.width, FooterHeight);
			Rect contentRect = new Rect(0, 0, inRect.width, footerRect.y - contentPadding);

			Text.Font = GameFont.Medium;
			Text.Anchor = TextAnchor.UpperCenter;
			Widgets.Label(new Rect(0, 0, inRect.width, titleHeight), popupDef.title);
			Text.Anchor = TextAnchor.UpperLeft;

			(bool hasPrevious, bool hasNext, bool showDone, bool hasCustomButton) = GetNavigationState();
			float checkboxReserved = popupDef.oneTime ? 0f : checkboxReservedHeight;
			Rect bodyRect = new Rect(0, 40f, contentRect.width, contentRect.height - 30f - checkboxReserved);

			DrawContent(bodyRect, popupDef.orientationStyle, footerRect.y, hasPrevious, hasNext || showDone, hasCustomButton);
			if (!popupDef.oneTime)
			{
				DrawCheckbox(footerRect);
			}
			DrawFooterNav(footerRect);
		}

		private void DrawCheckbox(Rect footerRect)
		{
			float checkboxHeight = 20f;
			float checkboxWidth = 120f;
			float checkboxSize = 12f;
			float checkboxY = footerRect.y - checkboxHeight - 5f;
			Rect checkRect = new Rect(Padding, checkboxY, checkboxWidth, checkboxHeight);
			Text.Font = GameFont.Tiny;
			TextAnchor anchor = Text.Anchor;
			Text.Anchor = TextAnchor.MiddleLeft;
			Widgets.Label(checkRect, "PF_DontShowAgain".Translate());
			if (Widgets.ButtonInvisible(checkRect))
			{
				dontShowAgain = !dontShowAgain;
				if (dontShowAgain)
				{
					SoundDefOf.Checkbox_TurnedOn.PlayOneShotOnCamera();
				}
				else
				{
					SoundDefOf.Checkbox_TurnedOff.PlayOneShotOnCamera();
				}
			}
			Widgets.Checkbox(new Vector2(checkRect.x + checkRect.width - checkboxSize, checkRect.y + (checkRect.height - checkboxSize) / 2f), ref dontShowAgain, size: checkboxSize);
			Text.Anchor = anchor;
			Text.Font = GameFont.Small;
		}

		private (bool hasPrevious, bool hasNext, bool showDone, bool hasCustomButton) GetNavigationState()
		{
			bool hasPrevious = popupDef.previousPopupDef != null;
			bool hasNext = popupDef.nextPopupDef != null;
			bool showDone = popupDef.closeable && !hasNext;
			bool hasCustomButton = !popupDef.customButtonLabel.NullOrEmpty();
			return (hasPrevious, hasNext, showDone, hasCustomButton);
		}

		private void DrawContent(Rect rect, PopupOrientation orientation, float footerY, bool hasPrevious, bool hasNext, bool hasCustomButton)
		{
			if (orientation == PopupOrientation.Center)
			{
				DrawCenteredContent(rect, footerY, hasPrevious, hasNext, hasCustomButton);
			}
			else
			{
				DrawSideContent(rect, orientation, hasCustomButton);
			}
		}

		private void DrawCenteredContent(Rect rect, float footerY, bool hasPrevious, bool hasNext, bool hasCustomButton)
		{
			float iconAspectRatio = 1.5f;
			float iconYOffset = 15f;
			Text.Font = GameFont.Small;
			Text.Anchor = TextAnchor.UpperLeft;
			float width = rect.width - Padding * 2;
			float height = Text.CalcHeight(popupDef.description, width) + 5;
			float descHeight = Mathf.Min(height, 50f);
			float descY = rect.y + rect.height - descHeight;
			Rect textRect = new Rect(rect.x + Padding, descY, width, descHeight);

			float availableHeight = descY - rect.y;
			float availableWidth = rect.width;
			float iconHeight = availableHeight;
			float iconWidth = iconHeight * iconAspectRatio;
			if (iconWidth > availableWidth)
			{
				iconWidth = availableWidth;
				iconHeight = iconWidth / iconAspectRatio;
			}
			float iconX = rect.x + (rect.width - iconWidth) / 2f;
			float iconY = rect.y - iconYOffset;
			iconHeight += iconYOffset;
			Rect iconRect = new Rect(iconX, iconY, iconWidth, iconHeight);

			DrawIcon(iconRect);
			DrawDescription(textRect);

			if (hasCustomButton)
			{
				float btnCenterY = footerY + (FooterHeight - ButtonHeight) / 2f;
				float btnMargin = Padding;
				float btnGap = 10f;
				Rect buttonRect;
				if (hasPrevious && hasNext)
				{
					float totalWidth = ButtonWidth * 3 + btnGap * 2;
					float startX = (rect.width - totalWidth) / 2f;
					float buttonX = startX + ButtonWidth + btnGap;
					buttonRect = new Rect(buttonX, btnCenterY, ButtonWidth, ButtonHeight);
				}
				else if (hasNext)
				{
					buttonRect = new Rect(btnMargin, btnCenterY, ButtonWidth, ButtonHeight);
				}
				else if (hasPrevious)
				{
					buttonRect = new Rect(rect.width - ButtonWidth - btnMargin, btnCenterY, ButtonWidth, ButtonHeight);
				}
				else
				{
					buttonRect = new Rect((rect.width - ButtonWidth) / 2f, btnCenterY, ButtonWidth, ButtonHeight);
				}
				DrawCustomButton(buttonRect);
			}
		}

		private void DrawSideContent(Rect rect, PopupOrientation orientation, bool hasCustomButton)
		{
			float iconWidthRatio = 0.4f;
			float customButtonMaxWidth = 180f;
			float customButtonSmallHeight = 35f;

			float iconWidth = rect.width * iconWidthRatio;
			float textWidth = rect.width - iconWidth - Padding;

			Rect iconRect = orientation == PopupOrientation.Left
				? new Rect(rect.x, rect.y, iconWidth, rect.height)
				: new Rect(rect.xMax - iconWidth, rect.y, iconWidth, rect.height);

			Rect textRect = orientation == PopupOrientation.Left
				? new Rect(rect.x + iconWidth + Padding, rect.y, textWidth, rect.height)
				: new Rect(rect.x, rect.y, textWidth, rect.height);

			DrawIcon(iconRect);
			float buttonSpace = hasCustomButton ? (customButtonSmallHeight + 10f) : 0f;
			Rect descRect = new Rect(textRect.x, textRect.y, textRect.width, textRect.height - buttonSpace);
			DrawDescription(descRect);

			if (hasCustomButton)
			{
				float buttonWidth = Mathf.Min(textRect.width - Padding, customButtonMaxWidth);
				float buttonX = textRect.x + (textRect.width - buttonWidth) / 2f;
				Rect buttonRect = new Rect(buttonX, textRect.yMax - customButtonSmallHeight, buttonWidth, customButtonSmallHeight);
				DrawCustomButton(buttonRect);
			}
		}

		private void DrawIcon(Rect rect)
		{
			if (popupDef.Icon != null)
			{
				GUI.DrawTexture(rect, popupDef.Icon, ScaleMode.ScaleToFit);
			}
		}
	
		private void DrawDescription(Rect rect)
		{
			Text.Font = GameFont.Small;
			Text.Anchor = TextAnchor.UpperLeft;
			Widgets.LabelScrollable(rect, popupDef.description, ref descriptionScroll);
		}

		private void NavigateToPopup(PopupDef targetPopup)
		{
			Close(false);
			Find.WindowStack.Add(new Dialog_Popup(targetPopup));
		}
	
		private void DrawCustomButton(Rect rect)
		{
			if (Widgets.ButtonText(rect, popupDef.customButtonLabel))
			{
				if (!popupDef.customButtonWebLink.NullOrEmpty())
				{
					Application.OpenURL(popupDef.customButtonWebLink);
				}
	
				if (popupDef.customButtonPopupDefLink != null)
				{
					NavigateToPopup(popupDef.customButtonPopupDefLink);
				}
			}
		}

		private void DrawNavButton(Rect rect, string labelKey, Action onClick)
		{
			if (Widgets.ButtonText(rect, labelKey.Translate()))
			{
				onClick();
			}
		}
	
		private void DrawFooterNav(Rect rect)
		{
			float centerY = (rect.height - ButtonHeight) / 2f;
			(bool hasPrevious, bool hasNext, bool showDone, bool _) = GetNavigationState();
	
			if (hasPrevious)
			{
				Rect prevRect = new Rect(Padding, rect.y + centerY, ButtonWidth, ButtonHeight);
				DrawNavButton(prevRect, "PF_PreviousButton", () => NavigateToPopup(popupDef.previousPopupDef));
			}
			if (showDone)
			{
				Rect doneRect = new Rect(rect.xMax - ButtonWidth - Padding, rect.y + centerY, ButtonWidth, ButtonHeight);
				DrawNavButton(doneRect, "PF_DoneButton", () => Close());
			}
			if (hasNext)
			{
				Rect nextRect = new Rect(rect.xMax - ButtonWidth - Padding, rect.y + centerY, ButtonWidth, ButtonHeight);
				DrawNavButton(nextRect, "PF_NextButton", () => NavigateToPopup(popupDef.nextPopupDef));
			}
		}

		public override void PostClose()
		{
			base.PostClose();
			if (!wasDeferred && (popupDef.oneTime || dontShowAgain))
			{
				if (popupDef.saveToClient)
				{
					PopupFrameworkMod.settings.MarkViewed(popupDef.defName);
				}
				else
				{
					if (WorldComponent_PopupManager.Instance is null)
					{
						Log.Error("Attempting to save " + popupDef + " to save, but world is null! Popup can't be saved.");
						return;
					}
					WorldComponent_PopupManager.Instance.MarkViewed(popupDef.defName);
				}
			}
			if (!wasDeferred)
			{
				PopupUtility.ShowNextPopup();
			}
		}

		public override void OnCancelKeyPressed()
		{
			if (popupDef.closeable)
			{
				base.OnCancelKeyPressed();
			}
		}
	}
}
