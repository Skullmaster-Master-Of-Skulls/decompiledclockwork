using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.Owin;
using Microsoft.Owin.Security;

namespace System.Net.Http
{
	/// <summary>Provides extension methods for the <see cref="T:System.Net.Http.HttpRequestMessage" /> class.</summary>
	// Token: 0x02000016 RID: 22
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class OwinHttpRequestMessageExtensions
	{
		/// <summary>Gets the OWIN context for the specified request.</summary>
		/// <returns>The OWIN environment for the specified context, if available; otherwise <see cref="null" />.</returns>
		/// <param name="request">The HTTP request message.</param>
		// Token: 0x060000AD RID: 173 RVA: 0x00004E0C File Offset: 0x0000300C
		public static IOwinContext GetOwinContext(this HttpRequestMessage request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			IOwinContext owinContext;
			IDictionary<string, object> dictionary;
			if (!request.Properties.TryGetValue<IOwinContext>("MS_OwinContext", out owinContext) && request.Properties.TryGetValue<IDictionary<string, object>>("MS_OwinEnvironment", out dictionary))
			{
				owinContext = new OwinContext(dictionary);
				request.SetOwinContext(owinContext);
				request.Properties.Remove("MS_OwinEnvironment");
			}
			return owinContext;
		}

		/// <summary>Sets the OWIN context for the specified request.</summary>
		/// <param name="request">The HTTP request message.</param>
		/// <param name="context">The OWIN context to set.</param>
		// Token: 0x060000AE RID: 174 RVA: 0x00004E6F File Offset: 0x0000306F
		public static void SetOwinContext(this HttpRequestMessage request, IOwinContext context)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			request.Properties["MS_OwinContext"] = context;
			request.Properties.Remove("MS_OwinEnvironment");
		}

		/// <summary>Gets the OWIN environment for the specified request.</summary>
		/// <returns>The OWIN environment for the specified request, if available; otherwise <see cref="null" />.</returns>
		/// <param name="request">The HTTP request message.</param>
		// Token: 0x060000AF RID: 175 RVA: 0x00004EB0 File Offset: 0x000030B0
		public static IDictionary<string, object> GetOwinEnvironment(this HttpRequestMessage request)
		{
			IOwinContext owinContext = request.GetOwinContext();
			if (owinContext == null)
			{
				return null;
			}
			return owinContext.Environment;
		}

		/// <summary>Sets the OWIN environment for the specified request.</summary>
		/// <param name="request">The HTTP request message.</param>
		/// <param name="environment">The OWIN environment to set.</param>
		// Token: 0x060000B0 RID: 176 RVA: 0x00004ECF File Offset: 0x000030CF
		public static void SetOwinEnvironment(this HttpRequestMessage request, IDictionary<string, object> environment)
		{
			request.SetOwinContext(new OwinContext(environment));
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00004EE0 File Offset: 0x000030E0
		internal static IAuthenticationManager GetAuthenticationManager(this HttpRequestMessage request)
		{
			IOwinContext owinContext = request.GetOwinContext();
			if (owinContext == null)
			{
				return null;
			}
			return owinContext.Authentication;
		}

		// Token: 0x0400002A RID: 42
		private const string OwinEnvironmentKey = "MS_OwinEnvironment";

		// Token: 0x0400002B RID: 43
		private const string OwinContextKey = "MS_OwinContext";
	}
}
