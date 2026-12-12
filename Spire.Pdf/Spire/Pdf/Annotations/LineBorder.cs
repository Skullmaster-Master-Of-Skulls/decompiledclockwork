using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Fields;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the border style of the Line annotation.
	/// </summary>
	// Token: 0x020000B1 RID: 177
	public class LineBorder : sprℓ
	{
		/// <summary>
		/// Gets or sets the width.
		/// </summary>
		/// <value>The line border width.</value>
		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x0009B31C File Offset: 0x0009A31C
		// (set) Token: 0x06000652 RID: 1618 RVA: 0x0009B360 File Offset: 0x0009A360
		public int BorderWidth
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
				int num = 9;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ = value;
				this.ᜃ.ᜀ(PdfNamedAction.b("킆", num), this.ᜀ);
			}
		}

		/// <summary>
		/// Gets or sets the border style.
		/// </summary>
		/// <value>The line border style.</value>
		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x0009B3CC File Offset: 0x0009A3CC
		// (set) Token: 0x06000654 RID: 1620 RVA: 0x0009B410 File Offset: 0x0009A410
		public PdfBorderStyle BorderStyle
		{
			get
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
				return this.ᜂ;
			}
			set
			{
				int num = 10;
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜂ = value;
				this.ᜃ.ᜀ(PdfNamedAction.b("\udb87", num), this.ᜀ(this.ᜂ));
			}
		}

		/// <summary>
		/// Gets or sets the Line Dash
		/// </summary>
		/// <value>The line border dash array.</value>
		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x0009B480 File Offset: 0x0009A480
		// (set) Token: 0x06000656 RID: 1622 RVA: 0x0009B4C4 File Offset: 0x0009A4C4
		public int DashArray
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
				return this.ᜁ;
			}
			set
			{
				int num = 12;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜁ = value;
				spr\u2077 spr_u = new spr\u2077();
				spr_u.ᜀ(0, new spr\u22BC(this.ᜁ));
				spr_u.ᜀ(1, new spr\u22BC(this.ᜁ));
				this.ᜃ.ᜁ(PdfNamedAction.b("캉", num), spr_u);
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06000657 RID: 1623 RVA: 0x0009B554 File Offset: 0x0009A554
		public LineBorder()
		{
			int num = 14;
			this.ᜃ = new spr\u1C3E();
			base..ctor();
			this.ᜃ.ᜁ(PdfNamedAction.b("\ud88b\uf78d\ue08f\uf791", num), new spr\u2017(PdfNamedAction.b("캋\ue18d\ue28f\uf691\uf193\ue495", num)));
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x0009B5A8 File Offset: 0x0009A5A8
		private string ᜀ(PdfBorderStyle A_0)
		{
			int num = 4;
			switch (A_0)
			{
			case PdfBorderStyle.Dashed:
				if (true)
				{
				}
				return PdfNamedAction.b("욁", num);
			case PdfBorderStyle.Beveled:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0091;
				default:
					if (false)
					{
					}
					return PdfNamedAction.b("삁", num);
				}
				break;
			case PdfBorderStyle.Inset:
				return PdfNamedAction.b("쮁", num);
			case PdfBorderStyle.Underline:
				goto IL_0091;
			}
			return PdfNamedAction.b("톁", num);
			IL_0091:
			return PdfNamedAction.b("힁", num);
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x0009B654 File Offset: 0x0009A654
		spr\u23E2 sprℓ.Element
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
				return this.ᜃ;
			}
		}

		// Token: 0x0400060A RID: 1546
		private int ᜀ;

		// Token: 0x0400060B RID: 1547
		private byte[] \u25D8\u0090\u007F\u0086;

		// Token: 0x0400060C RID: 1548
		private int ᜁ;

		// Token: 0x0400060D RID: 1549
		private int \u25D8\u00AB\u0088\u00A6;

		// Token: 0x0400060E RID: 1550
		private PdfBorderStyle ᜂ;

		// Token: 0x0400060F RID: 1551
		private spr\u1C3E ᜃ;
	}
}
