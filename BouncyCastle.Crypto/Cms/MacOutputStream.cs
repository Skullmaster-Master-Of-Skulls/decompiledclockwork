using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x0200028E RID: 654
	internal class MacOutputStream : BaseOutputStream
	{
		// Token: 0x06000FEF RID: 4079 RVA: 0x000406E8 File Offset: 0x0003F6E8
		internal MacOutputStream(IMac mac)
		{
			this.mac = mac;
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x00040704 File Offset: 0x0003F704
		public override void Write(byte[] b, int off, int len)
		{
			this.mac.BlockUpdate(b, off, len);
		}

		// Token: 0x06000FF1 RID: 4081 RVA: 0x00040720 File Offset: 0x0003F720
		public override void WriteByte(byte b)
		{
			this.mac.Update(b);
		}

		// Token: 0x040009DE RID: 2526
		private readonly IMac mac;
	}
}
