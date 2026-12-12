using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Annotations.Appearance;
using Spire.Pdf.Graphics;
using Spire.Pdf.Security;

namespace Spire.Pdf.Fields
{
	/// <summary>
	/// Represents signature field in the PDF Form.
	/// </summary>
	// Token: 0x020000A8 RID: 168
	public class PdfSignatureField : PdfSignatureAppearanceField
	{
		// Token: 0x060005DF RID: 1503 RVA: 0x00096A94 File Offset: 0x00095A94
		public PdfSignatureField(PdfPageBase page, string name)
			: base(page, name)
		{
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00096AAC File Offset: 0x00095AAC
		internal PdfSignatureField()
		{
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x00096AC0 File Offset: 0x00095AC0
		public new PdfAppearance Appearance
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
				return base.Widget.ᜀ();
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x00096B08 File Offset: 0x00095B08
		// (set) Token: 0x060005E3 RID: 1507 RVA: 0x00096B4C File Offset: 0x00095B4C
		public PdfSignature Signature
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
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜀ = value;
			}
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00096B90 File Offset: 0x00095B90
		protected override void Initialize()
		{
			int num = 12;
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
			base.Dictionary.ᜁ(PdfNamedAction.b("첉\ud88b", num), new spr\u2017(PdfNamedAction.b("\ud989\ue58b\ue98d", num)));
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00096C08 File Offset: 0x00095C08
		internal override void Save()
		{
			int num = 10;
			for (;;)
			{
				base.Save();
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_0061:
					if (true)
					{
					}
					spr\u243E spr_u243E = new spr\u243E(((PdfNewPage)this.Page).Document, this.ᜀ, this.ᜀ.Certificate);
					base.Dictionary.ᜀ(PdfNamedAction.b("\ude87", num), new spr\u1736(spr_u243E));
					num2 = 1;
					break;
				}
				default:
					if (false)
					{
					}
					num2 = 0;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.ᜀ != null)
						{
							num2 = 2;
							continue;
						}
						return;
					case 1:
						return;
					case 2:
						goto IL_0061;
					}
					break;
				}
			}
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x00096CD4 File Offset: 0x00095CD4
		internal override void Draw()
		{
			for (;;)
			{
				base.Draw();
				if (true)
				{
				}
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0065:
					this.Page.Canvas.DrawTemplate(this.Appearance.Normal, base.Location);
					num = 1;
					break;
				default:
					if (false)
					{
					}
					num = 2;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0065;
					case 1:
						return;
					case 2:
						if (base.Widget.ᜈ() != null)
						{
							num = 0;
							continue;
						}
						return;
					}
					break;
				}
			}
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x00096D78 File Offset: 0x00095D78
		protected override void DrawAppearance(PdfTemplate template)
		{
			for (;;)
			{
				base.DrawAppearance(template);
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜀ.DrawFieldAppearance)
						{
							num = 1;
							continue;
						}
						return;
					case 1:
					{
						sprἥ sprἥ = new sprἥ(new RectangleF(PointF.Empty, base.Size), base.BackBrush, null, base.BorderPen, base.BorderStyle, base.BorderWidth, base.ShadowBrush, base.RotationAngle);
						spr\u19CF.ᜁ(template.Graphics, sprἥ);
						num = 3;
						continue;
					}
					case 2:
						if (true)
						{
						}
						if (this.ᜀ != null)
						{
							num = 4;
							continue;
						}
						return;
					case 3:
						return;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					break;
				}
			}
		}

		// Token: 0x040005D5 RID: 1493
		private string \u2593\u0096\u00A1\u0086;

		// Token: 0x040005D6 RID: 1494
		private new PdfSignature ᜀ;
	}
}
