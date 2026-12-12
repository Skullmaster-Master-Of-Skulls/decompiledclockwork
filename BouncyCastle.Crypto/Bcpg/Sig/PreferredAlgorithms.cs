using System;

namespace Org.BouncyCastle.Bcpg.Sig
{
	// Token: 0x0200020E RID: 526
	public class PreferredAlgorithms : SignatureSubpacket
	{
		// Token: 0x06000D1C RID: 3356 RVA: 0x0003369C File Offset: 0x0003269C
		private static byte[] IntToByteArray(int[] v)
		{
			byte[] array = new byte[v.Length];
			for (int num = 0; num != v.Length; num++)
			{
				array[num] = (byte)v[num];
			}
			return array;
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x000336C8 File Offset: 0x000326C8
		public PreferredAlgorithms(SignatureSubpacketTag type, bool critical, bool isLongLength, byte[] data)
			: base(type, critical, isLongLength, data)
		{
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x000336E0 File Offset: 0x000326E0
		public PreferredAlgorithms(SignatureSubpacketTag type, bool critical, int[] preferences)
			: base(type, critical, false, PreferredAlgorithms.IntToByteArray(preferences))
		{
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x000336FC File Offset: 0x000326FC
		public int[] GetPreferences()
		{
			int[] array = new int[this.data.Length];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = (int)(this.data[num] & byte.MaxValue);
			}
			return array;
		}
	}
}
