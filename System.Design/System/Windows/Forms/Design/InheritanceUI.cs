using System;
using System.ComponentModel;
using System.Design;
using System.Drawing;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002FA RID: 762
	internal class InheritanceUI
	{
		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06001E54 RID: 7764 RVA: 0x000B7124 File Offset: 0x000B5324
		public Bitmap InheritanceGlyph
		{
			get
			{
				if (InheritanceUI.inheritanceGlyph == null)
				{
					InheritanceUI.inheritanceGlyph = new Bitmap(BitmapSelector.GetResourceStream(typeof(InheritanceUI), "InheritedGlyph.bmp"));
					InheritanceUI.inheritanceGlyph.MakeTransparent();
					if (DpiHelper.IsScalingRequired)
					{
						DpiHelper.ScaleBitmapLogicalToDevice(ref InheritanceUI.inheritanceGlyph, 0);
					}
				}
				return InheritanceUI.inheritanceGlyph;
			}
		}

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x06001E55 RID: 7765 RVA: 0x000B7178 File Offset: 0x000B5378
		public Rectangle InheritanceGlyphRectangle
		{
			get
			{
				if (InheritanceUI.inheritanceGlyphRect == Rectangle.Empty)
				{
					Size size = this.InheritanceGlyph.Size;
					InheritanceUI.inheritanceGlyphRect = new Rectangle(0, 0, size.Width, size.Height);
				}
				return InheritanceUI.inheritanceGlyphRect;
			}
		}

		// Token: 0x06001E56 RID: 7766 RVA: 0x000B71C4 File Offset: 0x000B53C4
		public void AddInheritedControl(Control c, InheritanceLevel level)
		{
			if (this.tooltip == null)
			{
				this.tooltip = new ToolTip();
				this.tooltip.ShowAlways = true;
			}
			string text;
			if (level == InheritanceLevel.InheritedReadOnly)
			{
				text = SR.GetString("DesignerInheritedReadOnly");
			}
			else
			{
				text = SR.GetString("DesignerInherited");
			}
			this.tooltip.SetToolTip(c, text);
			foreach (object obj in c.Controls)
			{
				Control control = (Control)obj;
				if (control.Site == null)
				{
					this.tooltip.SetToolTip(control, text);
				}
			}
		}

		// Token: 0x06001E57 RID: 7767 RVA: 0x000B7274 File Offset: 0x000B5474
		public void Dispose()
		{
			if (this.tooltip != null)
			{
				this.tooltip.Dispose();
			}
		}

		// Token: 0x06001E58 RID: 7768 RVA: 0x000B728C File Offset: 0x000B548C
		public void RemoveInheritedControl(Control c)
		{
			if (this.tooltip != null && this.tooltip.GetToolTip(c).Length > 0)
			{
				this.tooltip.SetToolTip(c, null);
				foreach (object obj in c.Controls)
				{
					Control control = (Control)obj;
					if (control.Site == null)
					{
						this.tooltip.SetToolTip(control, null);
					}
				}
			}
		}

		// Token: 0x040017C8 RID: 6088
		private static Bitmap inheritanceGlyph;

		// Token: 0x040017C9 RID: 6089
		private static Rectangle inheritanceGlyphRect;

		// Token: 0x040017CA RID: 6090
		private ToolTip tooltip;
	}
}
