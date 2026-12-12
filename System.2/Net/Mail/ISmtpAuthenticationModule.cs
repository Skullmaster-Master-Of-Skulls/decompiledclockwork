using System;
using System.Security.Authentication.ExtendedProtection;

namespace System.Net.Mail
{
	// Token: 0x02000267 RID: 615
	internal interface ISmtpAuthenticationModule
	{
		// Token: 0x0600170F RID: 5903
		Authorization Authenticate(string challenge, NetworkCredential credentials, object sessionCookie, string spn, ChannelBinding channelBindingToken);

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06001710 RID: 5904
		string AuthenticationType { get; }

		// Token: 0x06001711 RID: 5905
		void CloseContext(object sessionCookie);
	}
}
