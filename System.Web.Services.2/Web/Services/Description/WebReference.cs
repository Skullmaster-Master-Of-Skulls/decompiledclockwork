using System;
using System.CodeDom;
using System.Collections.Specialized;
using System.Web.Services.Discovery;

namespace System.Web.Services.Description
{
	/// <summary>Describes a reference to a collection of XML Web services.</summary>
	// Token: 0x0200009B RID: 155
	public sealed class WebReference
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Description.WebReference" /> class with the given data.</summary>
		/// <param name="documents">A <see cref="T:System.Web.Services.Discovery.DiscoveryClientDocumentCollection" />  that specifies a collection of description documents.</param>
		/// <param name="proxyCode">A <see cref="T:System.CodeDom.CodeNamespace" /> that specifies a namespace for code compilation.</param>
		/// <param name="protocolName">The protocol used by the XML Web service.</param>
		/// <param name="appSettingUrlKey">The URL key of the Web reference.</param>
		/// <param name="appSettingBaseUrl">The base URL of the Web reference.</param>
		// Token: 0x06000577 RID: 1399 RVA: 0x0002F724 File Offset: 0x0002D924
		public WebReference(DiscoveryClientDocumentCollection documents, CodeNamespace proxyCode, string protocolName, string appSettingUrlKey, string appSettingBaseUrl)
		{
			if (documents == null)
			{
				throw new ArgumentNullException("documents");
			}
			if (proxyCode == null)
			{
				throw new ArgumentNullException("proxyCode");
			}
			if (appSettingBaseUrl != null && appSettingUrlKey == null)
			{
				throw new ArgumentNullException("appSettingUrlKey");
			}
			this.protocolName = protocolName;
			this.appSettingUrlKey = appSettingUrlKey;
			this.appSettingBaseUrl = appSettingBaseUrl;
			this.documents = documents;
			this.proxyCode = proxyCode;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Description.WebReference" /> class with the given description document collection and proxy code namespace.</summary>
		/// <param name="documents">A <see cref="T:System.Web.Services.Discovery.DiscoveryClientDocumentCollection" />  that specifies a collection of description documents.</param>
		/// <param name="proxyCode">A <see cref="T:System.CodeDom.CodeNamespace" /> that specifies a namespace for code compilation.</param>
		// Token: 0x06000578 RID: 1400 RVA: 0x0002F78B File Offset: 0x0002D98B
		public WebReference(DiscoveryClientDocumentCollection documents, CodeNamespace proxyCode)
			: this(documents, proxyCode, null, null, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Description.WebReference" /> class with the given data.</summary>
		/// <param name="documents">A <see cref="T:System.Web.Services.Discovery.DiscoveryClientDocumentCollection" />  that specifies a collection of description documents.</param>
		/// <param name="proxyCode">A <see cref="T:System.CodeDom.CodeNamespace" /> that specifies a namespace for code compilation.</param>
		/// <param name="appSettingUrlKey">The URL key of the Web reference.</param>
		/// <param name="appSettingBaseUrl">The base URL of the Web reference.</param>
		// Token: 0x06000579 RID: 1401 RVA: 0x0002F798 File Offset: 0x0002D998
		public WebReference(DiscoveryClientDocumentCollection documents, CodeNamespace proxyCode, string appSettingUrlKey, string appSettingBaseUrl)
			: this(documents, proxyCode, null, appSettingUrlKey, appSettingBaseUrl)
		{
		}

		/// <summary>Gets the base URL of the Web reference.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the base URL of the Web reference.</returns>
		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x0002F7A6 File Offset: 0x0002D9A6
		public string AppSettingBaseUrl
		{
			get
			{
				return this.appSettingBaseUrl;
			}
		}

		/// <summary>Gets the URL key of the web reference.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the URL key of the Web reference.</returns>
		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x0002F7AE File Offset: 0x0002D9AE
		public string AppSettingUrlKey
		{
			get
			{
				return this.appSettingUrlKey;
			}
		}

		/// <summary>Gets the collection of description documents associated with the Web reference.</summary>
		/// <returns>The <see cref="T:System.Web.Services.Discovery.DiscoveryClientDocumentCollection" /> used to initialize the <see cref="T:System.Web.Services.Description.WebReference" /> instance.</returns>
		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x0002F7B6 File Offset: 0x0002D9B6
		public DiscoveryClientDocumentCollection Documents
		{
			get
			{
				return this.documents;
			}
		}

		/// <summary>Gets the code namespace associated with the Web reference.</summary>
		/// <returns>The <see cref="T:System.CodeDom.CodeNamespace" /> in which proxy code will be generated when the <see cref="M:System.Web.Services.Description.ServiceDescriptionImporter.GenerateWebReferences(System.Web.Services.Description.WebReferenceCollection,System.CodeDom.Compiler.CodeDomProvider,System.CodeDom.CodeCompileUnit,System.Web.Services.Description.WebReferenceOptions)" /> method is called.</returns>
		// Token: 0x1700017D RID: 381
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x0002F7BE File Offset: 0x0002D9BE
		public CodeNamespace ProxyCode
		{
			get
			{
				return this.proxyCode;
			}
		}

		/// <summary>Gets a collection of warnings generated when validating the description documents.</summary>
		/// <returns>A <see cref="T:System.Collections.Specialized.StringCollection" /> of validation warning text.</returns>
		// Token: 0x1700017E RID: 382
		// (get) Token: 0x0600057E RID: 1406 RVA: 0x0002F7C6 File Offset: 0x0002D9C6
		public StringCollection ValidationWarnings
		{
			get
			{
				if (this.validationWarnings == null)
				{
					this.validationWarnings = new StringCollection();
				}
				return this.validationWarnings;
			}
		}

		/// <summary>Gets a collection of warnings generated when importing Web Services Description Language (WSDL) service description documents.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Description.ServiceDescriptionImportWarnings" /> collection of warnings generated when importing WSDL service description documents.</returns>
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x0002F7E1 File Offset: 0x0002D9E1
		// (set) Token: 0x06000580 RID: 1408 RVA: 0x0002F7E9 File Offset: 0x0002D9E9
		public ServiceDescriptionImportWarnings Warnings
		{
			get
			{
				return this.warnings;
			}
			set
			{
				this.warnings = value;
			}
		}

		/// <summary>Gets or sets the protocol associated with the Web reference.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the name of the protocol associated with the Web reference.</returns>
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x0002F7F2 File Offset: 0x0002D9F2
		// (set) Token: 0x06000582 RID: 1410 RVA: 0x0002F808 File Offset: 0x0002DA08
		public string ProtocolName
		{
			get
			{
				if (this.protocolName != null)
				{
					return this.protocolName;
				}
				return string.Empty;
			}
			set
			{
				this.protocolName = value;
			}
		}

		// Token: 0x0400044B RID: 1099
		private CodeNamespace proxyCode;

		// Token: 0x0400044C RID: 1100
		private DiscoveryClientDocumentCollection documents;

		// Token: 0x0400044D RID: 1101
		private string appSettingUrlKey;

		// Token: 0x0400044E RID: 1102
		private string appSettingBaseUrl;

		// Token: 0x0400044F RID: 1103
		private string protocolName;

		// Token: 0x04000450 RID: 1104
		private ServiceDescriptionImportWarnings warnings;

		// Token: 0x04000451 RID: 1105
		private StringCollection validationWarnings;
	}
}
