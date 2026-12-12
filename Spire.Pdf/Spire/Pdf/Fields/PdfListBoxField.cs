using System;
using System.Drawing;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Fields
{
	/// <summary>
	/// Represents list box field of the PDF form.
	/// </summary>
	// Token: 0x020000AA RID: 170
	public class PdfListBoxField : PdfListField
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="page">Page the field to be placed on.</param>
		/// <param name="name">The name of the field.</param>
		// Token: 0x060005F0 RID: 1520 RVA: 0x00097350 File Offset: 0x00096350
		public PdfListBoxField(PdfPageBase page, string name)
			: base(page, name)
		{
		}

		/// <summary>
		/// Gets or sets a value indicating whether the field is multiselectable.
		/// </summary>
		/// <value><c>true</c> if multiselectable; otherwise, <c>false</c>.</value>
		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060005F1 RID: 1521 RVA: 0x00097368 File Offset: 0x00096368
		// (set) Token: 0x060005F2 RID: 1522 RVA: 0x000973AC File Offset: 0x000963AC
		public bool MultiSelect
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
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜀ)
						{
							num = 2;
							continue;
						}
						this.Flags -= 2097152;
						num = 3;
						continue;
					case 1:
						if (true)
						{
						}
						this.ᜀ = value;
						num = 0;
						continue;
					case 2:
						goto IL_0090;
					case 3:
						goto IL_0059;
					}
					if (this.ᜀ == value)
					{
						break;
					}
					num = 1;
				}
				IL_0059:
				goto IL_0092;
				IL_0090:
				this.Flags |= FieldFlags.MultiSelect;
				return;
				IL_0092:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0059;
				}
				if (false)
				{
				}
			}
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00097474 File Offset: 0x00096474
		internal override void Draw()
		{
			switch (0)
			{
			default:
			{
				RectangleF bounds;
				PdfFontBase pdfFontBase;
				for (;;)
				{
					base.Draw();
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (base.Widget.ᜈ() != null)
							{
								num = 4;
								continue;
							}
							bounds = this.Bounds;
							bounds.Location = PointF.Empty;
							pdfFontBase = base.Font;
							goto IL_0099;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0099;
							default:
								goto IL_0077;
							}
							break;
						case 2:
							if (pdfFontBase == null)
							{
								if (true)
								{
								}
								num = 3;
								continue;
							}
							goto IL_00EA;
						case 3:
							pdfFontBase = PdfNewDocument.DefaultFont;
							num = 1;
							continue;
						case 4:
							goto IL_0050;
						}
						break;
						IL_0099:
						num = 2;
					}
				}
				IL_0050:
				this.Page.Canvas.DrawTemplate(base.Appearance.Normal, base.Location);
				return;
				IL_0077:
				if (false)
				{
				}
				IL_00EA:
				sprἥ sprἥ = new sprἥ(bounds, base.BackBrush, base.ForeBrush, base.BorderPen, base.BorderStyle, base.BorderWidth, base.ShadowBrush, base.RotationAngle);
				PdfTemplate pdfTemplate = new PdfTemplate(bounds.Size);
				spr\u19CF.ᜀ(pdfTemplate.Graphics, sprἥ, base.Items, new int[] { base.SelectedIndex }, pdfFontBase, base.StringFormat);
				this.Page.Canvas.DrawTemplate(pdfTemplate, this.Bounds.Location, bounds.Size);
				return;
			}
			}
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x00097600 File Offset: 0x00096600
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
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x00097644 File Offset: 0x00096644
		protected override void DrawAppearance(PdfTemplate template)
		{
			sprἥ sprἥ;
			PdfFontBase pdfFontBase;
			for (;;)
			{
				base.DrawAppearance(template);
				sprἥ = new sprἥ(new RectangleF(PointF.Empty, base.Size), base.BackBrush, base.ForeBrush, base.BorderPen, base.BorderStyle, base.BorderWidth, base.ShadowBrush, base.RotationAngle);
				pdfFontBase = base.Font;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						pdfFontBase = new PdfFont(PdfFontFamily.TimesRoman, 12f);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 1:
						if (pdfFontBase == null)
						{
							num = 0;
							continue;
						}
						goto IL_00BE;
					case 2:
						goto IL_00BC;
					}
					break;
				}
			}
			IL_00BC:
			IL_00BE:
			spr\u19CF.ᜀ(template.Graphics, sprἥ, base.Items, new int[] { base.SelectedIndex }, pdfFontBase, base.StringFormat);
		}

		// Token: 0x040005DE RID: 1502
		private string \u2460\u0084\u0089\u00AE;

		// Token: 0x040005DF RID: 1503
		private long[] \u2460\u00A1\u009F\u0092;

		// Token: 0x040005E0 RID: 1504
		private new bool ᜀ;
	}
}
