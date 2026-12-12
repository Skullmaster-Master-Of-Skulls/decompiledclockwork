using System;
using System.Collections.Generic;

namespace System.Web.Mvc
{
	/// <summary>Defines the contract for temporary-data providers that store data that is viewed on the next request.</summary>
	// Token: 0x020001CD RID: 461
	public interface ITempDataProvider
	{
		/// <summary>Loads the temporary data.</summary>
		/// <returns>The temporary data.</returns>
		/// <param name="controllerContext">The controller context.</param>
		// Token: 0x06000D9C RID: 3484
		IDictionary<string, object> LoadTempData(ControllerContext controllerContext);

		/// <summary>Saves the temporary data.</summary>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="values">The values.</param>
		// Token: 0x06000D9D RID: 3485
		void SaveTempData(ControllerContext controllerContext, IDictionary<string, object> values);
	}
}
