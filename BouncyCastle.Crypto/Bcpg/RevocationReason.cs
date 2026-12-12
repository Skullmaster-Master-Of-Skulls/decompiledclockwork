using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000213 RID: 531
	public class RevocationReason : SignatureSubpacket
	{
		// Token: 0x06000D2E RID: 3374 RVA: 0x000338E0 File Offset: 0x000328E0
		public RevocationReason(bool isCritical, bool isLongLength, byte[] data)
			: base(SignatureSubpacketTag.RevocationReason, isCritical, isLongLength, data)
		{
		}

		// Token: 0x06000D2F RID: 3375 RVA: 0x000338F8 File Offset: 0x000328F8
		public RevocationReason(bool isCritical, RevocationReasonTag reason, string description)
			: base(SignatureSubpacketTag.RevocationReason, isCritical, false, RevocationReason.CreateData(reason, description))
		{
		}

		// Token: 0x06000D30 RID: 3376 RVA: 0x00033918 File Offset: 0x00032918
		private static byte[] CreateData(RevocationReasonTag reason, string description)
		{
			byte[] array = Strings.ToUtf8ByteArray(description);
			byte[] array2 = new byte[1 + array.Length];
			array2[0] = (byte)reason;
			Array.Copy(array, 0, array2, 1, array.Length);
			return array2;
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x00033948 File Offset: 0x00032948
		public virtual RevocationReasonTag GetRevocationReason()
		{
			return (RevocationReasonTag)base.GetData()[0];
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x00033960 File Offset: 0x00032960
		public virtual string GetRevocationDescription()
		{
			byte[] data = base.GetData();
			if (data.Length == 1)
			{
				return string.Empty;
			}
			byte[] array = new byte[data.Length - 1];
			Array.Copy(data, 1, array, 0, array.Length);
			return Strings.FromUtf8ByteArray(array);
		}
	}
}
