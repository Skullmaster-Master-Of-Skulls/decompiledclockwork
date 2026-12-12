using System;
using System.Net;

namespace Microsoft.Exchange.WebServices.Auth.Validation
{
	/// <summary>
	/// Definition of the HttpMetaDocumentRetriever class
	/// </summary>
	// Token: 0x0200000C RID: 12
	internal class HttpMetaDocumentRetriever : IMetaDocumentRetriever
	{
		/// <summary>
		/// Prevents a default instance of the HttpMetaDocumentRetriever class from being created.
		/// </summary>
		// Token: 0x0600003C RID: 60 RVA: 0x00002E90 File Offset: 0x00001090
		private HttpMetaDocumentRetriever()
		{
		}

		/// <summary>
		/// Gets a singleton instance of the HttpMetaDocumentRetriever class
		/// </summary>
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002E98 File Offset: 0x00001098
		internal static HttpMetaDocumentRetriever Instance
		{
			get
			{
				return HttpMetaDocumentRetriever.singleton;
			}
		}

		/// <summary>
		/// Gets an authentification MetaDocument via Http
		/// </summary>
		/// <param name="url">Uri to the MetaDocument</param>
		/// <param name="bypassCache">indicates whether the metadocument cache should be ignored</param>
		/// <param name="publicKeyDocument">string which will contain the returned public key document</param>
		// Token: 0x0600003E RID: 62 RVA: 0x00002EA0 File Offset: 0x000010A0
		public void GetData(Uri url, bool bypassCache, out string publicKeyDocument)
		{
			WebClient webClient = new WebClient();
			try
			{
				publicKeyDocument = webClient.DownloadString(url);
			}
			catch (WebException ex)
			{
				throw new MetadataAccessException(ex.Message);
			}
			finally
			{
				webClient.Dispose();
			}
		}

		/// <summary>
		/// holds the one permitted instance of the HttpMetaDocumentRetriever class.
		/// </summary>
		// Token: 0x0400001F RID: 31
		private static readonly HttpMetaDocumentRetriever singleton = new HttpMetaDocumentRetriever();
	}
}
