using System;

namespace System.Web.Mvc
{
	/// <summary>Defines the methods that are required for a view engine.</summary>
	// Token: 0x02000064 RID: 100
	public interface IViewEngine
	{
		/// <summary>Finds the specified partial view by using the specified controller context.</summary>
		/// <returns>The partial view.</returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="partialViewName">The name of the partial view.</param>
		/// <param name="useCache">true to specify that the view engine returns the cached view, if a cached view exists; otherwise, false.</param>
		// Token: 0x060002A2 RID: 674
		ViewEngineResult FindPartialView(ControllerContext controllerContext, string partialViewName, bool useCache);

		/// <summary>Finds the specified view by using the specified controller context.</summary>
		/// <returns>The page view.</returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="viewName">The name of the view.</param>
		/// <param name="masterName">The name of the master.</param>
		/// <param name="useCache">true to specify that the view engine returns the cached view, if a cached view exists; otherwise, false.</param>
		// Token: 0x060002A3 RID: 675
		ViewEngineResult FindView(ControllerContext controllerContext, string viewName, string masterName, bool useCache);

		/// <summary>Releases the specified view by using the specified controller context.</summary>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="view">The view.</param>
		// Token: 0x060002A4 RID: 676
		void ReleaseView(ControllerContext controllerContext, IView view);
	}
}
