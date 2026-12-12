using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData.Evaluation
{
	/// <summary>
	/// Implementation of the metadata builder which only returns values which were explicitly set (never computing or modifying them).
	/// </summary>
	// Token: 0x02000104 RID: 260
	internal sealed class NoOpEntityMetadataBuilder : ODataEntityMetadataBuilder
	{
		/// <summary>
		/// Creates a new no-op metadata builder.
		/// </summary>
		/// <param name="entry">The entry whose payload metadata is being queried.</param>
		// Token: 0x060006FB RID: 1787 RVA: 0x00018367 File Offset: 0x00016567
		internal NoOpEntityMetadataBuilder(ODataEntry entry)
		{
			this.entry = entry;
		}

		/// <summary>
		/// Gets the edit link of the entity.
		/// </summary>
		/// <returns>
		/// The absolute URI of the edit link for the entity.
		/// </returns>
		// Token: 0x060006FC RID: 1788 RVA: 0x00018376 File Offset: 0x00016576
		internal override Uri GetEditLink()
		{
			return this.entry.NonComputedEditLink;
		}

		/// <summary>
		/// Gets the read link of the entity.
		/// </summary>
		/// <returns>
		/// The absolute URI of the read link for the entity.
		/// </returns>
		// Token: 0x060006FD RID: 1789 RVA: 0x00018383 File Offset: 0x00016583
		internal override Uri GetReadLink()
		{
			return this.entry.NonComputedReadLink;
		}

		/// <summary>
		/// Gets the ID of the entity.
		/// </summary>
		/// <returns>
		/// The ID for the entity.
		/// </returns>
		// Token: 0x060006FE RID: 1790 RVA: 0x00018390 File Offset: 0x00016590
		internal override string GetId()
		{
			return this.entry.NonComputedId;
		}

		/// <summary>
		/// Gets the ETag of the entity.
		/// </summary>
		/// <returns>
		/// The ETag for the entity.
		/// </returns>
		// Token: 0x060006FF RID: 1791 RVA: 0x0001839D File Offset: 0x0001659D
		internal override string GetETag()
		{
			return this.entry.NonComputedETag;
		}

		/// <summary>
		/// Gets the default media resource of the entity.
		/// </summary>
		/// <returns>
		/// The the default media resource of the entity.
		/// Or null if the entity is not an MLE.
		/// </returns>
		// Token: 0x06000700 RID: 1792 RVA: 0x000183AA File Offset: 0x000165AA
		internal override ODataStreamReferenceValue GetMediaResource()
		{
			return this.entry.NonComputedMediaResource;
		}

		/// <summary>
		/// Gets the entity properties.
		/// </summary>
		/// <param name="nonComputedProperties">Non-computed properties from the entity.</param>
		/// <returns>The the computed and non-computed entity properties.</returns>
		// Token: 0x06000701 RID: 1793 RVA: 0x000183B7 File Offset: 0x000165B7
		internal override IEnumerable<ODataProperty> GetProperties(IEnumerable<ODataProperty> nonComputedProperties)
		{
			return nonComputedProperties;
		}

		/// <summary>
		/// Gets the list of computed and non-computed actions for the entity.
		/// </summary>
		/// <returns>The list of computed and non-computed actions for the entity.</returns>
		// Token: 0x06000702 RID: 1794 RVA: 0x000183BA File Offset: 0x000165BA
		internal override IEnumerable<ODataAction> GetActions()
		{
			return this.entry.NonComputedActions;
		}

		/// <summary>
		/// Gets the list of computed and non-computed functions for the entity.
		/// </summary>
		/// <returns>The list of computed and non-computed functions for the entity.</returns>
		// Token: 0x06000703 RID: 1795 RVA: 0x000183C7 File Offset: 0x000165C7
		internal override IEnumerable<ODataFunction> GetFunctions()
		{
			return this.entry.NonComputedFunctions;
		}

		/// <summary>
		/// Gets the navigation link URI for the specified navigation property.
		/// </summary>
		/// <param name="navigationPropertyName">The name of the navigation property to get the navigation link URI for.</param>
		/// <param name="navigationLinkUrl">The value of the link URI as seen on the wire or provided explicitly by the user or previously returned by the metadata builder, which may be null.</param>
		/// <param name="hasNavigationLinkUrl">true if the value of the <paramref name="navigationLinkUrl" /> was seen on the wire or provided explicitly by the user or previously returned by
		/// the metadata builder, false otherwise. This flag allows the metadata builder to determine whether a null navigation link url is an uninitialized value or a value that was set explicitly.</param>
		/// <returns>
		/// The navigation link URI for the navigation property.
		/// null if its not possible to determine the navigation link for the specified navigation property.
		/// </returns>
		// Token: 0x06000704 RID: 1796 RVA: 0x000183D4 File Offset: 0x000165D4
		internal override Uri GetNavigationLinkUri(string navigationPropertyName, Uri navigationLinkUrl, bool hasNavigationLinkUrl)
		{
			return navigationLinkUrl;
		}

		/// <summary>
		/// Gets the association link URI for the specified navigation property.
		/// </summary>
		/// <param name="navigationPropertyName">The name of the navigation property to get the association link URI for.</param>
		/// <param name="associationLinkUrl">The value of the link URI as seen on the wire or provided explicitly by the user or previously returned by the metadata builder, which may be null.</param>
		/// <param name="hasAssociationLinkUrl">true if the value of the <paramref name="associationLinkUrl" /> was seen on the wire or provided explicitly by the user or previously returned by
		/// the metadata builder, false otherwise. This flag allows the metadata builder to determine whether a null association link url is an uninitialized value or a value that was set explicitly.</param>
		/// <returns>
		/// The association link URI for the navigation property.
		/// null if its not possible to determine the association link for the specified navigation property.
		/// </returns>
		// Token: 0x06000705 RID: 1797 RVA: 0x000183D7 File Offset: 0x000165D7
		internal override Uri GetAssociationLinkUri(string navigationPropertyName, Uri associationLinkUrl, bool hasAssociationLinkUrl)
		{
			return associationLinkUrl;
		}

		/// <summary>
		/// The entry whose payload metadata is being queried.
		/// </summary>
		// Token: 0x040002A6 RID: 678
		private readonly ODataEntry entry;
	}
}
