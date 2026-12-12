using System;
using System.Collections.Specialized;

namespace System.Web
{
	/// <summary>Provides a wrapper class for the <see cref="T:System.Web.UnvalidatedRequestValuesBase" /> class, and provides access to HTTP request values without triggering ASP.NET request validation.</summary>
	// Token: 0x0200004F RID: 79
	public class UnvalidatedRequestValuesWrapper : UnvalidatedRequestValuesBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UnvalidatedRequestValuesWrapper" /> class.</summary>
		/// <param name="requestValues">The object that is passed to the constructor to initialize the class.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="requestValues" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060005A1 RID: 1441 RVA: 0x00007963 File Offset: 0x00005B63
		public UnvalidatedRequestValuesWrapper(UnvalidatedRequestValues requestValues)
		{
			if (requestValues == null)
			{
				throw new ArgumentNullException("requestValues");
			}
			this._requestValues = requestValues;
		}

		/// <summary>Gets the collection of form variables that the client submitted, without triggering ASP.NET request validation.</summary>
		/// <returns>The form variables from the HTTP request.</returns>
		// Token: 0x1700026D RID: 621
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x00007980 File Offset: 0x00005B80
		public override NameValueCollection Form
		{
			get
			{
				return this._requestValues.Form;
			}
		}

		/// <summary>Gets the collection of HTTP query string variables that the client submitted, without triggering ASP.NET request validation.</summary>
		/// <returns>The collection of query string variables sent by the client.</returns>
		// Token: 0x1700026E RID: 622
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x0000798D File Offset: 0x00005B8D
		public override NameValueCollection QueryString
		{
			get
			{
				return this._requestValues.QueryString;
			}
		}

		/// <summary>Gets the collection of HTTP headers that the client sent, without triggering ASP.NET request validation.</summary>
		/// <returns>The headers from the HTTP request.</returns>
		// Token: 0x1700026F RID: 623
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x0000799A File Offset: 0x00005B9A
		public override NameValueCollection Headers
		{
			get
			{
				return this._requestValues.Headers;
			}
		}

		/// <summary>Gets the collection of cookies that the client sent, without triggering ASP.NET request validation.</summary>
		/// <returns>The cookies from the HTTP request.</returns>
		// Token: 0x17000270 RID: 624
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x000079A7 File Offset: 0x00005BA7
		public override HttpCookieCollection Cookies
		{
			get
			{
				return this._requestValues.Cookies;
			}
		}

		/// <summary>Gets the collection of files that the client uploaded, without triggering ASP.NET request validation.</summary>
		/// <returns>The files from the HTTP request.</returns>
		// Token: 0x17000271 RID: 625
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x000079B4 File Offset: 0x00005BB4
		public override HttpFileCollectionBase Files
		{
			get
			{
				return new HttpFileCollectionWrapper(this._requestValues.Files);
			}
		}

		/// <summary>Gets the part of the requested URL that follows the website name, without triggering ASP.NET request validation.</summary>
		/// <returns>The part of the URL that follows the website name.</returns>
		// Token: 0x17000272 RID: 626
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x000079C6 File Offset: 0x00005BC6
		public override string RawUrl
		{
			get
			{
				return this._requestValues.RawUrl;
			}
		}

		/// <summary>Gets the virtual path of the requested resource without triggering ASP.NET request validation.</summary>
		/// <returns>The virtual path.</returns>
		// Token: 0x17000273 RID: 627
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x000079D3 File Offset: 0x00005BD3
		public override string Path
		{
			get
			{
				return this._requestValues.Path;
			}
		}

		/// <summary>Gets additional path information for a resource that has a URL extension, without triggering ASP.NET request validation.</summary>
		/// <returns>A string that contains additional path information for a resource.</returns>
		// Token: 0x17000274 RID: 628
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x000079E0 File Offset: 0x00005BE0
		public override string PathInfo
		{
			get
			{
				return this._requestValues.PathInfo;
			}
		}

		/// <summary>Gets the specified object from the <see cref="P:System.Web.HttpRequest.Form" />, <see cref="P:System.Web.HttpRequest.Cookies" />, <see cref="P:System.Web.HttpRequest.QueryString" />, or <see cref="P:System.Web.HttpRequest.ServerVariables" /> collection, without triggering ASP.NET request validation.</summary>
		/// <param name="field">The key of the object to retrieve.</param>
		/// <returns>The requested object, or <see langword="null" /> if the object is not found.</returns>
		// Token: 0x17000275 RID: 629
		public override string this[string field]
		{
			get
			{
				return this._requestValues[field];
			}
		}

		/// <summary>Gets the URL data for the request without triggering ASP.NET request validation.</summary>
		/// <returns>An object that contains the URL data for the request.</returns>
		// Token: 0x17000276 RID: 630
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x000079FB File Offset: 0x00005BFB
		public override Uri Url
		{
			get
			{
				return this._requestValues.Url;
			}
		}

		// Token: 0x04000153 RID: 339
		private readonly UnvalidatedRequestValues _requestValues;
	}
}
