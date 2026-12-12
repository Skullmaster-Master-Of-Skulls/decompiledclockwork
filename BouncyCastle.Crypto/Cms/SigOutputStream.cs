using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x0200029F RID: 671
	internal class SigOutputStream : BaseOutputStream
	{
		// Token: 0x06001074 RID: 4212 RVA: 0x000429E4 File Offset: 0x000419E4
		internal SigOutputStream(ISigner sig)
		{
			this.sig = sig;
		}

		// Token: 0x06001075 RID: 4213 RVA: 0x00042A00 File Offset: 0x00041A00
		public override void WriteByte(byte b)
		{
			try
			{
				this.sig.Update(b);
			}
			catch (SignatureException ex)
			{
				throw new CmsStreamException("signature problem: " + ex);
			}
		}

		// Token: 0x06001076 RID: 4214 RVA: 0x00042A4C File Offset: 0x00041A4C
		public override void Write(byte[] b, int off, int len)
		{
			try
			{
				this.sig.BlockUpdate(b, off, len);
			}
			catch (SignatureException ex)
			{
				throw new CmsStreamException("signature problem: " + ex);
			}
		}

		// Token: 0x04000A12 RID: 2578
		private readonly ISigner sig;
	}
}
