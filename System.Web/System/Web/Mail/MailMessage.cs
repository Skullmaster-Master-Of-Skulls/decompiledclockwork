using System;
using System.Collections;
using System.Text;

namespace System.Web.Mail
{
	/// <summary>Provides properties and methods for constructing an e-mail message. Recommended alternative: <see cref="N:System.Net.Mail" />.</summary>
	// Token: 0x0200011B RID: 283
	[Obsolete("The recommended alternative is System.Net.Mail.MailMessage. http://go.microsoft.com/fwlink/?linkid=14202")]
	public class MailMessage
	{
		/// <summary>Gets or sets the e-mail address of the sender. Recommended alternative: <see cref="N:System.Net.Mail" />.</summary>
		/// <returns>The sender's e-mail address.</returns>
		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06001154 RID: 4436 RVA: 0x000308BC File Offset: 0x0002EABC
		// (set) Token: 0x06001155 RID: 4437 RVA: 0x000308C4 File Offset: 0x0002EAC4
		public string From
		{
			get
			{
				return this.from;
			}
			set
			{
				this.from = value;
			}
		}

		/// <summary>Gets or sets a semicolon-delimited list of recipient e-mail addresses. Recommended alternative: <see cref="N:System.Net.Mail" />.</summary>
		/// <returns>A semicolon-delimited list of e-mail addresses.</returns>
		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06001156 RID: 4438 RVA: 0x000308CD File Offset: 0x0002EACD
		// (set) Token: 0x06001157 RID: 4439 RVA: 0x000308D5 File Offset: 0x0002EAD5
		public string To
		{
			get
			{
				return this.to;
			}
			set
			{
				this.to = value;
			}
		}

		/// <summary>Gets or sets a semicolon-delimited list of e-mail addresses that receive a carbon copy (CC) of the e-mail message. Recommended alternative: <see cref="N:System.Net.Mail" />.</summary>
		/// <returns>A semicolon-delimited list of e-mail addresses that receive a carbon copy (CC) of the e-mail message.</returns>
		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06001158 RID: 4440 RVA: 0x000308DE File Offset: 0x0002EADE
		// (set) Token: 0x06001159 RID: 4441 RVA: 0x000308E6 File Offset: 0x0002EAE6
		public string Cc
		{
			get
			{
				return this.cc;
			}
			set
			{
				this.cc = value;
			}
		}

		/// <summary>Gets or sets a semicolon-delimited list of email addresses that receive a blind carbon copy (BCC) of the e-mail message. Recommended alternative: <see cref="N:System.Net.Mail" />.</summary>
		/// <returns>A semicolon-delimited list of e-mail addresses that receive a blind carbon copy (BCC) of the e-mail message.</returns>
		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x0600115A RID: 4442 RVA: 0x000308EF File Offset: 0x0002EAEF
		// (set) Token: 0x0600115B RID: 4443 RVA: 0x000308F7 File Offset: 0x0002EAF7
		public string Bcc
		{
			get
			{
				return this.bcc;
			}
			set
			{
				this.bcc = value;
			}
		}

		/// <summary>Gets or sets the subject line of the e-mail message. Recommended alternative: <see cref="N:System.Net.Mail" />.</summary>
		/// <returns>The subject line of the e-mail message.</returns>
		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x0600115C RID: 4444 RVA: 0x00030900 File Offset: 0x0002EB00
		// (set) Token: 0x0600115D RID: 4445 RVA: 0x00030908 File Offset: 0x0002EB08
		public string Subject
		{
			get
			{
				return this.subject;
			}
			set
			{
				this.subject = value;
			}
		}

		/// <summary>Gets or sets the priority of the e-mail message. Recommended alternative: <see cref="N:System.Net.Mail" />.</summary>
		/// <returns>One of the <see cref="T:System.Web.Mail.MailPriority" /> values.</returns>
		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x0600115E RID: 4446 RVA: 0x00030911 File Offset: 0x0002EB11
		// (set) Token: 0x0600115F RID: 4447 RVA: 0x00030919 File Offset: 0x0002EB19
		public MailPriority Priority
		{
			get
			{
				return this.priority;
			}
			set
			{
				this.priority = value;
			}
		}

		/// <summary>Gets or sets the <see langword="Content-Base" /> HTTP header, the URL base of all relative URLs used within the HTML-encoded body of the e-mail message. Recommended alternative: <see cref="N:System.Net.Mail" />.</summary>
		/// <returns>The URL base.</returns>
		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06001160 RID: 4448 RVA: 0x00030922 File Offset: 0x0002EB22
		// (set) Token: 0x06001161 RID: 4449 RVA: 0x0003092A File Offset: 0x0002EB2A
		public string UrlContentBase
		{
			get
			{
				return this.urlContentBase;
			}
			set
			{
				this.urlContentBase = value;
			}
		}

