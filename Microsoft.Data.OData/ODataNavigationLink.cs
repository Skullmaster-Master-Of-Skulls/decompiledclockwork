using System;
using System.Diagnostics;
using Microsoft.Data.OData.Evaluation;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Represents a single link.
	/// </summary>
	// Token: 0x020002AD RID: 685
	[DebuggerDisplay("{Name}")]
	public sealed class ODataNavigationLink : ODataItem
	{
		/// <summary>Gets or sets a value that indicates whether the navigation link represents a collection or an entry.</summary>
		/// <returns>true if the navigation link represents a collection; false if the navigation represents an entry.</returns>
		/// <remarks>This property is required to have a value for ATOM payloads and is optional for JSON payloads.</remarks>
		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x0600171D RID: 5917 RVA: 0x00053CA9 File Offset: 0x00051EA9
		// (set) Token: 0x0600171E RID: 5918 RVA: 0x00053CB1 File Offset: 0x00051EB1
		public bool? IsCollection { get; set; }

		/// <summary>Gets or sets the name of the link.</summary>
		/// <returns>The name of the link.</returns>
		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x0600171F RID: 5919 RVA: 0x00053CBA File Offset: 0x00051EBA
		// (set) Token: 0x06001720 RID: 5920 RVA: 0x00053CC2 File Offset: 0x00051EC2
		public string Name { get; set; }

		/// <summary>Gets or sets the URI representing the Unified Resource Locator (URL) of the link.</summary>
		/// <returns>The URI representing the Unified Resource Locator (URL) of the link.</returns>
		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06001721 RID: 5921 RVA: 0x00053CCB File Offset: 0x00051ECB
		// (set) Token: 0x06001722 RID: 5922 RVA: 0x00053D05 File Offset: 0x00051F05
		public Uri Url
		{
			get
			{
				if (this.metadataBuilder != null)
				{
					this.url = this.metadataBuilder.GetNavigationLinkUri(this.Name, this.url, this.hasNavigationLink);
					this.hasNavigationLink = true;
				}
				return this.url;
			}
			set
			{
				this.url = value;
				this.hasNavigationLink = true;
			}
		}

		/// <summary>The association link URL for this navigation link. </summary>
		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06001723 RID: 5923 RVA: 0x00053D15 File Offset: 0x00051F15
		// (set) Token: 0x06001724 RID: 5924 RVA: 0x00053D4F File Offset: 0x00051F4F
		public Uri AssociationLinkUrl
		{
			get
			{
				if (this.metadataBuilder != null)
				{
					this.associationLinkUrl = this.metadataBuilder.GetAssociationLinkUri(this.Name, this.associationLinkUrl, this.hasAssociationUrl);
					this.hasAssociationUrl = true;
				}
				return this.associationLinkUrl;
			}
			set
			{
				this.associationLinkUrl = value;
				this.hasAssociationUrl = true;
			}
		}

		/// <summary>
		/// Sets the metadata builder for this navigation link.
		/// </summary>
		/// <param name="builder">The metadata builder used to compute values from model annotations.</param>
		// Token: 0x06001725 RID: 5925 RVA: 0x00053D5F File Offset: 0x00051F5F
		internal void SetMetadataBuilder(ODataEntityMetadataBuilder builder)
		{
			this.metadataBuilder = builder;
		}

		/// <summary>the metadata builder for this navigation link.</summary>
		// Token: 0x04000987 RID: 2439
		private ODataEntityMetadataBuilder metadataBuilder;

		/// <summary>URI representing the Unified Resource Locator (Url) of the link as provided by the user or seen on the wire (never computed).</summary>
		// Token: 0x04000988 RID: 2440
		private Uri url;

		/// <summary>true if the navigation link has been set by the user or seen on the wire or computed by the metadata builder, false otherwise.</summary>
		// Token: 0x04000989 RID: 2441
		private bool hasNavigationLink;

		/// <summary>The association link URL for this navigation link as provided by the user or seen on the wire (never computed).</summary>
		// Token: 0x0400098A RID: 2442
		private Uri associationLinkUrl;

		/// <summary>true if the association link has been set by the user or seen on the wire or computed by the metadata builder, false otherwise.</summary>
		// Token: 0x0400098B RID: 2443
		private bool hasAssociationUrl;
	}
}
