using System;
using System.Runtime.CompilerServices;

namespace System.Web
{
	/// <summary>Serves as the base class for classes that contain methods for setting cache-specific HTTP headers and for controlling the ASP.NET page output cache.</summary>
	// Token: 0x02000026 RID: 38
	[TypeForwardedFrom("System.Web.Abstractions, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public abstract class HttpCachePolicyBase
	{
		/// <summary>When overridden in a derived class, gets the list of <see langword="Content-Encoding" /> headers that are used to vary the output cache.</summary>
		/// <returns>The <see langword="Content-Encoding" /> headers that are used to select the cached response.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000216 RID: 534 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual HttpCacheVaryByContentEncodings VaryByContentEncodings
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the list of all HTTP headers that are used to vary cache output.</summary>
		/// <returns>The HTTP headers that are used to select the cached response.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000217 RID: 535 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual HttpCacheVaryByHeaders VaryByHeaders
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the list of parameters that are received by an HTTP <see langword="GET" /> or <see langword="POST" /> verb that affect caching.</summary>
		/// <returns>The cache-control parameters that are used to select the cached response.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000218 RID: 536 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual HttpCacheVaryByParams VaryByParams
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, registers a validation callback for the current response.</summary>
		/// <param name="handler">The object that will handle the request.</param>
		/// <param name="data">The user-supplied data that is passed to the <see cref="M:System.Web.HttpCachePolicyWrapper.AddValidationCallback(System.Web.HttpCacheValidateHandler,System.Object)" /> delegate.</param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x06000219 RID: 537 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void AddValidationCallback(HttpCacheValidateHandler handler, object data)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, appends the specified text to the <see langword="Cache-Control" /> HTTP header.</summary>
		/// <param name="extension">The text to append to the <see langword="Cache-Control" /> header.</param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x0600021A RID: 538 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void AppendCacheExtension(string extension)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, makes the response available in the browser history cache, regardless of the <see cref="T:System.Web.HttpCacheability" /> setting made on the server.</summary>
		/// <param name="allow">
		///       <see langword="true" /> to direct the client browser to store responses in the browser history cache; otherwise <see langword="false" />.</param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x0600021B RID: 539 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void SetAllowResponseInBrowserHistory(bool allow)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, sets the <see langword="Cache-Control" /> header to the specified <see cref="T:System.Web.HttpCacheability" /> value.</summary>
		/// <param name="cacheability">The <see cref="T:System.Web.HttpCacheability" /> enumeration value to set the header to.</param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x0600021C RID: 540 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void SetCacheability(HttpCacheability cacheability)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, sets the <see langword="Cache-Control" /> header to the specified <see cref="T:System.Web.HttpCacheability" /> value and appends an extension to the directive.</summary>
		/// <param name="cacheability">The <see cref="T:System.Web.HttpCacheability" /> enumeration value to set the header to.</param>
		/// <param name="field">The cache-control extension to add to the header.</param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x0600021D RID: 541 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void SetCacheability(HttpCacheability cacheability, string field)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, sets the <see langword="ETag" /> HTTP header to the specified string.</summary>
		/// <param name="etag">The text to use for the <see langword="ETag" /> header.</param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x0600021E RID: 542 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void SetETag(string etag)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, sets the <see langword="ETag" /> HTTP header based on the time stamps of the handler's file dependencies.</summary>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x0600021F RID: 543 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void SetETagFromFileDependencies()
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, sets the <see langword="Expires" /> HTTP header to an absolute date and time.</summary>
		/// <param name="date">The absolute expiration time.</param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x06000220 RID: 544 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void SetExpires(DateTime date)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, sets the <see langword="Last-Modified" /> HTTP header to the specified date and time.</summary>
		/// <param name="date">The date-time value to set the <see langword="Last-Modified" /> header to.</param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x06000221 RID: 545 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void SetLastModified(DateTime date)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, sets the <see langword="Last-Modified" /> HTTP header based on the time stamps of the handler's file dependencies.</summary>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x06000222 RID: 546 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void SetLastModifiedFromFileDependencies()
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, sets the <see langword="Cache-Control: max-age" /> HTTP header to the specified time span.</summary>
		/// <param name="delta">The time span to set the <see langword="Cache-Control: max-age" /> header to.</param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x06000223 RID: 547 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void SetMaxAge(TimeSpan delta)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, stops all origin-server caching for the current response.</summary>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x06000224 RID: 548 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void SetNoServerCaching()
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, sets the <see langword="Cache-Control: no-store" /> HTTP header.</summary>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x06000225 RID: 549 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void SetNoStore()
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, sets the <see langword="Cache-Control: no-transform" /> HTTP header.</summary>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x06000226 RID: 550 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void SetNoTransforms()
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, specifies whether the response contains the <see langword="vary:*" /> header when caching varies by parameters.</summary>
		/// <param name="omit">
		///       <see langword="true" /> to direct the <see cref="T:System.Web.HttpCachePolicy" /> object not to use the * value for its <see cref="P:System.Web.HttpCachePolicy.VaryByHeaders" /> property; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x06000227 RID: 551 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void SetOmitVaryStar(bool omit)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, sets the <see langword="Cache-Control: s-maxage" /> HTTP header to the specified time span.</summary>
		/// <param name="delta">The time span to set the <see langword="Cache-Control: s-maxage" /> header to.</param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x06000228 RID: 552 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void SetProxyMaxAge(TimeSpan delta)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, sets the <see langword="Cache-Control" /> HTTP header to either the <see langword="must-revalidate" /> or the <see langword="proxy-revalidate" /> directives, based on the specified enumeration value.</summary>
		/// <param name="revalidation">The <see cref="T:System.Web.HttpCacheRevalidation" /> enumeration value to set the <see langword="Cache-Control" /> header to.</param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x06000229 RID: 553 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void SetRevalidation(HttpCacheRevalidation revalidation)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, sets cache expiration to absolute or sliding.</summary>
		/// <param name="slide">
		///       <see langword="true" /> to set a sliding cache expiration, or <see langword="false" /> to set an absolute cache expiration.</param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x0600022A RID: 554 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void SetSlidingExpiration(bool slide)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, specifies whether the ASP.NET cache should ignore HTTP <see langword="Cache-Control" /> headers that are sent by the client that invalidate the cache.</summary>
		/// <param name="validUntilExpires">
		///       <see langword="true" /> to specify that ASP.NET should ignore <see langword="Cache-Control" /> invalidation headers; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x0600022B RID: 555 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void SetValidUntilExpires(bool validUntilExpires)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, specifies a text string to vary cached output responses by.</summary>
		/// <param name="custom">The text string to vary cached output by.</param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x0600022C RID: 556 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void SetVaryByCustom(string custom)
		{
			throw new NotImplementedException();
		}
	}
}
