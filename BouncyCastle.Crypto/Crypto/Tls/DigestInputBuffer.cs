using System;
using System.IO;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000441 RID: 1089
	internal class DigestInputBuffer : MemoryStream
	{
		// Token: 0x06001D2D RID: 7469 RVA: 0x0009A0E8 File Offset: 0x000990E8
		internal void UpdateDigest(IDigest d)
		{
			this.WriteTo(new DigestInputBuffer.DigStream(d));
		}

		// Token: 0x02000442 RID: 1090
		private class DigStream : BaseOutputStream
		{
			// Token: 0x06001D2F RID: 7471 RVA: 0x0009A118 File Offset: 0x00099118
			internal DigStream(IDigest d)
			{
				this.d = d;
			}

			// Token: 0x06001D30 RID: 7472 RVA: 0x0009A134 File Offset: 0x00099134
			public override void WriteByte(byte b)
			{
				this.d.Update(b);
			}

			// Token: 0x06001D31 RID: 7473 RVA: 0x0009A150 File Offset: 0x00099150
			public override void Write(byte[] buf, int off, int len)
			{
				this.d.BlockUpdate(buf, off, len);
			}

			// Token: 0x04001270 RID: 4720
			private readonly IDigest d;
		}
	}
}
