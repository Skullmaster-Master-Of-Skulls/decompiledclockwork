using System;
using System.IO;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000479 RID: 1145
	internal class SignerInputBuffer : MemoryStream
	{
		// Token: 0x06001E54 RID: 7764 RVA: 0x0009F444 File Offset: 0x0009E444
		internal void UpdateSigner(ISigner s)
		{
			this.WriteTo(new SignerInputBuffer.SigStream(s));
		}

		// Token: 0x0200047A RID: 1146
		private class SigStream : BaseOutputStream
		{
			// Token: 0x06001E56 RID: 7766 RVA: 0x0009F474 File Offset: 0x0009E474
			internal SigStream(ISigner s)
			{
				this.s = s;
			}

			// Token: 0x06001E57 RID: 7767 RVA: 0x0009F490 File Offset: 0x0009E490
			public override void WriteByte(byte b)
			{
				this.s.Update(b);
			}

			// Token: 0x06001E58 RID: 7768 RVA: 0x0009F4AC File Offset: 0x0009E4AC
			public override void Write(byte[] buf, int off, int len)
			{
				this.s.BlockUpdate(buf, off, len);
			}

			// Token: 0x040013BD RID: 5053
			private readonly ISigner s;
		}
	}
}
