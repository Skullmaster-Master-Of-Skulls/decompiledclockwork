using System;
using System.IO;
using System.Text;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000EC RID: 236
	internal class MimeWriter
	{
		// Token: 0x0600076C RID: 1900 RVA: 0x0002063A File Offset: 0x0001F63A
		public MimeWriter(Stream stream, string boundary)
			: this(stream, boundary, null, MimeWriter.DefaultLineLength)
		{
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x0002064A File Offset: 0x0001F64A
		public MimeWriter(Stream stream, string boundary, int lineLength)
			: this(stream, boundary, null, lineLength)
		{
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x00020656 File Offset: 0x0001F656
		public MimeWriter(Stream stream, string boundary, string preface)
			: this(stream, boundary, preface, MimeWriter.DefaultLineLength)
		{
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00020668 File Offset: 0x0001F668
		public MimeWriter(Stream stream, string boundary, string preface, int lineLength)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (boundary == null)
			{
				throw new ArgumentNullException("boundary");
			}
			if (lineLength < 40)
			{
				throw new ArgumentOutOfRangeException("lineLength", lineLength, SR.GetString("WSE2203"));
			}
			this.stream = stream;
			this.lineLength = lineLength;
			this.onCloseHandler = new EventHandler(this.OnClose);
			this.boundaryBytes = Encoding.ASCII.GetBytes(boundary);
			this.preface = preface;
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00020704 File Offset: 0x0001F704
		public void Close()
		{
			this.bufferBuilder.Append(MimeWriter.CRLF);
			this.bufferBuilder.Append(MimeWriter.DASHDASH);
			this.bufferBuilder.Append(this.boundaryBytes);
			this.bufferBuilder.Append(MimeWriter.DASHDASH);
			this.bufferBuilder.Append(MimeWriter.CRLF);
			this.Flush();
			this.stream.Close();
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00020774 File Offset: 0x0001F774
		public Stream GetContentStream()
		{
			if (this.isInContent)
			{
				throw new InvalidOperationException(SR.GetString("WSE2204"));
			}
			this.isInContent = true;
			this.CheckBoundary();
			this.bufferBuilder.Append(MimeWriter.CRLF);
			this.Flush();
			ClosableStream closableStream = new ClosableStream(this.stream, this.onCloseHandler);
			this.contentStream = closableStream;
			return closableStream;
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x000207D6 File Offset: 0x0001F7D6
		public void WriteHeader(HeaderField header)
		{
			if (header == null)
			{
				throw new ArgumentNullException("header");
			}
			if (this.isInContent)
			{
				throw new InvalidOperationException(SR.GetString("WSE2204"));
			}
			this.WriteHeader(header.Name, header.GetEncodedValue());
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00020810 File Offset: 0x0001F810
		public void WriteHeader(string name, string value)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (this.isInContent)
			{
				throw new InvalidOperationException(SR.GetString("WSE2204"));
			}
			this.CheckBoundary();
			this.bufferBuilder.Append(name);
			this.bufferBuilder.Append(": ");
			this.bufferBuilder.Append(value);
			this.bufferBuilder.Append(MimeWriter.CRLF);
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x00020890 File Offset: 0x0001F890
		public void WriteHeaders(HeaderFieldCollection headers)
		{
			if (headers == null)
			{
				throw new ArgumentNullException("headers");
			}
			foreach (object obj in headers)
			{
				HeaderField headerField = (HeaderField)obj;
				this.WriteHeader(headerField.Name, headerField.GetEncodedValue());
			}
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00020900 File Offset: 0x0001F900
		private void OnClose(object sender, EventArgs args)
		{
			if (this.contentStream != sender)
			{
				return;
			}
			this.contentStream.Flush();
			this.contentStream = null;
			this.writeBoundary = true;
			this.isInContent = false;
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x0002092C File Offset: 0x0001F92C
		private void CheckBoundary()
		{
			if (this.preface != null)
			{
				this.bufferBuilder.Append(this.preface);
				this.preface = null;
			}
			if (this.writeBoundary)
			{
				this.bufferBuilder.Append(MimeWriter.CRLF);
				this.bufferBuilder.Append(MimeWriter.DASHDASH);
				this.bufferBuilder.Append(this.boundaryBytes);
				this.bufferBuilder.Append(MimeWriter.CRLF);
				this.writeBoundary = false;
			}
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x000209A9 File Offset: 0x0001F9A9
		private void Flush()
		{
			if (this.bufferBuilder.Length > 0)
			{
				this.stream.Write(this.bufferBuilder.GetBuffer(), 0, this.bufferBuilder.Length);
				this.bufferBuilder.Reset();
			}
		}

		// Token: 0x040005DA RID: 1498
		private static int DefaultLineLength = 78;

		// Token: 0x040005DB RID: 1499
		private static byte[] DASHDASH = new byte[] { 45, 45 };

		// Token: 0x040005DC RID: 1500
		private static byte[] CRLF = new byte[] { 13, 10 };

		// Token: 0x040005DD RID: 1501
		private byte[] boundaryBytes;

		// Token: 0x040005DE RID: 1502
		private BufferBuilder bufferBuilder = new BufferBuilder();

		// Token: 0x040005DF RID: 1503
		private Stream contentStream;

		// Token: 0x040005E0 RID: 1504
		private bool isInContent;

		// Token: 0x040005E1 RID: 1505
		private int lineLength;

		// Token: 0x040005E2 RID: 1506
		private EventHandler onCloseHandler;

		// Token: 0x040005E3 RID: 1507
		private Stream stream;

		// Token: 0x040005E4 RID: 1508
		private bool writeBoundary = true;

		// Token: 0x040005E5 RID: 1509
		private string preface;
	}
}
