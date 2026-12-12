using System;

namespace System.Web.Hosting
{
	/// <summary>Defines an interface that can be implemented in a type in order to preload the type in an ASP.NET application that is running on IIS 7.0. </summary>
	// Token: 0x020007BA RID: 1978
	public interface IProcessHostPreloadClient
	{
		/// <summary>Provides initialization data that is required in order to preload the application.</summary>
		/// <param name="parameters">Data to initialize the application. This parameter can be <see langword="null" /> or an empty array.</param>
		// Token: 0x06005EF1 RID: 24305
		void Preload(string[] parameters);
	}
}
