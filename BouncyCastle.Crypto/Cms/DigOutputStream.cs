using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000285 RID: 645
	internal class DigOutputStream : BaseOutputStream
	{
		// Token: 0x06000FBD RID: 4029 RVA: 0x0003F664 File Offset: 0x0003E664
		internal DigOutputStream(IDigest dig)
		{
			this.dig = dig;
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x0003F680 File Offset: 0x0003E680
		public override void WriteByte(byte b)
		{
			this.dig.Update(b);
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x0003F69C File Offset: 0x0003E69C
		public override void Write(byte[] b, int off, int len)
		{
			this.dig.BlockUpdate(b, off, len);
		}

		// Token: 0x040009C6 RID: 2502
		private readonly IDigest dig;
	}
}
