using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Fields
{
	/// <summary>
	/// Represents check box field in the PDF form.
	/// </summary>
	// Token: 0x02000093 RID: 147
	public class PdfCheckBoxField : PdfCheckFieldBase
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="page">The page where the fields should be placed.</param>
		/// <param name="name">The name of the check box field.</param>
		// Token: 0x06000510 RID: 1296 RVA: 0x0009198C File Offset: 0x0009098C
		public PdfCheckBoxField(PdfPageBase page, string name)
			: base(page, name)
		{
		}

		/// <summary>
		/// Gets or sets a value indicating whether this  is checked.
		/// </summary>
		/// <value><c>true</c> if checked; otherwise, <c>false</c>.</value>
		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x000919A4 File Offset: 0x000909A4
		// (set) Token: 0x06000512 RID: 1298 RVA: 0x000919E8 File Offset: 0x000909E8
		public bool Checked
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
				int num = 5;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.ᜀ)
						{
							num2 = 2;
							continue;
						}
						base.Dictionary.ᜇ(PdfNamedAction.b("햂", num));
						num2 = 3;
						continue;
					case 2:
						goto IL_00E1;
					case 3:
						goto IL_0088;
					case 4:
						this.ᜀ = value;
						num2 = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						if (this.ᜀ == value)
						{
							return;
						}
						num2 = 4;
						break;
					}
				}
				IL_0088:
				return;
				IL_00E1:
				base.Dictionary.ᜀ(PdfNamedAction.b("햂", num), PdfNamedAction.b("\uda82\ue084\uf486", num));
			}
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00091AD8 File Offset: 0x00090AD8
		internal override void Save()
		{
			int num = 19;
			for (;;)
			{
				base.Save();
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (!this.Form.NeedAppearances)
						{
							num2 = 1;
							continue;
						}
						return;
					case 1:
						if (true)
						{
						}
						num2 = 6;
						continue;
					case 2:
						return;
					case 3:
						if (this.Form != null)
						{
							goto IL_0046;
						}
						return;
					case 4:
						goto IL_008F;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0046;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 6:
						if (!this.Checked)
						{
							num2 = 4;
							continue;
						}
						base.Widget.ᜀ(PdfNamedAction.b("좐\uf692\ue694", num));
						num2 = 2;
						continue;
					}
					break;
					IL_0046:
					num2 = 5;
				}
			}
			IL_008F:
			base.Widget.ᜀ(PdfNamedAction.b("\ude90\uf592\uf394", num));
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00091BE8 File Offset: 0x00090BE8
		internal override void Draw()
		{
			sprἥ sprἥ;
			PdfCheckFieldState pdfCheckFieldState;
			for (;;)
			{
				base.Draw();
				sprἥ = new sprἥ(this.Bounds, base.BackBrush, base.ForeBrush, base.BorderPen, base.BorderStyle, base.BorderWidth, base.ShadowBrush, base.RotationAngle);
				pdfCheckFieldState = PdfCheckFieldState.Checked;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							goto IL_008C;
						}
						break;
					case 1:
						if (!this.Checked)
						{
							num = 2;
							continue;
						}
						goto IL_00A6;
					case 2:
						pdfCheckFieldState = PdfCheckFieldState.Unchecked;
						num = 0;
						continue;
					}
					break;
				}
			}
			IL_008C:
			if (true)
			{
			}
			if (false)
			{
			}
			IL_00A6:
			spr\u19CF.ᜁ(this.Page.Canvas, sprἥ, base.StyleToString(base.Style), pdfCheckFieldState);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00091CBC File Offset: 0x00090CBC
		protected override void DrawAppearance()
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
			base.DrawAppearance();
			sprἥ sprἥ = new sprἥ(new RectangleF(PointF.Empty, base.Size), base.BackBrush, base.ForeBrush, base.BorderPen, base.BorderStyle, base.BorderWidth, base.ShadowBrush, base.RotationAngle);
			PdfTemplate pdfTemplate = base.Widget.ᜇ().Normal.On;
			spr\u19CF.ᜁ(pdfTemplate.Graphics, sprἥ, base.StyleToString(base.Style), PdfCheckFieldState.Checked);
			pdfTemplate = base.Widget.ᜇ().Normal.Off;
			spr\u19CF.ᜁ(pdfTemplate.Graphics, sprἥ, base.StyleToString(base.Style), PdfCheckFieldState.Unchecked);
			pdfTemplate = base.Widget.ᜇ().Pressed.On;
			spr\u19CF.ᜁ(pdfTemplate.Graphics, sprἥ, base.StyleToString(base.Style), PdfCheckFieldState.PressedChecked);
			pdfTemplate = base.Widget.ᜇ().Pressed.Off;
			spr\u19CF.ᜁ(pdfTemplate.Graphics, sprἥ, base.StyleToString(base.Style), PdfCheckFieldState.PressedUnchecked);
		}

		// Token: 0x0400055C RID: 1372
		private int \u2593\u0082\u0081\u00A4;

		// Token: 0x0400055D RID: 1373
		private string \u2593\u00AC\u0099\u007F;

		// Token: 0x0400055E RID: 1374
		private new bool ᜀ;
	}
}
