using System;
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
			Text.Anchor = TextAnchor.MiddleCenter;
			Widgets.Label(new Rect(0, 0, inRect.width, 40f), popupDef.title);
			Text.Anchor = TextAnchor.UpperLeft;

			bool hasPrevious = popupDef.previousPopupDef != null;
			bool hasNext = popupDef.nextPopupDef != null;
			bool showDone = popupDef.closeable && !hasNext;

			Rect bodyRect = new Rect(0, 50f, contentRect.width, contentRect.height - 50f);
			DrawContent(bodyRect, popupDef.orientationStyle, footerY, hasPrevious, hasNext || showDone);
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
				float descHeight = 80f;
				float descBottomMargin = 20f;
				float descY = rect.yMax - descHeight - descBottomMargin;
				textRect = new Rect(rect.x + padding, descY, rect.width - padding * 2, descHeight);
				float iconSpaceHeight = descY - rect.y - padding * 2;
				float iconHeight = iconSpaceHeight;
				float iconWidth = iconHeight * 1.5f;
				if (iconWidth > rect.width - padding * 2)
				{
					iconWidth = rect.width - padding * 2;
					iconHeight = iconWidth / 1.5f;
				}
				float iconX = (rect.width - iconWidth) / 2f;
				float iconY = rect.y + (iconSpaceHeight - iconHeight) / 2f;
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

					if (hasPrevious && hasNext)
					{
						float totalWidth = buttonWidth * 3 + btnGap * 2;
						float startX = (rect.width - totalWidth) / 2f;
						float buttonX = startX + buttonWidth + btnGap;

						Rect buttonRect = new Rect(buttonX, btnCenterY, buttonWidth, buttonHeight);
						DrawCustomButton(buttonRect);
					}
					else if (hasNext)
					{
						float buttonX = btnMargin;

						Rect buttonRect = new Rect(buttonX, btnCenterY, buttonWidth, buttonHeight);
						DrawCustomButton(buttonRect);
					}
					else if (hasPrevious)
					{
						float buttonX = rect.width - buttonWidth - btnMargin;

						Rect buttonRect = new Rect(buttonX, btnCenterY, buttonWidth, buttonHeight);
						DrawCustomButton(buttonRect);
					}
					else
					{
						float buttonX = (rect.width - buttonWidth) / 2f;

						Rect buttonRect = new Rect(buttonX, btnCenterY, buttonWidth, buttonHeight);
						DrawCustomButton(buttonRect);
					}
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
			if (!popupDef.oneTime)
			{
				Rect checkRect = new Rect(rect.x + 20f, rect.y + centerY, 150f, 24f);
				Widgets.CheckboxLabeled(checkRect, "PF_DontShowAgain".Translate(), ref dontShowAgain);
			}
			bool hasPrevious = popupDef.previousPopupDef != null;
			bool hasNext = popupDef.nextPopupDef != null;
			bool showDone = popupDef.closeable && !hasNext;
			float navStartX = (!popupDef.oneTime) ? 180f : 20f;

			if (hasPrevious)
			{
				Rect prevRect = new Rect(navStartX, rect.y + centerY, btnWidth, btnHeight);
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
