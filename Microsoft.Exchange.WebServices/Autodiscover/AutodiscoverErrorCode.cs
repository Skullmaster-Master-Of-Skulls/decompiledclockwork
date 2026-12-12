using System;

namespace Microsoft.Exchange.WebServices.Autodiscover
{
	/// <summary>
	/// Defines the error codes that can be returned by the Autodiscover service.
	/// </summary>
	// Token: 0x020001E5 RID: 485
	public enum AutodiscoverErrorCode
	{
		/// <summary>
		/// There was no Error.
		/// </summary>
		// Token: 0x04000D34 RID: 3380
		NoError,
		/// <summary>
		/// The caller must follow the e-mail address redirection that was returned by Autodiscover.
		/// </summary>
		// Token: 0x04000D35 RID: 3381
		RedirectAddress,
		/// <summary>
		/// The caller must follow the URL redirection that was returned by Autodiscover.
		/// </summary>
		// Token: 0x04000D36 RID: 3382
		RedirectUrl,
		/// <summary>
		/// The user that was passed in the request is invalid.
		/// </summary>
		// Token: 0x04000D37 RID: 3383
		InvalidUser,
		/// <summary>
		/// The request is invalid.
		/// </summary>
		// Token: 0x04000D38 RID: 3384
		InvalidRequest,
		/// <summary>
		/// A specified setting is invalid.
		/// </summary>
		// Token: 0x04000D39 RID: 3385
		InvalidSetting,
		/// <summary>
		/// A specified setting is not available.
		/// </summary>
		// Token: 0x04000D3A RID: 3386
		SettingIsNotAvailable,
		/// <summary>
		/// The server is too busy to process the request.
		/// </summary>
		// Token: 0x04000D3B RID: 3387
		ServerBusy,
		/// <summary>
		/// The requested domain is not valid.
		/// </summary>
		// Token: 0x04000D3C RID: 3388
		InvalidDomain,
		/// <summary>
		/// The organization is not federated.
		/// </summary>
		// Token: 0x04000D3D RID: 3389
		NotFederated,
		/// <summary>
		/// Internal server error.
		/// </summary>
		// Token: 0x04000D3E RID: 3390
		InternalServerError
	}
}
