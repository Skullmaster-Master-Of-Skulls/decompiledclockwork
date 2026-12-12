using System;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Defines the metadata attribute that enables an embedded resource in an assembly. This class cannot be inherited. </summary>
	// Token: 0x02000332 RID: 818
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	public sealed class WebResourceAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebResourceAttribute" /> class with the specified Web resource and resource content type.</summary>
		/// <param name="webResource">The name of the of Web resource.</param>
		/// <param name="contentType">The type of resource, such as "image/gif" or "text/javascript".</param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="webResource" /> is <see langword="null" /> or an empty string ("").- or -
		///         <paramref name="contentType" /> is <see langword="null" /> or an empty string ("").</exception>
		// Token: 0x060025E6 RID: 9702 RVA: 0x0007C97C File Offset: 0x0007AB7C
		public WebResourceAttribute(string webResource, string contentType)
		{
			if (string.IsNullOrEmpty(webResource))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("webResource");
			}
			if (string.IsNullOrEmpty(contentType))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("contentType");
			}
			this._contentType = contentType;
			this._webResource = webResource;
			this._performSubstitution = false;
		}

		/// <summary>Gets or set the path of a Content Delivery Network (CDN) that contains Web resources.</summary>
		/// <returns>The path of a Content Delivery Network (CDN).</returns>
		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x060025E7 RID: 9703 RVA: 0x0007C9CA File Offset: 0x0007ABCA
		// (set) Token: 0x060025E8 RID: 9704 RVA: 0x0007C9DB File Offset: 0x0007ABDB
		public string CdnPath
		{
			get
			{
				return this._cdnPath ?? string.Empty;
			}
			set
			{
				this._cdnPath = value;
			}
		}

		/// <summary>Gets or sets an expression that is used when a Web resource has successfully loaded.</summary>
		/// <returns>An expression that is used when a Web resource has successfully loaded.</returns>
		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x060025E9 RID: 9705 RVA: 0x0007C9E4 File Offset: 0x0007ABE4
		// (set) Token: 0x060025EA RID: 9706 RVA: 0x0007C9EC File Offset: 0x0007ABEC
		public string LoadSuccessExpression { get; set; }

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x060025EB RID: 9707 RVA: 0x0007C9F8 File Offset: 0x0007ABF8
		internal string CdnPathSecureConnection
		{
			get
			{
				if (this._cdnPathSecureConnection == null)
				{
					string text = this.CdnPath;
					if (string.IsNullOrEmpty(text) || !this.CdnSupportsSecureConnection || !text.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
					{
						text = string.Empty;
					}
					else
					{
						text = "https" + text.Substring(4);
					}
					this._cdnPathSecureConnection = text;
				}
				return this._cdnPathSecureConnection;
			}
		}

		/// <summary>Gets or set a value that indicates to the <see cref="T:System.Web.UI.ScriptManager" /> whether a script resource should be accessed using a secure connection to the content delivery network (CDN) path when the page is accessed using HTTPS.</summary>
		/// <returns>
		///     <see langword="true" /> if the CDN should be accessed using HTTPS; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x060025EC RID: 9708 RVA: 0x0007CA59 File Offset: 0x0007AC59
		// (set) Token: 0x060025ED RID: 9709 RVA: 0x0007CA61 File Offset: 0x0007AC61
		public bool CdnSupportsSecureConnection
		{
			get
			{
				return this._cdnSupportsSecureConnection;
			}
			set
			{
				this._cdnSupportsSecureConnection = value;
			}
		}

		/// <summary>Gets a string containing the MIME type of the resource that is referenced by the <see cref="T:System.Web.UI.WebResourceAttribute" /> class.</summary>
		/// <returns>The content type of the resource.</returns>
		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x060025EE RID: 9710 RVA: 0x0007CA6A File Offset: 0x0007AC6A
		public string ContentType
		{
			get
			{
				return this._contentType;
			}
		}

		/// <summary>Gets or sets a Boolean value that determines whether, during processing of the embedded resource referenced by the <see cref="T:System.Web.UI.WebResourceAttribute" /> class, other Web resource URLs are parsed and replaced with the full path to the resource.</summary>
		/// <returns>
		///     <see langword="true" /> if embedded resources are resolved during processing of the resource; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x060025EF RID: 9711 RVA: 0x0007CA72 File Offset: 0x0007AC72
		// (set) Token: 0x060025F0 RID: 9712 RVA: 0x0007CA7A File Offset: 0x0007AC7A
		public bool PerformSubstitution
		{
			get
			{
				return this._performSubstitution;
			}
			set
			{
				this._performSubstitution = value;
			}
		}

		/// <summary>Gets a string containing the name of the resource that is referenced by the <see cref="T:System.Web.UI.WebResourceAttribute" /> class.</summary>
		/// <returns>The name of the resource.</returns>
		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x060025F1 RID: 9713 RVA: 0x0007CA83 File Offset: 0x0007AC83
		public string WebResource
		{
			get
			{
				return this._webResource;
			}
		}

		// Token: 0x04001DA0 RID: 7584
		private string _contentType;

		// Token: 0x04001DA1 RID: 7585
		private bool _performSubstitution;

		// Token: 0x04001DA2 RID: 7586
		private string _webResource;

		// Token: 0x04001DA3 RID: 7587
		private string _cdnPath;

		// Token: 0x04001DA4 RID: 7588
		private string _cdnPathSecureConnection;

		// Token: 0x04001DA5 RID: 7589
		private bool _cdnSupportsSecureConnection;

		// Token: 0x04001DA6 RID: 7590
		internal const string _microsoftCdnBasePath = "http://ajax.aspnetcdn.com/ajax/4.6/1/";
	}
}
