using System;

namespace System.Web.Mail
{
	/// <summary>Provides enumerated values for e-mail encoding. Recommended alternative: <see cref="N:System.Net.Mail" />.</summary>
	// Token: 0x02000119 RID: 281
	[Obsolete("The recommended alternative is System.Net.Mime.TransferEncoding. http://go.microsoft.com/fwlink/?linkid=14202")]
	public enum MailEncoding
	{
		/// <summary>Specifies that the e-mail message uses UUEncode encoding.</summary>
		// Token: 0x040013C7 RID: 5063
		UUEncode,
		/// <summary>Specifies that the e-mail message uses Base64 encoding.</summary>
		// Token: 0x040013C8 RID: 5064
		Base64
	}
}
