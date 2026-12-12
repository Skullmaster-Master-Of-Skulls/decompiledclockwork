using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x020004B0 RID: 1200
	public class UseSrtpData
	{
		// Token: 0x060020AB RID: 8363 RVA: 0x000AB464 File Offset: 0x000AA464
		public UseSrtpData(int[] protectionProfiles, byte[] mki)
		{
			if (protectionProfiles == null || protectionProfiles.Length < 1 || protectionProfiles.Length >= 32768)
			{
				throw new ArgumentException("must have length from 1 to (2^15 - 1)", "protectionProfiles");
			}
			if (mki == null)
			{
				mki = TlsUtilities.EmptyBytes;
			}
			else if (mki.Length > 255)
			{
				throw new ArgumentException("cannot be longer than 255 bytes", "mki");
			}
			this.mProtectionProfiles = protectionProfiles;
			this.mMki = mki;
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x060020AC RID: 8364 RVA: 0x000AB4D0 File Offset: 0x000AA4D0
		public virtual int[] ProtectionProfiles
		{
			get
			{
				return this.mProtectionProfiles;
			}
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x060020AD RID: 8365 RVA: 0x000AB4E4 File Offset: 0x000AA4E4
		public virtual byte[] Mki
		{
			get
			{
				return this.mMki;
			}
		}

		// Token: 0x0400148C RID: 5260
		protected readonly int[] mProtectionProfiles;

		// Token: 0x0400148D RID: 5261
		protected readonly byte[] mMki;
	}
}
