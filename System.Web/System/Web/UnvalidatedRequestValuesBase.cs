using System;
using System.Collections.Specialized;

namespace System.Web
{
	/// <summary>Serves as the base class for classes that provide access to HTTP request values without triggering ASP.NET request validation.</summary>
	// Token: 0x02000050 RID: 80
	public abstract class UnvalidatedRequestValuesBase
	{
		/// <summary>When overridden in a derived class, gets the collection of form variables that the client submitted, without triggering ASP.NET request validation.</summary>
		/// <returns>The form variables from the HTTP request.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x17000277 RID: 631
		// (get) Token: 0x060005AC RID: 1452 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual NameValueCollection Form
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the collection of HTTP query string variables that the client submitted, without triggering ASP.NET request validation.</summary>
		/// <returns>The collection of query string variables sent by the client.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x17000278 RID: 632
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual NameValueCollection QueryString
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the collection of HTTP headers that the client sent, without triggering ASP.NET request validation.</summary>
		/// <returns>The headers from the HTTP request.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x17000279 RID: 633
		// (get) Token: 0x060005AE RID: 1454 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual NameValueCollection Headers
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the collection of cookies that the client sent, without triggering ASP.NET request validation.</summary>
		/// <returns>The cookies from the HTTP request.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x1700027A RID: 634
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual HttpCookieCollection Cookies
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the collection of files that the client uploaded, without triggering ASP.NET request validation.</summary>
		/// <returns>The files from the HTTP request.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x1700027B RID: 635
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual HttpFileCollectionBase Files
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the part of the requested URL that follows the website name, without triggering ASP.NET request validation.</summary>
		/// <returns>The part of the URL that follows the website name.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x1700027C RID: 636
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string RawUrl
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the virtual path of the requested resource without triggering ASP.NET request validation.</summary>
		/// <returns>The virtual path.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x1700027D RID: 637
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string Path
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets additional path information for a resource that has a URL extension, without triggering ASP.NET request validation.</summary>
		/// <returns>A string that contains additional path information for a resource.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x1700027E RID: 638
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string PathInfo
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the specified object from the <see cref="P:System.Web.HttpRequest.Form" />, <see cref="P:System.Web.HttpRequest.Cookies" />, <see cref="P:System.Web.HttpRequest.QueryString" />, or <see cref="P:System.Web.HttpRequest.ServerVariables" /> collection, without triggering ASP.NET request validation.</summary>
		/// <param name="field">The key of the object to retrieve.</param>
		/// <returns>The object specified by the <paramref name="field" /> parameter.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x1700027F RID: 639
		public virtual string this[string field]
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the URL data for the request without triggering request validation.</summary>
		/// <returns>An object that contains the URL data for the request.</returns>
		/// <exception cref="T:System.NotImplementedException">The property is not implemented.</exception>
		// Token: 0x17000280 RID: 640
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual Uri Url
		{
			get
			{
				throw new NotImplementedException();
			}
		}
	}
}
