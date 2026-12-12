using System;
using System.Collections.Specialized;
using System.IO;
using System.Net.Mime;

namespace System.Net.Mail
{
	// Token: 0x02000271 RID: 625
	internal class MailWriter : BaseWriter
	{
		// Token: 0x06001778 RID: 6008 RVA: 0x00077C7C File Offset: 0x00075E7C
		internal MailWriter(Stream stream)
			: base(stream, true)
		{
		}

		// Token: 0x06001779 RID: 6009 RVA: 0x00077C88 File Offset: 0x00075E88
		internal override void WriteHeaders(NameValueCollection headers, bool allowUnicode)
		{
			if (headers == null)
			{
				throw new ArgumentNullException("headers");
			}
			foreach (object obj in headers)
			{
				string text = (string)obj;
				string[] values = headers.GetValues(text);
				foreach (string text2 in values)
				{
					base.WriteHeader(text, text2, allowUnicode);
				}
			}
		}

		// Token: 0x0600177A RID: 6010 RVA: 0x00077D14 File Offset: 0x00075F14
		internal override void Close()
		{
			this.bufferBuilder.Append(BaseWriter.CRLF);
			base.Flush(null);
			this.stream.Close();
		}

		// Token: 0x0600177B RID: 6011 RVA: 0x00077D38 File Offset: 0x00075F38
		protected override void OnClose(object sender, EventArgs args)
		{
			this.contentStream.Flush();
			this.contentStream = null;
		}
	}
}