		/// <summary>Gets or sets the <see langword="Content-Location" /> HTTP header for the e-mail message. Recommended alternative: <see cref="N:System.Net.Mail" />.</summary>
		/// <returns>The <see langword="content-base" /> header.</returns>
		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06001162 RID: 4450 RVA: 0x00030933 File Offset: 0x0002EB33
		// (set) Token: 0x06001163 RID: 4451 RVA: 0x0003093B File Offset: 0x0002EB3B
		public string UrlContentLocation
		{
			get
			{
				return this.urlContentLocation;
			}
			set
			{
				this.urlContentLocation = value;
			}
		}

		/// <summary>Gets or sets the body of the e-mail message. Recommended alternative: <see cref="N:System.Net.Mail" />.</summary>
		/// <returns>The body of the e-mail message.</returns>
		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06001164 RID: 4452 RVA: 0x00030944 File Offset: 0x0002EB44
		// (set) Token: 0x06001165 RID: 4453 RVA: 0x0003094C File Offset: 0x0002EB4C
		public string Body
		{
			get
			{
				return this.body;
			}
			set
			{
				this.body = value;
			}
		}

		/// <summary>Gets or sets the content type of the body of the e-mail message. Recommended alternative: <see cref="N:System.Net.Mail" />.</summary>
		/// <returns>One of the <see cref="T:System.Web.Mail.MailFormat" /> values.</returns>
		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06001166 RID: 4454 RVA: 0x00030955 File Offset: 0x0002EB55
		// (set) Token: 0x06001167 RID: 4455 RVA: 0x0003095D File Offset: 0x0002EB5D
		public MailFormat BodyFormat
		{
			get
			{
				return this.bodyFormat;
			}
			set
			{
				this.bodyFormat = value;
			}
		}

		/// <summary>Gets or sets the encoding type of the body of the e-mail message. Recommended alternative: <see cref="N:System.Net.Mail" />.</summary>
		/// <returns>One of the <see cref="T:System.Text.Encoding" /> values that indicates the encoding type of the body of the e-mail message.</returns>
		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06001168 RID: 4456 RVA: 0x00030966 File Offset: 0x0002EB66
		// (set) Token: 0x06001169 RID: 4457 RVA: 0x0003096E File Offset: 0x0002EB6E
		public Encoding BodyEncoding
		{
			get
			{
				return this.bodyEncoding;
			}
			set
			{
				this.bodyEncoding = value;
			}
		}

		/// <summary>Specifies the custom headers that are transmitted with the e-mail message. Recommended alternative: <see cref="N:System.Net.Mail" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionary" /> collection of custom headers.</returns>
		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x0600116A RID: 4458 RVA: 0x00030977 File Offset: 0x0002EB77
		public IDictionary Headers
		{
			get
			{
				return this._headers;
			}
		}

		/// <summary>Gets a collection of objects that map to Microsoft Collaboration Data Objects (CDO) fields. Recommended alternative: <see cref="N:System.Net.Mail" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionary" /> collection of objects that map to Collaboration Data Objects (CDO) fields.</returns>
		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x0600116B RID: 4459 RVA: 0x0003097F File Offset: 0x0002EB7F
		public IDictionary Fields
		{
			get
			{
				return this._fields;
			}
		}

		/// <summary>Specifies the collection of attachments that are transmitted with the message. Recommended alternative: <see cref="N:System.Net.Mail" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IList" /> collection of <see cref="T:System.Web.Mail.MailAttachment" /> objects.</returns>
		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x0600116C RID: 4460 RVA: 0x00030987 File Offset: 0x0002EB87
		public IList Attachments
		{
			get
			{
				return this._attachments;
			}
		}

		// Token: 0x040013CB RID: 5067
		private Hashtable _headers = new Hashtable();

		// Token: 0x040013CC RID: 5068
		private Hashtable _fields = new Hashtable();

		// Token: 0x040013CD RID: 5069
		private ArrayList _attachments = new ArrayList();

		// Token: 0x040013CE RID: 5070
		private string from;

		// Token: 0x040013CF RID: 5071
		private string to;

		// Token: 0x040013D0 RID: 5072
		private string cc;

		// Token: 0x040013D1 RID: 5073
		private string bcc;

		// Token: 0x040013D2 RID: 5074
		private string subject;

		// Token: 0x040013D3 RID: 5075
		private MailPriority priority;

		// Token: 0x040013D4 RID: 5076
		private string urlContentBase;

		// Token: 0x040013D5 RID: 5077
		private string urlContentLocation;

		// Token: 0x040013D6 RID: 5078
		private string body;

		// Token: 0x040013D7 RID: 5079
		private MailFormat bodyFormat;

		// Token: 0x040013D8 RID: 5080
		private Encoding bodyEncoding = Encoding.Default;
	}
}
