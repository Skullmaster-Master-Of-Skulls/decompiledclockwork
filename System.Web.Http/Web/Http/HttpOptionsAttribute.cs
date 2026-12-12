using System;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http
{
	/// <summary>Represents an attribute that is used to restrict an HTTP method so that the method handles only HTTP OPTIONS requests.</summary>
	// Token: 0x020000B7 RID: 183
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	public sealed class HttpOptionsAttribute : Attribute, IActionHttpMethodProvider
	{
		/// <summary>Gets the http methods that correspond to this attribute.</summary>
		/// <returns>The http methods that correspond to this attribute.</returns>
		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x0000CDD9 File Offset: 0x0000AFD9
		public Collection<HttpMethod> HttpMethods
		{
			get
			{
				return HttpOptionsAttribute._supportedMethods;
			}
		}

		// Token: 0x04000130 RID: 304
		private static readonly Collection<HttpMethod> _supportedMethods = new Collection<HttpMethod>(new HttpMethod[] { HttpMethod.Options });
	}
}
