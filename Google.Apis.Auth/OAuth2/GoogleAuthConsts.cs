using System;

namespace Google.Apis.Auth.OAuth2
{
	/// <summary>
	/// Google OAuth2 constants.
	/// Canonical source for these URLs is: https://accounts.google.com/.well-known/openid-configuration
	/// </summary>
	// Token: 0x02000012 RID: 18
	public static class GoogleAuthConsts
	{
		/// <summary>The authorization code server URL.</summary>
		// Token: 0x04000022 RID: 34
		public const string AuthorizationUrl = "https://accounts.google.com/o/oauth2/auth";

		/// <summary>The OpenID Connect authorization code server URL.</summary>
		/// <remarks>
		/// Use of this <see cref="F:Google.Apis.Auth.OAuth2.GoogleAuthConsts.OidcAuthorizationUrl" /> is not 100% compatible with using
		/// <see cref="F:Google.Apis.Auth.OAuth2.GoogleAuthConsts.AuthorizationUrl" />, so they are two distinct URLs.
		/// Internally within this library only this more up-to-date <see cref="F:Google.Apis.Auth.OAuth2.GoogleAuthConsts.OidcAuthorizationUrl" /> is used.
		/// </remarks>
		// Token: 0x04000023 RID: 35
		public const string OidcAuthorizationUrl = "https://accounts.google.com/o/oauth2/v2/auth";

		/// <summary>The approval URL (used in the Windows solution as a callback).</summary>
		// Token: 0x04000024 RID: 36
		public const string ApprovalUrl = "https://accounts.google.com/o/oauth2/approval";

		/// <summary>The authorization token server URL.</summary>
		// Token: 0x04000025 RID: 37
		public const string TokenUrl = "https://accounts.google.com/o/oauth2/token";

		/// <summary>The OpenID Connect authorization token server URL.</summary>
		/// <remarks>
		/// Use of this <see cref="F:Google.Apis.Auth.OAuth2.GoogleAuthConsts.OidcTokenUrl" /> is not 100% compatible with using
		/// <see cref="F:Google.Apis.Auth.OAuth2.GoogleAuthConsts.TokenUrl" />, so they are two distinct URLs.
		/// Internally within this library only this more up-to-date <see cref="F:Google.Apis.Auth.OAuth2.GoogleAuthConsts.OidcTokenUrl" /> is used.
		/// </remarks>
		// Token: 0x04000026 RID: 38
		public const string OidcTokenUrl = "https://www.googleapis.com/oauth2/v4/token";

		/// <summary>The Compute Engine authorization token server URL</summary>
		// Token: 0x04000027 RID: 39
		public const string ComputeTokenUrl = "http://metadata/computeMetadata/v1/instance/service-accounts/default/token";

		/// <summary>The path to the Google revocation endpoint.</summary>
		// Token: 0x04000028 RID: 40
		public const string RevokeTokenUrl = "https://accounts.google.com/o/oauth2/revoke";

		/// <summary>Installed application redirect URI.</summary>
		// Token: 0x04000029 RID: 41
		public const string InstalledAppRedirectUri = "urn:ietf:wg:oauth:2.0:oob";

		/// <summary>Installed application localhost redirect URI.</summary>
		// Token: 0x0400002A RID: 42
		public const string LocalhostRedirectUri = "http://localhost";
	}
}
