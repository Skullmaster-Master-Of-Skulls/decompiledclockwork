using System;

namespace Org.BouncyCastle.Bcpg.Sig
{
	// Token: 0x02000208 RID: 520
	public class Exportable : SignatureSubpacket
	{
		// Token: 0x06000CFE RID: 3326 RVA: 0x0003306C File Offset: 0x0003206C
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

		// Token: 0x06000CFF RID: 3327 RVA: 0x0003308C File Offset: 0x0003208C
		public Exportable(bool critical, bool isLongLength, byte[] data)
			: base(SignatureSubpacketTag.Exportable, critical, isLongLength, data)
		{
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x000330A4 File Offset: 0x000320A4
		public Exportable(bool critical, bool isExportable)
			: base(SignatureSubpacketTag.Exportable, critical, false, Exportable.BooleanToByteArray(isExportable))
		{
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x000330C0 File Offset: 0x000320C0
		public bool IsExportable()
		{
			return this.data[0] != 0;
		}
	}
}
