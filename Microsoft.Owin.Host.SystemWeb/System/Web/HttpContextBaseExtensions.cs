using System;
using System.Collections.Generic;
using Microsoft.Owin;
using Microsoft.Owin.Host.SystemWeb;

namespace System.Web
{
	/// <summary>
	/// Provides extension methods for <see cref="T:System.Web.HttpContextBase" />.
	/// </summary>
	// Token: 0x02000011 RID: 17
	public static class HttpContextBaseExtensions
	{
		// Token: 0x06000097 RID: 151 RVA: 0x000048AA File Offset: 0x00002AAA
		private static IDictionary<string, object> GetOwinEnvironment(this HttpContextBase context)
		{
			return (IDictionary<string, object>)context.Items[HttpContextItemKeys.OwinEnvironmentKey];
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Owin.IOwinContext" /> for the current request.
		/// </summary>
		/// <param name="context"></param>
		/// <returns></returns>
		// Token: 0x06000098 RID: 152 RVA: 0x000048C4 File Offset: 0x00002AC4
		public static IOwinContext GetOwinContext(this HttpContextBase context)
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
		// Token: 0x06000099 RID: 153 RVA: 0x000048EC File Offset: 0x00002AEC
		public static IOwinContext GetOwinContext(this HttpRequestBase request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			return request.RequestContext.HttpContext.GetOwinContext();
		}
	}
}
