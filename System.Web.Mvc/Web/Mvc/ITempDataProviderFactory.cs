using System;

namespace System.Web.Mvc
{
	/// <summary>Used to create an <see cref="T:System.Web.Mvc.ITempDataProvider" /> instance for the controller.</summary>
	// Token: 0x02000034 RID: 52
	public interface ITempDataProviderFactory
	{
		/// <summary>Creates an instance of <see cref="T:System.Web.Mvc.ITempDataProvider" /> for the controller.</summary>
		/// <returns>The created <see cref="T:System.Web.Mvc.ITempDataProvider" />.</returns>
		// Token: 0x0600010B RID: 267
		ITempDataProvider CreateInstance();
	}
}
