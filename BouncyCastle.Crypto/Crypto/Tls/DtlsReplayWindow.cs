using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000450 RID: 1104
	internal class DtlsReplayWindow
	{
		// Token: 0x06001D8F RID: 7567 RVA: 0x0009C758 File Offset: 0x0009B758
		internal bool ShouldDiscard(long seq)
		{
			if ((seq & 281474976710655L) != seq)
			{
				return true;
			}
			if (seq <= this.mLatestConfirmedSeq)
			{
				long num = this.mLatestConfirmedSeq - seq;
				if (num >= 64L)
				{
					return true;
				}
				if ((this.mBitmap & (1L << (int)num)) != 0L)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001D90 RID: 7568 RVA: 0x0009C7A8 File Offset: 0x0009B7A8
		internal void ReportAuthenticated(long seq)
		{
			if ((seq & 281474976710655L) != seq)
			{
				throw new ArgumentException("out of range", "seq");
			}
			if (seq <= this.mLatestConfirmedSeq)
			{
				long num = this.mLatestConfirmedSeq - seq;
				if (num < 64L)
				{
					this.mBitmap |= 1L << (int)num;
					return;
				}
			}
			else
			{
				long num2 = seq - this.mLatestConfirmedSeq;
				if (num2 >= 64L)
				{
					this.mBitmap = 1L;
				}
				else
				{
					this.mBitmap <<= (int)num2;
					this.mBitmap |= 1L;
				}
				this.mLatestConfirmedSeq = seq;
			}
		}

		// Token: 0x06001D91 RID: 7569 RVA: 0x0009C844 File Offset: 0x0009B844
		internal void Reset()
		{
			this.mLatestConfirmedSeq = -1L;
			this.mBitmap = 0L;
		}

		// Token: 0x040012B2 RID: 4786
		private const long VALID_SEQ_MASK = 281474976710655L;

		// Token: 0x040012B3 RID: 4787
		private const long WINDOW_SIZE = 64L;

		// Token: 0x040012B4 RID: 4788
		private long mLatestConfirmedSeq = -1L;

		// Token: 0x040012B5 RID: 4789
		private long mBitmap = 0L;
	}
}
