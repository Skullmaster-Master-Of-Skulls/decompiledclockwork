using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Caching;
using System.Web.Routing;

namespace System.Web
{
	/// <summary>Encapsulates the HTTP intrinsic object that provides HTTP-response information from an ASP.NET operation.</summary>
	// Token: 0x02000031 RID: 49
	[TypeForwardedFrom("System.Web.Abstractions, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public class HttpResponseWrapper : HttpResponseBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.HttpResponseWrapper" /> class.</summary>
		/// <param name="httpResponse">The object that this wrapper class provides access to.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="httpResponse" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060003CC RID: 972 RVA: 0x000054EF File Offset: 0x000036EF
		public HttpResponseWrapper(HttpResponse httpResponse)
		{
			if (httpResponse == null)
			{
				throw new ArgumentNullException("httpResponse");
			}
			this._httpResponse = httpResponse;
		}

		/// <summary>Gets or sets a value that indicates whether to buffer output and send it after the complete response has finished processing.</summary>
		/// <returns>
		///     <see langword="true" /> if the output is buffered; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060003CD RID: 973 RVA: 0x0000550C File Offset: 0x0000370C
		// (set) Token: 0x060003CE RID: 974 RVA: 0x00005519 File Offset: 0x00003719
		public override bool Buffer
		{
			get
			{
				return this._httpResponse.Buffer;
			}
			set
			{
				this._httpResponse.Buffer = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether to buffer output and send it after the complete page has finished processing.</summary>
		/// <returns>
		///     <see langword="true" /> if the output is buffered; otherwise <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060003CF RID: 975 RVA: 0x00005527 File Offset: 0x00003727
		// (set) Token: 0x060003D0 RID: 976 RVA: 0x00005534 File Offset: 0x00003734
		public override bool BufferOutput
		{
			get
			{
				return this._httpResponse.BufferOutput;
			}
			set
			{
				this._httpResponse.BufferOutput = value;
			}
		}

		/// <summary>Gets the caching policy (such as expiration time, privacy settings, and vary clauses) of the current Web page.</summary>
		/// <returns>The caching policy of the current response.</returns>
		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x00005542 File Offset: 0x00003742
		public override HttpCachePolicyBase Cache
		{
			get
			{
				return new HttpCachePolicyWrapper(this._httpResponse.Cache);
			}
		}

		/// <summary>Gets or sets the <see langword="Cache-Control" /> HTTP header that matches one of the <see cref="T:System.Web.HttpCacheability" /> enumeration values.</summary>
		/// <returns>The caching policy of the current response.</returns>
		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x00005554 File Offset: 0x00003754
		// (set) Token: 0x060003D3 RID: 979 RVA: 0x00005561 File Offset: 0x00003761
		public override string CacheControl
		{
			get
			{
				return this._httpResponse.CacheControl;
			}
			set
			{
				this._httpResponse.CacheControl = value;
			}
		}

		/// <summary>Gets or sets the HTTP character set of the current response.</summary>
		/// <returns>The HTTP character set of the current response.</returns>
		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x0000556F File Offset: 0x0000376F
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x0000557C File Offset: 0x0000377C
		public override string Charset
		{
			get
			{
				return this._httpResponse.Charset;
			}
			set
			{
				this._httpResponse.Charset = value;
			}
		}

		/// <summary>Gets a <see cref="T:System.Threading.CancellationToken" /> object that is tripped when the client disconnects.</summary>
		/// <returns>The cancellation token that is tripped when the client disconnects.</returns>
		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x0000558A File Offset: 0x0000378A
		public override CancellationToken ClientDisconnectedToken
		{
			get
			{
				return this._httpResponse.ClientDisconnectedToken;
			}
		}

		/// <summary>Gets or sets the content encoding of the current response.</summary>
		/// <returns>The information about the content encoding of the current response.</returns>
		/// <exception cref="T:System.ArgumentNullException">Attempted to set <see cref="P:System.Web.HttpResponse.ContentEncoding" /> to <see langword="null" />.</exception>
		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x00005597 File Offset: 0x00003797
		// (set) Token: 0x060003D8 RID: 984 RVA: 0x000055A4 File Offset: 0x000037A4
		public override Encoding ContentEncoding
		{
			get
			{
				return this._httpResponse.ContentEncoding;
			}
			set
			{
				this._httpResponse.ContentEncoding = value;
			}
		}

		/// <summary>Gets or sets the HTTP MIME type of the current response.</summary>
		/// <returns>The HTTP MIME type of the current response. The default value is "<see langword="text/html" />".</returns>
		/// <exception cref="T:System.Web.HttpException">The <see cref="P:System.Web.HttpResponse.ContentType" /> property is set to <see langword="null" />.</exception>
		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x000055B2 File Offset: 0x000037B2
		// (set) Token: 0x060003DA RID: 986 RVA: 0x000055BF File Offset: 0x000037BF
		public override string ContentType
		{
			get
			{
				return this._httpResponse.ContentType;
			}
			set
			{
				this._httpResponse.ContentType = value;
			}
		}

		/// <summary>Gets the response cookie collection.</summary>
		/// <returns>The response cookie collection.</returns>
		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060003DB RID: 987 RVA: 0x000055CD File Offset: 0x000037CD
		public override HttpCookieCollection Cookies
		{
			get
			{
				return this._httpResponse.Cookies;
			}
		}

		/// <summary>Gets or sets the number of minutes before a page that is cached on the client or proxy expires. If the user returns to the same page before it expires, the cached version is displayed. <see cref="P:System.Web.HttpResponseWrapper.Expires" /> is provided for compatibility with earlier versions of ASP.</summary>
		/// <returns>The number of minutes before the page expires.</returns>
		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060003DC RID: 988 RVA: 0x000055DA File Offset: 0x000037DA
		// (set) Token: 0x060003DD RID: 989 RVA: 0x000055E7 File Offset: 0x000037E7
		public override int Expires
		{
			get
			{
				return this._httpResponse.Expires;
			}
			set
			{
				this._httpResponse.Expires = value;
			}
		}

		/// <summary>Gets or sets the absolute date and time at which cached information expires in the cache. <see cref="P:System.Web.HttpResponseWrapper.ExpiresAbsolute" /> is provided for compatibility with earlier versions of ASP.</summary>
		/// <returns>The date and time at which the page expires.</returns>
		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060003DE RID: 990 RVA: 0x000055F5 File Offset: 0x000037F5
		// (set) Token: 0x060003DF RID: 991 RVA: 0x00005602 File Offset: 0x00003802
		public override DateTime ExpiresAbsolute
		{
			get
			{
				return this._httpResponse.ExpiresAbsolute;
			}
			set
			{
				this._httpResponse.ExpiresAbsolute = value;
			}
		}

		/// <summary>Gets or sets a filter object that is used to modify the HTTP entity body before transmission.</summary>
		/// <returns>An object that acts as the output filter.</returns>
		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x00005610 File Offset: 0x00003810
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x0000561D File Offset: 0x0000381D
		public override Stream Filter
		{
			get
			{
				return this._httpResponse.Filter;
			}
			set
			{
				this._httpResponse.Filter = value;
			}
		}

		/// <summary>Gets the collection of response headers.</summary>
		/// <returns>The response headers.</returns>
		/// <exception cref="T:System.PlatformNotSupportedException">The operation requires the integrated pipeline mode in IIS 7.0 and at least the .NET Framework version 3.0.</exception>
		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x0000562B File Offset: 0x0000382B
		public override NameValueCollection Headers
		{
			get
			{
				return this._httpResponse.Headers;
			}
		}

		/// <summary>Gets a value indicating whether the response headers have been written.</summary>
		/// <returns>
		///     <see langword="true" /> if the response headers have been written; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x00005638 File Offset: 0x00003838
		public override bool HeadersWritten
		{
			get
			{
				return this._httpResponse.HeadersWritten;
			}
		}

		/// <summary>Gets or sets the encoding for the header of the current response.</summary>
		/// <returns>The information about the encoding for the current header.</returns>
		/// <exception cref="T:System.ArgumentNullException">The encoding value is <see langword="null" />.</exception>
		/// <exception cref="T:System.Web.HttpException">The encoding value is <see cref="P:System.Text.Encoding.Unicode" />.- or -The headers have already been sent.</exception>
		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x00005645 File Offset: 0x00003845
		// (set) Token: 0x060003E5 RID: 997 RVA: 0x00005652 File Offset: 0x00003852
		public override Encoding HeaderEncoding
		{
			get
			{
				return this._httpResponse.HeaderEncoding;
			}
			set
			{
				this._httpResponse.HeaderEncoding = value;
			}
		}

		/// <summary>Gets a value that indicates whether the client is connected to the server.</summary>
		/// <returns>
		///     <see langword="true" /> if the client is currently connected; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x00005660 File Offset: 0x00003860
		public override bool IsClientConnected
		{
			get
			{
				return this._httpResponse.IsClientConnected;
			}
		}

		/// <summary>Gets a value that indicates whether the client is being redirected to a new location.</summary>
		/// <returns>
		///     <see langword="true" /> if the value of the location response header differs from the current location; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x0000566D File Offset: 0x0000386D
		public override bool IsRequestBeingRedirected
		{
			get
			{
				return this._httpResponse.IsRequestBeingRedirected;
			}
		}

		/// <summary>Gets the object that enables output of text to the outgoing HTTP response stream.</summary>
		/// <returns>An object that enables custom output to the client.</returns>
		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x0000567A File Offset: 0x0000387A
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x00005687 File Offset: 0x00003887
		public override TextWriter Output
		{
			get
			{
				return this._httpResponse.Output;
			}
			set
			{
				this._httpResponse.Output = value;
			}
		}

		/// <summary>Provides binary output to the outgoing HTTP content body.</summary>
		/// <returns>An object that represents the raw contents of the outgoing HTTP content body.</returns>
		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x00005695 File Offset: 0x00003895
		public override Stream OutputStream
		{
			get
			{
				return this._httpResponse.OutputStream;
			}
		}

		/// <summary>Gets or sets the value of the HTTP <see langword="Location" /> header.</summary>
		/// <returns>The absolute URL of the HTTP <see langword="Location" /> header.</returns>
		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x000056A2 File Offset: 0x000038A2
		// (set) Token: 0x060003EC RID: 1004 RVA: 0x000056AF File Offset: 0x000038AF
		public override string RedirectLocation
		{
			get
			{
				return this._httpResponse.RedirectLocation;
			}
			set
			{
				this._httpResponse.RedirectLocation = value;
			}
		}

		/// <summary>Sets the <see langword="Status" /> value that is returned to the client.</summary>
		/// <returns>The status of the HTTP output. The default value is "200 (OK)". For information about valid status codes, see HTTP Status Codes on the MSDN Web site.</returns>
		/// <exception cref="T:System.Web.HttpException">
		///         <see langword="Status" /> is set to an invalid status code.</exception>
		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060003ED RID: 1005 RVA: 0x000056BD File Offset: 0x000038BD
		// (set) Token: 0x060003EE RID: 1006 RVA: 0x000056CA File Offset: 0x000038CA
		public override string Status
		{
			get
			{
				return this._httpResponse.Status;
			}
			set
			{
				this._httpResponse.Status = value;
			}
		}

		/// <summary>Gets or sets the HTTP status code of the output that is returned to the client.</summary>
		/// <returns>The status code of the HTTP output that is returned to the client. The default value is 200. For information about valid status codes, see HTTP Status Codes on the MSDN Web site.</returns>
		/// <exception cref="T:System.Web.HttpException">
		///         <see cref="P:System.Web.HttpResponse.StatusCode" /> was set after the HTTP headers were sent.</exception>
		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x000056D8 File Offset: 0x000038D8
		// (set) Token: 0x060003F0 RID: 1008 RVA: 0x000056E5 File Offset: 0x000038E5
		public override int StatusCode
		{
			get
			{
				return this._httpResponse.StatusCode;
			}
			set
			{
				this._httpResponse.StatusCode = value;
			}
		}

		/// <summary>Gets or sets the HTTP status message of the output that is returned to the client.</summary>
		/// <returns>The status message of the HTTP output that is returned to the client. The default value is "OK". For information about valid status codes, see HTTP Status Codes on the MSDN Web site.</returns>
		/// <exception cref="T:System.Web.HttpException">
		///         <see langword="StatusDescription" /> was set after the HTTP headers were sent.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The status value is longer than 512 characters.</exception>
		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x000056F3 File Offset: 0x000038F3
		// (set) Token: 0x060003F2 RID: 1010 RVA: 0x00005700 File Offset: 0x00003900
		public override string StatusDescription
		{
			get
			{
				return this._httpResponse.StatusDescription;
			}
			set
			{
				this._httpResponse.StatusDescription = value;
			}
		}

		/// <summary>Gets or sets a value that qualifies the status code of the response.</summary>
		/// <returns>The IIS 7.0 substatus code.</returns>
		/// <exception cref="T:System.PlatformNotSupportedException">The operation requires the integrated pipeline mode in IIS 7.0 and at least the .NET Framework version 3.0.</exception>
		/// <exception cref="T:System.Web.HttpException">The status code was set after all HTTP headers were sent.</exception>
		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x0000570E File Offset: 0x0000390E
		// (set) Token: 0x060003F4 RID: 1012 RVA: 0x0000571B File Offset: 0x0000391B
		public override int SubStatusCode
		{
			get
			{
				return this._httpResponse.SubStatusCode;
			}
			set
			{
				this._httpResponse.SubStatusCode = value;
			}
		}

		/// <summary>Gets a value that indicates whether the connection supports asynchronous flush operations.</summary>
		/// <returns>
		///     <see langword="true" /> if the connection supports asynchronous flush operations; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x00005729 File Offset: 0x00003929
		public override bool SupportsAsyncFlush
		{
			get
			{
				return this._httpResponse.SupportsAsyncFlush;
			}
		}

		/// <summary>Gets or sets a value that indicates whether to send HTTP content to the client.</summary>
		/// <returns>
		///     <see langword="true" /> if output is suppressed; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x00005736 File Offset: 0x00003936
		// (set) Token: 0x060003F7 RID: 1015 RVA: 0x00005743 File Offset: 0x00003943
		public override bool SuppressContent
		{
			get
			{
				return this._httpResponse.SuppressContent;
			}
			set
			{
				this._httpResponse.SuppressContent = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether to suppress the default Cache Control: private header for the current HTTP response.</summary>
		/// <returns>
		///     <see langword="true" /> to suppress the default Cache Control: private header for the current HTTP response; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x00005751 File Offset: 0x00003951
		// (set) Token: 0x060003F9 RID: 1017 RVA: 0x0000575E File Offset: 0x0000395E
		public override bool SuppressDefaultCacheControlHeader
		{
			get
			{
				return this._httpResponse.SuppressDefaultCacheControlHeader;
			}
			set
			{
				this._httpResponse.SuppressDefaultCacheControlHeader = value;
			}
		}

		/// <summary>Gets or sets a value that specifies whether forms authentication redirection to the login page should be suppressed.</summary>
		/// <returns>
		///     <see langword="true" /> if forms authentication redirection should be suppressed; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x0000576C File Offset: 0x0000396C
		// (set) Token: 0x060003FB RID: 1019 RVA: 0x00005779 File Offset: 0x00003979
		public override bool SuppressFormsAuthenticationRedirect
		{
			get
			{
				return this._httpResponse.SuppressFormsAuthenticationRedirect;
			}
			set
			{
				this._httpResponse.SuppressFormsAuthenticationRedirect = value;
			}
		}

		/// <summary>Gets or sets a value that specifies whether IIS 7.0 custom errors are disabled.</summary>
		/// <returns>
		///     <see langword="true" /> if IIS 7.0 custom errors are disabled; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x00005787 File Offset: 0x00003987
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x00005794 File Offset: 0x00003994
		public override bool TrySkipIisCustomErrors
		{
			get
			{
				return this._httpResponse.TrySkipIisCustomErrors;
			}
			set
			{
				this._httpResponse.TrySkipIisCustomErrors = value;
			}
		}

		/// <summary>Makes the validity of a cached response dependent on the specified item in the cache.</summary>
		/// <param name="cacheKey">The key of the item that the cached response is dependent on.</param>
		// Token: 0x060003FE RID: 1022 RVA: 0x000057A2 File Offset: 0x000039A2
		public override void AddCacheItemDependency(string cacheKey)
		{
			this._httpResponse.AddCacheItemDependency(cacheKey);
		}

		/// <summary>Makes the validity of a cached response dependent on the specified items in the cache.</summary>
		/// <param name="cacheKeys">A collection that contains the keys of the items that the cached response is dependent on.</param>
		// Token: 0x060003FF RID: 1023 RVA: 0x000057B0 File Offset: 0x000039B0
		public override void AddCacheItemDependencies(ArrayList cacheKeys)
		{
			this._httpResponse.AddCacheItemDependencies(cacheKeys);
		}

		/// <summary>Makes the validity of a cached item dependent on the specified items in the cache.</summary>
		/// <param name="cacheKeys">An array that contains the keys of the items that the cached response is dependent on.</param>
		// Token: 0x06000400 RID: 1024 RVA: 0x000057BE File Offset: 0x000039BE
		public override void AddCacheItemDependencies(string[] cacheKeys)
		{
			this._httpResponse.AddCacheItemDependencies(cacheKeys);
		}

		/// <summary>When overridden in a derived class, associates cache dependencies with the response that enable the response to be invalidated if it is cached and if the specified dependencies change.</summary>
		/// <param name="dependencies">A file, cache key, or <see cref="T:System.Web.Caching.CacheDependency" /> object to add to the list of application dependencies.</param>
		// Token: 0x06000401 RID: 1025 RVA: 0x000057CC File Offset: 0x000039CC
		public override void AddCacheDependency(params CacheDependency[] dependencies)
		{
			this._httpResponse.AddCacheDependency(dependencies);
		}

		/// <summary>Adds a single file name to the collection of file names on which the current response is dependent.</summary>
		/// <param name="filename">The name of the file to add.</param>
		// Token: 0x06000402 RID: 1026 RVA: 0x000057DA File Offset: 0x000039DA
		public override void AddFileDependency(string filename)
		{
			this._httpResponse.AddFileDependency(filename);
		}

		/// <summary>Registers a callback that the ASP.NET runtime will invoke immediately before response headers are sent for this request.</summary>
		/// <param name="callback">The callback method.</param>
		/// <returns>An <see cref="T:System.Web.ISubscriptionToken" /> object that represents the subscription to the OnSendingHeaders pseudo event.</returns>
		// Token: 0x06000403 RID: 1027 RVA: 0x000057E8 File Offset: 0x000039E8
		public override ISubscriptionToken AddOnSendingHeaders(Action<HttpContextBase> callback)
		{
			return this._httpResponse.AddOnSendingHeaders(HttpContextWrapper.WrapCallback(callback));
		}

		/// <summary>Adds file names to the collection of file names on which the current response is dependent.</summary>
		/// <param name="filenames">The names of the files to add.</param>
		// Token: 0x06000404 RID: 1028 RVA: 0x000057FB File Offset: 0x000039FB
		public override void AddFileDependencies(ArrayList filenames)
		{
			this._httpResponse.AddFileDependencies(filenames);
		}

		/// <summary>Adds an array of file names to the collection of file names on which the current response is dependent.</summary>
		/// <param name="filenames">An array of files names to add.</param>
		// Token: 0x06000405 RID: 1029 RVA: 0x00005809 File Offset: 0x00003A09
		public override void AddFileDependencies(string[] filenames)
		{
			this._httpResponse.AddFileDependencies(filenames);
		}

		/// <summary>Adds an HTTP header to the current response. This method is provided for compatibility with earlier versions of ASP.</summary>
		/// <param name="name">The name of the HTTP header to add <paramref name="value" /> to.</param>
		/// <param name="value">The string to add to the header.</param>
		// Token: 0x06000406 RID: 1030 RVA: 0x00005817 File Offset: 0x00003A17
		public override void AddHeader(string name, string value)
		{
			this._httpResponse.AddHeader(name, value);
		}

		/// <summary>Adds an HTTP cookie to the HTTP response cookie collection.</summary>
		/// <param name="cookie">The cookie to add to the response.</param>
		/// <exception cref="T:System.Web.HttpException">The cookie was added after the HTTP headers were sent.</exception>
		// Token: 0x06000407 RID: 1031 RVA: 0x00005826 File Offset: 0x00003A26
		public override void AppendCookie(HttpCookie cookie)
		{
			this._httpResponse.AppendCookie(cookie);
		}

		/// <summary>Adds an HTTP header to the current response.</summary>
		/// <param name="name">The name of the HTTP header to add to the current response.</param>
		/// <param name="value">The value of the header.</param>
		/// <exception cref="T:System.Web.HttpException">The header was appended after the HTTP headers were sent.</exception>
		// Token: 0x06000408 RID: 1032 RVA: 0x00005834 File Offset: 0x00003A34
		public override void AppendHeader(string name, string value)
		{
			this._httpResponse.AppendHeader(name, value);
		}

		/// <summary>Adds custom log information to the Internet Information Services (IIS) log file.</summary>
		/// <param name="param">The text to add to the log file.</param>
		// Token: 0x06000409 RID: 1033 RVA: 0x00005843 File Offset: 0x00003A43
		public override void AppendToLog(string param)
		{
			this._httpResponse.AppendToLog(param);
		}

		/// <summary>Adds a session ID to the virtual path if the session is using <see cref="P:System.Web.Configuration.SessionStateSection.Cookieless" /> session state, and returns the combined path. </summary>
		/// <param name="virtualPath">The virtual path of a resource.</param>
		/// <returns>The virtual path with the session ID inserted. If <see cref="P:System.Web.Configuration.SessionStateSection.Cookieless" /> session state is not used, returns the original <paramref name="virtualpath" /> value.</returns>
		// Token: 0x0600040A RID: 1034 RVA: 0x00005851 File Offset: 0x00003A51
		public override string ApplyAppPathModifier(string virtualPath)
		{
			return this._httpResponse.ApplyAppPathModifier(virtualPath);
		}

		/// <summary>Sends the currently buffered response to the client.</summary>
		/// <param name="callback">The callback object.</param>
		/// <param name="state">The response state.</param>
		/// <returns>The asynchronous result object.</returns>
		/// <exception cref="T:System.Web.HttpException">The response is already completed.</exception>
		// Token: 0x0600040B RID: 1035 RVA: 0x0000585F File Offset: 0x00003A5F
		public override IAsyncResult BeginFlush(AsyncCallback callback, object state)
		{
			return this._httpResponse.BeginFlush(callback, state);
		}

		/// <summary>Writes a string of binary characters to the HTTP output stream.</summary>
		/// <param name="buffer">The binary characters to write to the current response.</param>
		// Token: 0x0600040C RID: 1036 RVA: 0x0000586E File Offset: 0x00003A6E
		public override void BinaryWrite(byte[] buffer)
		{
			this._httpResponse.BinaryWrite(buffer);
		}

		/// <summary>Clears all headers and content output from the current response.</summary>
		// Token: 0x0600040D RID: 1037 RVA: 0x0000587C File Offset: 0x00003A7C
		public override void Clear()
		{
			this._httpResponse.Clear();
		}

		/// <summary>Clears all content output from the current response.</summary>
		// Token: 0x0600040E RID: 1038 RVA: 0x00005889 File Offset: 0x00003A89
		public override void ClearContent()
		{
			this._httpResponse.ClearContent();
		}

		/// <summary>Clears all headers from the current response.</summary>
		// Token: 0x0600040F RID: 1039 RVA: 0x00005896 File Offset: 0x00003A96
		public override void ClearHeaders()
		{
			this._httpResponse.ClearHeaders();
		}

		/// <summary>Closes the socket connection to a client.</summary>
		// Token: 0x06000410 RID: 1040 RVA: 0x000058A3 File Offset: 0x00003AA3
		public override void Close()
		{
			this._httpResponse.Close();
		}

		/// <summary>Disables kernel caching for the current response.</summary>
		// Token: 0x06000411 RID: 1041 RVA: 0x000058B0 File Offset: 0x00003AB0
		public override void DisableKernelCache()
		{
			this._httpResponse.DisableKernelCache();
		}

		/// <summary>Disables IIS user-mode caching for this response.</summary>
		// Token: 0x06000412 RID: 1042 RVA: 0x000058BD File Offset: 0x00003ABD
		public override void DisableUserCache()
		{
			this._httpResponse.DisableUserCache();
		}

		/// <summary>Sends all currently buffered output to the client, stops execution of the requested process, and raises the <see cref="E:System.Web.HttpApplication.EndRequest" /> event.</summary>
		/// <exception cref="T:System.Threading.ThreadAbortException">The call to <see cref="M:System.Web.HttpResponse.End" /> has terminated the current request.</exception>
		// Token: 0x06000413 RID: 1043 RVA: 0x000058CA File Offset: 0x00003ACA
		public override void End()
		{
			this._httpResponse.End();
		}

		/// <summary>Completes an asynchronous flush operation.</summary>
		/// <param name="asyncResult">The asynchronous result object.</param>
		/// <exception cref="T:System.ArgumentNullException">Asynchronous flush is not supported and the <paramref name="asyncResult" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">Asynchronous flush is not supported and the <paramref name="asyncResult" /> parameter cannot be cast to a <see langword="FlushAsyncResult" /> object.</exception>
		// Token: 0x06000414 RID: 1044 RVA: 0x000058D7 File Offset: 0x00003AD7
		public override void EndFlush(IAsyncResult asyncResult)
		{
			this._httpResponse.EndFlush(asyncResult);
		}

		/// <summary>Sends all currently buffered output to the client.</summary>
		/// <exception cref="T:System.Web.HttpException">The method was called after the response was finished.</exception>
		// Token: 0x06000415 RID: 1045 RVA: 0x000058E5 File Offset: 0x00003AE5
		public override void Flush()
		{
			this._httpResponse.Flush();
		}

		/// <summary>Asynchronously sends all currently buffered output to the client.</summary>
		/// <returns>A <see cref="T:System.Threading.Tasks.Task" /> object that represents the asynchronous operation.</returns>
		// Token: 0x06000416 RID: 1046 RVA: 0x000058F2 File Offset: 0x00003AF2
		public override Task FlushAsync()
		{
			return this._httpResponse.FlushAsync();
		}

		/// <summary>Appends an HTTP <see langword="PICS-Label" /> header to the current response.</summary>
		/// <param name="value">The string to add to the <see langword="PICS-Label" /> header.</param>
		// Token: 0x06000417 RID: 1047 RVA: 0x000058FF File Offset: 0x00003AFF
		public override void Pics(string value)
		{
			this._httpResponse.Pics(value);
		}

		/// <summary>Redirects a request to the specified URL.</summary>
		/// <param name="url">The target location.</param>
		/// <exception cref="T:System.Web.HttpException">Redirection was attempted after the HTTP headers were sent.</exception>
		// Token: 0x06000418 RID: 1048 RVA: 0x0000590D File Offset: 0x00003B0D
		public override void Redirect(string url)
		{
			this._httpResponse.Redirect(url);
		}

		/// <summary>Redirects a request to the specified URL and specifies whether execution of the current process should terminate.</summary>
		/// <param name="url">The target location. </param>
		/// <param name="endResponse">
		///       <see langword="true" /> to terminate the current process.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="url" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="url" /> contains a newline character.</exception>
		/// <exception cref="T:System.Web.HttpException">Redirection was attempted after the HTTP headers were sent.</exception>
		/// <exception cref="T:System.ApplicationException">The request is the result of a callback.</exception>
		// Token: 0x06000419 RID: 1049 RVA: 0x0000591B File Offset: 0x00003B1B
		public override void Redirect(string url, bool endResponse)
		{
			this._httpResponse.Redirect(url, endResponse);
		}

		/// <summary>Performs a permanent redirect from the requested URL to the specified URL.</summary>
		/// <param name="url">The URL to redirect the request to.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="url" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="url" /> includes a newline character (\n).</exception>
		// Token: 0x0600041A RID: 1050 RVA: 0x0000592A File Offset: 0x00003B2A
		public override void RedirectPermanent(string url)
		{
			this._httpResponse.RedirectPermanent(url);
		}

		/// <summary>Performs a permanent redirect from the requested URL to the specified URL, and provides the option to complete the response.</summary>
		/// <param name="url">The URL to redirect the request to.</param>
		/// <param name="endResponse">
		///       <see langword="true" /> to terminate the response; otherwise <see langword="false" />. The default is <see langword="false" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="url" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="url" /> includes a newline character (\n).</exception>
		// Token: 0x0600041B RID: 1051 RVA: 0x00005938 File Offset: 0x00003B38
		public override void RedirectPermanent(string url, bool endResponse)
		{
			this._httpResponse.RedirectPermanent(url, endResponse);
		}

		/// <summary>Redirects a request to a new URL by using the specified route parameter values.</summary>
		/// <param name="routeValues">The route parameter values.</param>
		/// <exception cref="T:System.InvalidOperationException">No route corresponds to the specified route parameters.</exception>
		/// <exception cref="T:System.Web.HttpException">Redirection was attempted after the HTTP headers had been sent.</exception>
		// Token: 0x0600041C RID: 1052 RVA: 0x00005947 File Offset: 0x00003B47
		public override void RedirectToRoute(object routeValues)
		{
			this._httpResponse.RedirectToRoute(routeValues);
		}

		/// <summary>Redirects a request to a new URL by using the specified route name.</summary>
		/// <param name="routeName">The name of the route.</param>
		/// <exception cref="T:System.InvalidOperationException">No route corresponds to the specified route name.</exception>
		/// <exception cref="T:System.Web.HttpException">Redirection was attempted after the HTTP headers had been sent.</exception>
		// Token: 0x0600041D RID: 1053 RVA: 0x00005955 File Offset: 0x00003B55
		public override void RedirectToRoute(string routeName)
		{
			this._httpResponse.RedirectToRoute(routeName);
		}

		/// <summary>Redirects a request to a new URL by using the specified route parameter values.</summary>
		/// <param name="routeValues">The route parameter values.</param>
		/// <exception cref="T:System.InvalidOperationException">No route corresponds to the specified route parameters.</exception>
		/// <exception cref="T:System.Web.HttpException">Redirection was attempted after the HTTP headers had been sent.</exception>
		// Token: 0x0600041E RID: 1054 RVA: 0x00005963 File Offset: 0x00003B63
		public override void RedirectToRoute(RouteValueDictionary routeValues)
		{
			this._httpResponse.RedirectToRoute(routeValues);
		}

		/// <summary>Redirects a request to a new URL by using the specified route name and route parameter values.</summary>
		/// <param name="routeName">The name of the route.</param>
		/// <param name="routeValues">The route parameter values.</param>
		/// <exception cref="T:System.InvalidOperationException">No route corresponds to the specified route parameters.</exception>
		/// <exception cref="T:System.Web.HttpException">Redirection was attempted after the HTTP headers had been sent.</exception>
		// Token: 0x0600041F RID: 1055 RVA: 0x00005971 File Offset: 0x00003B71
		public override void RedirectToRoute(string routeName, object routeValues)
		{
			this._httpResponse.RedirectToRoute(routeName, routeValues);
		}

		/// <summary>Redirects a request to a new URL by using the specified route name and route parameter values.</summary>
		/// <param name="routeName">The name of the route.</param>
		/// <param name="routeValues">The route parameter values.</param>
		/// <exception cref="T:System.InvalidOperationException">No route corresponds to the specified route parameters.</exception>
		/// <exception cref="T:System.Web.HttpException">Redirection was attempted after the HTTP headers had been sent.</exception>
		// Token: 0x06000420 RID: 1056 RVA: 0x00005980 File Offset: 0x00003B80
		public override void RedirectToRoute(string routeName, RouteValueDictionary routeValues)
		{
			this._httpResponse.RedirectToRoute(routeName, routeValues);
		}

		/// <summary>Performs a permanent redirection from a requested URL to a new URL by using the specified route parameter values.</summary>
		/// <param name="routeValues">The route parameter values.</param>
		/// <exception cref="T:System.InvalidOperationException">No route corresponds to the specified route parameters.</exception>
		/// <exception cref="T:System.Web.HttpException">Redirection was attempted after the HTTP headers had been sent.</exception>
		// Token: 0x06000421 RID: 1057 RVA: 0x0000598F File Offset: 0x00003B8F
		public override void RedirectToRoutePermanent(object routeValues)
		{
			this._httpResponse.RedirectToRoutePermanent(routeValues);
		}

		/// <summary>Performs a permanent redirection from a requested URL to a new URL by using the specified route name.</summary>
		/// <param name="routeName">The name of the route.</param>
		/// <exception cref="T:System.InvalidOperationException">No route corresponds to the specified route name.</exception>
		/// <exception cref="T:System.Web.HttpException">Redirection was attempted after the HTTP headers had been sent.</exception>
		// Token: 0x06000422 RID: 1058 RVA: 0x0000599D File Offset: 0x00003B9D
		public override void RedirectToRoutePermanent(string routeName)
		{
			this._httpResponse.RedirectToRoutePermanent(routeName);
		}

		/// <summary>Performs a permanent redirection from a requested URL to a new URL by using the specified route parameter values.</summary>
		/// <param name="routeValues">The route parameter values.</param>
		/// <exception cref="T:System.InvalidOperationException">No route corresponds to the specified route parameters.</exception>
		/// <exception cref="T:System.Web.HttpException">Redirection was attempted after the HTTP headers had been sent.</exception>
		// Token: 0x06000423 RID: 1059 RVA: 0x000059AB File Offset: 0x00003BAB
		public override void RedirectToRoutePermanent(RouteValueDictionary routeValues)
		{
			this._httpResponse.RedirectToRoutePermanent(routeValues);
		}

		/// <summary>Performs a permanent redirection from a requested URL to a new URL by using a route name and route parameter values that correspond to the new URL.</summary>
		/// <param name="routeName">The name of the route.</param>
		/// <param name="routeValues">The route parameter values.</param>
		/// <exception cref="T:System.InvalidOperationException">No route corresponds to the specified route parameters.</exception>
		/// <exception cref="T:System.Web.HttpException">Redirection was attempted after the HTTP headers had been sent.</exception>
		// Token: 0x06000424 RID: 1060 RVA: 0x000059B9 File Offset: 0x00003BB9
		public override void RedirectToRoutePermanent(string routeName, object routeValues)
		{
			this._httpResponse.RedirectToRoutePermanent(routeName, routeValues);
		}

		/// <summary>Performs a permanent redirection from a requested URL to a new URL by using the specified route name and route parameter values.</summary>
		/// <param name="routeName">The name of the route.</param>
		/// <param name="routeValues">The route parameter values.</param>
		/// <exception cref="T:System.InvalidOperationException">No route corresponds to the specified route parameters.</exception>
		/// <exception cref="T:System.Web.HttpException">Redirection was attempted after the HTTP headers had been sent.</exception>
		// Token: 0x06000425 RID: 1061 RVA: 0x000059C8 File Offset: 0x00003BC8
		public override void RedirectToRoutePermanent(string routeName, RouteValueDictionary routeValues)
		{
			this._httpResponse.RedirectToRoutePermanent(routeName, routeValues);
		}

		/// <summary>Removes from the cache all cached items that are associated with the specified path.</summary>
		/// <param name="path">The virtual absolute path to the items to be removed from the cache.</param>
		// Token: 0x06000426 RID: 1062 RVA: 0x000059D7 File Offset: 0x00003BD7
		public override void RemoveOutputCacheItem(string path)
		{
			HttpResponse.RemoveOutputCacheItem(path);
		}

		/// <summary>Uses the specified output-cache provider to remove all output-cache artifacts that are associated with the specified path.</summary>
		/// <param name="path">The virtual absolute path of the items that are removed from the cache. </param>
		/// <param name="providerName">The provider that is used to remove the output-cache artifacts that are associated with the specified path.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="path" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="path" /> is an invalid path.</exception>
		// Token: 0x06000427 RID: 1063 RVA: 0x000059DF File Offset: 0x00003BDF
		public override void RemoveOutputCacheItem(string path, string providerName)
		{
			HttpResponse.RemoveOutputCacheItem(path, providerName);
		}

		/// <summary>Updates an existing cookie in the cookie collection.</summary>
		/// <param name="cookie">The cookie in the collection to be updated.</param>
		/// <exception cref="T:System.Web.HttpException">The cookie was set after the HTTP headers were sent.</exception>
		// Token: 0x06000428 RID: 1064 RVA: 0x000059E8 File Offset: 0x00003BE8
		public override void SetCookie(HttpCookie cookie)
		{
			this._httpResponse.SetCookie(cookie);
		}

		/// <summary>Writes the specified file to the HTTP response output stream, without buffering it in memory.</summary>
		/// <param name="filename">The name of the file to write to the HTTP output stream.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="filename" /> is <see langword="null" /></exception>
		// Token: 0x06000429 RID: 1065 RVA: 0x000059F6 File Offset: 0x00003BF6
		public override void TransmitFile(string filename)
		{
			this._httpResponse.TransmitFile(filename);
		}

		/// <summary>Writes the specified part of a file to the HTTP response output stream, without buffering it in memory.</summary>
		/// <param name="filename">The name of the file to write to the HTTP output stream.</param>
		/// <param name="offset">The position in the file where writing starts.</param>
		/// <param name="length">The number of bytes to write, starting at <paramref name="offset" />.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="offset" /> parameter is less than zero.- or -The <paramref name="length" /> parameter is less than -1.- or - The <paramref name="length" /> parameter is greater than the file size minus <paramref name="offset" />.</exception>
		/// <exception cref="T:System.PlatformNotSupportedException">The out-of-process worker request is not supported.- or -The response is not using a <see cref="T:System.Web.HttpWriter" /> object.</exception>
		// Token: 0x0600042A RID: 1066 RVA: 0x00005A04 File Offset: 0x00003C04
		public override void TransmitFile(string filename, long offset, long length)
		{
			this._httpResponse.TransmitFile(filename, offset, length);
		}

		/// <summary>Writes the specified string to the HTTP response output stream.</summary>
		/// <param name="s">The string to write to the HTTP output stream.</param>
		// Token: 0x0600042B RID: 1067 RVA: 0x00005A14 File Offset: 0x00003C14
		public override void Write(string s)
		{
			this._httpResponse.Write(s);
		}

		/// <summary>Writes a character to an HTTP response output stream.</summary>
		/// <param name="ch">The character to write to the HTTP output stream.</param>
		// Token: 0x0600042C RID: 1068 RVA: 0x00005A22 File Offset: 0x00003C22
		public override void Write(char ch)
		{
			this._httpResponse.Write(ch);
		}

		/// <summary>Writes the specified array of characters to the HTTP response output stream.</summary>
		/// <param name="buffer">The character array to write.</param>
		/// <param name="index">The position in the character array where writing starts.</param>
		/// <param name="count">The number of characters to write, starting at <paramref name="index" />.</param>
		// Token: 0x0600042D RID: 1069 RVA: 0x00005A30 File Offset: 0x00003C30
		public override void Write(char[] buffer, int index, int count)
		{
			this._httpResponse.Write(buffer, index, count);
		}

		/// <summary>Writes the specified object to the HTTP response stream.</summary>
		/// <param name="obj">The object to write to the HTTP output stream.</param>
		// Token: 0x0600042E RID: 1070 RVA: 0x00005A40 File Offset: 0x00003C40
		public override void Write(object obj)
		{
			this._httpResponse.Write(obj);
		}

		/// <summary>Writes the contents of the specified file to the HTTP response output stream as a file block.</summary>
		/// <param name="filename">The name of the file to write to the HTTP output stream.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="filename" /> parameter is <see langword="null" />.</exception>
		// Token: 0x0600042F RID: 1071 RVA: 0x00005A4E File Offset: 0x00003C4E
		public override void WriteFile(string filename)
		{
			this._httpResponse.WriteFile(filename);
		}

		/// <summary>Writes the contents of the specified file to the HTTP response output stream and specifies whether the content is written as a memory block.</summary>
		/// <param name="filename">The name of the file to write to the current response.</param>
		/// <param name="readIntoMemory">
		///       <see langword="true" /> to write the file into a memory block.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="filename" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06000430 RID: 1072 RVA: 0x00005A5C File Offset: 0x00003C5C
		public override void WriteFile(string filename, bool readIntoMemory)
		{
			this._httpResponse.WriteFile(filename, readIntoMemory);
		}

		/// <summary>Writes the specified file to the HTTP response output stream.</summary>
		/// <param name="filename">The name of the file to write to the HTTP output stream.</param>
		/// <param name="offset">The position in the file where writing starts.</param>
		/// <param name="size">The number of bytes to write, starting at <paramref name="offset" />.</param>
		/// <exception cref="T:System.Web.HttpException">
		///         <paramref name="offset" /> is less than 0.- or -
		///         <paramref name="size" /> is greater than the file size minus <paramref name="offset" />.</exception>
		// Token: 0x06000431 RID: 1073 RVA: 0x00005A6B File Offset: 0x00003C6B
		public override void WriteFile(string filename, long offset, long size)
		{
			this._httpResponse.WriteFile(filename, offset, size);
		}

		/// <summary>Writes the specified file to the HTTP response output stream.</summary>
		/// <param name="fileHandle">The file handle of the file to write to the HTTP output stream.</param>
		/// <param name="offset">The position in the file where writing starts.</param>
		/// <param name="size">The number of bytes to write, starting at <paramref name="offset" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="fileHandle" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Web.HttpException">
		///         <paramref name="offset" /> is less than 0.- or -
		///         <paramref name="size" /> is greater than the file size minus <paramref name="offset" />.</exception>
		// Token: 0x06000432 RID: 1074 RVA: 0x00005A7B File Offset: 0x00003C7B
		public override void WriteFile(IntPtr fileHandle, long offset, long size)
		{
			this._httpResponse.WriteFile(fileHandle, offset, size);
		}

		/// <summary>Inserts substitution blocks into the response, which enables dynamic generation of regions for cached output responses.</summary>
		/// <param name="callback">The method, user control, or object to substitute.</param>
		/// <exception cref="T:System.ArgumentException">The target of the <paramref name="callback" /> parameter is of type <see cref="T:System.Web.UI.Control" />.</exception>
		// Token: 0x06000433 RID: 1075 RVA: 0x00005A8B File Offset: 0x00003C8B
		public override void WriteSubstitution(HttpResponseSubstitutionCallback callback)
		{
			this._httpResponse.WriteSubstitution(callback);
		}

		/// <summary>This API is to support applications sending push promises to HTTP 2.0 clients. You can find more details regarding to Http2 server push at HTTP/2 Specification Section 8.2: Server Push.</summary>
		/// <param name="path">The URL of the push request. It should be the virtual path of the relative resource that the server wants to push to the client.</param>
		// Token: 0x06000434 RID: 1076 RVA: 0x00005A99 File Offset: 0x00003C99
		public override void PushPromise(string path)
		{
			this._httpResponse.PushPromise(path);
		}

		/// <summary>This API is to support applications sending push promises to HTTP 2.0 clients. You can find more details regarding to Http2 server push at HTTP/2 Specification Section 8.2: Server Push.</summary>
		/// <param name="path">The URL of the push request. It should be the virtual path of the relative resource that the server wants to push to the client.</param>
		/// <param name="method">Http request method that would be used by the push request.</param>
		/// <param name="headers">Http request header that would be used by the push request.</param>
		// Token: 0x06000435 RID: 1077 RVA: 0x00005AA7 File Offset: 0x00003CA7
		public override void PushPromise(string path, string method, NameValueCollection headers)
		{
			this._httpResponse.PushPromise(path, method, headers);
		}

		// Token: 0x0400010E RID: 270
		private HttpResponse _httpResponse;
	}
}
