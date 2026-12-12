using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http
{
	/// <summary>Represents an attribute that specifies which HTTP methods an action method will respond to.</summary>
	// Token: 0x02000020 RID: 32
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	public sealed class AcceptVerbsAttribute : Attribute, IActionHttpMethodProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.AcceptVerbsAttribute" /> class by using the action method it will respond to.</summary>
		/// <param name="method">The HTTP method that the action method will respond to.</param>
		// Token: 0x060000C0 RID: 192 RVA: 0x00004AC8 File Offset: 0x00002CC8
		public AcceptVerbsAttribute(string method)
			: this(new string[] { method })
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.AcceptVerbsAttribute" /> class by using a list of HTTP methods that the action method will respond to.</summary>
		/// <param name="methods">The HTTP methods that the action method will respond to.</param>
		// Token: 0x060000C1 RID: 193 RVA: 0x00004AF0 File Offset: 0x00002CF0
		public AcceptVerbsAttribute(params string[] methods)
		{
			Collection<HttpMethod> collection;
			if (methods == null)
			{
				collection = new Collection<HttpMethod>(new HttpMethod[0]);
			}
			else
			{
				collection = new Collection<HttpMethod>(methods.Select<string, HttpMethod>((string method) => HttpMethodHelper.GetHttpMethod(method)).ToArray<HttpMethod>());
			}
			this._httpMethods = collection;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00004B46 File Offset: 0x00002D46
		internal AcceptVerbsAttribute(params HttpMethod[] methods)
		{
			this._httpMethods = new Collection<HttpMethod>(methods);
		}

		/// <summary>Gets or sets the list of HTTP methods that the action method will respond to.</summary>
		/// <returns>Gets or sets the list of HTTP methods that the action method will respond to.</returns>
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00004B5A File Offset: 0x00002D5A
		public Collection<HttpMethod> HttpMethods
		{
			get
			{
				return this._httpMethods;
			}
		}

		// Token: 0x04000037 RID: 55
		private readonly Collection<HttpMethod> _httpMethods;
	}
}
