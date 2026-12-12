using System;
using System.Collections.Generic;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// The result of parsing an OData metadata URI in JSON Lite.
	/// </summary>
	// Token: 0x0200016D RID: 365
	internal sealed class ODataJsonLightMetadataUriParseResult
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.OData.JsonLight.ODataJsonLightMetadataUriParseResult" /> class.
		/// </summary>
		/// <param name="metadataUriFromPayload">The metadata URI read from the payload in its unparsed form.</param>
		// Token: 0x06000A38 RID: 2616 RVA: 0x00021553 File Offset: 0x0001F753
		internal ODataJsonLightMetadataUriParseResult(Uri metadataUriFromPayload)
		{
			this.metadataUriFromPayload = metadataUriFromPayload;
		}

		/// <summary>
		/// The metadata URI read from the payload in its unparsed form.
		/// </summary>
		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x00021562 File Offset: 0x0001F762
		internal Uri MetadataUri
		{
			get
			{
				return this.metadataUriFromPayload;
			}
		}

		/// <summary>
		/// The metadata document URI as read from the payload.
		/// </summary>
		/// <remarks>This is the metadata URI as read from the payload without the fragment.</remarks>
		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000A3A RID: 2618 RVA: 0x0002156A File Offset: 0x0001F76A
		// (set) Token: 0x06000A3B RID: 2619 RVA: 0x00021572 File Offset: 0x0001F772
		internal Uri MetadataDocumentUri
		{
			get
			{
				return this.metadataDocumentUri;
			}
			set
			{
				this.metadataDocumentUri = value;
			}
		}

		/// <summary>
		/// The fragment portion of the metadata URI.
		/// </summary>
		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000A3C RID: 2620 RVA: 0x0002157B File Offset: 0x0001F77B
		// (set) Token: 0x06000A3D RID: 2621 RVA: 0x00021583 File Offset: 0x0001F783
		internal string Fragment
		{
			get
			{
				return this.fragment;
			}
			set
			{
				this.fragment = value;
			}
		}

		/// <summary>
		/// The $select query option.
		/// </summary>
		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000A3E RID: 2622 RVA: 0x0002158C File Offset: 0x0001F78C
		// (set) Token: 0x06000A3F RID: 2623 RVA: 0x00021594 File Offset: 0x0001F794
		internal string SelectQueryOption
		{
			get
			{
				return this.selectQueryOption;
			}
			set
			{
				this.selectQueryOption = value;
			}
		}

		/// <summary>
		/// The resolved entity set as specified in the metadata URI.
		/// </summary>
		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000A40 RID: 2624 RVA: 0x0002159D File Offset: 0x0001F79D
		// (set) Token: 0x06000A41 RID: 2625 RVA: 0x000215A5 File Offset: 0x0001F7A5
		internal IEdmEntitySet EntitySet
		{
			get
			{
				return this.entitySet;
			}
			set
			{
				this.entitySet = value;
			}
		}

		/// <summary>
		/// The resolved structured type as specified in the metadata URI.
		/// </summary>
		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000A42 RID: 2626 RVA: 0x000215AE File Offset: 0x0001F7AE
		// (set) Token: 0x06000A43 RID: 2627 RVA: 0x000215B6 File Offset: 0x0001F7B6
		internal IEdmType EdmType
		{
			get
			{
				return this.edmType;
			}
			set
			{
				this.edmType = value;
			}
		}

		/// <summary>
		/// The navigation property as specified in the metadata URI.
		/// </summary>
		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x000215BF File Offset: 0x0001F7BF
		// (set) Token: 0x06000A45 RID: 2629 RVA: 0x000215C7 File Offset: 0x0001F7C7
		internal IEdmNavigationProperty NavigationProperty
		{
			get
			{
				return this.navigationProperty;
			}
			set
			{
				this.navigationProperty = value;
			}
		}

		/// <summary>
		/// The detected payload kinds from parsing the metadata URI.
		/// </summary>
		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x000215D0 File Offset: 0x0001F7D0
		// (set) Token: 0x06000A47 RID: 2631 RVA: 0x000215D8 File Offset: 0x0001F7D8
		internal IEnumerable<ODataPayloadKind> DetectedPayloadKinds
		{
			get
			{
				return this.detectedPayloadKinds;
			}
			set
			{
				this.detectedPayloadKinds = value;
			}
		}

		/// <summary>
		/// true if we just parsed the metadata Uri for null properties, i.e. ~/$metadata#Edm.Null; false otherwise.
		/// </summary>
		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x000215E1 File Offset: 0x0001F7E1
		// (set) Token: 0x06000A49 RID: 2633 RVA: 0x000215E9 File Offset: 0x0001F7E9
		internal bool IsNullProperty
		{
			get
			{
				return this.isNullProperty;
			}
			set
			{
				this.isNullProperty = value;
			}
		}

		/// <summary>The metadata URI read from the payload in its unparsed form.</summary>
		// Token: 0x040003BE RID: 958
		private readonly Uri metadataUriFromPayload;

		/// <summary>The metadata document URI as read from the payload.</summary>
		// Token: 0x040003BF RID: 959
		private Uri metadataDocumentUri;

		/// <summary>The fragment portion of the metadata URI.</summary>
		// Token: 0x040003C0 RID: 960
		private string fragment;

		/// <summary>The $select query option.</summary>
		// Token: 0x040003C1 RID: 961
		private string selectQueryOption;

		/// <summary>The resolved entity set as specified in the metadata URI.</summary>
		// Token: 0x040003C2 RID: 962
		private IEdmEntitySet entitySet;

		/// <summary>The resolved structured type as specified in the metadata URI.</summary>
		// Token: 0x040003C3 RID: 963
		private IEdmType edmType;

		/// <summary>The navigation property as specified in the metadata URI.</summary>
		// Token: 0x040003C4 RID: 964
		private IEdmNavigationProperty navigationProperty;

		/// <summary>The detected payload kinds from parsing the metadata URI.</summary>
		// Token: 0x040003C5 RID: 965
		private IEnumerable<ODataPayloadKind> detectedPayloadKinds;

		/// <summary>true if we just parsed the metadata Uri for null properties, i.e. ~/$metadata#Edm.Null; false otherwise.</summary>
		// Token: 0x040003C6 RID: 966
		private bool isNullProperty;
	}
}
