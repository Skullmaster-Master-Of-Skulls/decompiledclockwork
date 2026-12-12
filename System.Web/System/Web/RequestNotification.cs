using System;

namespace System.Web
{
	/// <summary>Indicates when events and other life-cycle events occur while a <see cref="T:System.Web.HttpApplication" /> request is being processed.</summary>
	// Token: 0x020000ED RID: 237
	[Flags]
	public enum RequestNotification
	{
		/// <summary>Indicates that the <see cref="E:System.Web.HttpApplication.BeginRequest" /> event was raised for the request and is processing.</summary>
		// Token: 0x0400057C RID: 1404
		BeginRequest = 1,
		/// <summary>Indicates that the <see cref="E:System.Web.HttpApplication.AuthenticateRequest" /> event was raised for the request and is processing.</summary>
		// Token: 0x0400057D RID: 1405
		AuthenticateRequest = 2,
		/// <summary>Indicates that the <see cref="E:System.Web.HttpApplication.AuthorizeRequest" /> event was raised for the request and is processing.</summary>
		// Token: 0x0400057E RID: 1406
		AuthorizeRequest = 4,
		/// <summary>Indicates that the <see cref="E:System.Web.HttpApplication.ResolveRequestCache" /> event was raised for the request and is processing.</summary>
		// Token: 0x0400057F RID: 1407
		ResolveRequestCache = 8,
		/// <summary>Indicates that the <see cref="E:System.Web.HttpApplication.MapRequestHandler" /> event was raised for the request and is processing.</summary>
		// Token: 0x04000580 RID: 1408
		MapRequestHandler = 16,
		/// <summary>Indicates that the <see cref="E:System.Web.HttpApplication.AcquireRequestState" /> event was raised for the request and is processing.</summary>
		// Token: 0x04000581 RID: 1409
		AcquireRequestState = 32,
		/// <summary>Indicates a point in the application life cycle just before the handler that processes the request is mapped.</summary>
		// Token: 0x04000582 RID: 1410
		PreExecuteRequestHandler = 64,
		/// <summary>Indicates that the handler that is mapped to the requested resource is being invoked to process the request.</summary>
		// Token: 0x04000583 RID: 1411
		ExecuteRequestHandler = 128,
		/// <summary>Indicates that the <see cref="E:System.Web.HttpApplication.ReleaseRequestState" /> event was raised for the request and is processing.</summary>
		// Token: 0x04000584 RID: 1412
		ReleaseRequestState = 256,
		/// <summary>Indicates that the <see cref="E:System.Web.HttpApplication.UpdateRequestCache" /> event was raised for the request and is processing.</summary>
		// Token: 0x04000585 RID: 1413
		UpdateRequestCache = 512,
		/// <summary>Indicates that the <see cref="E:System.Web.HttpApplication.LogRequest" /> event was raised for the request and is processing.</summary>
		// Token: 0x04000586 RID: 1414
		LogRequest = 1024,
		/// <summary>Indicates that the <see cref="E:System.Web.HttpApplication.EndRequest" /> event was raised for the request and is processing.</summary>
		// Token: 0x04000587 RID: 1415
		EndRequest = 2048,
		/// <summary>Indicates that processing of the request is complete and that the response is being sent.</summary>
		// Token: 0x04000588 RID: 1416
		SendResponse = 536870912
	}
}
