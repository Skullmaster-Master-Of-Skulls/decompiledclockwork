using System;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents an element that could be drawn and/or filled.
	/// </summary>
	// Token: 0x02000ED9 RID: 3801
	public abstract class PdfFillElement : PdfDrawWidget
	{
		// Token: 0x06006EF7 RID: 28407 RVA: 0x005A2800 File Offset: 0x005A1800
		protected PdfFillElement()
		{
		}

		// Token: 0x06006EF8 RID: 28408 RVA: 0x005A2814 File Offset: 0x005A1814
		protected PdfFillElement(PdfPen pen)
			: base(pen)
		{
		}

		// Token: 0x06006EF9 RID: 28409 RVA: 0x005A2828 File Offset: 0x005A1828
		protected PdfFillElement(PdfBrush brush)
			: this()
		{
			this.ᜀ = brush;
		}

		// Token: 0x06006EFA RID: 28410 RVA: 0x005A2844 File Offset: 0x005A1844
		protected PdfFillElement(PdfPen pen, PdfBrush brush)
			: this(pen)
		{
			this.ᜀ = brush;
		}

		/// <summary>
		/// Gets or sets the brush.
		/// </summary>
		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x06006EFB RID: 28411 RVA: 0x005A2860 File Offset: 0x005A1860
		// (set) Token: 0x06006EFC RID: 28412 RVA: 0x005A28A4 File Offset: 0x005A18A4
		public PdfBrush Brush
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
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ = value;
			}
		}

		// Token: 0x06006EFD RID: 28413 RVA: 0x005A28E8 File Offset: 0x005A18E8
		protected override PdfPen GetPen()
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_005F;
				case 1:
					if (base.Pen != null)
					{
						if (true)
						{
						}
						num = 2;
						continue;
					}
					goto IL_0081;
				case 2:
					goto IL_003C;
				}
				if (this.ᜀ == null)
				{
					num = 0;
					continue;
				}
				goto IL_003C;
				IL_005F:
				num = 1;
				continue;
				IL_003C:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005F;
				default:
					goto IL_0052;
				}
			}
			IL_0052:
			if (false)
			{
			}
			return base.Pen;
			IL_0081:
			return PdfPens.Black;
		}

		// Token: 0x04005CF4 RID: 23796
		private long \u2609\u0088\u0097\u00A8;

		// Token: 0x04005CF5 RID: 23797
		private int[] \u25D8\u0089\u00A7\u00AF;

		// Token: 0x04005CF6 RID: 23798
		private float[] \u25D9\u0097\u00B0\u009D;

		// Token: 0x04005CF7 RID: 23799
		private long \u25D8\u008C\u0085\u008E;

		// Token: 0x04005CF8 RID: 23800
		private int[] \u25D8\u0082\u0080\u0083;

		// Token: 0x04005CF9 RID: 23801
		private new PdfBrush ᜀ;
	}
}
