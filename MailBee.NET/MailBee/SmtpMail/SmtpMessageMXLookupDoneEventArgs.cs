using System;
using System.Collections.Specialized;
using a;
using MailBee.Mime;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Contains the event data for <see cref="E:MailBee.SmtpMail.Smtp.MessageMXLookupDone" /> event.
	/// </summary>
	// Token: 0x0200013C RID: 316
	public class SmtpMessageMXLookupDoneEventArgs : CommonEventArgs
	{
		// Token: 0x060009ED RID: 2541 RVA: 0x0002E319 File Offset: 0x0002D319
		internal SmtpMessageMXLookupDoneEventArgs(MailMessage A_0, StringCollection A_1, StringCollection A_2, StringCollection A_3, bc A_4)
			: base(A_4)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = A_2;
			this.d = A_3;
		}

		/// <summary>
		/// Gets the mail message which is being sent.
		/// </summary>
		/// <value>A reference to the <see cref="P:MailBee.SmtpMail.SmtpMessageMXLookupDoneEventArgs.MailMessage" /> object representing the message which is being sent.</value>
		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x060009EE RID: 2542 RVA: 0x0002E340 File Offset: 0x0002D340
		public MailMessage MailMessage
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets the list of domains of the message recipients.
		/// </summary>
		/// <value>A reference to the <see cref="T:System.Collections.Specialized.StringCollection" /> object
		/// which contains the list of all domains the message recipients e-mail addresses belong to.</value>
		/// <remarks>For instance, if the message is addressed to
		/// <i>jdoe@domain1.com, bill@domain2.com, kathy@domain2.com, sales@domain2.com, joe@subdomain.domain2.com</i>,
		/// the list of domains would be <i>domain1.com, domain2.com, subdomain.domain2.com</i>.</remarks>
		// Token: 0x170002FA RID: 762
		// (get) Token: 0x060009EF RID: 2543 RVA: 0x0002E348 File Offset: 0x0002D348
		public StringCollection IntendedDomains
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets the list of domains MX lookup succeeded for.
		/// </summary>
		/// <value>A reference to the <see cref="T:System.Collections.Specialized.StringCollection" /> object
		/// which contains the list of all recipients domains, for which MX or A records have been found.</value>
		/// <remarks>If at least one MX or A record has been reported by the DNS server for the given domain,
		/// it means this domain probably has SMTP service running on the host specified by MX/A record,
		/// and can accept mail for delivery. Such domain will be placed into <see cref="P:MailBee.SmtpMail.SmtpMessageMXLookupDoneEventArgs.SuccessfulDomains" />
		/// list.</remarks>
		// Token: 0x170002FB RID: 763
		// (get) Token: 0x060009F0 RID: 2544 RVA: 0x0002E350 File Offset: 0x0002D350
		public StringCollection SuccessfulDomains
		{
			get
			{
				return this.c;
			}
		}

		/// <summary>
		/// Gets the list of domains MX lookup failed for.
		/// </summary>
		/// <value>A reference to the <see cref="T:System.Collections.Specialized.StringCollection" /> object
		/// which contains the list of all recipients domains, for which SMTP servers have been found.</value>
		/// <remarks>If no MX or A records have been reported by the DNS server for the given domain,
		/// it means this domain cannot accept mail for delivery. Such domain will be placed into
		///  <see cref="P:MailBee.SmtpMail.SmtpMessageMXLookupDoneEventArgs.FailedDomains" /> list.
		/// </remarks>
		// Token: 0x170002FC RID: 764
		// (get) Token: 0x060009F1 RID: 2545 RVA: 0x0002E358 File Offset: 0x0002D358
		public StringCollection FailedDomains
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x040007D7 RID: 2007
		private MailMessage a;

		// Token: 0x040007D8 RID: 2008
		private StringCollection b;

		// Token: 0x040007D9 RID: 2009
		private StringCollection c;

		// Token: 0x040007DA RID: 2010
		private StringCollection d;
	}
}
