using System;
using Org.BouncyCastle.Utilities.Date;

namespace Org.BouncyCastle.Bcpg.Sig
{
	// Token: 0x02000215 RID: 533
	public class SignatureCreationTime : SignatureSubpacket
	{
		// Token: 0x06000D33 RID: 3379 RVA: 0x000339A0 File Offset: 0x000329A0
		protected static byte[] TimeToBytes(DateTime time)
		{
			long num = DateTimeUtilities.DateTimeToUnixMs(time) / 1000L;
			return new byte[]
			{
				(byte)(num >> 24),
				(byte)(num >> 16),
				(byte)(num >> 8),
				(byte)num
			};
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x000339E0 File Offset: 0x000329E0
		public SignatureCreationTime(bool critical, bool isLongLength, byte[] data)
			: base(SignatureSubpacketTag.CreationTime, critical, isLongLength, data)
		{
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x000339F8 File Offset: 0x000329F8
		public SignatureCreationTime(bool critical, DateTime date)
			: base(SignatureSubpacketTag.CreationTime, critical, false, SignatureCreationTime.TimeToBytes(date))
		{
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x00033A14 File Offset: 0x00032A14
		public DateTime GetTime()
		{
			long num = (long)((ulong)(((int)this.data[0] << 24) | ((int)this.data[1] << 16) | ((int)this.data[2] << 8) | (int)this.data[3]));
			return DateTimeUtilities.UnixMsToDateTime(num * 1000L);
		}
	}
}
