using System;
using Microsoft.Data.OData.Evaluation;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Represents a media resource.
	/// </summary>
	// Token: 0x020002AE RID: 686
	public sealed class ODataStreamReferenceValue : ODataValue
	{
		/// <summary>Gets or sets the edit link for media resource.</summary>
		/// <returns>The edit link for media resource.</returns>
		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06001727 RID: 5927 RVA: 0x00053D70 File Offset: 0x00051F70
		// (set) Token: 0x06001728 RID: 5928 RVA: 0x00053DBA File Offset: 0x00051FBA
		public Uri EditLink
		{
			get
			{
				Uri uri;
				if (!this.hasNonComputedEditLink)
				{
					if ((uri = this.computedEditLink) == null)
					{
						if (this.metadataBuilder != null)
						{
							return this.computedEditLink = this.metadataBuilder.GetStreamEditLink(this.edmPropertyName);
						}
						return null;
					}
				}
				else
				{
					uri = this.editLink;
				}
				return uri;
			}
			set
			{
				this.editLink = value;
				this.hasNonComputedEditLink = true;
			}
		}

		/// <summary>Gets or sets the read link for media resource.</summary>
		/// <returns>The read link for media resource.</returns>
		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06001729 RID: 5929 RVA: 0x00053DCC File Offset: 0x00051FCC
		// (set) Token: 0x0600172A RID: 5930 RVA: 0x00053E16 File Offset: 0x00052016
		public Uri ReadLink
		{
			get
			{
				Uri uri;
				if (!this.hasNonComputedReadLink)
				{
					if ((uri = this.computedReadLink) == null)
					{
						if (this.metadataBuilder != null)
						{
							return this.computedReadLink = this.metadataBuilder.GetStreamReadLink(this.edmPropertyName);
						}
						return null;
					}
				}
				else
				{
					uri = this.readLink;
				}
				return uri;
			}
			set
			{
				this.readLink = value;
				this.hasNonComputedReadLink = true;
			}
		}

		/// <summary>Gets or sets the content media type.</summary>
		/// <returns>The content media type.</returns>
		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x0600172B RID: 5931 RVA: 0x00053E26 File Offset: 0x00052026
		// (set) Token: 0x0600172C RID: 5932 RVA: 0x00053E2E File Offset: 0x0005202E
		public string ContentType { get; set; }

		/// <summary>Gets or sets the media resource ETag.</summary>
		/// <returns>The media resource ETag.</returns>
		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x0600172D RID: 5933 RVA: 0x00053E37 File Offset: 0x00052037
		// (set) Token: 0x0600172E RID: 5934 RVA: 0x00053E3F File Offset: 0x0005203F
		public string ETag { get; set; }

		/// <summary>
		/// Sets the metadata builder for this stream reference value.
		/// </summary>
		/// <param name="builder">The metadata builder used to compute values from model annotations.</param>
		/// <param name="propertyName">The property name for the named stream; null for the default media resource.</param>
		// Token: 0x0600172F RID: 5935 RVA: 0x00053E48 File Offset: 0x00052048
		internal void SetMetadataBuilder(ODataEntityMetadataBuilder builder, string propertyName)
		{
			this.metadataBuilder = builder;
			this.edmPropertyName = propertyName;
			this.computedEditLink = null;
			this.computedReadLink = null;
		}

		/// <summary>
		/// Gets the metadata builder for this stream reference value.
		/// </summary>
		/// <returns>The metadata builder used to compute links.</returns>
		// Token: 0x06001730 RID: 5936 RVA: 0x00053E66 File Offset: 0x00052066
		internal ODataEntityMetadataBuilder GetMetadataBuilder()
		{
			return this.metadataBuilder;
		}

		/// <summary>the metadata builder for this OData entry.</summary>
		// Token: 0x0400098E RID: 2446
		private ODataEntityMetadataBuilder metadataBuilder;

		/// <summary>The name of the named stream this value belongs to; null for the default media resource.</summary>
		// Token: 0x0400098F RID: 2447
		private string edmPropertyName;

		/// <summary>Edit link for media resource.</summary>
		// Token: 0x04000990 RID: 2448
		private Uri editLink;

		/// <summary>Edit link for media resource.</summary>
		// Token: 0x04000991 RID: 2449
		private Uri computedEditLink;

		/// <summary>true if an edit link was provided by the user or seen on the wire, false otherwise.</summary>
		// Token: 0x04000992 RID: 2450
		private bool hasNonComputedEditLink;

		/// <summary>Read link for media resource.</summary>
		// Token: 0x04000993 RID: 2451
		private Uri readLink;

		/// <summary>Read link for media resource.</summary>
		// Token: 0x04000994 RID: 2452
		private Uri computedReadLink;

		/// <summary>true if a read link was provided by the user or seen on the wire, false otherwise.</summary>
		// Token: 0x04000995 RID: 2453
		private bool hasNonComputedReadLink;
	}
}
