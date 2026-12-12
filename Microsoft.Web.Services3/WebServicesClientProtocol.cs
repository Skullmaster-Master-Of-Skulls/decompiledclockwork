using System;
using System.Globalization;
using System.Net;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Design;
using Microsoft.Web.Services3.Messaging.Configuration;
using Microsoft.Web.Services3.Mime;
using Microsoft.Web.Services3.Referral;
using Microsoft.Web.Services3.Security;
using Microsoft.Web.Services3.Security.Tokens;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3
{
	// Token: 0x0200005E RID: 94
	public class WebServicesClientProtocol : SoapHttpClientProtocol
	{
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000359 RID: 857 RVA: 0x0000D320 File Offset: 0x0000C320
		// (set) Token: 0x0600035A RID: 858 RVA: 0x0000D328 File Offset: 0x0000C328
		internal StateManager CurrentOperationState
		{
			get
			{
				return this.currentOperationState;
			}
			set
			{
				this.currentOperationState = value;
			}
		}

		// Token: 0x0600035B RID: 859 RVA: 0x0000D334 File Offset: 0x0000C334
		public WebServicesClientProtocol()
		{
			this._requestContext = new SoapContext();
			this._requestContext.SessionState = new StateManager();
			this._requestContext.OperationState = new StateManager();
			this._requestContext.MessageState = new StateManager();
			this.credentials = new CredentialSet();
			this._requestContext.Addressing.ReplyTo = new ReplyTo(WSAddressing.AnonymousRole);
			this.InitializePipeline();
			if (this.IsLocalFileSystemWebService(this.Url))
			{
				this.UseDefaultCredentials = true;
				this.useDefaultCredentialsSetExplicitly = false;
				return;
			}
			this.useDefaultCredentialsSetExplicitly = true;
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600035C RID: 860 RVA: 0x0000D3E4 File Offset: 0x0000C3E4
		// (set) Token: 0x0600035D RID: 861 RVA: 0x0000D3EC File Offset: 0x0000C3EC
		internal WebServicesClientAsyncResult AsyncResult
		{
			get
			{
				return this._asyncResult;
			}
			set
			{
				this._asyncResult = value;
			}
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0000D3F8 File Offset: 0x0000C3F8
		private void InitializePipeline()
		{
			Pipeline pipeline = Pipeline.TryCreateForClient(base.GetType());
			if (pipeline == null)
			{
				this.SetPolicy(Policy.CreateWse2PipelinePolicy());
				return;
			}
			this.Pipeline = pipeline;
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0000D428 File Offset: 0x0000C428
		public void SetPolicy(Policy policy)
		{
			if (policy == null)
			{
				throw new ArgumentNullException("policy");
			}
			this.Pipeline = policy.CreateClientPipeline(new PipelineCreationContext(base.GetType()));
			this._requestContext.SessionState = new StateManager();
			this._requestContext.OperationState = new StateManager();
			this._requestContext.MessageState = new StateManager();
			this._requestContext.Credentials.SetCredentials(this.credentials);
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0000D4A4 File Offset: 0x0000C4A4
		public void SetPolicy(string policyName)
		{
			if (policyName == null)
			{
				throw new ArgumentNullException("policyName");
			}
			if (Policies.Default.ContainsKey(policyName))
			{
				this.SetPolicy(Policies.Default[policyName]);
				return;
			}
			throw new ArgumentOutOfRangeException(string.Format(CultureInfo.CurrentCulture, "Policy '{0}' is not configured in the system", new object[] { policyName }));
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000361 RID: 865 RVA: 0x0000D4FE File Offset: 0x0000C4FE
		// (set) Token: 0x06000362 RID: 866 RVA: 0x0000D508 File Offset: 0x0000C508
		public EndpointReference Destination
		{
			get
			{
				return this._destination;
			}
			set
			{
				if (value == null || value.Address == null || value.Address.Value == null)
				{
					throw new ArgumentNullException("Destination");
				}
				Uri uri = ReferralCache.ResolvePath((Uri)value.Address);
				if (uri != null)
				{
					value.Via = uri;
					base.Url = uri.AbsoluteUri;
				}
				else
				{
					base.Url = value.Address.Value.AbsoluteUri;
				}
				this._destination = value;
				this._requestContext.Addressing.Destination = value;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000363 RID: 867 RVA: 0x0000D5AC File Offset: 0x0000C5AC
		// (set) Token: 0x06000364 RID: 868 RVA: 0x0000D5C9 File Offset: 0x0000C5C9
		public Pipeline Pipeline
		{
			get
			{
				if (this._pipeline == null)
				{
					this._pipeline = new Pipeline(null, null);
				}
				return this._pipeline;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Pipeline");
				}
				this._pipeline = value;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000365 RID: 869 RVA: 0x0000D5E0 File Offset: 0x0000C5E0
		// (set) Token: 0x06000366 RID: 870 RVA: 0x0000D5E8 File Offset: 0x0000C5E8
		public bool RequireMtom
		{
			get
			{
				return this._requireMtom;
			}
			set
			{
				this._requireMtom = value;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000367 RID: 871 RVA: 0x0000D5F1 File Offset: 0x0000C5F1
		public SoapContext RequestSoapContext
		{
			get
			{
				return this._requestContext;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000368 RID: 872 RVA: 0x0000D5F9 File Offset: 0x0000C5F9
		public SoapContext ResponseSoapContext
		{
			get
			{
				return this._responseContext;
			}
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0000D604 File Offset: 0x0000C604
		public void SetClientCredential<TSecurityToken>(TSecurityToken clientToken) where TSecurityToken : SecurityToken
		{
			if (typeof(TSecurityToken).Equals(typeof(SecurityContextToken)))
			{
				this.RequestSoapContext.SessionState.Set<SecureConversationCorrelationState>(new SecureConversationCorrelationState((SecurityContextToken)((object)clientToken)));
				return;
			}
			this.credentials.SetClientToken<TSecurityToken>(clientToken);
			this.RequestSoapContext.Credentials.UltimateReceiver.SetClientToken<TSecurityToken>(clientToken);
		}

		// Token: 0x0600036A RID: 874 RVA: 0x0000D674 File Offset: 0x0000C674
		public TSecurityToken GetClientCredential<TSecurityToken>() where TSecurityToken : SecurityToken
		{
			TSecurityToken tsecurityToken = default(TSecurityToken);
			if (typeof(TSecurityToken).Equals(typeof(SecurityContextToken)))
			{
				SecureConversationCorrelationState secureConversationCorrelationState = this.RequestSoapContext.SessionState.Get<SecureConversationCorrelationState>();
				if (secureConversationCorrelationState != null)
				{
					tsecurityToken = (TSecurityToken)((object)secureConversationCorrelationState.Token);
				}
			}
			else
			{
				tsecurityToken = this.credentials.GetClientToken<TSecurityToken>();
			}
			return tsecurityToken;
		}

		// Token: 0x0600036B RID: 875 RVA: 0x0000D6D3 File Offset: 0x0000C6D3
		public void SetServiceCredential<TSecurityToken>(TSecurityToken serviceToken) where TSecurityToken : SecurityToken
		{
			this.credentials.SetServiceToken<TSecurityToken>(serviceToken);
			this.RequestSoapContext.Credentials.UltimateReceiver.SetServiceToken<TSecurityToken>(serviceToken);
		}

		// Token: 0x0600036C RID: 876 RVA: 0x0000D6F9 File Offset: 0x0000C6F9
		public TSecurityToken GetServiceCredential<TSecurityToken>() where TSecurityToken : SecurityToken
		{
			return this.credentials.GetServiceToken<TSecurityToken>();
		}

		// Token: 0x0600036D RID: 877 RVA: 0x0000D706 File Offset: 0x0000C706
		internal void SetResponseSoapContext(SoapContext context)
		{
			this._responseContext = context;
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0000D710 File Offset: 0x0000C710
		protected override XmlReader GetReaderForMessage(SoapClientMessage message, int bufferSize)
		{
			string text = message.ContentType;
			if (this.RequireMtom)
			{
				text = this._responseContentType;
			}
			return new SoapEnvelopeReaderWrapper(message, text).Reader;
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0000D740 File Offset: 0x0000C740
		protected override WebRequest GetWebRequest(Uri uri)
		{
			WebRequest webRequest = null;
			Uri uri2 = uri;
			if (this._requestContext.Addressing.Destination.Via != null)
			{
				uri2 = this._requestContext.Addressing.Destination.Via.Value;
			}
			try
			{
				webRequest = base.GetWebRequest(uri2);
			}
			catch
			{
				webRequest = new NonHttpSoapWebRequest(uri2);
			}
			this._requestContext.WebRequest = webRequest;
			return webRequest;
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0000D7BC File Offset: 0x0000C7BC
		protected override WebResponse GetWebResponse(WebRequest request)
		{
			return this.GetResponse(request, null);
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0000D7C8 File Offset: 0x0000C7C8
		private WebResponse GetResponse(WebRequest request, IAsyncResult result)
		{
			WebResponse webResponse;
			try
			{
				if (result != null)
				{
					webResponse = base.GetWebResponse(request, result);
				}
				else
				{
					webResponse = base.GetWebResponse(request);
				}
				this._responseContentType = webResponse.ContentType;
				if (this.RequireMtom && MtomHelper.IsXopContentType(webResponse.ContentType))
				{
					webResponse = new MtomWebResponse(webResponse);
				}
			}
			catch (WebException ex)
			{
				webResponse = ex.Response;
				if (webResponse == null)
				{
					throw;
				}
				if (!SoapHelper.IsSoapContentType(webResponse.ContentType) && !ContentType.MatchesBase(webResponse.ContentType, "application/framing") && !MtomHelper.IsXopContentType(webResponse.ContentType))
				{
					throw;
				}
				this._responseContentType = webResponse.ContentType;
				if (MtomHelper.IsXopContentType(webResponse.ContentType))
				{
					webResponse = new MtomWebResponse(webResponse);
				}
				throw new WebException(ex.Message, ex, ex.Status, webResponse);
			}
			return webResponse;
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0000D898 File Offset: 0x0000C898
		protected override WebResponse GetWebResponse(WebRequest request, IAsyncResult result)
		{
			return this.GetResponse(request, result);
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0000D8A2 File Offset: 0x0000C8A2
		protected override XmlWriter GetWriterForMessage(SoapClientMessage message, int bufferSize)
		{
			return new SoapEnvelopeWriter(message);
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000374 RID: 884 RVA: 0x0000D8AA File Offset: 0x0000C8AA
		// (set) Token: 0x06000375 RID: 885 RVA: 0x0000D8D4 File Offset: 0x0000C8D4
		public new string Url
		{
			get
			{
				if (this.Destination != null)
				{
					return this.Destination.Address.Value.ToString();
				}
				return null;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Url");
				}
				if (this.IsLocalFileSystemWebService(base.Url) && !this.useDefaultCredentialsSetExplicitly && !this.IsLocalFileSystemWebService(value))
				{
					base.UseDefaultCredentials = false;
				}
				this.Destination = new EndpointReference(new Uri(value));
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000376 RID: 886 RVA: 0x0000D926 File Offset: 0x0000C926
		// (set) Token: 0x06000377 RID: 887 RVA: 0x0000D92E File Offset: 0x0000C92E
		public new bool UseDefaultCredentials
		{
			get
			{
				return base.UseDefaultCredentials;
			}
			set
			{
				base.UseDefaultCredentials = value;
				this.useDefaultCredentialsSetExplicitly = true;
			}
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0000D940 File Offset: 0x0000C940
		private bool IsLocalFileSystemWebService(string url)
		{
			if (url == null || url.Length == 0)
			{
				return false;
			}
			Uri uri = new Uri(url);
			return uri.Port >= 1024 && uri.Port <= 5000 && string.Compare(uri.Host, "localHost", StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x040003E7 RID: 999
		private EndpointReference _destination;

		// Token: 0x040003E8 RID: 1000
		private SoapContext _requestContext;

		// Token: 0x040003E9 RID: 1001
		private SoapContext _responseContext;

		// Token: 0x040003EA RID: 1002
		private Pipeline _pipeline;

		// Token: 0x040003EB RID: 1003
		private WebServicesClientAsyncResult _asyncResult;

		// Token: 0x040003EC RID: 1004
		private StateManager currentOperationState;

		// Token: 0x040003ED RID: 1005
		private CredentialSet credentials;

		// Token: 0x040003EE RID: 1006
		private bool _requireMtom = WebServicesConfiguration.MessagingConfiguration.MtomSendMode == MtomSendMode.On;

		// Token: 0x040003EF RID: 1007
		private string _responseContentType;

		// Token: 0x040003F0 RID: 1008
		private bool useDefaultCredentialsSetExplicitly;
	}
}
