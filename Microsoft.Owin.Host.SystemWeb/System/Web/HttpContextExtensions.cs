using System;
using System.Collections.Generic;
using Microsoft.Owin;
using Microsoft.Owin.Host.SystemWeb;

namespace System.Web
{
	/// <summary>
	/// Provides extension methods for <see cref="T:System.Web.HttpContext" />.
	/// </summary>
	// Token: 0x02000013 RID: 19
	public static class HttpContextExtensions
	{
		// Token: 0x0600009B RID: 155 RVA: 0x00004918 File Offset: 0x00002B18
		private static IDictionary<string, object> GetOwinEnvironment(this HttpContext context)
		{
			return (IDictionary<string, object>)context.Items[HttpContextItemKeys.OwinEnvironmentKey];
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Owin.IOwinContext" /> for the current request.
		/// </summary>
		/// <param name="context"></param>
		/// <returns></returns>
		// Token: 0x0600009C RID: 156 RVA: 0x00004930 File Offset: 0x00002B30
		public static IOwinContext GetOwinContext(this HttpContext context)
		{
			IDictionary<string, object> owinEnvironment = context.GetOwinEnvironment();
			if (owinEnvironment == null)
			{
				throw new InvalidOperationException(Resources.HttpContext_OwinEnvironmentNotFound);
			}
			return new OwinContext(owinEnvironment);
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Owin.IOwinContext" /> for the current request.
		/// </summary>
		/// <param name="request"></param>
		/// <returns></returns>
		// Token: 0x0600009D RID: 157 RVA: 0x00004958 File Offset: 0x00002B58
		public static IOwinContext GetOwinContext(this HttpRequest request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			return request.RequestContext.HttpContext.GetOwinContext();
		}
	}
}
