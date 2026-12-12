using System;

namespace System.Web.Mvc
{
	/// <summary>Defines the methods that are required for an authorization filter.</summary>
	// Token: 0x020000FF RID: 255
	public interface IAuthorizationFilter
	{
		/// <summary>Called when authorization is required.</summary>
		/// <param name="filterContext">The filter context.</param>
		// Token: 0x0600068C RID: 1676
		void OnAuthorization(AuthorizationContext filterContext);
	}
}
