using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000447 RID: 1095
	internal class DtlsEpoch
	{
		// Token: 0x06001D50 RID: 7504 RVA: 0x0009B2B4 File Offset: 0x0009A2B4
		internal DtlsEpoch(int epoch, TlsCipher cipher)
		{
			if (epoch < 0)
			{
				throw new ArgumentException("must be >= 0", "epoch");
			}
			if (cipher == null)
			{
				throw new ArgumentNullException("cipher");
			}
			this.mEpoch = epoch;
			this.mCipher = cipher;
		}

		// Token: 0x06001D51 RID: 7505 RVA: 0x0009B30C File Offset: 0x0009A30C
		internal long AllocateSequenceNumber()
		{
			long num;
			this.mSequenceNumber = (num = this.mSequenceNumber) + 1L;
			return num;
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06001D52 RID: 7506 RVA: 0x0009B32C File Offset: 0x0009A32C
		internal TlsCipher Cipher
		{
			get
			{
				return this.mCipher;
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06001D53 RID: 7507 RVA: 0x0009B340 File Offset: 0x0009A340
		internal int Epoch
		{
			get
			{
				return this.mEpoch;
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06001D54 RID: 7508 RVA: 0x0009B354 File Offset: 0x0009A354
		internal DtlsReplayWindow ReplayWindow
		{
			get
			{
				return this.mReplayWindow;
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06001D55 RID: 7509 RVA: 0x0009B368 File Offset: 0x0009A368
		internal long SequenceNumber
		{
			get
			{
				return this.mSequenceNumber;
			}
		}

		// Token: 0x04001287 RID: 4743
		private readonly DtlsReplayWindow mReplayWindow = new DtlsReplayWindow();

		// Token: 0x04001288 RID: 4744
		private readonly int mEpoch;

		// Token: 0x04001289 RID: 4745
		private readonly TlsCipher mCipher;

		// Token: 0x0400128A RID: 4746
		private long mSequenceNumber = 0L;
	}
}
