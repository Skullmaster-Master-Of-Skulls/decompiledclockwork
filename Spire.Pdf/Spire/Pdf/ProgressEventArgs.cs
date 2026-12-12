using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf
{
	/// <summary>
	/// Shows the saving progress.
	/// </summary>
	// Token: 0x02000DF5 RID: 3573
	public class ProgressEventArgs
	{
		// Token: 0x06006A0C RID: 27148 RVA: 0x0055F6F8 File Offset: 0x0055E6F8
		internal ProgressEventArgs(int A_0, int A_1)
		{
			int num = 11;
			base..ctor();
			if (A_1 <= 0)
			{
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("ﶈ\ue48a歷\uee8e\ufd90", num), PdfNamedAction.b("\udd88\ue48a歷\uee8e\ufd90뎒ﲔ\ue496릘\uf79a\uf89c\uec9e튠莢톤쾦첨얪趬삮쎰鎲킴욶첸\udaba톼龾뗀곂\ue5c4뷆곈맊ꋌ\ue1ce", num));
			}
			if (A_0 < 0)
			{
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uea88ﺊﾌﶎ\uf490ﶒ\ue194", num), PdfNamedAction.b("쪈ﺊﾌﶎ\uf490ﶒ\ue194랖滛漢\uf39c뾞쾠첢톤螦쮨캪趬쎮풰삲운鞶춸펺\ud8bc톾\ue1c0맂ꃄ뗆ꛈ\ue5ca", num));
			}
			this.ᜁ = A_0;
			this.ᜀ = A_1;
		}

		// Token: 0x06006A0D RID: 27149 RVA: 0x0055F774 File Offset: 0x0055E774
		private ProgressEventArgs()
		{
		}

		/// <summary>
		/// Gets the total number of the elements (pages) that need to be saved.
		/// </summary>     
		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06006A0E RID: 27150 RVA: 0x0055F788 File Offset: 0x0055E788
		public int Total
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
		/// Gets the current element (page) index that just was saved.
		/// </summary>
		/// <remarks>The index value increases constantly from 0 to Total.</remarks>
		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06006A0F RID: 27151 RVA: 0x0055F7CC File Offset: 0x0055E7CC
		public int Current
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
		/// Gets the progress.
		/// </summary>
		/// <remarks>Progress constantly increases from 0.0 to 1.0.
		/// 1.0 value means that entire document has been saved.</remarks>
		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06006A10 RID: 27152 RVA: 0x0055F810 File Offset: 0x0055E810
		public float Progress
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
				return (float)this.Current / (float)this.Total;
			}
		}

		// Token: 0x04005444 RID: 21572
		private string \u2460\u00A6\u007F\u0098;

		// Token: 0x04005445 RID: 21573
		private int ᜀ;

		// Token: 0x04005446 RID: 21574
		private string \u2460\u0096\u00A9\u008F;

		// Token: 0x04005447 RID: 21575
		private string[] \u2593\u00A7\u009F\u0085;

		// Token: 0x04005448 RID: 21576
		private int ᜁ;
	}
}
