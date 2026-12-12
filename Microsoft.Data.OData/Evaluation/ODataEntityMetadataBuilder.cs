using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.OData.JsonLight;

namespace Microsoft.Data.OData.Evaluation
{
	/// <summary>
	/// Extensibility point for customizing how OData entity metadata (edit-links, IDs, ETags, etc) is built.
	/// </summary>
	// Token: 0x02000102 RID: 258
	internal abstract class ODataEntityMetadataBuilder
	{
		/// <summary>
		/// Gets an instance of the metadata builder which never returns anything other than nulls.
		/// </summary>
		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060006E2 RID: 1762 RVA: 0x00018299 File Offset: 0x00016499
		internal static ODataEntityMetadataBuilder Null
		{
			get
			{
				return ODataEntityMetadataBuilder.NullEntityMetadataBuilder.Instance;
			}
		}

		/// <summary>
		/// Gets the edit link of the entity.
		/// </summary>
		/// <returns>
		/// The absolute URI of the edit link for the entity.
		/// Or null if it is not possible to determine the edit link.
		/// </returns>
		// Token: 0x060006E3 RID: 1763
		internal abstract Uri GetEditLink();

		/// <summary>
		/// Gets the read link of the entity.
		/// </summary>
		/// <returns>
		/// The absolute URI of the read link for the entity.
		/// Or null if it is not possible to determine the read link.
		/// </returns>
		// Token: 0x060006E4 RID: 1764
		internal abstract Uri GetReadLink();

		/// <summary>
		/// Gets the ID of the entity.
		/// </summary>
		/// <returns>
		/// The ID for the entity.
		/// Or null if it is not possible to determine the ID.
		/// </returns>
		// Token: 0x060006E5 RID: 1765
		internal abstract string GetId();

		/// <summary>
		/// Gets the ETag of the entity.
		/// </summary>
		/// <returns>
		/// The ETag for the entity.
		/// Or null if it is not possible to determine the ETag.
		/// </returns>
		// Token: 0x060006E6 RID: 1766
		internal abstract string GetETag();

		/// <summary>
		/// Gets the default media resource of the entity.
		/// </summary>
		/// <returns>
		/// The the default media resource of the entity.
		/// Or null if the entity is not an MLE.
		/// </returns>
		// Token: 0x060006E7 RID: 1767 RVA: 0x000182A0 File Offset: 0x000164A0
		internal virtual ODataStreamReferenceValue GetMediaResource()
		{
			return null;
		}

		/// <summary>
		/// Gets the entity properties.
		/// </summary>
		/// <param name="nonComputedProperties">Non-computed properties from the entity.</param>
		/// <returns>The the computed and non-computed entity properties.</returns>
		// Token: 0x060006E8 RID: 1768 RVA: 0x000182B6 File Offset: 0x000164B6
		internal virtual IEnumerable<ODataProperty> GetProperties(IEnumerable<ODataProperty> nonComputedProperties)
		{
			if (nonComputedProperties != null)
			{
				return nonComputedProperties.Where<ODataProperty>((ODataProperty p) => !(p.ODataValue is ODataStreamReferenceValue));
			}
			return null;
		}

		/// <summary>
		/// Gets the list of computed and non-computed actions for the entity.
		/// </summary>
		/// <returns>The list of computed and non-computed actions for the entity.</returns>
		// Token: 0x060006E9 RID: 1769 RVA: 0x000182E0 File Offset: 0x000164E0
		internal virtual IEnumerable<ODataAction> GetActions()
		{
			return null;
		}

		/// <summary>
		/// Gets the list of computed and non-computed functions for the entity.
		/// </summary>
		/// <returns>The list of computed and non-computed functions for the entity.</returns>
		// Token: 0x060006EA RID: 1770 RVA: 0x000182E3 File Offset: 0x000164E3
		internal virtual IEnumerable<ODataFunction> GetFunctions()
		{
			return null;
		}

		/// <summary>
		/// Marks the given navigation link as processed.
		/// </summary>
		/// <param name="navigationPropertyName">The navigation link we've already processed.</param>
		// Token: 0x060006EB RID: 1771 RVA: 0x000182E6 File Offset: 0x000164E6
		internal virtual void MarkNavigationLinkProcessed(string navigationPropertyName)
		{
		}

		/// <summary>
		/// Returns the next unprocessed navigation link or null if there's no more navigation links to process.
		/// </summary>
		/// <returns>Returns the next unprocessed navigation link or null if there's no more navigation links to process.</returns>
		// Token: 0x060006EC RID: 1772 RVA: 0x000182E8 File Offset: 0x000164E8
		internal virtual ODataJsonLightReaderNavigationLinkInfo GetNextUnprocessedNavigationLink()
		{
			return null;
		}

		/// <summary>
		/// Gets the edit link of a stream value.
		/// </summary>
		/// <param name="streamPropertyName">The name of the stream property the edit link is computed for; 
		/// or null for the default media resource.</param>
		/// <returns>
		/// The absolute URI of the edit link for the specified stream property or the default media resource.
		/// Or null if it is not possible to determine the stream edit link.
		/// </returns>
		// Token: 0x060006ED RID: 1773 RVA: 0x000182EB File Offset: 0x000164EB
		internal virtual Uri GetStreamEditLink(string streamPropertyName)
		{
			ExceptionUtils.CheckArgumentStringNotEmpty(streamPropertyName, "streamPropertyName");
			return null;
		}

