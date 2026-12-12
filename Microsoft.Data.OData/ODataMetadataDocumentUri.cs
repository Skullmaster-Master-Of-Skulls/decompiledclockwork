using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Simple structure for storing both a base URI and the select clause for generating metadata links in JSON-Light payloads.
	/// </summary>
	// Token: 0x02000150 RID: 336
	internal sealed class ODataMetadataDocumentUri
	{
		/// <summary>
		/// Initializes a new instance of <see cref="T:Microsoft.Data.OData.ODataMetadataDocumentUri" />.
		/// </summary>
		/// <param name="baseUri">The base uri to the metadata document.</param>
		// Token: 0x06000914 RID: 2324 RVA: 0x0001CCCE File Offset: 0x0001AECE
		internal ODataMetadataDocumentUri(Uri baseUri)
		{
			ExceptionUtils.CheckArgumentNotNull<Uri>(baseUri, "baseUri");
			if (!baseUri.IsAbsoluteUri)
			{
				throw new ODataException(Strings.WriterValidationUtils_MessageWriterSettingsMetadataDocumentUriMustBeNullOrAbsolute(UriUtilsCommon.UriToString(baseUri)));
			}
			this.baseUri = baseUri;
		}

		/// <summary>
		/// Gets the base uri to the metadata document.
		/// </summary>
		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x0001CD01 File Offset: 0x0001AF01
		internal Uri BaseUri
		{
			get
			{
				return this.baseUri;
			}
		}

		/// <summary>
		/// Gets the select clause to include when generating metadata links.
		/// </summary>
		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x0001CD09 File Offset: 0x0001AF09
		// (set) Token: 0x06000917 RID: 2327 RVA: 0x0001CD11 File Offset: 0x0001AF11
		internal string SelectClause
		{
			get
			{
				return this.selectClause;
			}
			set
			{
				this.selectClause = value;
			}
		}

		/// <summary>The base uri to the metadata document.</summary>
		// Token: 0x04000364 RID: 868
		private readonly Uri baseUri;

		/// <summary>The select clause to include when generating metadata links.</summary>
		// Token: 0x04000365 RID: 869
		private string selectClause;
	}
}
