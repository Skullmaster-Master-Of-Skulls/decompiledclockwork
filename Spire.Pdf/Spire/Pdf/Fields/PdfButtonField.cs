using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Fields
{
	/// <summary>
	/// Represents button field in the PDF form.
	/// </summary>
	// Token: 0x0200009C RID: 156
	public class PdfButtonField : PdfAppearanceField
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="page">The page where the fields should be placed.</param>
		/// <param name="name">The name of the button.</param>
		// Token: 0x0600058C RID: 1420 RVA: 0x00095710 File Offset: 0x00094710
		public PdfButtonField(PdfPageBase page, string name)
			: base(page, name)
		{
			base.StringFormat.Alignment = PdfTextAlignment.Center;
			base.Widget.ᜂ().ᜀ(name);
			base.Widget.ᜀ(PdfTextAlignment.Center);
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x0009575C File Offset: 0x0009475C
		internal PdfButtonField()
		{
		}

		/// <summary>
		/// Gets or sets the caption text.
		/// </summary>
		/// <value>The caption text.</value>
		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x0009577C File Offset: 0x0009477C
		// (set) Token: 0x0600058F RID: 1423 RVA: 0x000957C0 File Offset: 0x000947C0
		public string Text
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜀ;
			}
			set
			{
				int num = 12;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_005C;
					case 1:
						return;
					case 2:
						goto IL_00AD;
					case 3:
						if (this.ᜀ != value)
						{
							num2 = 2;
							continue;
						}
						return;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AD;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					}
					if (true)
					{
					}
					if (value == null)
					{
						num2 = 0;
						continue;
					}
					num2 = 3;
					continue;
					IL_00AD:
					this.ᜀ = value;
					base.Widget.ᜂ().ᜀ(this.ᜀ);
					num2 = 1;
				}
				IL_005C:
				throw new ArgumentNullException(PdfNamedAction.b("\ude89\ue98b\uf68d\ue48f", num));
			}
		}

		/// <summary>
		/// Adds Print action to current button field.
		/// <remarks>Clicking on the specified button will trigger the Print Dialog Box.</remarks>
		/// </summary>
		// Token: 0x06000590 RID: 1424 RVA: 0x00095890 File Offset: 0x00094890
		public void AddPrintAction()
		{
			int num = 18;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			spr\u1C3E spr_u1C3E = new spr\u1C3E();
			spr_u1C3E.ᜁ(PdfNamedAction.b("\ude8f", num), new spr\u2017(PdfNamedAction.b("삏\ue091ﶓ\uf895\uec97", num)));
			spr_u1C3E.ᜁ(PdfNamedAction.b("쎏", num), new spr\u2017(PdfNamedAction.b("\ude8f\uf391煉\uf395ﲗ", num)));
			spr\u2077 spr_u = base.Dictionary.ᜈ(PdfNamedAction.b("\udb8fﮑ\uf093\ue595", num)) as spr\u2077;
			spr\u1736 spr_u2 = spr_u.ᜂ(0) as spr\u1736;
			spr\u1C3E spr_u1C3E2 = spr_u2.ᜅ() as spr\u1C3E;
			spr_u1C3E2.ᜁ(PdfNamedAction.b("톏", num), spr_u1C3E);
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x00095978 File Offset: 0x00094978
		internal override void Draw()
		{
			switch (0)
			{
			default:
			{
				PdfFontBase pdfFontBase;
				RectangleF bounds;
				for (;;)
				{
					base.Draw();
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0050;
						case 1:
							goto IL_0061;
						case 2:
							goto IL_00C6;
						case 3:
							if (pdfFontBase != null)
							{
								goto IL_00EA;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00C6;
							default:
								if (false)
								{
								}
								if (true)
								{
								}
								num = 2;
								continue;
							}
							break;
						case 4:
							if (base.Widget.ᜈ() != null)
							{
								num = 0;
								continue;
							}
							bounds = this.Bounds;
							bounds.Location = PointF.Empty;
							pdfFontBase = base.Font;
							num = 3;
							continue;
						}
						break;
						IL_00C6:
						pdfFontBase = PdfNewDocument.DefaultFont;
						num = 1;
					}
				}
				IL_0050:
				this.Page.Canvas.DrawTemplate(base.Appearance.Normal, base.Location);
				return;
				IL_0061:
				IL_00EA:
				sprἥ sprἥ = new sprἥ(bounds, base.BackBrush, base.ForeBrush, base.BorderPen, base.BorderStyle, base.BorderWidth, base.ShadowBrush, base.RotationAngle);
				PdfTemplate pdfTemplate = new PdfTemplate(bounds.Size);
				spr\u19CF.ᜁ(pdfTemplate.Graphics, sprἥ, this.Text, pdfFontBase, base.StringFormat);
				this.Page.Canvas.DrawTemplate(pdfTemplate, this.Bounds.Location, bounds.Size);
				return;
			}
			}
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x00095AF0 File Offset: 0x00094AF0
		internal override void Save()
		{
			for (;;)
			{
				base.Save();
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 3;
						continue;
					case 1:
						if (this.Form != null)
						{
							num = 6;
							continue;
						}
						return;
					case 2:
						this.DrawPressedAppearance(base.Widget.ᜀ().Pressed);
						num = 4;
						continue;
					case 3:
						if (true)
						{
						}
						if (base.Widget.ᜀ().ᜁ() == null)
						{
							num = 2;
							continue;
						}
						return;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C0;
						default:
							goto IL_007B;
						}
						break;
					case 5:
						goto IL_00C0;
					case 6:
						num = 5;
						continue;
					}
					break;
					IL_00C0:
					if (this.Form.NeedAppearances)
					{
						return;
					}
					num = 0;
				}
			}
			IL_007B:
			if (false)
			{
			}
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x00095BE4 File Offset: 0x00094BE4
		protected override void Initialize()
		{
			int num = 0;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			base.Initialize();
			base.Dictionary.ᜁ(PdfNamedAction.b("㡽푿", num), new spr\u2017(PdfNamedAction.b("㱽\uf47f\uec81", num)));
			base.BackColor = new PdfRGBColor(byte.MaxValue, 211, 211, 211);
			this.Flags |= FieldFlags.PushButton;
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x00095C8C File Offset: 0x00094C8C
		protected override void DrawAppearance(PdfTemplate template)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			base.DrawAppearance(template);
			sprἥ sprἥ = new sprἥ(new RectangleF(PointF.Empty, base.Size), base.BackBrush, base.ForeBrush, base.BorderPen, base.BorderStyle, base.BorderWidth, base.ShadowBrush, base.RotationAngle);
			spr\u19CF.ᜁ(template.Graphics, sprἥ, this.Text, base.GetFont(), base.StringFormat);
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00095D2C File Offset: 0x00094D2C
		protected void DrawPressedAppearance(PdfTemplate template)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			sprἥ sprἥ = new sprἥ(new RectangleF(PointF.Empty, base.Size), base.BackBrush, base.ForeBrush, base.BorderPen, base.BorderStyle, base.BorderWidth, base.ShadowBrush, base.RotationAngle);
			spr\u19CF.ᜀ(template.Graphics, sprἥ, this.Text, base.GetFont(), base.StringFormat);
		}

		// Token: 0x04000592 RID: 1426
		private string \u2593\u00AD\u00AF\u009D;

		// Token: 0x04000593 RID: 1427
		private byte[] \u25D9\u0092\u008F\u0094;

		// Token: 0x04000594 RID: 1428
		private string[] \u2609\u009F\u0097\u0093;

		// Token: 0x04000595 RID: 1429
		private string \u2609\u00A7\u00A4\u0095;

		// Token: 0x04000596 RID: 1430
		private float \u25D9\u008C\u0097\u008C;

		// Token: 0x04000597 RID: 1431
		private new string ᜀ = string.Empty;
	}
}
