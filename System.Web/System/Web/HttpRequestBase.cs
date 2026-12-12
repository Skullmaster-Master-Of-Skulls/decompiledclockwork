using System;
using System.Collections.Specialized;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Authentication.ExtendedProtection;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Web.Routing;

namespace System.Web
{
	/// <summary>Serves as the base class for classes that enable ASP.NET to read the HTTP values sent by a client during a Web request.</summary>
	// Token: 0x0200002E RID: 46
	[TypeForwardedFrom("System.Web.Abstractions, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public abstract class HttpRequestBase
	{
		/// <summary>When overridden in a derived class, gets an array of client-supported MIME accept types.</summary>
		/// <returns>An array of client-supported MIME accept types.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string[] AcceptTypes
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the virtual root path of the ASP.NET application on the server.</summary>
		/// <returns>The virtual path of the current application.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string ApplicationPath
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the anonymous identifier for the user, if it is available.</summary>
		/// <returns>The current anonymous user identifier.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string AnonymousID
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the virtual path of the application root and makes it relative by using the tilde (~) notation for the application root (as in "~/page.aspx").</summary>
		/// <returns>The virtual path of the application root for the current request with the tilde operator (~) added.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string AppRelativeCurrentExecutionFilePath
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets information about the requesting client's browser capabilities.</summary>
		/// <returns>An object that represents the capabilities of the client browser.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual HttpBrowserCapabilitiesBase Browser
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the <see cref="T:System.Security.Authentication.ExtendedProtection.ChannelBinding" /> object of the current <see cref="T:System.Web.HttpWorkerRequest" /> instance.</summary>
		/// <returns>The <see cref="T:System.Security.Authentication.ExtendedProtection.ChannelBinding" /> object of the current <see cref="T:System.Web.HttpWorkerRequest" /> instance.</returns>
		/// <exception cref="T:System.NotImplementedException">The current <see cref="T:System.Web.HttpWorkerRequest" /> object is not a <see langword="System.Web.Hosting.IIS7WorkerRequest" /> object or a <see langword="System.Web.Hosting.ISAPIWorkerRequestInProc" /> object.</exception>
		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual ChannelBinding HttpChannelBinding
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the current request's client security certificate.</summary>
		/// <returns>The client's security certificate.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual HttpClientCertificate ClientCertificate
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets or sets the character set of the data that is provided by the client.</summary>
		/// <returns>The client's character set.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x00003ABB File Offset: 0x00001CBB
		// (set) Token: 0x060002E8 RID: 744 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual Encoding ContentEncoding
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the length, in bytes, of content that was sent by the client.</summary>
		/// <returns>The length, in bytes, of content that was sent by the client.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual int ContentLength
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets or sets the MIME content type of the request.</summary>
		/// <returns>The MIME content type of the request, such as "text/html".</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060002EA RID: 746 RVA: 0x00003ABB File Offset: 0x00001CBB
		// (set) Token: 0x060002EB RID: 747 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string ContentType
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the collection of cookies that were sent by the client.</summary>
		/// <returns>The client's cookies.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060002EC RID: 748 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual HttpCookieCollection Cookies
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the virtual path of the current request.</summary>
		/// <returns>The virtual path of the page handler that is currently executing.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060002ED RID: 749 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string CurrentExecutionFilePath
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When implemented in a derived class, gets the extension of the file name that is specified in the <see cref="P:System.Web.HttpRequest.CurrentExecutionFilePath" /> property.</summary>
		/// <returns>The extension of the file name that is specified in the <see cref="P:System.Web.HttpRequest.CurrentExecutionFilePath" /> property.</returns>
		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060002EE RID: 750 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string CurrentExecutionFilePathExtension
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the virtual path of the current request.</summary>
		/// <returns>The virtual path of the current request.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060002EF RID: 751 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string FilePath
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the collection of files that were uploaded by the client, in multipart MIME format.</summary>
		/// <returns>The files that were uploaded by the client. The items in the <see cref="T:System.Web.HttpFileCollection" /> object are of type <see cref="T:System.Web.HttpPostedFile" />.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual HttpFileCollectionBase Files
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets or sets the filter to use when the current input stream is being read.</summary>
		/// <returns>An object to use as the filter.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x00003ABB File Offset: 0x00001CBB
		// (set) Token: 0x060002F2 RID: 754 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual Stream Filter
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the collection of form variables that were sent by the client.</summary>
		/// <returns>The form variables.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual NameValueCollection Form
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the HTTP data-transfer method (such as <see langword="GET" />, <see langword="POST" />, or <see langword="HEAD" />) that was used by the client.</summary>
		/// <returns>The HTTP data-transfer method that was used by the client.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060002F4 RID: 756 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string HttpMethod
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the contents of the incoming HTTP entity body.</summary>
		/// <returns>The contents of the incoming HTTP entity body.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual Stream InputStream
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets a value that indicates whether the request has been authenticated.</summary>
		/// <returns>
		///     <see langword="true" /> if the request has been authenticated; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual bool IsAuthenticated
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets a value that indicates whether the request is from the local computer.</summary>
		/// <returns>
		///     <see langword="true" /> if the request is from the local computer; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual bool IsLocal
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets a value that indicates whether the HTTP connection uses secure sockets (HTTPS protocol).</summary>
		/// <returns>
		///     <see langword="true" /> if the connection is an SSL connection that uses HTTPS protocol; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual bool IsSecureConnection
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the <see cref="T:System.Security.Principal.WindowsIdentity" /> type for the current user.</summary>
		/// <returns>The identity for the current user.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual WindowsIdentity LogonUserIdentity
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets a combined collection of <see cref="P:System.Web.HttpRequest.QueryString" />, <see cref="P:System.Web.HttpRequest.Form" />, <see cref="P:System.Web.HttpRequest.ServerVariables" />, and <see cref="P:System.Web.HttpRequest.Cookies" /> items.</summary>
		/// <returns>The collection of combined values.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060002FA RID: 762 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual NameValueCollection Params
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the virtual path of the current request.</summary>
		/// <returns>The virtual path of the current request.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060002FB RID: 763 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string Path
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets additional path information for a resource that has a URL extension.</summary>
		/// <returns>The additional path information for the resource.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060002FC RID: 764 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string PathInfo
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the physical file-system path of the current application's root directory.</summary>
		/// <returns>The file-system path of the current application's root directory.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060002FD RID: 765 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string PhysicalApplicationPath
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the physical file-system path of the requested resource.</summary>
		/// <returns>The file-system path of the requested resource.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060002FE RID: 766 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string PhysicalPath
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the complete URL of the current request.</summary>
		/// <returns>The complete URL of the current request.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060002FF RID: 767 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string RawUrl
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When implemented in a derived class, gets a value that indicates whether the request entity body has been read, and if so, how it was read.</summary>
		/// <returns>The value that indicates how the request entity body was read, or that it has not yet been read.</returns>
		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000300 RID: 768 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual ReadEntityBodyMode ReadEntityBodyMode
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the <see cref="T:System.Web.Routing.RequestContext" /> instance of the current request.</summary>
		/// <returns>The <see cref="T:System.Web.Routing.RequestContext" /> instance of the current request. For non-routed requests, the <see cref="T:System.Web.Routing.RequestContext" /> object that is returned is empty.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000301 RID: 769 RVA: 0x00003ABB File Offset: 0x00001CBB
		// (set) Token: 0x06000302 RID: 770 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual RequestContext RequestContext
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets or sets the HTTP data-transfer method (<see langword="GET" /> or <see langword="POST" />) that was used by the client.</summary>
		/// <returns>The HTTP data-transfer method type that was used by the client.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000303 RID: 771 RVA: 0x00003ABB File Offset: 0x00001CBB
		// (set) Token: 0x06000304 RID: 772 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string RequestType
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets a collection of Web server variables.</summary>
		/// <returns>The server variables.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000305 RID: 773 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual NameValueCollection ServerVariables
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When implemented in a derived class, gets a <see cref="T:System.Threading.CancellationToken" /> object that is tripped when a request times out.</summary>
		/// <returns>The cancellation token.</returns>
		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000306 RID: 774 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual CancellationToken TimedOutToken
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets or sets the token binding information for this instance.</summary>
		/// <returns>The token binding information for this instance.</returns>
		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000307 RID: 775 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual ITlsTokenBindingInfo TlsTokenBindingInfo
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the number of bytes in the current input stream.</summary>
		/// <returns>The number of bytes in the input stream.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000308 RID: 776 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual int TotalBytes
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When implemented in a derived class, provides access to HTTP request values without triggering request validation.</summary>
		/// <returns>Unvalidated request values.</returns>
		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000309 RID: 777 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual UnvalidatedRequestValuesBase Unvalidated
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets information about the URL of the current request.</summary>
		/// <returns>An object that contains information about the URL of the current request.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000193 RID: 403
		// (get) Token: 0x0600030A RID: 778 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual Uri Url
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets information about the URL of the client request that linked to the current URL.</summary>
		/// <returns>The URL of the page that linked to the current request.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600030B RID: 779 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual Uri UrlReferrer
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the complete user-agent string of the client.</summary>
		/// <returns>The complete user-agent string of the client.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000195 RID: 405
		// (get) Token: 0x0600030C RID: 780 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string UserAgent
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets a sorted array of client language preferences.</summary>
		/// <returns>A sorted array of client language preferences, or <see langword="null" /> if the array is empty.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000196 RID: 406
		// (get) Token: 0x0600030D RID: 781 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string[] UserLanguages
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the IP host address of the client.</summary>
		/// <returns>The IP address of the client.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600030E RID: 782 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string UserHostAddress
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the DNS name of the client.</summary>
		/// <returns>The DNS name of the client.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600030F RID: 783 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string UserHostName
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the collection of HTTP headers that were sent by the client.</summary>
		/// <returns>The request headers.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000310 RID: 784 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual NameValueCollection Headers
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the collection of HTTP query-string variables.</summary>
		/// <returns>The query-string variables that were sent by the client in the URL of the current request. </returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000311 RID: 785 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual NameValueCollection QueryString
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the specified object from the <see cref="P:System.Web.HttpRequestBase.Cookies" />, <see cref="P:System.Web.HttpRequestBase.Form" />, <see cref="P:System.Web.HttpRequestBase.QueryString" />, or <see cref="P:System.Web.HttpRequestBase.ServerVariables" /> collections.</summary>
		/// <param name="key">The name of the collection member to get.</param>
		/// <returns>The <see cref="P:System.Web.HttpRequestBase.QueryString" />, <see cref="P:System.Web.HttpRequestBase.Form" />, <see cref="P:System.Web.HttpRequestBase.Cookies" />, or <see cref="P:System.Web.HttpRequestBase.ServerVariables" /> collection member that is specified by <paramref name="key" />. If the specified <paramref name="key" /> value is not found, <see langword="null" /> is returned.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x1700019B RID: 411
		public virtual string this[string key]
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Forcibly terminates the underlying TCP connection, causing any outstanding I/O to fail.</summary>
		// Token: 0x06000313 RID: 787 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void Abort()
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, performs a binary read of a specified number of bytes from the current input stream.</summary>
		/// <param name="count">The number of bytes to read. </param>
		/// <returns>An array that contains the binary data.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x06000314 RID: 788 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual byte[] BinaryRead(int count)
		{
			throw new NotImplementedException();
		}

		/// <summary>When implemented in a derived class, gets a <see cref="T:System.IO.Stream" /> object that can be used to read the incoming HTTP entity body.</summary>
		/// <returns>A <see cref="T:System.IO.Stream" /> object that can be used to read the incoming HTTP entity body. Because this information is preserved, downstream code such as ASP.NET Web Forms pages (.aspx files) will run successfully. This is not the case with the <see cref="M:System.Web.HttpRequest.GetBufferlessInputStream" /> method.</returns>
		// Token: 0x06000315 RID: 789 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual Stream GetBufferedInputStream()
		{
			throw new NotImplementedException();
		}

		/// <summary>When implemented in a derived class, gets a <see cref="T:System.IO.Stream" /> object that can be used to read the incoming HTTP entity body, optionally disabling the request length limit that is set in the <see cref="P:System.Web.Configuration.HttpRuntimeSection.MaxRequestLength" /> property.</summary>
		/// <returns>A <see cref="T:System.IO.Stream" /> object that can be used to read the incoming HTTP entity body.</returns>
		// Token: 0x06000316 RID: 790 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual Stream GetBufferlessInputStream()
		{
			throw new NotImplementedException();
		}

		/// <summary>When implemented in a derived class, gets a <see cref="T:System.IO.Stream" /> object that can be used to read the incoming HTTP entity body, optionally disabling the request length limit that is set in the <see cref="P:System.Web.Configuration.HttpRuntimeSection.MaxRequestLength" /> property.</summary>
		/// <param name="disableMaxRequestLength">
		///       <see langword="true" /> to disable the request length limit; otherwise, <see langword="false" />.</param>
		/// <returns>A <see cref="T:System.IO.Stream" /> object that can be used to read the incoming HTTP entity body.</returns>
		// Token: 0x06000317 RID: 791 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual Stream GetBufferlessInputStream(bool disableMaxRequestLength)
		{
			throw new NotImplementedException();
		}

		/// <summary>When implemented in a derived class, provides a copy of the HTTP request entity body to IIS.</summary>
		// Token: 0x06000318 RID: 792 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void InsertEntityBody()
		{
			throw new NotImplementedException();
		}

		/// <summary>When implemented in a derived class, provides IIS with a copy of the HTTP request entity body and with information about the request entity object.</summary>
		/// <param name="buffer">An array that contains the request entity data.</param>
		/// <param name="offset">The zero-based position in <paramref name="buffer" /> at which to begin storing the request entity data.</param>
		/// <param name="count">The number of bytes to read into the <paramref name="buffer" /> array.</param>
		// Token: 0x06000319 RID: 793 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void InsertEntityBody(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, maps an incoming image-field form parameter to appropriate x-coordinate and y-coordinate values.</summary>
		/// <param name="imageFieldName">The name of the image map. </param>
		/// <returns>A two-dimensional array of integers.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x0600031A RID: 794 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual int[] MapImageCoordinates(string imageFieldName)
		{
			throw new NotImplementedException();
		}

		/// <summary>Maps an incoming image field form parameter into appropriate x and y coordinate values.</summary>
		/// <param name="imageFieldName">The name of the image field.</param>
		/// <returns>The x and y coordinate values.</returns>
		// Token: 0x0600031B RID: 795 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual double[] MapRawImageCoordinates(string imageFieldName)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, maps the specified virtual path to a physical path on the server.</summary>
		/// <param name="virtualPath">The virtual path (absolute or relative) to map to a physical path. </param>
		/// <returns>The physical path on the server that is specified by <paramref name="virtualPath" />.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x0600031C RID: 796 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string MapPath(string virtualPath)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, maps the specified virtual path to a physical path on the server.</summary>
		/// <param name="virtualPath">The virtual path (absolute or relative) to map to a physical path. </param>
		/// <param name="baseVirtualDir">The virtual base directory path that is used for relative resolution. </param>
		/// <param name="allowCrossAppMapping">
		///       <see langword="true" /> to indicate that <paramref name="virtualPath" /> can belong to another application; otherwise, <see langword="false" />. </param>
		/// <returns>The physical path on the server.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x0600031D RID: 797 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string MapPath(string virtualPath, string baseVirtualDir, bool allowCrossAppMapping)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, causes validation to occur for the collections that are accessed through the <see cref="P:System.Web.HttpRequestBase.Cookies" />, <see cref="P:System.Web.HttpRequestBase.Form" />, and <see cref="P:System.Web.HttpRequestBase.QueryString" /> properties.</summary>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x0600031E RID: 798 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void ValidateInput()
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, saves an HTTP request to disk.</summary>
		/// <param name="filename">The physical drive path. </param>
		/// <param name="includeHeaders">A value that specifies whether to save HTTP headers to disk. </param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x0600031F RID: 799 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void SaveAs(string filename, bool includeHeaders)
		{
			throw new NotImplementedException();
		}
	}
}
