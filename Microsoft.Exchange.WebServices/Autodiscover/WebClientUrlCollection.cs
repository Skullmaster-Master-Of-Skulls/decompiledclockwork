using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Exchange.WebServices.Data;

namespace Microsoft.Exchange.WebServices.Autodiscover
{
	/// <summary>
	/// Represents a user setting that is a collection of Exchange web client URLs.
	/// </summary>
	// Token: 0x02000021 RID: 33
	public sealed class WebClientUrlCollection
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Autodiscover.WebClientUrlCollection" /> class.
		/// </summary>
		// Token: 0x06000161 RID: 353 RVA: 0x0000712C File Offset: 0x0000612C
		internal WebClientUrlCollection()
		{
			this.urls = new List<WebClientUrl>();
		}

		/// <summary>
		/// Loads instance of WebClientUrlCollection from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		// Token: 0x06000162 RID: 354 RVA: 0x00007140 File Offset: 0x00006140
		internal static WebClientUrlCollection LoadFromXml(EwsXmlReader reader)
		{
			WebClientUrlCollection webClientUrlCollection = new WebClientUrlCollection();
			do
			{
				reader.Read();
				if (reader.NodeType == XmlNodeType.Element && reader.LocalName == "WebClientUrl")
				{
					webClientUrlCollection.Urls.Add(WebClientUrl.LoadFromXml(reader));
				}
			}
			while (!reader.IsEndElement(XmlNamespace.Autodiscover, "WebClientUrls"));
			return webClientUrlCollection;
		}

		/// <summary>
		/// Gets the URLs.
		/// </summary>
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000163 RID: 355 RVA: 0x00007195 File Offset: 0x00006195
		public List<WebClientUrl> Urls
		{
			get
			{
				return this.urls;
			}
		}

		// Token: 0x0400007E RID: 126
		private List<WebClientUrl> urls;
	}
}