		/// <summary>
		/// Gets the read link of a stream value.
		/// </summary>
		/// <param name="streamPropertyName">The name of the stream property the read link is computed for; 
		/// or null for the default media resource.</param>
		/// <returns>
		/// The absolute URI of the read link for the specified stream property or the default media resource.
		/// Or null if it is not possible to determine the stream read link.
		/// </returns>
		// Token: 0x060006EE RID: 1774 RVA: 0x000182F9 File Offset: 0x000164F9
		internal virtual Uri GetStreamReadLink(string streamPropertyName)
		{
			ExceptionUtils.CheckArgumentStringNotEmpty(streamPropertyName, "streamPropertyName");
			return null;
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
		// Token: 0x060006EF RID: 1775 RVA: 0x00018307 File Offset: 0x00016507
		internal virtual Uri GetNavigationLinkUri(string navigationPropertyName, Uri navigationLinkUrl, bool hasNavigationLinkUrl)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(navigationPropertyName, "navigationPropertyName");
			return null;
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
		// Token: 0x060006F0 RID: 1776 RVA: 0x00018315 File Offset: 0x00016515
		internal virtual Uri GetAssociationLinkUri(string navigationPropertyName, Uri associationLinkUrl, bool hasAssociationLinkUrl)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(navigationPropertyName, "navigationPropertyName");
			return null;
		}

		/// <summary>
		/// Get the operation target URI for the specified <paramref name="operationName" />.
		/// </summary>
		/// <param name="operationName">The fully qualified name of the operation for which to get the target URI.</param>
		/// <param name="bindingParameterTypeName">The binding parameter type name to include in the target, or null/empty if there is none.</param>
		/// <returns>
		/// The target URI for the operation.
		/// null if it is not possible to determine the target URI for the specified operation.
		/// </returns>
		// Token: 0x060006F1 RID: 1777 RVA: 0x00018323 File Offset: 0x00016523
		internal virtual Uri GetOperationTargetUri(string operationName, string bindingParameterTypeName)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(operationName, "operationName");
			return null;
		}

		/// <summary>
		/// Get the operation title for the specified <paramref name="operationName" />.
		/// </summary>
		/// <param name="operationName">The fully qualified name of the operation for which to get the target URI.</param>
		/// <returns>
		/// The title for the operation.
		/// null if it is not possible to determine the title for the specified operation.
		/// </returns>
		// Token: 0x060006F2 RID: 1778 RVA: 0x00018331 File Offset: 0x00016531
		internal virtual string GetOperationTitle(string operationName)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(operationName, "operationName");
			return null;
		}

		/// <summary>
		/// Implementation of the metadata builder which only returns nulls.
		/// </summary>
		// Token: 0x02000103 RID: 259
		private sealed class NullEntityMetadataBuilder : ODataEntityMetadataBuilder
		{
			/// <summary>
			/// Prevents a default instance of the <see cref="T:Microsoft.Data.OData.Evaluation.ODataEntityMetadataBuilder.NullEntityMetadataBuilder" /> class from being created.
			/// </summary>
			// Token: 0x060006F5 RID: 1781 RVA: 0x00018347 File Offset: 0x00016547
			private NullEntityMetadataBuilder()
			{
			}

			/// <summary>
			/// Gets the edit link of the entity.
			/// </summary>
			/// <returns>
			/// The absolute URI of the edit link for the entity.
			/// Or null if it is not possible to determine the edit link.
			/// </returns>
			// Token: 0x060006F6 RID: 1782 RVA: 0x0001834F File Offset: 0x0001654F
			internal override Uri GetEditLink()
			{
				return null;
			}

			/// <summary>
			/// Gets the read link of the entity.
			/// </summary>
			/// <returns>
			/// The absolute URI of the read link for the entity.
			/// Or null if it is not possible to determine the read link.
			/// </returns>
			// Token: 0x060006F7 RID: 1783 RVA: 0x00018352 File Offset: 0x00016552
			internal override Uri GetReadLink()
			{
				return null;
			}

			/// <summary>
			/// Gets the ID of the entity.
			/// </summary>
			/// <returns>
			/// The ID for the entity.
			/// Or null if it is not possible to determine the ID.
			/// </returns>
			// Token: 0x060006F8 RID: 1784 RVA: 0x00018355 File Offset: 0x00016555
			internal override string GetId()
			{
				return null;
			}

			/// <summary>
			/// Gets the ETag of the entity.
			/// </summary>
			/// <returns>
			/// The ETag for the entity.
			/// Or null if it is not possible to determine the ETag.
			/// </returns>
			// Token: 0x060006F9 RID: 1785 RVA: 0x00018358 File Offset: 0x00016558
			internal override string GetETag()
			{
				return null;
			}

			/// <summary>
			/// Singleton instance of the null metadata builder.
			/// </summary>
			// Token: 0x040002A5 RID: 677
			internal static readonly ODataEntityMetadataBuilder.NullEntityMetadataBuilder Instance = new ODataEntityMetadataBuilder.NullEntityMetadataBuilder();
		}
	}
}
