using System;
using System.Xml;
using Microsoft.Exchange.WebServices.Data;

namespace Microsoft.Exchange.WebServices.Autodiscover
{
	/// <summary>
	/// Represents the URL of the Exchange web client.
	/// </summary>
	// Token: 0x02000020 RID: 32
	public sealed class WebClientUrl
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Autodiscover.WebClientUrl" /> class.
		/// </summary>
		// Token: 0x0600015A RID: 346 RVA: 0x00007079 File Offset: 0x00006079
		private WebClientUrl()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Autodiscover.WebClientUrl" /> class.
		/// </summary>
		/// <param name="authenticationMethods">The authentication methods.</param>
		/// <param name="url">The URL.</param>
		// Token: 0x0600015B RID: 347 RVA: 0x00007081 File Offset: 0x00006081
		internal WebClientUrl(string authenticationMethods, string url)
		{
			this.authenticationMethods = authenticationMethods;
			this.url = url;
		}

		/// <summary>
		/// Loads WebClientUrl instance from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <returns>WebClientUrl.</returns>
		// Token: 0x0600015C RID: 348 RVA: 0x00007098 File Offset: 0x00006098
		internal static WebClientUrl LoadFromXml(EwsXmlReader reader)
		{
			WebClientUrl webClientUrl = new WebClientUrl();
			do
			{
				reader.Read();
				string localName;
				if (reader.NodeType == XmlNodeType.Element && (localName = reader.LocalName) != null)
				{
					if (!(localName == "AuthenticationMethods"))
					{
						if (localName == "Url")
						{
							webClientUrl.Url = reader.ReadElementValue<string>();
						}
					}
					else
					{
						webClientUrl.AuthenticationMethods = reader.ReadElementValue<string>();
					}
				}
			}
			while (!reader.IsEndElement(XmlNamespace.Autodiscover, "WebClientUrl"));
			return webClientUrl;
		}

		/// <summary>
		/// Gets the authentication methods.
		/// </summary>
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600015D RID: 349 RVA: 0x0000710A File Offset: 0x0000610A
		// (set) Token: 0x0600015E RID: 350 RVA: 0x00007112 File Offset: 0x00006112
		public string AuthenticationMethods
		{
			get
			{
				return this.authenticationMethods;
			}
			internal set
			{
				this.authenticationMethods = value;
			}
		}

		/// <summary>
		/// Gets the URL.
		/// </summary>
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600015F RID: 351 RVA: 0x0000711B File Offset: 0x0000611B
		// (set) Token: 0x06000160 RID: 352 RVA: 0x00007123 File Offset: 0x00006123
		public string Url
		{
			get
			{
				return this.url;
			}
			internal set
			{
				this.url = value;
			}
		}

		// Token: 0x0400007C RID: 124
		private string authenticationMethods;

		// Token: 0x0400007D RID: 125
		private string url;
	}
}
