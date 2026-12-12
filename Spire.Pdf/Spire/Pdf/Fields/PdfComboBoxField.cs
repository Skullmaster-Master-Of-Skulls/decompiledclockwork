using System;
using System.Drawing;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Fields
{
	/// <summary>
	/// Represents combo box field in the PDF Form.
	/// </summary>
	// Token: 0x0200009F RID: 159
	public class PdfComboBoxField : PdfListField, IPdfComboBoxField
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="page">Page the field to be placed on.</param>
		/// <param name="name">The name of the field.</param>
		// Token: 0x060005CF RID: 1487 RVA: 0x00096230 File Offset: 0x00095230
		public PdfComboBoxField(PdfPageBase page, string name)
			: base(page, name)
		{
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00096248 File Offset: 0x00095248
		internal PdfComboBoxField()
		{
		}

		/// <summary>
		/// Gets or sets a value indicating whether this  is editable.
		/// </summary>
		/// <value><c>true</c> if editable; otherwise, <c>false</c>.</value>
		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x0009625C File Offset: 0x0009525C
		// (set) Token: 0x060005D2 RID: 1490 RVA: 0x000962A0 File Offset: 0x000952A0
		public bool Editable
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
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_0038;
					case 2:
						goto IL_00B9;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0038;
						default:
							if (false)
							{
							}
							if (this.ᜀ)
							{
								num = 2;
								continue;
							}
							this.Flags &= FieldFlags.Edit;
							num = 4;
							continue;
						}
						break;
					case 4:
						goto IL_005C;
					}
					if (this.ᜀ != value)
					{
						num = 1;
						continue;
					}
					break;
					IL_0038:
					if (true)
					{
					}
					this.ᜀ = value;
					num = 3;
				}
				IL_005C:
				return;
				IL_00B9:
				this.Flags |= FieldFlags.Edit;
			}
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00096368 File Offset: 0x00095368
		internal override void Draw()
		{
			switch (0)
			{
			default:
			{
				RectangleF bounds;
				PdfFontBase pdfFontBase;
				string text;
				sprἥ sprἥ;
				PdfTemplate pdfTemplate;
				for (;;)
				{
					base.Draw();
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (base.SelectedIndex != -1)
							{
								num = 4;
								continue;
							}
							goto IL_018E;
						case 1:
							goto IL_012B;
						case 2:
							goto IL_005F;
						case 3:
							if (base.Widget.ᜈ() != null)
							{
								num = 2;
								continue;
							}
							bounds = this.Bounds;
							bounds.Location = PointF.Empty;
							pdfFontBase = base.Font;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_011F;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								num = 5;
								continue;
							}
							break;
						case 4:
							text = base.SelectedItem.Text;
							goto IL_011F;
						case 5:
							if (pdfFontBase == null)
							{
								num = 6;
								continue;
							}
							goto IL_0064;
						case 6:
							pdfFontBase = PdfNewDocument.DefaultFont;
							num = 7;
							continue;
						case 7:
							goto IL_0064;
						}
						break;
						IL_0064:
						sprἥ = new sprἥ(bounds, base.BackBrush, base.ForeBrush, base.BorderPen, base.BorderStyle, base.BorderWidth, base.ShadowBrush, base.RotationAngle);
						pdfTemplate = new PdfTemplate(bounds.Size);
						text = string.Empty;
						num = 0;
						continue;
						IL_011F:
						num = 1;
					}
				}
				IL_005F:
				this.Page.Canvas.DrawTemplate(base.Appearance.Normal, base.Location);
				return;
				IL_012B:
				IL_018E:
				spr\u19CF.ᜂ(pdfTemplate.Graphics, sprἥ);
				pdfTemplate.Graphics.DrawString(text, pdfFontBase, base.ForeBrush, bounds, base.StringFormat);
				this.Page.Canvas.DrawTemplate(pdfTemplate, this.Bounds.Location, bounds.Size);
				return;
			}
			}
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00096554 File Offset: 0x00095554
		protected override void Initialize()
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			base.Initialize();
			this.Flags |= FieldFlags.Combo;
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x000965A8 File Offset: 0x000955A8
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
			spr\u19CF.ᜂ(template.Graphics, sprἥ);
		}

		// Token: 0x0400059B RID: 1435
		private float \u25D8ª\u0080\u00A0;

		// Token: 0x0400059C RID: 1436
		private byte[] \u25D9\u007F\u0090\u00A9;

		// Token: 0x0400059D RID: 1437
		private new bool ᜀ;
	}
}
