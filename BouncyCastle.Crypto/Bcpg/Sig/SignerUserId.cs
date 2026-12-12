using System;

namespace Org.BouncyCastle.Bcpg.Sig
{
	// Token: 0x02000217 RID: 535
	public class SignerUserId : SignatureSubpacket
	{
		// Token: 0x06000D3B RID: 3387 RVA: 0x00033B1C File Offset: 0x00032B1C
		private static byte[] UserIdToBytes(string id)
		{
			byte[] array = new byte[id.Length];
			for (int num = 0; num != id.Length; num++)
			{
				array[num] = (byte)id[num];
			}
			return array;
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x00033B54 File Offset: 0x00032B54
		public SignerUserId(bool critical, bool isLongLength, byte[] data)
			: base(SignatureSubpacketTag.SignerUserId, critical, isLongLength, data)
		{
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x00033B6C File Offset: 0x00032B6C
		public SignerUserId(bool critical, string userId)
			: base(SignatureSubpacketTag.SignerUserId, critical, false, SignerUserId.UserIdToBytes(userId))
		{
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x00033B8C File Offset: 0x00032B8C
		public string GetId()
		{
			char[] array = new char[this.data.Length];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = (char)(this.data[num] & byte.MaxValue);
			}
			return new string(array);
		}
	}
}
