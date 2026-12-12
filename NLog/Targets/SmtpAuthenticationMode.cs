using System;

namespace NLog.Targets
{
	/// <summary>
	/// SMTP authentication modes.
	/// </summary>
	// Token: 0x0200016D RID: 365
	public enum SmtpAuthenticationMode
	{
		/// <summary>
		/// No authentication.
		/// </summary>
		// Token: 0x040003C8 RID: 968
		None,
		/// <summary>
		/// Basic - username and password.
		/// </summary>
		// Token: 0x040003C9 RID: 969
		Basic,
		/// <summary>
		/// NTLM Authentication.
		/// </summary>
		// Token: 0x040003CA RID: 970
		Ntlm
	}
}
