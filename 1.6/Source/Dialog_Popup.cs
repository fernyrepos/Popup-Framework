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
			float footerHeight = 50f;
			float footerY = inRect.height - footerHeight;
			Rect footerRect = new Rect(0, footerY, inRect.width, footerHeight);
			Rect contentRect = new Rect(0, 0, inRect.width, footerY - 10f);

			Text.Font = GameFont.Medium;
			Text.Anchor = TextAnchor.UpperCenter;
			Widgets.Label(new Rect(0, 0, inRect.width, 28f), popupDef.title);
			Text.Anchor = TextAnchor.UpperLeft;

			bool hasPrevious = popupDef.previousPopupDef != null;
			bool hasNext = popupDef.nextPopupDef != null;
			bool showDone = popupDef.closeable && !hasNext;

			float checkboxReservedHeight = !popupDef.oneTime ? 25f : 0f;
			Rect bodyRect = new Rect(0, 40f, contentRect.width, contentRect.height - 30f - checkboxReservedHeight);

			DrawContent(bodyRect, popupDef.orientationStyle, footerY, hasPrevious, hasNext || showDone);
			if (!popupDef.oneTime)
			{
				float checkboxHeight = 20f;
				float checkboxY = footerY - checkboxHeight - 5f;
				Rect checkRect = new Rect(20f, checkboxY, 120f, checkboxHeight);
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
				Widgets.Checkbox(new Vector2(checkRect.x + checkRect.width - 12f, checkRect.y + (checkRect.height - 12f) / 2f), ref dontShowAgain, size: 12);
				Text.Anchor = anchor;
				Text.Font = GameFont.Small;
			}
			DrawFooterNav(footerRect);
		}

		private void DrawContent(Rect rect, PopupOrientation orientation, float footerY, bool hasPrevious, bool hasNext)
		{
			float padding = 20f;
			Rect iconRect;
			Rect textRect;
			if (orientation == PopupOrientation.Center)
			{
				bool hasCustomButton = !popupDef.customButtonLabel.NullOrEmpty();
				float descHeight = 50f;
				float descY = rect.y + rect.height - descHeight;
				textRect = new Rect(rect.x + padding, descY, rect.width - padding * 2, descHeight);

				float availableHeight = descY - rect.y ;
				float availableWidth = rect.width;
				float iconHeight = availableHeight;
				float iconWidth = iconHeight * 1.5f;
				if (iconWidth > availableWidth)
				{
					iconWidth = availableWidth;
					iconHeight = iconWidth / 1.5f;
				}

				float iconX = rect.x + (rect.width - iconWidth) / 2f;
				float iconY = rect.y;
				iconRect = new Rect(iconX, iconY, iconWidth, iconHeight);

				DrawIcon(iconRect);
				DrawDescription(textRect);

				if (hasCustomButton)
				{
					float buttonWidth = 140f;
					float buttonHeight = 40f;
					float btnMargin = 20f;
					float btnGap = 10f;

					float btnCenterY = footerY + (50f - buttonHeight) / 2f;

					Rect buttonRect;
					if (hasPrevious && hasNext)
					{
						float totalWidth = buttonWidth * 3 + btnGap * 2;
						float startX = (rect.width - totalWidth) / 2f;
						float buttonX = startX + buttonWidth + btnGap;

						buttonRect = new Rect(buttonX, btnCenterY, buttonWidth, buttonHeight);
					}
					else if (hasNext)
					{
						float buttonX = btnMargin;
						buttonRect = new Rect(buttonX, btnCenterY, buttonWidth, buttonHeight);
					}
					else if (hasPrevious)
					{
						float buttonX = rect.width - buttonWidth - btnMargin;
						buttonRect = new Rect(buttonX, btnCenterY, buttonWidth, buttonHeight);
					}
					else
					{
						float buttonX = (rect.width - buttonWidth) / 2f;
						buttonRect = new Rect(buttonX, btnCenterY, buttonWidth, buttonHeight);
					}
					DrawCustomButton(buttonRect);
				}
			}
			else
			{
				float iconWidthRatio = 0.4f;
				float iconWidth = rect.width * iconWidthRatio;
				float textWidth = rect.width - iconWidth - padding;

				if (orientation == PopupOrientation.Left)
				{
					iconRect = new Rect(rect.x, rect.y, iconWidth, rect.height);
					textRect = new Rect(rect.x + iconWidth + padding, rect.y, textWidth, rect.height);
				}
				else
				{
					iconRect = new Rect(rect.xMax - iconWidth, rect.y, iconWidth, rect.height);
					textRect = new Rect(rect.x, rect.y, textWidth, rect.height);
				}

				DrawIcon(iconRect);
				float buttonHeight = 35f;
				bool hasCustomButton = !popupDef.customButtonLabel.NullOrEmpty();
				float buttonSpace = hasCustomButton ? (buttonHeight + 10f) : 0f;
				Rect descRect = new Rect(textRect.x, textRect.y, textRect.width, textRect.height - buttonSpace);
				DrawDescription(descRect);

				if (hasCustomButton)
				{
					float buttonMaxWidth = 180f;
					float buttonWidth = Mathf.Min(textRect.width - padding, buttonMaxWidth);
					float buttonX = textRect.x + (textRect.width - buttonWidth) / 2f;

					Rect buttonRect = new Rect(buttonX, textRect.yMax - buttonHeight, buttonWidth, buttonHeight);
					DrawCustomButton(buttonRect);
				}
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
					Close(false);
					Find.WindowStack.Add(new Dialog_Popup(popupDef.customButtonPopupDefLink));
				}
			}
		}

		private void DrawFooterNav(Rect rect)
		{
			float btnWidth = 140f;
			float btnHeight = 40f;
			float centerY = (rect.height - btnHeight) / 2f;

			bool hasPrevious = popupDef.previousPopupDef != null;
			bool hasNext = popupDef.nextPopupDef != null;
			bool showDone = popupDef.closeable && !hasNext;

			if (hasPrevious)
			{
				Rect prevRect = new Rect(20f, rect.y + centerY, btnWidth, btnHeight);
				if (Widgets.ButtonText(prevRect, "PF_PreviousButton".Translate()))
				{
					Close(false);
					Find.WindowStack.Add(new Dialog_Popup(popupDef.previousPopupDef));
				}
			}
			if (showDone)
			{
				Rect doneRect = new Rect(rect.xMax - btnWidth - 20f, rect.y + centerY, btnWidth, btnHeight);
				if (Widgets.ButtonText(doneRect, "PF_DoneButton".Translate()))
				{
					Close();
				}
			}
			if (hasNext)
			{
				Rect nextRect = new Rect(rect.xMax - btnWidth - 20f, rect.y + centerY, btnWidth, btnHeight);
				if (Widgets.ButtonText(nextRect, "PF_NextButton".Translate()))
				{
					Close(false);
					Find.WindowStack.Add(new Dialog_Popup(popupDef.nextPopupDef));
				}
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
	}
}
