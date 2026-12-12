using System;

namespace System.Web
{
	/// <summary>Provides module initialization and disposal events to the implementing class.</summary>
	// Token: 0x020000D1 RID: 209
	public interface IHttpModule
	{
		/// <summary>Initializes a module and prepares it to handle requests.</summary>
		/// <param name="context">An <see cref="T:System.Web.HttpApplication" /> that provides access to the methods, properties, and events common to all application objects within an ASP.NET application </param>
		// Token: 0x06000DE5 RID: 3557
		void Init(HttpApplication context);

		/// <summary>Disposes of the resources (other than memory) used by the module that implements <see cref="T:System.Web.IHttpModule" />.</summary>
		// Token: 0x06000DE6 RID: 3558
		void Dispose();
	}
}
