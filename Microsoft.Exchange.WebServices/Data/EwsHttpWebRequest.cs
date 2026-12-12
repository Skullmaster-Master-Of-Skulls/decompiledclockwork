using System;
using System.IO;
using System.Net;
using System.Security.Cryptography.X509Certificates;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an implementation of the IEwsHttpWebRequest interface that uses HttpWebRequest.
	/// </summary>
	// Token: 0x020000C8 RID: 200
	internal class EwsHttpWebRequest : IEwsHttpWebRequest
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.EwsHttpWebRequest" /> class.
		/// </summary>
		/// <param name="uri">The URI.</param>
		// Token: 0x060008EC RID: 2284 RVA: 0x0001DAE6 File Offset: 0x0001CAE6
		internal EwsHttpWebRequest(Uri uri)
		{
			this.request = (HttpWebRequest)WebRequest.Create(uri);
		}

		/// <summary>
		/// Aborts this instance.
		/// </summary>
		// Token: 0x060008ED RID: 2285 RVA: 0x0001DAFF File Offset: 0x0001CAFF
		void IEwsHttpWebRequest.Abort()
		{
			this.request.Abort();
		}

		/// <summary>
		/// Begins an asynchronous request for a <see cref="T:System.IO.Stream" /> object to use to write data.
		/// </summary>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate.</param>
		/// <param name="state">The state object for this request.</param>
		/// <returns>
		/// An <see cref="T:System.IAsyncResult" /> that references the asynchronous request.
		/// </returns>
		// Token: 0x060008EE RID: 2286 RVA: 0x0001DB0C File Offset: 0x0001CB0C
		IAsyncResult IEwsHttpWebRequest.BeginGetRequestStream(AsyncCallback callback, object state)
		{
			return this.request.BeginGetRequestStream(callback, state);
		}

		/// <summary>
		/// Begins an asynchronous request to an Internet resource.
		/// </summary>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate</param>
		/// <param name="state">The state object for this request.</param>
		/// <returns>
		/// An <see cref="T:System.IAsyncResult" /> that references the asynchronous request for a response.
		/// </returns>
		// Token: 0x060008EF RID: 2287 RVA: 0x0001DB1B File Offset: 0x0001CB1B
		IAsyncResult IEwsHttpWebRequest.BeginGetResponse(AsyncCallback callback, object state)
		{
			return this.request.BeginGetResponse(callback, state);
		}

		/// <summary>
		/// Ends an asynchronous request for a <see cref="T:System.IO.Stream" /> object to use to write data.
		/// </summary>
		/// <param name="asyncResult">The pending request for a stream.</param>
		/// <returns>
		/// A <see cref="T:System.IO.Stream" /> to use to write request data.
		/// </returns>
		// Token: 0x060008F0 RID: 2288 RVA: 0x0001DB2A File Offset: 0x0001CB2A
		Stream IEwsHttpWebRequest.EndGetRequestStream(IAsyncResult asyncResult)
		{
			return this.request.EndGetRequestStream(asyncResult);
		}

		/// <summary>
		/// Ends an asynchronous request to an Internet resource.
		/// </summary>
		/// <param name="asyncResult">The pending request for a response.</param>
		/// <returns>
		/// A <see cref="T:Microsoft.Exchange.WebServices.Data.IEwsHttpWebResponse" /> that contains the response from the Internet resource.
		/// </returns>
		// Token: 0x060008F1 RID: 2289 RVA: 0x0001DB38 File Offset: 0x0001CB38
		IEwsHttpWebResponse IEwsHttpWebRequest.EndGetResponse(IAsyncResult asyncResult)
		{
			return new EwsHttpWebResponse((HttpWebResponse)this.request.EndGetResponse(asyncResult));
		}

		/// <summary>
		/// Gets a <see cref="T:System.IO.Stream" /> object to use to write request data.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.IO.Stream" /> to use to write request data.
		/// </returns>
		// Token: 0x060008F2 RID: 2290 RVA: 0x0001DB50 File Offset: 0x0001CB50
		Stream IEwsHttpWebRequest.GetRequestStream()
		{
			return this.request.GetRequestStream();
		}

		/// <summary>
		/// Returns a response from an Internet resource.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.Net.HttpWebResponse" /> that contains the response from the Internet resource.
		/// </returns>
		// Token: 0x060008F3 RID: 2291 RVA: 0x0001DB5D File Offset: 0x0001CB5D
		IEwsHttpWebResponse IEwsHttpWebRequest.GetResponse()
		{
			return new EwsHttpWebResponse(this.request.GetResponse() as HttpWebResponse);
		}

		/// <summary>
		/// Gets or sets the value of the Accept HTTP header.
		/// </summary>
		/// <returns>The value of the Accept HTTP header. The default value is null.</returns>
		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060008F4 RID: 2292 RVA: 0x0001DB74 File Offset: 0x0001CB74
		// (set) Token: 0x060008F5 RID: 2293 RVA: 0x0001DB81 File Offset: 0x0001CB81
		string IEwsHttpWebRequest.Accept
		{
			get
			{
				return this.request.Accept;
			}
			set
			{
				this.request.Accept = value;
			}
		}

		/// <summary>
		/// Gets or sets a value that indicates whether the request should follow redirection responses.
		/// </summary>
		/// <returns>
		/// True if the request should automatically follow redirection responses from the Internet resource; otherwise, false.
		/// The default value is true.
		/// </returns>
		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060008F6 RID: 2294 RVA: 0x0001DB8F File Offset: 0x0001CB8F
		// (set) Token: 0x060008F7 RID: 2295 RVA: 0x0001DB9C File Offset: 0x0001CB9C
		bool IEwsHttpWebRequest.AllowAutoRedirect
		{
			get
			{
				return this.request.AllowAutoRedirect;
			}
			set
			{
				this.request.AllowAutoRedirect = value;
			}
		}

		/// <summary>
		/// Gets or sets the client certificates.
		/// </summary>
		/// <value></value>
		/// <returns>The collection of X509 client certificates.</returns>
		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060008F8 RID: 2296 RVA: 0x0001DBAA File Offset: 0x0001CBAA
		// (set) Token: 0x060008F9 RID: 2297 RVA: 0x0001DBB7 File Offset: 0x0001CBB7
		X509CertificateCollection IEwsHttpWebRequest.ClientCertificates
		{
			get
			{
				return this.request.ClientCertificates;
			}
			set
			{
				this.request.ClientCertificates = value;
			}
		}

		/// <summary>
		/// Gets or sets the value of the Content-type HTTP header.
		/// </summary>
		/// <returns>The value of the Content-type HTTP header. The default value is null.</returns>
		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060008FA RID: 2298 RVA: 0x0001DBC5 File Offset: 0x0001CBC5
		// (set) Token: 0x060008FB RID: 2299 RVA: 0x0001DBD2 File Offset: 0x0001CBD2
		string IEwsHttpWebRequest.ContentType
		{
			get
			{
				return this.request.ContentType;
			}
			set
			{
				this.request.ContentType = value;
			}
		}

		/// <summary>
		/// Gets or sets the cookie container.
		/// </summary>
		/// <value>The cookie container.</value>
		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x0001DBE0 File Offset: 0x0001CBE0
		// (set) Token: 0x060008FD RID: 2301 RVA: 0x0001DBED File Offset: 0x0001CBED
		CookieContainer IEwsHttpWebRequest.CookieContainer
		{
			get
			{
				return this.request.CookieContainer;
			}
			set
			{
				this.request.CookieContainer = value;
			}
		}

		/// <summary>
		/// Gets or sets authentication information for the request.
		/// </summary>
		/// <returns>An <see cref="T:System.Net.ICredentials" /> that contains the authentication credentials associated with the request. The default is null.</returns>
		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x0001DBFB File Offset: 0x0001CBFB
		// (set) Token: 0x060008FF RID: 2303 RVA: 0x0001DC08 File Offset: 0x0001CC08
		ICredentials IEwsHttpWebRequest.Credentials
		{
			get
			{
				return this.request.Credentials;
			}
			set
			{
				this.request.Credentials = value;
			}
		}

		/// <summary>
		/// Specifies a collection of the name/value pairs that make up the HTTP headers.
		/// </summary>
		/// <returns>A <see cref="T:System.Net.WebHeaderCollection" /> that contains the name/value pairs that make up the headers for the HTTP request.</returns>
		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000900 RID: 2304 RVA: 0x0001DC16 File Offset: 0x0001CC16
		// (set) Token: 0x06000901 RID: 2305 RVA: 0x0001DC23 File Offset: 0x0001CC23
		WebHeaderCollection IEwsHttpWebRequest.Headers
		{
			get
			{
				return this.request.Headers;
			}
			set
			{
				this.request.Headers = value;
			}
		}

		/// <summary>
		/// Gets or sets the method for the request.
		/// </summary>
		/// <returns>The request method to use to contact the Internet resource. The default value is GET.</returns>
		/// <exception cref="T:System.ArgumentException">No method is supplied.-or- The method string contains invalid characters. </exception>
		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000902 RID: 2306 RVA: 0x0001DC31 File Offset: 0x0001CC31
		// (set) Token: 0x06000903 RID: 2307 RVA: 0x0001DC3E File Offset: 0x0001CC3E
		string IEwsHttpWebRequest.Method
		{
			get
			{
				return this.request.Method;
			}
			set
			{
				this.request.Method = value;
			}
		}

		/// <summary>
		/// Gets or sets proxy information for the request.
		/// </summary>
		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000904 RID: 2308 RVA: 0x0001DC4C File Offset: 0x0001CC4C
		// (set) Token: 0x06000905 RID: 2309 RVA: 0x0001DC59 File Offset: 0x0001CC59
		IWebProxy IEwsHttpWebRequest.Proxy
		{
			get
			{
				return this.request.Proxy;
			}
			set
			{
				this.request.Proxy = value;
			}
		}

		/// <summary>
		/// Gets or sets a value that indicates whether to send an authenticate header with the request.
		/// </summary>
		/// <returns>true to send a WWW-authenticate HTTP header with requests after authentication has taken place; otherwise, false. The default is false.</returns>
		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000906 RID: 2310 RVA: 0x0001DC67 File Offset: 0x0001CC67
		// (set) Token: 0x06000907 RID: 2311 RVA: 0x0001DC74 File Offset: 0x0001CC74
		bool IEwsHttpWebRequest.PreAuthenticate
		{
			get
			{
				return this.request.PreAuthenticate;
			}
			set
			{
				this.request.PreAuthenticate = value;
			}
		}

		/// <summary>
		/// Gets the original Uniform Resource Identifier (URI) of the request.
		/// </summary>
		/// <returns>A <see cref="T:System.Uri" /> that contains the URI of the Internet resource passed to the <see cref="M:System.Net.WebRequest.Create(System.String)" /> method.</returns>
		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000908 RID: 2312 RVA: 0x0001DC82 File Offset: 0x0001CC82
		Uri IEwsHttpWebRequest.RequestUri
		{
			get
			{
				return this.request.RequestUri;
			}
		}

		/// <summary>
		/// Gets or sets the time-out value in milliseconds for the <see cref="M:System.Net.HttpWebRequest.GetResponse" /> and <see cref="M:System.Net.HttpWebRequest.GetRequestStream" /> methods.
		/// </summary>
		/// <returns>The number of milliseconds to wait before the request times out. The default is 100,000 milliseconds (100 seconds).</returns>
		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000909 RID: 2313 RVA: 0x0001DC8F File Offset: 0x0001CC8F
		// (set) Token: 0x0600090A RID: 2314 RVA: 0x0001DC9C File Offset: 0x0001CC9C
		int IEwsHttpWebRequest.Timeout
		{
			get
			{
				return this.request.Timeout;
			}
			set
			{
				this.request.Timeout = value;
			}
		}

		/// <summary>
		/// Gets or sets a <see cref="T:System.Boolean" /> value that controls whether default credentials are sent with requests.
		/// </summary>
		/// <returns>true if the default credentials are used; otherwise false. The default value is false.</returns>
		// Token: 0x1700023E RID: 574
		// (get) Token: 0x0600090B RID: 2315 RVA: 0x0001DCAA File Offset: 0x0001CCAA
		// (set) Token: 0x0600090C RID: 2316 RVA: 0x0001DCB7 File Offset: 0x0001CCB7
		bool IEwsHttpWebRequest.UseDefaultCredentials
		{
			get
			{
				return this.request.UseDefaultCredentials;
			}
			set
			{
				this.request.UseDefaultCredentials = value;
			}
		}

		/// <summary>
		/// Gets or sets the value of the User-agent HTTP header.
		/// </summary>
		/// <returns>The value of the User-agent HTTP header. The default value is null.The value for this property is stored in <see cref="T:System.Net.WebHeaderCollection" />. If WebHeaderCollection is set, the property value is lost.</returns>
		// Token: 0x1700023F RID: 575
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x0001DCC5 File Offset: 0x0001CCC5
		// (set) Token: 0x0600090E RID: 2318 RVA: 0x0001DCD2 File Offset: 0x0001CCD2
		string IEwsHttpWebRequest.UserAgent
		{
			get
			{
				return this.request.UserAgent;
			}
			set
			{
				this.request.UserAgent = value;
			}
		}

		/// <summary>
		/// Gets or sets if the request to the internet resource should contain a Connection HTTP header with the value Keep-alive
		/// </summary>
		// Token: 0x17000240 RID: 576
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x0001DCE0 File Offset: 0x0001CCE0
		// (set) Token: 0x06000910 RID: 2320 RVA: 0x0001DCED File Offset: 0x0001CCED
		public bool KeepAlive
		{
			get
			{
				return this.request.KeepAlive;
			}
			set
			{
				this.request.KeepAlive = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the connection group for the request. 
		/// </summary>
		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x0001DCFB File Offset: 0x0001CCFB
		// (set) Token: 0x06000912 RID: 2322 RVA: 0x0001DD08 File Offset: 0x0001CD08
		public string ConnectionGroupName
		{
			get
			{
				return this.request.ConnectionGroupName;
			}
			set
			{
				this.request.ConnectionGroupName = value;
			}
		}

		/// <summary>
		/// Underlying HttpWebRequest.
		/// </summary>
		// Token: 0x040002C3 RID: 707
		private HttpWebRequest request;
	}
}
