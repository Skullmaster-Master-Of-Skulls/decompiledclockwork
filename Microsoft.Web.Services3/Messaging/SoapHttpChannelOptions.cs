using System;
using System.Net;
using System.Security.Cryptography.X509Certificates;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000B2 RID: 178
	public sealed class SoapHttpChannelOptions
	{
		// Token: 0x06000580 RID: 1408 RVA: 0x0001658A File Offset: 0x0001558A
		internal SoapHttpChannelOptions()
		{
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x000165AF File Offset: 0x000155AF
		// (set) Token: 0x06000582 RID: 1410 RVA: 0x000165B7 File Offset: 0x000155B7
		public bool AllowAutoRedirect
		{
			get
			{
				return this._allowAutoRedirect;
			}
			set
			{
				this._allowAutoRedirect = value;
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x000165C0 File Offset: 0x000155C0
		public X509CertificateCollection ClientCertificates
		{
			get
			{
				if (this._certificates == null)
				{
					this._certificates = new X509CertificateCollection();
				}
				return this._certificates;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x000165DB File Offset: 0x000155DB
		// (set) Token: 0x06000585 RID: 1413 RVA: 0x000165E3 File Offset: 0x000155E3
		public string Connection
		{
			get
			{
				return this._connection;
			}
			set
			{
				this._connection = value;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x000165EC File Offset: 0x000155EC
		// (set) Token: 0x06000587 RID: 1415 RVA: 0x000165F4 File Offset: 0x000155F4
		public string ConnectionGroupName
		{
			get
			{
				return this._connectionGroupName;
			}
			set
			{
				this._connectionGroupName = value;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000588 RID: 1416 RVA: 0x000165FD File Offset: 0x000155FD
		// (set) Token: 0x06000589 RID: 1417 RVA: 0x00016605 File Offset: 0x00015605
		public CookieContainer CookieContainer
		{
			get
			{
				return this._cookies;
			}
			set
			{
				this._cookies = value;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600058A RID: 1418 RVA: 0x0001660E File Offset: 0x0001560E
		// (set) Token: 0x0600058B RID: 1419 RVA: 0x00016616 File Offset: 0x00015616
		public ICredentials Credentials
		{
			get
			{
				return this._credentials;
			}
			set
			{
				this._credentials = value;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x0001661F File Offset: 0x0001561F
		// (set) Token: 0x0600058D RID: 1421 RVA: 0x00016627 File Offset: 0x00015627
		public bool KeepAlive
		{
			get
			{
				return this._keepAlive;
			}
			set
			{
				this._keepAlive = value;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x00016630 File Offset: 0x00015630
		// (set) Token: 0x0600058F RID: 1423 RVA: 0x00016638 File Offset: 0x00015638
		public bool PreAuthenticate
		{
			get
			{
				return this._preAuthenticate;
			}
			set
			{
				this._preAuthenticate = value;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x00016641 File Offset: 0x00015641
		// (set) Token: 0x06000591 RID: 1425 RVA: 0x00016649 File Offset: 0x00015649
		public IWebProxy Proxy
		{
			get
			{
				return this._proxy;
			}
			set
			{
				this._proxy = value;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x00016652 File Offset: 0x00015652
		// (set) Token: 0x06000593 RID: 1427 RVA: 0x0001665A File Offset: 0x0001565A
		public bool SendChunked
		{
			get
			{
				return this._sendChunked;
			}
			set
			{
				this._sendChunked = value;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x00016663 File Offset: 0x00015663
		// (set) Token: 0x06000595 RID: 1429 RVA: 0x0001666B File Offset: 0x0001566B
		public int Timeout
		{
			get
			{
				return this._timeout;
			}
			set
			{
				this._timeout = value;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x00016674 File Offset: 0x00015674
		// (set) Token: 0x06000597 RID: 1431 RVA: 0x0001667C File Offset: 0x0001567C
		public bool UnsafeAuthenticatedConnectionSharing
		{
			get
			{
				return this._unsafeSharing;
			}
			set
			{
				this._unsafeSharing = value;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x00016685 File Offset: 0x00015685
		// (set) Token: 0x06000599 RID: 1433 RVA: 0x0001668D File Offset: 0x0001568D
		public string UserAgent
		{
			get
			{
				return this._agent;
			}
			set
			{
				this._agent = value;
			}
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x00016698 File Offset: 0x00015698
		public void ExportTo(HttpWebRequest webRequest)
		{
			if (webRequest != null)
			{
				webRequest.AllowAutoRedirect = this.AllowAutoRedirect;
				if (this.ClientCertificates != null)
				{
					foreach (X509Certificate x509Certificate in this.ClientCertificates)
					{
						webRequest.ClientCertificates.Add(x509Certificate);
					}
				}
				if (webRequest.Connection != this.Connection)
				{
					webRequest.Connection = this.Connection;
				}
				webRequest.ConnectionGroupName = this.ConnectionGroupName;
				webRequest.CookieContainer = this.CookieContainer;
				webRequest.Credentials = this.Credentials;
				webRequest.KeepAlive = this.KeepAlive;
				webRequest.PreAuthenticate = this.PreAuthenticate;
				if (this.Proxy != null)
				{
					webRequest.Proxy = this.Proxy;
				}
				webRequest.UnsafeAuthenticatedConnectionSharing = this.UnsafeAuthenticatedConnectionSharing;
				webRequest.UserAgent = this.UserAgent;
				webRequest.SendChunked = this.SendChunked;
				webRequest.Timeout = this.Timeout;
			}
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x000167AC File Offset: 0x000157AC
		public void ImportFrom(HttpWebRequest webRequest)
		{
			if (webRequest != null)
			{
				this.AllowAutoRedirect = webRequest.AllowAutoRedirect;
				if (webRequest.ClientCertificates != null)
				{
					foreach (X509Certificate x509Certificate in webRequest.ClientCertificates)
					{
						this.ClientCertificates.Add(x509Certificate);
					}
				}
				if (this.Connection != webRequest.Connection)
				{
					this.Connection = webRequest.Connection;
				}
				this.ConnectionGroupName = webRequest.ConnectionGroupName;
				this.CookieContainer = webRequest.CookieContainer;
				this.Credentials = webRequest.Credentials;
				this.KeepAlive = webRequest.KeepAlive;
				this.PreAuthenticate = webRequest.PreAuthenticate;
				if (webRequest.Proxy != null)
				{
					this.Proxy = webRequest.Proxy;
				}
				this.UnsafeAuthenticatedConnectionSharing = webRequest.UnsafeAuthenticatedConnectionSharing;
				this.UserAgent = webRequest.UserAgent;
				this.SendChunked = webRequest.SendChunked;
				this.Timeout = webRequest.Timeout;
			}
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x000168C0 File Offset: 0x000158C0
		public void ImportFrom(SoapHttpChannelOptions options)
		{
			if (options != null)
			{
				this.AllowAutoRedirect = options.AllowAutoRedirect;
				if (options.ClientCertificates != null)
				{
					foreach (X509Certificate x509Certificate in options.ClientCertificates)
					{
						this.ClientCertificates.Add(x509Certificate);
					}
				}
				if (this.Connection != options.Connection)
				{
					this.Connection = options.Connection;
				}
				this.ConnectionGroupName = options.ConnectionGroupName;
				this.CookieContainer = options.CookieContainer;
				this.Credentials = options.Credentials;
				this.KeepAlive = options.KeepAlive;
				this.PreAuthenticate = options.PreAuthenticate;
				if (options.Proxy != null)
				{
					this.Proxy = options.Proxy;
				}
				this.UnsafeAuthenticatedConnectionSharing = options.UnsafeAuthenticatedConnectionSharing;
				this.UserAgent = options.UserAgent;
				this.SendChunked = options.SendChunked;
				this.Timeout = options.Timeout;
			}
		}

		// Token: 0x040004D0 RID: 1232
		private string _agent = "Microsoft WSE 3.0";

		// Token: 0x040004D1 RID: 1233
		private bool _allowAutoRedirect;

		// Token: 0x040004D2 RID: 1234
		private X509CertificateCollection _certificates;

		// Token: 0x040004D3 RID: 1235
		private string _connectionGroupName = string.Empty;

		// Token: 0x040004D4 RID: 1236
		private string _connection;

		// Token: 0x040004D5 RID: 1237
		private CookieContainer _cookies;

		// Token: 0x040004D6 RID: 1238
		private ICredentials _credentials;

		// Token: 0x040004D7 RID: 1239
		private bool _keepAlive = true;

		// Token: 0x040004D8 RID: 1240
		private bool _preAuthenticate;

		// Token: 0x040004D9 RID: 1241
		private IWebProxy _proxy;

		// Token: 0x040004DA RID: 1242
		private bool _unsafeSharing;

		// Token: 0x040004DB RID: 1243
		private int _timeout;

		// Token: 0x040004DC RID: 1244
		private bool _sendChunked;
	}
}
