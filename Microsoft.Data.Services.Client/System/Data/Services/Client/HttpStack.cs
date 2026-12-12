using System;

namespace System.Data.Services.Client
{
	/// <summary>Represents the type of HTTP implementation to use when accessing the data service.Supported only by the WCF Data Services 5.0 client for Silverlight.</summary>
	// Token: 0x0200003D RID: 61
	internal enum HttpStack
	{
		/// <summary>
		/// Automatically choose the HTTP stack
		/// When possible XmlHttp stack will be used, otherwise the Client stack will be used
		/// </summary>
		// Token: 0x0400021C RID: 540
		Auto
	}
}
