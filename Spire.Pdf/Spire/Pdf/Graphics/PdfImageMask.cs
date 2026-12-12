using System;
using System.Drawing.Imaging;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents the image mask object for bitmaps.
	/// </summary>
	// Token: 0x02000EDD RID: 3805
	public class PdfImageMask : PdfMask
	{
		/// <summary>
		/// Gets the image mask.
		/// </summary>
		/// <value>The image mask.</value>
		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x06006F2B RID: 28459 RVA: 0x005A3D08 File Offset: 0x005A2D08
		public PdfBitmap Mask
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
		}

		/// <summary>
		/// Gets the mask type.
		/// </summary>
		/// <value><c>true</c> if soft mask; otherwise, hard mask <c>false</c>.</value>
		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x06006F2C RID: 28460 RVA: 0x005A3D4C File Offset: 0x005A2D4C
		public bool SoftMask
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
		}

		/// <summary>
		/// Creates new PdfImageMask object.
		/// </summary>
		/// <param name="imageMask">The image mask.</param>
		// Token: 0x06006F2D RID: 28461 RVA: 0x005A3D90 File Offset: 0x005A2D90
		public PdfImageMask(PdfBitmap imageMask)
		{
			int num = 17;
			base..ctor();
			if (imageMask == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue68eﲐ\uf292\uf294\uf296풘漢\uee9c\uf49e", num));
			}
			PixelFormat pixelFormat = imageMask.InternalImage.PixelFormat;
			if (pixelFormat == PixelFormat.Format8bppIndexed)
			{
				this.ᜁ = true;
			}
			else
			{
				if (pixelFormat != PixelFormat.Format1bppIndexed)
				{
					throw new ArgumentException(PdfNamedAction.b("\ue68eﲐ\uf292\uf294\uf296풘漢\uee9c\uf49e", num), PdfNamedAction.b("욎ﲐ\uf292\uf294\uf296릘\uf69aﲜ\uec9e쪠莢횤쾦욨\udeaa솬쮮醰톲킴鞶\udeb8즺\udcbc욾\ue1c0냂ꛄꛆꗈ껊\uedccꃎꏐ\uf3d2럔믖룘룚뛜\uffde胠跢臤쟦黨菪蓬鯮铰\uddf2", num));
				}
				this.ᜁ = false;
			}
			this.ᜀ = imageMask;
		}

		// Token: 0x04005D04 RID: 23812
		private PdfBitmap ᜀ;

		// Token: 0x04005D05 RID: 23813
		private string[] \u25D8\u009A\u008C\u0091;

		// Token: 0x04005D06 RID: 23814
		private int[] \u25D8\u009F\u009A\u0086;

		// Token: 0x04005D07 RID: 23815
		private float[] \u2593\u0086\u00A7\u0085;

		// Token: 0x04005D08 RID: 23816
		private long \u2460\u00A4\u0086\u00AC;

		// Token: 0x04005D09 RID: 23817
		private bool ᜁ;
	}
}
