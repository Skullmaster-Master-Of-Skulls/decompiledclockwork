using System;

namespace Microsoft.Exchange.WebServices.Auth.Validation
{
	/// <summary>
	/// Definition for the IMetaDocumentRetriever Interface
	/// </summary>
	// Token: 0x0200000B RID: 11
	public interface IMetaDocumentRetriever
	{
		/// <summary>
		/// Retrieves a MetaDocument for validating a Token Signature
		/// </summary>
		/// <param name="url">Url to the metadocument</param>
		/// <param name="bypassCache">Ignore a catched version of the metadocument</param>
		/// <param name="publicKeyDocument">string which will contain the returned public key document</param>
		// Token: 0x0600003B RID: 59
		void GetData(Uri url, bool bypassCache, out string publicKeyDocument);
	}
}
