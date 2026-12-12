using System;

namespace Org.BouncyCastle.Bcpg.Sig
{
	// Token: 0x0200020F RID: 527
	public class PrimaryUserId : SignatureSubpacket
	{
		// Token: 0x06000D20 RID: 3360 RVA: 0x00033738 File Offset: 0x00032738
		private static byte[] BooleanToByteArray(bool val)
		{
			byte[] array = new byte[1];
			if (val)
			{
				array[0] = 1;
				return array;
			}
			return array;
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x00033758 File Offset: 0x00032758
		public PrimaryUserId(bool critical, bool isLongLength, byte[] data)
			: base(SignatureSubpacketTag.PrimaryUserId, critical, isLongLength, data)
		{
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x00033770 File Offset: 0x00032770
		public PrimaryUserId(bool critical, bool isPrimaryUserId)
			: base(SignatureSubpacketTag.PrimaryUserId, critical, false, PrimaryUserId.BooleanToByteArray(isPrimaryUserId))
		{
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x00033790 File Offset: 0x00032790
		public bool IsPrimaryUserId()
		{
			return this.data[0] != 0;
		}
	}
}
