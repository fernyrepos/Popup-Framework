using System;
using UnityEngine;
using Verse;

namespace PopupFramework
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
	public class HotSwappableAttribute : Attribute
	{
	}
	[HotSwappable]
	public class Dialog_Popup : Window
	{
		private PopupDef popupDef;
		public override Vector2 InitialSize => popupDef.dimensions;
		public Dialog_Popup(PopupDef def)
		{
			popupDef = def;
			forcePause = true;
			absorbInputAroundWindow = true;
			closeOnAccept = false;
			doCloseX = def.closeable;
			layer = WindowLayer.Super;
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
			Rect bodyRect = new Rect(0, 50f, contentRect.width, contentRect.height - 50f);
			DrawContent(bodyRect, popupDef.orientationStyle);
			DrawFooterNav(footerRect);
		}
		private void DrawContent(Rect rect, PopupOrientation orientation)
		{
			float padding = 20f;
			float buttonHeight = 35f;
			float buttonMaxWidth = 180f;

			float iconWidthRatio = orientation == PopupOrientation.Center ? 0.5f : 0.45f;
			float iconWidth = rect.width * iconWidthRatio;
			float contentWidth = rect.width - iconWidth - padding;

			Rect iconRect, contentRect;
			bool buttonFirst = orientation == PopupOrientation.Right;

			switch (orientation)
			{
				case PopupOrientation.Center:
				case PopupOrientation.Left:
					iconRect = new Rect(rect.x, rect.y, iconWidth, rect.height);
					contentRect = new Rect(rect.x + iconWidth + padding, rect.y, contentWidth, rect.height);
					break;
				case PopupOrientation.Right:
					iconRect = new Rect(rect.xMax - iconWidth, rect.y, iconWidth, rect.height);
					contentRect = new Rect(rect.x, rect.y, contentWidth, rect.height);
					break;
				default:
					return;
			}

			DrawIcon(iconRect);

			float currentY = contentRect.y;
			if (buttonFirst && !popupDef.customButtonLabel.NullOrEmpty())
			{
				float buttonWidth = Mathf.Min(contentWidth - padding, buttonMaxWidth);
				DrawCustomButton(new Rect(contentRect.x, currentY, buttonWidth, buttonHeight));
				currentY += buttonHeight + 15f;
			}
			float descHeight = orientation == PopupOrientation.Center
				? contentRect.height * 0.6f
				: Text.CalcHeight(popupDef.description, contentWidth);

			DrawDescription(new Rect(contentRect.x, currentY, contentWidth, descHeight));
			currentY += descHeight + 10f;
			if (!buttonFirst && !popupDef.customButtonLabel.NullOrEmpty())
			{
				float buttonWidth = Mathf.Min(contentWidth - padding, buttonMaxWidth);
				DrawCustomButton(new Rect(contentRect.x, currentY, buttonWidth, buttonHeight));
			}

			Text.Anchor = TextAnchor.UpperLeft;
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

		private Vector2 descriptionScroll;
		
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
				Rect prevRect = new Rect(rect.x + 20f, rect.y + centerY, btnWidth, btnHeight);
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
			if (popupDef.saveToClient)
			{
				PopupFrameworkMod.settings.MarkViewed(popupDef.defName);
			}
			else
			{
				WorldComponent_PopupManager.Instance.MarkViewed(popupDef.defName);
			}
		}
	}
}
