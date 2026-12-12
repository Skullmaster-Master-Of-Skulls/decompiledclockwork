using System;
using System.Runtime.CompilerServices;

namespace System.Web
{
	/// <summary>Encapsulates the HTTP intrinsic object that contains methods for setting cache-specific HTTP headers and for controlling the ASP.NET page output cache.</summary>
	// Token: 0x02000027 RID: 39
	[TypeForwardedFrom("System.Web.Abstractions, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public class HttpCachePolicyWrapper : HttpCachePolicyBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.HttpCachePolicyWrapper" /> class. </summary>
		/// <param name="httpCachePolicy">The object that this wrapper class provides access to.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="httpCachePolicy" /> is <see langword="null" />.</exception>
		// Token: 0x0600022E RID: 558 RVA: 0x00004AD2 File Offset: 0x00002CD2
		public HttpCachePolicyWrapper(HttpCachePolicy httpCachePolicy)
		{
			if (httpCachePolicy == null)
			{
				throw new ArgumentNullException("httpCachePolicy");
			}
			this._httpCachePolicy = httpCachePolicy;
		}

		/// <summary>Gets the list of <see langword="Content-Encoding" /> headers that will be used to vary the output cache.</summary>
		/// <returns>An object that specifies which <see langword="Content-Encoding" /> headers are used to select the cached response.</returns>
		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600022F RID: 559 RVA: 0x00004AEF File Offset: 0x00002CEF
		public override HttpCacheVaryByContentEncodings VaryByContentEncodings
		{
			get
			{
				return this._httpCachePolicy.VaryByContentEncodings;
			}
		}

		/// <summary>Gets the list of all HTTP headers that will be used to vary cache output.</summary>
		/// <returns>An object that specifies which HTTP headers are used to select the cached response.</returns>
		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000230 RID: 560 RVA: 0x00004AFC File Offset: 0x00002CFC
		public override HttpCacheVaryByHeaders VaryByHeaders
		{
			get
			{
				return this._httpCachePolicy.VaryByHeaders;
			}
		}

		/// <summary>Gets the list of parameters received by an HTTP <see langword="GET" /> or HTTP <see langword="POST" /> that affect caching.</summary>
		/// <returns>An object that specifies which cache-control parameters are used to select the cached response.</returns>
		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000231 RID: 561 RVA: 0x00004B09 File Offset: 0x00002D09
		public override HttpCacheVaryByParams VaryByParams
		{
			get
			{
				return this._httpCachePolicy.VaryByParams;
			}
		}

		/// <summary>Registers a validation callback for the current response.</summary>
		/// <param name="handler">The object that will handle the request.</param>
		/// <param name="data">The user-supplied data that is passed to the <see cref="M:System.Web.HttpCachePolicyWrapper.AddValidationCallback(System.Web.HttpCacheValidateHandler,System.Object)" /> delegate.</param>
		/// <exception cref="T:System.ArgumentNullException">The specified <paramref name="handler" /> is <see langword="null" />. </exception>
		// Token: 0x06000232 RID: 562 RVA: 0x00004B16 File Offset: 0x00002D16
		public override void AddValidationCallback(HttpCacheValidateHandler handler, object data)
		{
			this._httpCachePolicy.AddValidationCallback(handler, data);
		}

		/// <summary>Appends the specified text to the <see langword="Cache-Control" /> HTTP header.</summary>
		/// <param name="extension">The text to append to the <see langword="Cache-Control" /> header.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="extension" /> is <see langword="null" />. </exception>
		// Token: 0x06000233 RID: 563 RVA: 0x00004B25 File Offset: 0x00002D25
		public override void AppendCacheExtension(string extension)
		{
			this._httpCachePolicy.AppendCacheExtension(extension);
		}

		/// <summary>Makes the response available in the browser history cache, regardless of the <see cref="T:System.Web.HttpCacheability" /> setting made on the server.</summary>
		/// <param name="allow">
		///       <see langword="true" /> to direct the client browser to store responses in the browser history cache; otherwise <see langword="false" />. The default is <see langword="false" />.</param>
		// Token: 0x06000234 RID: 564 RVA: 0x00004B33 File Offset: 0x00002D33
		public override void SetAllowResponseInBrowserHistory(bool allow)
		{
			this._httpCachePolicy.SetAllowResponseInBrowserHistory(allow);
		}

		/// <summary>Sets the <see langword="Cache-Control" /> header to the specified <see cref="T:System.Web.HttpCacheability" /> value.</summary>
		/// <param name="cacheability">The <see cref="T:System.Web.HttpCacheability" /> enumeration value to set the header to.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="cacheability" /> is not one of the enumeration values. </exception>
		// Token: 0x06000235 RID: 565 RVA: 0x00004B41 File Offset: 0x00002D41
		public override void SetCacheability(HttpCacheability cacheability)
		{
			this._httpCachePolicy.SetCacheability(cacheability);
		}

		/// <summary>Sets the <see langword="Cache-Control" /> header to the specified <see cref="T:System.Web.HttpCacheability" /> value and appends an extension to the directive.</summary>
		/// <param name="cacheability">The <see cref="T:System.Web.HttpCacheability" /> enumeration value to set the header to.</param>
		/// <param name="field">The cache-control extension to add to the header.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="field" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="cacheability" /> is not <see cref="F:System.Web.HttpCacheability.Private" /> or <see cref="F:System.Web.HttpCacheability.NoCache" />. </exception>
		// Token: 0x06000236 RID: 566 RVA: 0x00004B4F File Offset: 0x00002D4F
		public override void SetCacheability(HttpCacheability cacheability, string field)
		{
			this._httpCachePolicy.SetCacheability(cacheability, field);
		}

		/// <summary>Sets the <see langword="ETag" /> HTTP header to the specified string.</summary>
		/// <param name="etag">The text to use for the <see langword="ETag" /> header.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="etag" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.InvalidOperationException">The <see langword="ETag" /> header has already been set. - or -The <see cref="M:System.Web.HttpCachePolicy.SetETagFromFileDependencies" /> method has already been called.</exception>
		// Token: 0x06000237 RID: 567 RVA: 0x00004B5E File Offset: 0x00002D5E
		public override void SetETag(string etag)
		{
			this._httpCachePolicy.SetETag(etag);
		}

		/// <summary>Sets the <see langword="ETag" /> HTTP header based on the time stamps of the handler's file dependencies.</summary>
		/// <exception cref="T:System.InvalidOperationException">The <see langword="ETag" /> header has already been set. </exception>
		// Token: 0x06000238 RID: 568 RVA: 0x00004B6C File Offset: 0x00002D6C
		public override void SetETagFromFileDependencies()
		{
			this._httpCachePolicy.SetETagFromFileDependencies();
		}

		/// <summary>Sets the <see langword="Expires" /> HTTP header to an absolute date and time.</summary>
		/// <param name="date">The absolute expiration time.</param>
		// Token: 0x06000239 RID: 569 RVA: 0x00004B79 File Offset: 0x00002D79
		public override void SetExpires(DateTime date)
		{
			this._httpCachePolicy.SetExpires(date);
		}

		/// <summary>Sets the <see langword="Last-Modified" /> HTTP header to the specified date and time.</summary>
		/// <param name="date">The date-time value to set the <see langword="Last-Modified" /> header to.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="date" /> is later than the current <see langword="DateTime" />. </exception>
		// Token: 0x0600023A RID: 570 RVA: 0x00004B87 File Offset: 0x00002D87
		public override void SetLastModified(DateTime date)
		{
			this._httpCachePolicy.SetLastModified(date);
		}

		/// <summary>Sets the <see langword="Last-Modified" /> HTTP header based on the time stamps of the handler's file dependencies.</summary>
		// Token: 0x0600023B RID: 571 RVA: 0x00004B95 File Offset: 0x00002D95
		public override void SetLastModifiedFromFileDependencies()
		{
			this._httpCachePolicy.SetLastModifiedFromFileDependencies();
		}

		/// <summary>Sets the <see langword="Cache-Control: max-age" /> HTTP header to the specified time span.</summary>
		/// <param name="delta">The time span to set the <see langword="Cache" />-<see langword="Control: max-age" /> header to.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="delta" /> is less than 0 or greater than one year. </exception>
		// Token: 0x0600023C RID: 572 RVA: 0x00004BA2 File Offset: 0x00002DA2
		public override void SetMaxAge(TimeSpan delta)
		{
			this._httpCachePolicy.SetMaxAge(delta);
		}

		/// <summary>Stops all origin-server caching for the current response.</summary>
		// Token: 0x0600023D RID: 573 RVA: 0x00004BB0 File Offset: 0x00002DB0
		public override void SetNoServerCaching()
		{
			this._httpCachePolicy.SetNoServerCaching();
		}

		/// <summary>Sets the <see langword="Cache-Control: no-store" /> HTTP header.</summary>
		// Token: 0x0600023E RID: 574 RVA: 0x00004BBD File Offset: 0x00002DBD
		public override void SetNoStore()
		{
			this._httpCachePolicy.SetNoStore();
		}

		/// <summary>Sets the <see langword="Cache-Control: no-transform" /> HTTP header.</summary>
		// Token: 0x0600023F RID: 575 RVA: 0x00004BCA File Offset: 0x00002DCA
		public override void SetNoTransforms()
		{
			this._httpCachePolicy.SetNoTransforms();
		}

		/// <summary>Specifies whether the response contains the <see langword="vary:*" /> header when varying by parameters.</summary>
		/// <param name="omit">
		///       <see langword="true" /> to direct the <see cref="T:System.Web.HttpCachePolicy" /> object to not use the * value for its <see cref="P:System.Web.HttpCachePolicy.VaryByHeaders" /> property; otherwise, <see langword="false" />.</param>
		// Token: 0x06000240 RID: 576 RVA: 0x00004BD7 File Offset: 0x00002DD7
		public override void SetOmitVaryStar(bool omit)
		{
			this._httpCachePolicy.SetOmitVaryStar(omit);
		}

		/// <summary>Sets the <see langword="Cache-Control: s-maxage" /> HTTP header to the specified time span.</summary>
		/// <param name="delta">The time span to set the <see langword="Cache-Control: s-maxage" /> header to.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="delta" /> is less than 0. </exception>
		// Token: 0x06000241 RID: 577 RVA: 0x00004BE5 File Offset: 0x00002DE5
		public override void SetProxyMaxAge(TimeSpan delta)
		{
			this._httpCachePolicy.SetProxyMaxAge(delta);
		}

		/// <summary>Sets the <see langword="Cache-Control" /> HTTP header to either the <see langword="must-revalidate" /> or the <see langword="proxy-revalidate" /> directives, based on the specified enumeration value.</summary>
		/// <param name="revalidation">The <see cref="T:System.Web.HttpCacheRevalidation" /> enumeration value to set the <see langword="Cache-Control" /> header to.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="revalidation" /> is not one of the enumeration values. </exception>
		// Token: 0x06000242 RID: 578 RVA: 0x00004BF3 File Offset: 0x00002DF3
		public override void SetRevalidation(HttpCacheRevalidation revalidation)
		{
			this._httpCachePolicy.SetRevalidation(revalidation);
		}

		/// <summary>Sets cache expiration to absolute or sliding.</summary>
		/// <param name="slide">
		///       <see langword="true" /> to set a sliding cache expiration, and false to set an absolute cache expiration.</param>
		// Token: 0x06000243 RID: 579 RVA: 0x00004C01 File Offset: 0x00002E01
		public override void SetSlidingExpiration(bool slide)
		{
			this._httpCachePolicy.SetSlidingExpiration(slide);
		}

		/// <summary>Specifies whether the ASP.NET cache should ignore HTTP <see langword="Cache-Control" /> headers sent by the client that invalidate the cache.</summary>
		/// <param name="validUntilExpires">
		///       <see langword="true" /> to specify that ASP.NET should ignore <see langword="Cache-Control" /> invalidation headers; otherwise, <see langword="false" />.</param>
		// Token: 0x06000244 RID: 580 RVA: 0x00004C0F File Offset: 0x00002E0F
		public override void SetValidUntilExpires(bool validUntilExpires)
		{
			this._httpCachePolicy.SetValidUntilExpires(validUntilExpires);
		}

		/// <summary>Specifies a text string to vary cached output responses by.</summary>
		/// <param name="custom">The text string to vary cached output by.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="custom" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="M:System.Web.HttpCachePolicy.SetVaryByCustom(System.String)" /> method has already been called. </exception>
		// Token: 0x06000245 RID: 581 RVA: 0x00004C1D File Offset: 0x00002E1D
		public override void SetVaryByCustom(string custom)
		{
			this._httpCachePolicy.SetVaryByCustom(custom);
		}

		// Token: 0x04000109 RID: 265
		private HttpCachePolicy _httpCachePolicy;
	}
}
