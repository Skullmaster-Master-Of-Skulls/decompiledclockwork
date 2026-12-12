using System;
using System.IO;
using System.Text;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000E9 RID: 233
	internal class MimeReader
	{
		// Token: 0x0600075B RID: 1883 RVA: 0x0001FF48 File Offset: 0x0001EF48
		public MimeReader(Stream stream, string boundary)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (boundary == null)
			{
				throw new ArgumentNullException("boundary");
			}
			this.reader = new DelimittedStreamReader(stream);
			this.boundary = new byte[boundary.Length + 4];
			this.boundary[0] = 13;
			this.boundary[1] = 10;
			this.boundary[2] = 45;
			this.boundary[3] = 45;
			Encoding.ASCII.GetBytes(boundary, 0, boundary.Length, this.boundary, 4);
			this.reader.Push(this.boundary, 0, 2);
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x0600075C RID: 1884 RVA: 0x0001FFF8 File Offset: 0x0001EFF8
		public string Preface
		{
			get
			{
				if (this.content == null)
				{
					Stream nextStream = this.reader.GetNextStream(this.boundary);
					this.content = new StreamReader(nextStream, Encoding.ASCII, false, 256).ReadToEnd();
					nextStream.Close();
					if (this.content == null)
					{
						this.content = string.Empty;
					}
				}
				return this.content;
			}
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x0002005C File Offset: 0x0001F05C
		public Stream GetContentStream(ContentTransferEncoding contentTransferEncoding)
		{
			this.fieldReader.Close();
			this.currentStream = this.reader.GetNextStream(this.boundary);
			Stream stream = this.currentStream;
			this.currentStream = null;
			if (contentTransferEncoding != ContentTransferEncoding.Binary)
			{
				throw new FormatException(SR.GetString("Only binary content-transfer-encoding is supported."));
			}
			return stream;
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x000200AE File Offset: 0x0001F0AE
		public Stream GetContentStream()
		{
			return this.GetContentStream(ContentTransferEncoding.Binary);
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x000200B8 File Offset: 0x0001F0B8
		public bool ReadNextPart()
		{
			string preface = this.Preface;
			if (this.currentStream != null)
			{
				this.currentStream.Close();
				this.currentStream = null;
			}
			Stream nextStream = this.reader.GetNextStream(MimeReader.CRLFCRLF);
			if (nextStream == null)
			{
				return false;
			}
			if (this.BlockRead(nextStream, this.scratch, 0, 2) == 2)
			{
				if (this.scratch[0] == 13 && this.scratch[1] == 10)
				{
					if (this.fieldReader == null)
					{
						this.fieldReader = new HeaderFieldReader(nextStream);
					}
					else
					{
						this.fieldReader.Reset(nextStream);
					}
					return true;
				}
				if (this.scratch[0] == 45 && this.scratch[1] == 45)
				{
					int num = this.BlockRead(nextStream, this.scratch, 0, 2);
					if (num < 2 || (this.scratch[0] == 13 && this.scratch[1] == 10))
					{
						return false;
					}
				}
			}
			throw new FormatException(SR.GetString("WSE2202"));
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x000201A4 File Offset: 0x0001F1A4
		public HeaderFieldCollection ReadHeaders()
		{
			HeaderFieldCollection headerFieldCollection = new HeaderFieldCollection();
			while (this.fieldReader.Read())
			{
				headerFieldCollection.Add(this.fieldReader.Name, this.fieldReader.Value);
			}
			return headerFieldCollection;
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x000201E3 File Offset: 0x0001F1E3
		public HeaderField ReadHeader()
		{
			if (this.fieldReader.Read())
			{
				return new HeaderField(this.fieldReader.Name, this.fieldReader.Value);
			}
			return null;
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00020210 File Offset: 0x0001F210
		private int BlockRead(Stream stream, byte[] buffer, int offset, int count)
		{
			int num = 0;
			do
			{
				int num2 = stream.Read(buffer, offset + num, count - num);
				if (num2 == 0)
				{
					break;
				}
				num += num2;
			}
			while (num < count);
			return num;
		}

		// Token: 0x040005CC RID: 1484
		private static byte[] CRLFCRLF = new byte[] { 13, 10, 13, 10 };

		// Token: 0x040005CD RID: 1485
		private byte[] boundary;

		// Token: 0x040005CE RID: 1486
		private string content;

		// Token: 0x040005CF RID: 1487
		private Stream currentStream;

		// Token: 0x040005D0 RID: 1488
		private HeaderFieldReader fieldReader;

		// Token: 0x040005D1 RID: 1489
		private DelimittedStreamReader reader;

		// Token: 0x040005D2 RID: 1490
		private byte[] scratch = new byte[2];
	}
}
