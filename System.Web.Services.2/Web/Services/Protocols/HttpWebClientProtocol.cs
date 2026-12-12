using System;
using System.Collections;
using System.ComponentModel;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace System.Web.Services.Protocols
{
	/// <summary>Represents the base class for all XML Web service client proxies that use the HTTP transport protocol.</summary>
	// Token: 0x020000CB RID: 203
	[ComVisible(true)]
	public abstract class HttpWebClientProtocol : WebClientProtocol
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Protocols.HttpWebClientProtocol" /> class.</summary>
		// Token: 0x06000718 RID: 1816 RVA: 0x000372FF File Offset: 0x000354FF
		protected HttpWebClientProtocol()
		{
			this.allowAutoRedirect = false;
			this.userAgent = HttpWebClientProtocol.UserAgentDefault;
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x0003731C File Offset: 0x0003551C
		internal HttpWebClientProtocol(HttpWebClientProtocol protocol)
			: base(protocol)
		{
			this.allowAutoRedirect = protocol.allowAutoRedirect;
			this.enableDecompression = protocol.enableDecompression;
			this.cookieJar = protocol.cookieJar;
			this.clientCertificates = protocol.clientCertificates;
			this.proxy = protocol.proxy;
			this.userAgent = protocol.userAgent;
		}

		/// <summary>Gets or sets whether the client automatically follows server redirects.</summary>
		/// <returns>
		///     <see langword="true" /> to automatically redirect the client to follow server redirects; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		/// <exception cref="T:System.Net.WebException">The <see cref="P:System.Web.Services.Protocols.HttpWebClientProtocol.AllowAutoRedirect" /> property is <see langword="false" /> and the Web server attempts to redirect the request. </exception>
		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x0600071A RID: 1818 RVA: 0x00037378 File Offset: 0x00035578
		// (set) Token: 0x0600071B RID: 1819 RVA: 0x00037380 File Offset: 0x00035580
		[DefaultValue(false)]
		[WebServicesDescription("ClientProtocolAllowAutoRedirect")]
		public bool AllowAutoRedirect
		{
			get
			{
				return this.allowAutoRedirect;
			}
			set
			{
				this.allowAutoRedirect = value;
			}
		}

		/// <summary>Gets or sets the collection of cookies.</summary>
		/// <returns>A <see cref="T:System.Net.CookieContainer" /> that represents the cookies for a Web Services client.</returns>
		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x0600071C RID: 1820 RVA: 0x00037389 File Offset: 0x00035589
		// (set) Token: 0x0600071D RID: 1821 RVA: 0x00037391 File Offset: 0x00035591
		[DefaultValue(null)]
		[WebServicesDescription("ClientProtocolCookieContainer")]
		public CookieContainer CookieContainer
		{
			get
			{
				return this.cookieJar;
			}
			set
			{
				this.cookieJar = value;
			}
		}

		/// <summary>Gets the collection of client certificates.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.X509Certificates.X509CertificateCollection" /> that represents the client certificates.</returns>
		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x0600071E RID: 1822 RVA: 0x0003739A File Offset: 0x0003559A
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebServicesDescription("ClientProtocolClientCertificates")]
		public X509CertificateCollection ClientCertificates
		{
			get
			{
				if (this.clientCertificates == null)
				{
					this.clientCertificates = new X509CertificateCollection();
				}
				return this.clientCertificates;
			}
		}

		/// <summary>Gets or sets a value that indicates whether decompression is enabled for this <see cref="T:System.Web.Services.Protocols.HttpWebClientProtocol" />. </summary>
		/// <returns>
		///     <see langword="true" /> if decompression is enabled for this <see cref="T:System.Web.Services.Protocols.HttpWebClientProtocol" />; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600071F RID: 1823 RVA: 0x000373B5 File Offset: 0x000355B5
		// (set) Token: 0x06000720 RID: 1824 RVA: 0x000373BD File Offset: 0x000355BD
		[DefaultValue(false)]
		[WebServicesDescription("ClientProtocolEnableDecompression")]
		public bool EnableDecompression
		{
			get
			{
				return this.enableDecompression;
			}
			set
			{
				this.enableDecompression = value;
			}
		}

		/// <summary>Gets or sets the value for the user agent header that is sent with each request.</summary>
		/// <returns>The value of the HTTP protocol user agent header. The default is "MS Web Services Client Protocol <paramref name="number" /> ", where <paramref name="number" /> is the version of the common language runtime (for example, 1.0.3705.0).</returns>
		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000721 RID: 1825 RVA: 0x000373C6 File Offset: 0x000355C6
		// (set) Token: 0x06000722 RID: 1826 RVA: 0x000373DC File Offset: 0x000355DC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebServicesDescription("ClientProtocolUserAgent")]
		public string UserAgent
		{
			get
			{
				if (this.userAgent != null)
				{
					return this.userAgent;
				}
				return string.Empty;
			}
			set
			{
				this.userAgent = value;
			}
		}

		/// <summary>Gets or sets proxy information for making an XML Web service request through a firewall.</summary>
		/// <returns>An <see cref="T:System.Net.IWebProxy" /> that contains the proxy information for making requests through a firewall. The default value is the operating system proxy settings.</returns>
		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000723 RID: 1827 RVA: 0x000373E5 File Offset: 0x000355E5
		// (set) Token: 0x06000724 RID: 1828 RVA: 0x000373ED File Offset: 0x000355ED
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IWebProxy Proxy
		{
			get
			{
				return this.proxy;
			}
			set
			{
				this.proxy = value;
			}
		}

		/// <summary>Creates a <see cref="T:System.Net.WebRequest" /> for the specified URI.</summary>
		/// <param name="uri">The <see cref="T:System.Uri" /> for creating the <see cref="T:System.Net.WebRequest" />. </param>
		/// <returns>The created <see cref="T:System.Net.WebRequest" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <paramref name="uri" /> parameter is <see langword="null" />. </exception>
		// Token: 0x06000725 RID: 1829 RVA: 0x000373F8 File Offset: 0x000355F8
		protected override WebRequest GetWebRequest(Uri uri)
		{
			WebRequest webRequest = base.GetWebRequest(uri);
			HttpWebRequest httpWebRequest = webRequest as HttpWebRequest;
			if (httpWebRequest != null)
			{
				httpWebRequest.UserAgent = this.UserAgent;
				httpWebRequest.AllowAutoRedirect = this.allowAutoRedirect;
				httpWebRequest.AutomaticDecompression = (this.enableDecompression ? DecompressionMethods.GZip : DecompressionMethods.None);
				httpWebRequest.AllowWriteStreamBuffering = true;
				httpWebRequest.SendChunked = false;
				if (this.unsafeAuthenticatedConnectionSharing != httpWebRequest.UnsafeAuthenticatedConnectionSharing)
				{
					httpWebRequest.UnsafeAuthenticatedConnectionSharing = this.unsafeAuthenticatedConnectionSharing;
				}
				if (this.proxy != null)
				{
					httpWebRequest.Proxy = this.proxy;
				}
				if (this.clientCertificates != null && this.clientCertificates.Count > 0)
				{
					httpWebRequest.ClientCertificates.AddRange(this.clientCertificates);
				}
				httpWebRequest.CookieContainer = this.cookieJar;
			}
			return webRequest;
		}

		/// <summary>Returns a response from a synchronous request to an XML Web service method.</summary>
		/// <param name="request">The <see cref="T:System.Net.WebRequest" /> from which to get the response. </param>
		/// <returns>A response from a synchronous request to an XML Web service method.</returns>
		// Token: 0x06000726 RID: 1830 RVA: 0x000374B4 File Offset: 0x000356B4
		protected override WebResponse GetWebResponse(WebRequest request)
		{
			return base.GetWebResponse(request);
		}

		/// <summary>Returns a response from an asynchronous request to an XML Web service method.</summary>
		/// <param name="request">The <see cref="T:System.Net.WebRequest" /> from which to get the response. </param>
		/// <param name="result">The <see cref="T:System.IAsyncResult" /> to pass to <see cref="M:System.Net.HttpWebRequest.EndGetResponse(System.IAsyncResult)" /> when the response has completed. </param>
		/// <returns>A response from an asynchronous request to an XML Web service method.</returns>
		// Token: 0x06000727 RID: 1831 RVA: 0x000374CC File Offset: 0x000356CC
		protected override WebResponse GetWebResponse(WebRequest request, IAsyncResult result)
		{
			return base.GetWebResponse(request, result);
		}

		/// <summary>Gets or sets a value that indicates whether connection sharing is enabled when the client uses NTLM authentication to connect to the Web server that hosts the XML Web service.</summary>
		/// <returns>
		///     <see langword="true" /> if connection sharing is enabled; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000728 RID: 1832 RVA: 0x000374E3 File Offset: 0x000356E3
		// (set) Token: 0x06000729 RID: 1833 RVA: 0x000374EB File Offset: 0x000356EB
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool UnsafeAuthenticatedConnectionSharing
		{
			get
			{
				return this.unsafeAuthenticatedConnectionSharing;
			}
			set
			{
				this.unsafeAuthenticatedConnectionSharing = value;
			}
		}

		/// <summary>Cancels an asynchronous call to an XML Web service method, unless the call has already completed.</summary>
		/// <param name="userState">The object provided in the last parameter to the asynchronous call of the <see langword="Begin" /> method.</param>
		// Token: 0x0600072A RID: 1834 RVA: 0x000374F4 File Offset: 0x000356F4
		protected void CancelAsync(object userState)
		{
			if (userState == null)
			{
				userState = base.NullToken;
			}
			WebClientAsyncResult webClientAsyncResult = this.OperationCompleted(userState, new object[1], null, true);
			if (webClientAsyncResult != null)
			{
				webClientAsyncResult.Abort();
			}
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x00037528 File Offset: 0x00035728
		internal WebClientAsyncResult OperationCompleted(object userState, object[] parameters, Exception e, bool canceled)
		{
			WebClientAsyncResult webClientAsyncResult = (WebClientAsyncResult)base.AsyncInvokes[userState];
			if (webClientAsyncResult != null)
			{
				AsyncOperation asyncOperation = (AsyncOperation)webClientAsyncResult.AsyncState;
				UserToken userToken = (UserToken)asyncOperation.UserSuppliedState;
				InvokeCompletedEventArgs e2 = new InvokeCompletedEventArgs(parameters, e, canceled, userState);
				base.AsyncInvokes.Remove(userState);
				asyncOperation.PostOperationCompleted(userToken.Callback, e2);
			}
			return webClientAsyncResult;
		}

		/// <summary>Gets the <see cref="T:System.Xml.Serialization.XmlMembersMapping" /> for each XML Web service method exposed by the specified type, and stores the mappings in the specified <see cref="T:System.Collections.ArrayList" />.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> that exposes the XML Web service methods.</param>
		/// <param name="mappings">A <see cref="T:System.Collections.ArrayList" /> that is used to store the mappings.</param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="type" /> can be assigned to a <see cref="T:System.Web.Services.Protocols.SoapHttpClientProtocol" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600072C RID: 1836 RVA: 0x00037588 File Offset: 0x00035788
		public static bool GenerateXmlMappings(Type type, ArrayList mappings)
		{
			if (!typeof(SoapHttpClientProtocol).IsAssignableFrom(type))
			{
				return false;
			}
			WebServiceBindingAttribute attribute = WebServiceBindingReflector.GetAttribute(type);
			if (attribute == null)
			{
				throw new InvalidOperationException(Res.GetString("WebClientBindingAttributeRequired"));
			}
			string @namespace = attribute.Namespace;
			bool flag = SoapReflector.ServiceDefaultIsEncoded(type);
			ArrayList arrayList = new ArrayList();
			SoapClientType.GenerateXmlMappings(type, arrayList, @namespace, flag, mappings);
			return true;
		}

		/// <summary>Gets the <see cref="T:System.Xml.Serialization.XmlMembersMapping" /> for each XML Web service method exposed by the specified types, and stores the mappings in the specified <see cref="T:System.Collections.ArrayList" />, as well as in a <see cref="T:System.Collections.Hashtable" /> that this method returns.</summary>
		/// <param name="types">An array of type <see cref="T:System.Type" /> that contains the types that expose the XML Web service methods.</param>
		/// <param name="mappings">A <see cref="T:System.Collections.ArrayList" /> that is used to store the mappings.</param>
		/// <returns>A <see cref="T:System.Collections.Hashtable" /> that contains the <see cref="T:System.Xml.Serialization.XmlMembersMapping" /> for each XML Web service method exposed by the specified types. The types contained in <paramref name="types" /> are used as keys.</returns>
		// Token: 0x0600072D RID: 1837 RVA: 0x000375E4 File Offset: 0x000357E4
		public static Hashtable GenerateXmlMappings(Type[] types, ArrayList mappings)
		{
			if (types == null)
			{
				throw new ArgumentNullException("types");
			}
			Hashtable hashtable = new Hashtable();
			foreach (Type type in types)
			{
				ArrayList arrayList = new ArrayList();
				if (HttpWebClientProtocol.GenerateXmlMappings(type, mappings))
				{
					hashtable.Add(type, arrayList);
					mappings.Add(arrayList);
				}
			}
			return hashtable;
		}

		// Token: 0x040004D1 RID: 1233
		private bool allowAutoRedirect;

		// Token: 0x040004D2 RID: 1234
		private bool enableDecompression;

		// Token: 0x040004D3 RID: 1235
		private CookieContainer cookieJar;

		// Token: 0x040004D4 RID: 1236
		private X509CertificateCollection clientCertificates;

		// Token: 0x040004D5 RID: 1237
		private IWebProxy proxy;

		// Token: 0x040004D6 RID: 1238
		private static string UserAgentDefault = "Mozilla/4.0 (compatible; MSIE 6.0; MS Web Services Client Protocol " + Environment.Version.ToString() + ")";

		// Token: 0x040004D7 RID: 1239
		private string userAgent;

		// Token: 0x040004D8 RID: 1240
		private bool unsafeAuthenticatedConnectionSharing;
	}
}
