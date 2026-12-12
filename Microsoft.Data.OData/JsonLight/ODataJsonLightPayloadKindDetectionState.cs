using System;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// JSON Ligth specific state which is created during payload kind detection and reused during standard reading if available.
	/// </summary>
	// Token: 0x02000142 RID: 322
	internal sealed class ODataJsonLightPayloadKindDetectionState
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="metadataUriParseResult">The parsed metadata URI.</param>
		// Token: 0x06000895 RID: 2197 RVA: 0x0001BE38 File Offset: 0x0001A038
		internal ODataJsonLightPayloadKindDetectionState(ODataJsonLightMetadataUriParseResult metadataUriParseResult)
		{
			this.metadataUriParseResult = metadataUriParseResult;
		}

		/// <summary>The parsed metadata URI.</summary>
		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000896 RID: 2198 RVA: 0x0001BE47 File Offset: 0x0001A047
		internal ODataJsonLightMetadataUriParseResult MetadataUriParseResult
		{
			get
			{
				return this.metadataUriParseResult;
			}
		}

		/// <summary>The parsed metadata URI.</summary>
		// Token: 0x0400034C RID: 844
		private readonly ODataJsonLightMetadataUriParseResult metadataUriParseResult;
	}
}
