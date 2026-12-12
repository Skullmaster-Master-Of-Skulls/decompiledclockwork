using System;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Describes a graphics element which can be drawn by a pen.
	/// </summary>
	// Token: 0x02000ED8 RID: 3800
	public abstract class PdfDrawWidget : PdfShapeWidget
	{
		// Token: 0x06006EF2 RID: 28402 RVA: 0x005A26F4 File Offset: 0x005A16F4
		protected PdfDrawWidget()
		{
		}

		// Token: 0x06006EF3 RID: 28403 RVA: 0x005A2708 File Offset: 0x005A1708
		protected PdfDrawWidget(PdfPen pen)
			: this()
		{
			this.ᜀ = pen;
		}

		/// <summary>
		/// Gets or sets a pen that will be used to draw the element.
		/// </summary>
		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x06006EF4 RID: 28404 RVA: 0x005A2724 File Offset: 0x005A1724
		// (set) Token: 0x06006EF5 RID: 28405 RVA: 0x005A2768 File Offset: 0x005A1768
		public PdfPen Pen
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

		// Token: 0x06006EF6 RID: 28406 RVA: 0x005A27AC File Offset: 0x005A17AC
		protected virtual PdfPen GetPen()
		{
			if (this.ᜀ != null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					return this.ᜀ;
				}
			}
			return PdfPens.Black;
		}

		// Token: 0x04005CED RID: 23789
		private bool \u2609\u00A3\u008A\u0097;

		// Token: 0x04005CEE RID: 23790
		private float[] \u25D9\u008F\u009B\u00AC;

		// Token: 0x04005CEF RID: 23791
		private long \u2609\u00A8\u0091\u0093;

		// Token: 0x04005CF0 RID: 23792
		private byte \u25D9\u0086\u00AD\u00A0;

		// Token: 0x04005CF1 RID: 23793
		private float[] \u2593\u0081\u0083\u00AF;

		// Token: 0x04005CF2 RID: 23794
		private float \u2593\u0085\u00A6\u00A2;

		// Token: 0x04005CF3 RID: 23795
		private new PdfPen ᜀ;
	}
}
