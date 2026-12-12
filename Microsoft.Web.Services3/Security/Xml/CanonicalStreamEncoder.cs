using System;
using System.IO;

namespace Microsoft.Web.Services3.Security.Xml
{
	// Token: 0x02000272 RID: 626
	internal sealed class CanonicalStreamEncoder : CanonicalEncoder
	{
		// Token: 0x06001207 RID: 4615 RVA: 0x0004F8E4 File Offset: 0x0004E8E4
		public CanonicalStreamEncoder(Stream stream)
		{
			this.stream = stream;
		}

		// Token: 0x06001208 RID: 4616 RVA: 0x0004F8F3 File Offset: 0x0004E8F3
		protected override void WriteBufferCore(byte[] buffer, int offset, int count, bool flush)
		{
			this.stream.Write(buffer, offset, count);
			if (flush)
			{
				this.stream.Flush();
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06001209 RID: 4617 RVA: 0x0004F912 File Offset: 0x0004E912
		internal Stream Stream
		{
			get
			{
				return this.stream;
			}
		}

		// Token: 0x04000AE0 RID: 2784
		private readonly Stream stream;
	}
}
