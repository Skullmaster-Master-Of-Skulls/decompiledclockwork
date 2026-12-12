using System;

namespace Org.BouncyCastle.Bcpg.Sig
{
	// Token: 0x0200020C RID: 524
	public class KeyFlags : SignatureSubpacket
	{
		// Token: 0x06000D11 RID: 3345 RVA: 0x00033404 File Offset: 0x00032404
		private static byte[] IntToByteArray(int v)
		{
			byte[] array = new byte[4];
			int num = 0;
			for (int num2 = 0; num2 != 4; num2++)
			{
				array[num2] = (byte)(v >> num2 * 8);
				if (array[num2] != 0)
				{
					num = num2;
				}
			}
			byte[] array2 = new byte[num + 1];
			Array.Copy(array, 0, array2, 0, array2.Length);
			return array2;
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x00033450 File Offset: 0x00032450
		public KeyFlags(bool critical, bool isLongLength, byte[] data)
			: base(SignatureSubpacketTag.KeyFlags, critical, isLongLength, data)
		{
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x00033468 File Offset: 0x00032468
		public KeyFlags(bool critical, int flags)
			: base(SignatureSubpacketTag.KeyFlags, critical, false, KeyFlags.IntToByteArray(flags))
		{
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000D14 RID: 3348 RVA: 0x00033488 File Offset: 0x00032488
		public int Flags
		{
			get
			{
				int num = 0;
				for (int num2 = 0; num2 != this.data.Length; num2++)
				{
					num |= (int)(this.data[num2] & byte.MaxValue) << num2 * 8;
				}
				return num;
			}
		}

		// Token: 0x040007EE RID: 2030
		public const int CertifyOther = 1;

		// Token: 0x040007EF RID: 2031
		public const int SignData = 2;

		// Token: 0x040007F0 RID: 2032
		public const int EncryptComms = 4;

		// Token: 0x040007F1 RID: 2033
		public const int EncryptStorage = 8;

		// Token: 0x040007F2 RID: 2034
		public const int Split = 16;

		// Token: 0x040007F3 RID: 2035
		public const int Authentication = 32;

		// Token: 0x040007F4 RID: 2036
		public const int Shared = 128;
	}
}
