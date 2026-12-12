using System;
using System.Web.Mvc.Properties;

namespace System.Web.Mvc
{
	/// <summary>Represents an attribute that forces an unsecured HTTP request to be re-sent over HTTPS.</summary>
	// Token: 0x0200014C RID: 332
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
	public class RequireHttpsAttribute : FilterAttribute, IAuthorizationFilter
	{
		/// <summary>Determines whether a request is secured (HTTPS) and, if it is not, calls the <see cref="M:System.Web.Mvc.RequireHttpsAttribute.HandleNonHttpsRequest(System.Web.Mvc.AuthorizationContext)" /> method.</summary>
		/// <param name="filterContext">An object that encapsulates information that is required in order to use the <see cref="T:System.Web.Mvc.RequireHttpsAttribute" /> attribute.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="filterContext" /> parameter is null.</exception>
		// Token: 0x0600088E RID: 2190 RVA: 0x0001797A File Offset: 0x00015B7A
		public virtual void OnAuthorization(AuthorizationContext filterContext)
		{
			if (filterContext == null)
			{
				throw new ArgumentNullException("filterContext");
			}
			if (!filterContext.HttpContext.Request.IsSecureConnection)
			{
				this.HandleNonHttpsRequest(filterContext);
			}
		}

		/// <summary>Handles unsecured HTTP requests that are sent to the action method.</summary>
		/// <param name="filterContext">An object that encapsulates information that is required in order to use the <see cref="T:System.Web.Mvc.RequireHttpsAttribute" /> attribute.</param>
		/// <exception cref="T:System.InvalidOperationException">The HTTP request contains an invalid transfer method override. All GET requests are considered invalid.</exception>
		// Token: 0x0600088F RID: 2191 RVA: 0x000179A4 File Offset: 0x00015BA4
		protected virtual void HandleNonHttpsRequest(AuthorizationContext filterContext)
		{
			if (!string.Equals(filterContext.HttpContext.Request.HttpMethod, "GET", StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidOperationException(MvcResources.RequireHttpsAttribute_MustUseSsl);
			}
			string text = "https://" + filterContext.HttpContext.Request.Url.Host + filterContext.HttpContext.Request.RawUrl;
			filterContext.Result = new RedirectResult(text);
		}
	}
}
