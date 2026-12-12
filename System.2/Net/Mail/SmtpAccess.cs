using System;

namespace System.Net.Mail
{
	/// <summary>Specifies the level of access allowed to a Simple Mail Transport Protocol (SMTP) server.</summary>
	// Token: 0x02000290 RID: 656
	public enum SmtpAccess
	{
		/// <summary>No access to an SMTP host.</summary>
		// Token: 0x04001847 RID: 6215
		None,
		/// <summary>Connection to an SMTP host on the default port (port 25).</summary>
		// Token: 0x04001848 RID: 6216
		Connect,
		/// <summary>Connection to an SMTP host on any port.</summary>
		// Token: 0x04001849 RID: 6217
		ConnectToUnrestrictedPort
	}
}
