using System;

namespace System.Web.Mail
{
	/// <summary>Specifies the priority level for the e-mail message. Recommended alternative: <see cref="N:System.Net.Mail" />.</summary>
	// Token: 0x02000118 RID: 280
	[Obsolete("The recommended alternative is System.Net.Mail.MailPriority. http://go.microsoft.com/fwlink/?linkid=14202")]
	public enum MailPriority
	{
		/// <summary>Specifies that the e-mail message has normal priority.</summary>
		// Token: 0x040013C3 RID: 5059
		Normal,
		/// <summary>Specifies that the e-mail message has low priority.</summary>
		// Token: 0x040013C4 RID: 5060
		Low,
		/// <summary>Specifies that the e-mail message has high priority.</summary>
		// Token: 0x040013C5 RID: 5061
		High
	}
}
