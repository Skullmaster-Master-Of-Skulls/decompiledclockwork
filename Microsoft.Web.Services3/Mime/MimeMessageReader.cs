using System;
using System.IO;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000E7 RID: 231
	internal class MimeMessageReader
	{
		// Token: 0x0600074F RID: 1871 RVA: 0x0001FD71 File Offset: 0x0001ED71
		public MimeMessageReader(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this.reader = new DelimittedStreamReader(stream);
			this.headerFieldReader = new HeaderFieldReader(this.reader.GetNextStream(MimeMessageReader.CRLFCRLF));
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x0001FDB0 File Offset: 0x0001EDB0
		public Stream GetContentStream()
		{
			if (this.getContentStreamCalled)
			{
				throw new InvalidOperationException(SR.GetString("WSE2201"));
			}
			this.headerFieldReader.Close();
			Stream nextStream = this.reader.GetNextStream(null);
			this.getContentStreamCalled = true;
			return nextStream;
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x0001FDF8 File Offset: 0x0001EDF8
		public HeaderFieldCollection ReadHeaders()
		{
			HeaderFieldCollection headerFieldCollection = new HeaderFieldCollection();
			while (this.headerFieldReader.Read())
			{
				headerFieldCollection.Add(this.headerFieldReader.Name, this.headerFieldReader.Value);
			}
			return headerFieldCollection;
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x0001FE37 File Offset: 0x0001EE37
		public HeaderField ReadHeader()
		{
			if (this.headerFieldReader.Read())
			{
				return new HeaderField(this.headerFieldReader.Name, this.headerFieldReader.Value);
			}
			return null;
		}

		// Token: 0x040005C3 RID: 1475
		private static byte[] CRLFCRLF = new byte[] { 13, 10, 13, 10 };

		// Token: 0x040005C4 RID: 1476
		private bool getContentStreamCalled;

		// Token: 0x040005C5 RID: 1477
		private HeaderFieldReader headerFieldReader;

		// Token: 0x040005C6 RID: 1478
		private DelimittedStreamReader reader;
	}
}
