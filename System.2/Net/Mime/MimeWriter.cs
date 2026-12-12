using System;
using System.Collections.Specialized;
using System.IO;
using System.Text;

namespace System.Net.Mime
{
	// Token: 0x0200024D RID: 589
	internal class MimeWriter : BaseWriter
	{
		// Token: 0x0600164B RID: 5707 RVA: 0x00073A66 File Offset: 0x00071C66
		internal MimeWriter(Stream stream, string boundary)
			: base(stream, false)
		{
			if (boundary == null)
			{
				throw new ArgumentNullException("boundary");
			}
			this.boundaryBytes = Encoding.ASCII.GetBytes(boundary);
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x00073A98 File Offset: 0x00071C98
		internal override void WriteHeaders(NameValueCollection headers, bool allowUnicode)
		{
			if (headers == null)
			{
				throw new ArgumentNullException("headers");
			}
			foreach (object obj in headers)
			{
				string text = (string)obj;
				base.WriteHeader(text, headers[text], allowUnicode);
			}
		}

		// Token: 0x0600164D RID: 5709 RVA: 0x00073B04 File Offset: 0x00071D04
		internal IAsyncResult BeginClose(AsyncCallback callback, object state)
		{
			MultiAsyncResult multiAsyncResult = new MultiAsyncResult(this, callback, state);
			this.Close(multiAsyncResult);
			multiAsyncResult.CompleteSequence();
			return multiAsyncResult;
		}

		// Token: 0x0600164E RID: 5710 RVA: 0x00073B28 File Offset: 0x00071D28
		internal void EndClose(IAsyncResult result)
		{
			MultiAsyncResult.End(result);
			this.stream.Close();
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x00073B3C File Offset: 0x00071D3C
		internal override void Close()
		{
			this.Close(null);
			this.stream.Close();
		}

		// Token: 0x06001650 RID: 5712 RVA: 0x00073B50 File Offset: 0x00071D50
		private void Close(MultiAsyncResult multiResult)
		{
			this.bufferBuilder.Append(BaseWriter.CRLF);
			this.bufferBuilder.Append(MimeWriter.DASHDASH);
			this.bufferBuilder.Append(this.boundaryBytes);
			this.bufferBuilder.Append(MimeWriter.DASHDASH);
			this.bufferBuilder.Append(BaseWriter.CRLF);
			base.Flush(multiResult);
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x00073BB5 File Offset: 0x00071DB5
		protected override void OnClose(object sender, EventArgs args)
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

		// Token: 0x06001652 RID: 5714 RVA: 0x00073BE4 File Offset: 0x00071DE4
		protected override void CheckBoundary()
		{
			if (this.writeBoundary)
			{
				this.bufferBuilder.Append(BaseWriter.CRLF);
				this.bufferBuilder.Append(MimeWriter.DASHDASH);
				this.bufferBuilder.Append(this.boundaryBytes);
				this.bufferBuilder.Append(BaseWriter.CRLF);
				this.writeBoundary = false;
			}
		}

		// Token: 0x04001722 RID: 5922
		private static byte[] DASHDASH = new byte[] { 45, 45 };

		// Token: 0x04001723 RID: 5923
		private byte[] boundaryBytes;

		// Token: 0x04001724 RID: 5924
		private bool writeBoundary = true;
	}
}
