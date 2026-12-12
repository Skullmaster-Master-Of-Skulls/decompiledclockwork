using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// TokenCredentials provides credentials if you already have a token.
	/// </summary>
	// Token: 0x020001D2 RID: 466
	public sealed class TokenCredentials : WSSecurityBasedCredentials
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.TokenCredentials" /> class.
		/// </summary>
		/// <param name="securityToken">The token.</param>
		// Token: 0x06001542 RID: 5442 RVA: 0x0003BBAC File Offset: 0x0003ABAC
		public TokenCredentials(string securityToken)
			: base(securityToken)
		{
			EwsUtilities.ValidateParam(securityToken, "securityToken");
		}

		/// <summary>
		/// This method is called to apply credentials to a service request before the request is made.
		/// </summary>
		/// <param name="request">The request.</param>
		// Token: 0x06001543 RID: 5443 RVA: 0x0003BBC0 File Offset: 0x0003ABC0
		internal override void PrepareWebRequest(IEwsHttpWebRequest request)
		{
			base.EwsUrl = request.RequestUri;
		}
	}
}
