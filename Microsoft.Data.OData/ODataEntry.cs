using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Data.OData.Evaluation;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Represents a single entity.
	/// </summary>
	// Token: 0x020002B0 RID: 688
	[DebuggerDisplay("Id: {Id} TypeName: {TypeName}")]
	public sealed class ODataEntry : ODataItem
	{
		/// <summary>Gets or sets the entry ETag.</summary>
		/// <returns>The entry ETag.</returns>
		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x0600173A RID: 5946 RVA: 0x00053F11 File Offset: 0x00052111
		// (set) Token: 0x0600173B RID: 5947 RVA: 0x00053F1E File Offset: 0x0005211E
		public string ETag
		{
			get
			{
				return this.MetadataBuilder.GetETag();
			}
			set
			{
				this.etag = value;
				this.hasNonComputedETag = true;
			}
		}

		/// <summary>Gets or sets the Entry identifier.</summary>
		/// <returns>The Entry identifier.</returns>
		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x0600173C RID: 5948 RVA: 0x00053F2E File Offset: 0x0005212E
		// (set) Token: 0x0600173D RID: 5949 RVA: 0x00053F3B File Offset: 0x0005213B
		public string Id
		{
			get
			{
				return this.MetadataBuilder.GetId();
			}
			set
			{
				this.id = value;
				this.hasNonComputedId = true;
			}
		}

		/// <summary>Gets or sets the link used to edit the entry.</summary>
		/// <returns>The link used to edit the entry.</returns>
		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x0600173E RID: 5950 RVA: 0x00053F4B File Offset: 0x0005214B
		// (set) Token: 0x0600173F RID: 5951 RVA: 0x00053F58 File Offset: 0x00052158
		public Uri EditLink
		{
			get
			{
				return this.MetadataBuilder.GetEditLink();
			}
			set
			{
				this.editLink = value;
				this.hasNonComputedEditLink = true;
			}
		}

		/// <summary>Gets or sets a link that can be used to read the entry.</summary>
		/// <returns>The link that can be used to read the entry.</returns>
		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06001740 RID: 5952 RVA: 0x00053F68 File Offset: 0x00052168
		// (set) Token: 0x06001741 RID: 5953 RVA: 0x00053F75 File Offset: 0x00052175
		public Uri ReadLink
		{
			get
			{
				return this.MetadataBuilder.GetReadLink();
			}
			set
			{
				this.readLink = value;
				this.hasNonComputedReadLink = true;
			}
		}

		/// <summary>Gets or sets the default media resource of the media link entry.</summary>
		/// <returns>The default media resource of the media link entry.</returns>
		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06001742 RID: 5954 RVA: 0x00053F85 File Offset: 0x00052185
		// (set) Token: 0x06001743 RID: 5955 RVA: 0x00053F92 File Offset: 0x00052192
		public ODataStreamReferenceValue MediaResource
		{
			get
			{
				return this.MetadataBuilder.GetMediaResource();
			}
			set
			{
				this.mediaResource = value;
			}
		}

		/// <summary>Gets or sets the association links.</summary>
		/// <returns>The association links.</returns>
		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06001744 RID: 5956 RVA: 0x00053F9B File Offset: 0x0005219B
		// (set) Token: 0x06001745 RID: 5957 RVA: 0x00053FA3 File Offset: 0x000521A3
		public IEnumerable<ODataAssociationLink> AssociationLinks { get; set; }

		/// <summary>Gets or sets the entity actions.</summary>
		/// <returns>The entity actions.</returns>
		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06001746 RID: 5958 RVA: 0x00053FAC File Offset: 0x000521AC
		// (set) Token: 0x06001747 RID: 5959 RVA: 0x00053FB9 File Offset: 0x000521B9
		public IEnumerable<ODataAction> Actions
		{
			get
			{
				return this.MetadataBuilder.GetActions();
			}
			set
			{
				this.actions = value;
			}
		}

		/// <summary>Gets or sets the entity functions.</summary>
		/// <returns>The entity functions.</returns>
		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06001748 RID: 5960 RVA: 0x00053FC2 File Offset: 0x000521C2
		// (set) Token: 0x06001749 RID: 5961 RVA: 0x00053FCF File Offset: 0x000521CF
		public IEnumerable<ODataFunction> Functions
		{
			get
			{
				return this.MetadataBuilder.GetFunctions();
			}
			set
			{
				this.functions = value;
			}
		}

		/// <summary>Gets or sets the entry properties.</summary>
		/// <returns>The entry properties.</returns>
		/// <remarks>
		/// Non-property content goes to annotations.
		/// </remarks>
		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x0600174A RID: 5962 RVA: 0x00053FD8 File Offset: 0x000521D8
		// (set) Token: 0x0600174B RID: 5963 RVA: 0x00053FEB File Offset: 0x000521EB
		public IEnumerable<ODataProperty> Properties
		{
			get
			{
				return this.MetadataBuilder.GetProperties(this.properties);
			}
			set
			{
				this.properties = value;
			}
		}

		/// <summary>Gets or sets the type name of the entry.</summary>
		/// <returns>The type name of the entry.</returns>
		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x0600174C RID: 5964 RVA: 0x00053FF4 File Offset: 0x000521F4
		// (set) Token: 0x0600174D RID: 5965 RVA: 0x00053FFC File Offset: 0x000521FC
		public string TypeName { get; set; }

		/// <summary>
		/// Collection of custom instance annotations.
		/// </summary>
		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x0600174E RID: 5966 RVA: 0x00054005 File Offset: 0x00052205
		// (set) Token: 0x0600174F RID: 5967 RVA: 0x0005400D File Offset: 0x0005220D
		public ICollection<ODataInstanceAnnotation> InstanceAnnotations
		{
			get
			{
				return base.GetInstanceAnnotations();
			}
			set
			{
				base.SetInstanceAnnotations(value);
			}
		}

		/// <summary>
		/// The metadata builder for this OData entry.
		/// </summary>
		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06001750 RID: 5968 RVA: 0x00054016 File Offset: 0x00052216
		// (set) Token: 0x06001751 RID: 5969 RVA: 0x00054032 File Offset: 0x00052232
		internal ODataEntityMetadataBuilder MetadataBuilder
		{
			get
			{
				if (this.metadataBuilder == null)
				{
					this.metadataBuilder = new NoOpEntityMetadataBuilder(this);
				}
				return this.metadataBuilder;
			}
			set
			{
				this.metadataBuilder = value;
			}
		}

		/// <summary>
		/// Returns the entry's Id property that has been set directly, and was not computed using the metadata builder.
		/// </summary>
		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06001752 RID: 5970 RVA: 0x0005403B File Offset: 0x0005223B
		internal string NonComputedId
		{
			get
			{
				return this.id;
			}
		}

		/// <summary>
		/// true if an id was provided by the user or seen on the wire, false otherwise.
		/// </summary>
		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06001753 RID: 5971 RVA: 0x00054043 File Offset: 0x00052243
		internal bool HasNonComputedId
		{
			get
			{
				return this.hasNonComputedId;
			}
		}

		/// <summary>
		/// Returns the entry's EditLink property that has been set directly, and was not computed using the metadata builder.
		/// </summary>
		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06001754 RID: 5972 RVA: 0x0005404B File Offset: 0x0005224B
		internal Uri NonComputedEditLink
		{
			get
			{
				return this.editLink;
			}
		}

		/// <summary>
		/// true if an edit link was provided by the user or seen on the wire, false otherwise.
		/// </summary>
		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06001755 RID: 5973 RVA: 0x00054053 File Offset: 0x00052253
		internal bool HasNonComputedEditLink
		{
			get
			{
				return this.hasNonComputedEditLink;
			}
		}

		/// <summary>
		/// Returns the entry's ReadLink property that has been set directly, and was not computed using the metadata builder.
		/// </summary>
		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06001756 RID: 5974 RVA: 0x0005405B File Offset: 0x0005225B
		internal Uri NonComputedReadLink
		{
			get
			{
				return this.readLink;
			}
		}

		/// <summary>
		/// true if a read link was provided by the user or seen on the wire, false otherwise.
		/// </summary>
		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06001757 RID: 5975 RVA: 0x00054063 File Offset: 0x00052263
		internal bool HasNonComputedReadLink
		{
			get
			{
				return this.hasNonComputedReadLink;
			}
		}

		/// <summary>
		/// Returns the entry's ETag property that has been set directly, and was not computed using the metadata builder.
		/// </summary>
		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06001758 RID: 5976 RVA: 0x0005406B File Offset: 0x0005226B
		internal string NonComputedETag
		{
			get
			{
				return this.etag;
			}
		}

		/// <summary>
		/// true if an etag was provided by the user or seen on the wire, false otherwise.
		/// </summary>
		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06001759 RID: 5977 RVA: 0x00054073 File Offset: 0x00052273
		internal bool HasNonComputedETag
		{
			get
			{
				return this.hasNonComputedETag;
			}
		}

		/// <summary>Returns the default media resource of the media link entry that has been set directly and was not computed using the metadata builder.</summary>
		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x0600175A RID: 5978 RVA: 0x0005407B File Offset: 0x0005227B
		internal ODataStreamReferenceValue NonComputedMediaResource
		{
			get
			{
				return this.mediaResource;
			}
		}

		/// <summary>Returns the entity properties that has been set directly and was not computed using the metadata builder.</summary>
		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x0600175B RID: 5979 RVA: 0x00054083 File Offset: 0x00052283
		internal IEnumerable<ODataProperty> NonComputedProperties
		{
			get
			{
				return this.properties;
			}
		}

		/// <summary>Returns the entity actions that has been set directly and was not computed using the metadata builder.</summary>
		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x0600175C RID: 5980 RVA: 0x0005408B File Offset: 0x0005228B
		internal IEnumerable<ODataAction> NonComputedActions
		{
			get
			{
				return this.actions;
			}
		}

		/// <summary>Returns the entity functions that has been set directly and was not computed using the metadata builder.</summary>
		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x0600175D RID: 5981 RVA: 0x00054093 File Offset: 0x00052293
		internal IEnumerable<ODataFunction> NonComputedFunctions
		{
			get
			{
				return this.functions;
			}
		}

		/// <summary>
		/// Provides additional serialization information to the <see cref="T:Microsoft.Data.OData.ODataWriter" /> for this <see cref="T:Microsoft.Data.OData.ODataEntry" />.
		/// </summary>
		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x0600175E RID: 5982 RVA: 0x0005409B File Offset: 0x0005229B
		// (set) Token: 0x0600175F RID: 5983 RVA: 0x000540A3 File Offset: 0x000522A3
		internal ODataFeedAndEntrySerializationInfo SerializationInfo
		{
			get
			{
				return this.serializationInfo;
			}
			set
			{
				this.serializationInfo = ODataFeedAndEntrySerializationInfo.Validate(value);
			}
		}

		/// <summary>the metadata builder for this OData entry.</summary>
		// Token: 0x0400099B RID: 2459
		private ODataEntityMetadataBuilder metadataBuilder;

		/// <summary>The entry ETag, as provided by the user or seen on the wire (never computed).</summary>
		// Token: 0x0400099C RID: 2460
		private string etag;

		/// <summary>true if an etag was provided by the user or seen on the wire, false otherwise.</summary>
		// Token: 0x0400099D RID: 2461
		private bool hasNonComputedETag;

		/// <summary>The Entry ID, as provided by the user or seen on the wire (never computed).</summary>
		// Token: 0x0400099E RID: 2462
		private string id;

		/// <summary>true if an id was provided by the user or seen on the wire, false otherwise.</summary>
		// Token: 0x0400099F RID: 2463
		private bool hasNonComputedId;

		/// <summary>Link used to edit the entry, as provided by the user or seen on the wire (never computed).</summary>
		// Token: 0x040009A0 RID: 2464
		private Uri editLink;

		/// <summary>true if an edit link was provided by the user or seen on the wire, false otherwise.</summary>
		// Token: 0x040009A1 RID: 2465
		private bool hasNonComputedEditLink;

		/// <summary>A link that can be used to read the entry, as provided by the user or seen on the wire (never computed).</summary>
		// Token: 0x040009A2 RID: 2466
		private Uri readLink;

		/// <summary>true if a read link was provided by the user or seen on the wire, false otherwise.</summary>
		// Token: 0x040009A3 RID: 2467
		private bool hasNonComputedReadLink;

		/// <summary>The default media resource of the media link entry, as provided by the user or seen on the wire (never computed).</summary>
		// Token: 0x040009A4 RID: 2468
		private ODataStreamReferenceValue mediaResource;

		/// <summary>The entry properties provided by the user or seen on the wire (never computed).</summary>
		// Token: 0x040009A5 RID: 2469
		private IEnumerable<ODataProperty> properties;

		/// <summary>The entry actions provided by the user or seen on the wire (never computed).</summary>
		// Token: 0x040009A6 RID: 2470
		private IEnumerable<ODataAction> actions;

		/// <summary>The entry functions provided by the user or seen on the wire (never computed).</summary>
		// Token: 0x040009A7 RID: 2471
		private IEnumerable<ODataFunction> functions;

		/// <summary>
		/// Provides additional serialization information to the <see cref="T:Microsoft.Data.OData.ODataWriter" /> for this <see cref="T:Microsoft.Data.OData.ODataEntry" />.
		/// </summary>
		// Token: 0x040009A8 RID: 2472
		private ODataFeedAndEntrySerializationInfo serializationInfo;
	}
}
