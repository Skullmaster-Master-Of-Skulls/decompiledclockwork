using System;

namespace Org.BouncyCastle.Bcpg.Sig
{
	// Token: 0x02000210 RID: 528
	public class Revocable : SignatureSubpacket
	{
		// Token: 0x06000D24 RID: 3364 RVA: 0x000337AC File Offset: 0x000327AC
		private static byte[] BooleanToByteArray(bool value)
		{
			byte[] array = new byte[1];
			if (value)
			{
				array[0] = 1;
				return array;
			}
			return array;
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x000337CC File Offset: 0x000327CC
		public Revocable(bool critical, bool isLongLength, byte[] data)
			: base(SignatureSubpacketTag.Revocable, critical, isLongLength, data)
		{
		}

		// Token: 0x06000D26 RID: 3366 RVA: 0x000337E4 File Offset: 0x000327E4
		public Revocable(bool critical, bool isRevocable)
			: base(SignatureSubpacketTag.Revocable, critical, false, Revocable.BooleanToByteArray(isRevocable))
		{
		}

		// Token: 0x06000D27 RID: 3367 RVA: 0x00033800 File Offset: 0x00032800
		public bool IsRevocable()
		{
			return this.data[0] != 0;
		}
	}
}
