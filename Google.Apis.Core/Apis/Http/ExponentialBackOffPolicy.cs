using System;

namespace Google.Apis.Http
{
	/// <summary>
	/// Indicates if exponential back-off is used automatically on exceptions in a service requests and \ or when 503 
	/// responses is returned form the server.
	/// </summary>
	// Token: 0x02000027 RID: 39
	[Flags]
	public enum ExponentialBackOffPolicy
	{
		/// <summary>Exponential back-off is disabled.</summary>
		// Token: 0x04000056 RID: 86
		None = 0,
		/// <summary>Exponential back-off is enabled only for exceptions.</summary>
		// Token: 0x04000057 RID: 87
		Exception = 1,
		/// <summary>Exponential back-off is enabled only for 503 HTTP Status code.</summary>
		// Token: 0x04000058 RID: 88
		UnsuccessfulResponse503 = 2
	}
}
