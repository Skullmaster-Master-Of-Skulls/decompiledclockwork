using System;
using System.IO;

namespace System.Web.Mail
{
	/// <summary>Provides properties and methods for constructing an e-mail attachment. Recommended alternative: <see cref="N:System.Net.Mail" />.</summary>
	// Token: 0x0200011A RID: 282
	[Obsolete("The recommended alternative is System.Net.Mail.Attachment. http://go.microsoft.com/fwlink/?linkid=14202")]
	public class MailAttachment
	{
		/// <summary>Gets the name of the attachment file. Recommended alternative: <see cref="N:System.Net.Mail" />.</summary>
		/// <returns>The name of the attachment file.</returns>
		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x0600114F RID: 4431 RVA: 0x00030820 File Offset: 0x0002EA20
		public string Filename
		{
			get
			{
				return this._filename;
			}
		}

		/// <summary>Gets the type of encoding for the e-mail attachment. Recommended alternative: <see cref="N:System.Net.Mail" />.</summary>
		/// <returns>One of the <see cref="T:System.Web.Mail.MailEncoding" /> values.</returns>
		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06001150 RID: 4432 RVA: 0x00030828 File Offset: 0x0002EA28
		public MailEncoding Encoding
		{
			get
			{
				return this._encoding;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mail.MailAttachment" /> class with the specified file name for the attachment. Sets the <see cref="T:System.Text.Encoding" /> property to <see cref="F:System.Web.Mail.MailEncoding.UUEncode" /> by default. Recommended alternative: <see cref="N:System.Net.Mail" />.</summary>
		/// <param name="filename">The name of the attachment file. </param>
		// Token: 0x06001151 RID: 4433 RVA: 0x00030830 File Offset: 0x0002EA30
		public MailAttachment(string filename)
		{
			this._filename = filename;
			this._encoding = MailEncoding.Base64;
			this.VerifyFile();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mail.MailAttachment" /> class with the specified file name and encoding type for the attachment. Recommended alternative: <see cref="N:System.Net.Mail" />.</summary>
		/// <param name="filename">The name of the attachment file. </param>
		/// <param name="encoding">The type of <see cref="T:System.Web.Mail.MailEncoding" /> for the attachment. </param>
		// Token: 0x06001152 RID: 4434 RVA: 0x0003084C File Offset: 0x0002EA4C
		public MailAttachment(string filename, MailEncoding encoding)
		{
			this._filename = filename;
			this._encoding = encoding;
			this.VerifyFile();
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x00030868 File Offset: 0x0002EA68
		private void VerifyFile()
		{
			try
			{
				File.Open(this._filename, FileMode.Open, FileAccess.Read, FileShare.Read).Close();
			}
			catch
			{
				throw new HttpException(SR.GetString("Bad_attachment", new object[] { this._filename }));
			}
		}

		// Token: 0x040013C9 RID: 5065
		private string _filename;

		// Token: 0x040013CA RID: 5066
		private MailEncoding _encoding;
	}
}
