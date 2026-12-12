using System;
using System.Diagnostics;
using Microsoft.Data.OData.Evaluation;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Represents an association link.
	/// </summary>
	// Token: 0x02000290 RID: 656
	[DebuggerDisplay("{Name}")]
	public sealed class ODataAssociationLink : ODataAnnotatable
	{
		/// <summary>Gets or sets the name of the association link.</summary>
		/// <returns>The name of the associate link.</returns>
		/// <remarks>This is the name of the navigation property to which the association link belongs.</remarks>
		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x0600161C RID: 5660 RVA: 0x00051321 File Offset: 0x0004F521
		// (set) Token: 0x0600161D RID: 5661 RVA: 0x00051329 File Offset: 0x0004F529
		public string Name { get; set; }

		/// <summary>Gets or sets the URI representing the Unified Resource Locator (URL) of the link.</summary>
		/// <returns>The URI representing the Unified Resource Locator (URL) of the link.</returns>
		/// <remarks>This URL should point to a resource which can be used to retrieve or modify the association itself
		/// not the URL to traverse the navigation property.</remarks>
		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x0600161E RID: 5662 RVA: 0x00051332 File Offset: 0x0004F532
		// (set) Token: 0x0600161F RID: 5663 RVA: 0x0005136C File Offset: 0x0004F56C
		public Uri Url
		{
			get
			{
				if (this.metadataBuilder != null)
				{
					this.url = this.metadataBuilder.GetAssociationLinkUri(this.Name, this.url, this.hasAssociationLinkUrl);
					this.hasAssociationLinkUrl = true;
				}
				return this.url;
			}
			set
			{
				this.url = value;
				this.hasAssociationLinkUrl = true;
			}
		}

		/// <summary>
		/// Sets the metadata builder for this association link.
		/// </summary>
		/// <param name="builder">The metadata builder used to compute values from model annotations.</param>
		// Token: 0x06001620 RID: 5664 RVA: 0x0005137C File Offset: 0x0004F57C
		internal void SetMetadataBuilder(ODataEntityMetadataBuilder builder)
		{
			this.metadataBuilder = builder;
		}

		/// <summary>the metadata builder for this association link.</summary>
		// Token: 0x04000868 RID: 2152
		private ODataEntityMetadataBuilder metadataBuilder;

		/// <summary>URI representing the Unified Resource Locator (Url) of the link.</summary>
		// Token: 0x04000869 RID: 2153
		private Uri url;

		/// <summary>true if the association link has been set by the user or seen on the wire or computed by the metadata builder, false otherwise.</summary>
		// Token: 0x0400086A RID: 2154
		private bool hasAssociationLinkUrl;
	}
}
