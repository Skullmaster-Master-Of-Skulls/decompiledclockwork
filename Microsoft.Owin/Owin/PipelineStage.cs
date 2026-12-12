using System;

namespace Owin
{
	/// <summary>
	/// An ordered list of known Asp.Net integrated pipeline stages. More details on the ASP.NET integrated pipeline can be found at http://msdn.microsoft.com/en-us/library/system.web.httpapplication.aspx
	/// </summary>
	// Token: 0x02000012 RID: 18
	public enum PipelineStage
	{
		/// <summary>
		/// Corresponds to the AuthenticateRequest stage of the ASP.NET integrated pipeline.
		/// </summary>
		// Token: 0x0400000C RID: 12
		Authenticate,
		/// <summary>
		/// Corresponds to the PostAuthenticateRequest stage of the ASP.NET integrated pipeline.
		/// </summary>
		// Token: 0x0400000D RID: 13
		PostAuthenticate,
		/// <summary>
		/// Corresponds to the AuthorizeRequest stage of the ASP.NET integrated pipeline.
		/// </summary>
		// Token: 0x0400000E RID: 14
		Authorize,
		/// <summary>
		/// Corresponds to the PostAuthorizeRequest stage of the ASP.NET integrated pipeline.
		/// </summary>
		// Token: 0x0400000F RID: 15
		PostAuthorize,
		/// <summary>
		/// Corresponds to the ResolveRequestCache stage of the ASP.NET integrated pipeline.
		/// </summary>
		// Token: 0x04000010 RID: 16
		ResolveCache,
		/// <summary>
		/// Corresponds to the PostResolveRequestCache stage of the ASP.NET integrated pipeline.
		/// </summary>
		// Token: 0x04000011 RID: 17
		PostResolveCache,
		/// <summary>
		/// Corresponds to the MapRequestHandler stage of the ASP.NET integrated pipeline.
		/// </summary>
		// Token: 0x04000012 RID: 18
		MapHandler,
		/// <summary>
		/// Corresponds to the PostMapRequestHandler stage of the ASP.NET integrated pipeline.
		/// </summary>
		// Token: 0x04000013 RID: 19
		PostMapHandler,
		/// <summary>
		/// Corresponds to the AcquireRequestState stage of the ASP.NET integrated pipeline.
		/// </summary>
		// Token: 0x04000014 RID: 20
		AcquireState,
		/// <summary>
		/// Corresponds to the PostAcquireRequestState stage of the ASP.NET integrated pipeline.
		/// </summary>
		// Token: 0x04000015 RID: 21
		PostAcquireState,
		/// <summary>
		/// Corresponds to the PreRequestHandlerExecute stage of the ASP.NET integrated pipeline.
		/// </summary>
		// Token: 0x04000016 RID: 22
		PreHandlerExecute
	}
}
