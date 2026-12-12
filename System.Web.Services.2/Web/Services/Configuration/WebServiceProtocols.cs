using System;

namespace System.Web.Services.Configuration
{
	/// <summary>Specifies the transmission protocols that are used to decrypt data sent from a client browser in the HTTP request.</summary>
	// Token: 0x02000023 RID: 35
	[Flags]
	public enum WebServiceProtocols
	{
		/// <summary>Unknown protocol.</summary>
		// Token: 0x0400022F RID: 559
		Unknown = 0,
		/// <summary>The HTTP SOAP protocol.</summary>
		// Token: 0x04000230 RID: 560
		HttpSoap = 1,
		/// <summary>The HTTP GET protocol.</summary>
		// Token: 0x04000231 RID: 561
		HttpGet = 2,
		/// <summary>The HTTP POST protocol.</summary>
		// Token: 0x04000232 RID: 562
		HttpPost = 4,
		/// <summary>The Web Services Documentation protocol.</summary>
		// Token: 0x04000233 RID: 563
		Documentation = 8,
		/// <summary>The HTTP POST LOCALHOST protocol.</summary>
		// Token: 0x04000234 RID: 564
		HttpPostLocalhost = 16,
		/// <summary>The HTTP SOAP version 1.2 protocol.</summary>
		// Token: 0x04000235 RID: 565
		HttpSoap12 = 32,
		/// <summary>Any version of the HTTP SOAP protocol.</summary>
		// Token: 0x04000236 RID: 566
		AnyHttpSoap = 33
	}
}
