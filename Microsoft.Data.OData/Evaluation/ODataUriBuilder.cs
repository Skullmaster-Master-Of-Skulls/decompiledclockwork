using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData.Evaluation
{
	/// <summary>
	/// Extensibility point for customizing how OData uri's are built.
	/// </summary>
	// Token: 0x02000139 RID: 313
	internal abstract class ODataUriBuilder
	{
		/// <summary>
		/// Builds the base URI for the entity container.
		/// </summary>
		/// <returns>
		/// The base URI for the entity container.
		/// This can be either an absolute URI,
		/// or relative URI which will be combined with the URI of the metadata document for the service.
		/// null if the model doesn't have the service base URI annotation.
		/// </returns>
		// Token: 0x0600084C RID: 2124 RVA: 0x0001B3D0 File Offset: 0x000195D0
		internal virtual Uri BuildBaseUri()
		{
			return null;
		}

		/// <summary>
		/// Builds the URI for an entity set.
		/// </summary>
		/// <param name="baseUri">The URI to append to.</param>
		/// <param name="entitySetName">The entity set name.</param>
		/// <returns>The entity set URI.</returns>
		// Token: 0x0600084D RID: 2125 RVA: 0x0001B3D3 File Offset: 0x000195D3
		internal virtual Uri BuildEntitySetUri(Uri baseUri, string entitySetName)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(entitySetName, "entitySetName");
			return null;
		}

		/// <summary>
		/// Builds the entity instance URI with the given key property values.
		/// </summary>
		/// <param name="baseUri">The URI to append to.</param>
		/// <param name="keyProperties">The list of name value pair for key properties.</param>
		/// <param name="entityTypeName">The full name of the entity type we are building the key expression for.</param>
		/// <returns>The entity instance URI.</returns>
		// Token: 0x0600084E RID: 2126 RVA: 0x0001B3E1 File Offset: 0x000195E1
		internal virtual Uri BuildEntityInstanceUri(Uri baseUri, ICollection<KeyValuePair<string, object>> keyProperties, string entityTypeName)
		{
			ExceptionUtils.CheckArgumentNotNull<ICollection<KeyValuePair<string, object>>>(keyProperties, "keyProperties");
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(entityTypeName, "entityTypeName");
			return null;
		}

		/// <summary>
		/// Builds the edit link for a stream property.
		/// </summary>
		/// <param name="baseUri">The URI to append to.</param>
		/// <param name="streamPropertyName">
		/// The name of the stream property the link is computed for; 
		/// or null for the default media resource.
		/// </param>
		/// <returns>The edit link for the stream.</returns>
		// Token: 0x0600084F RID: 2127 RVA: 0x0001B3FA File Offset: 0x000195FA
		internal virtual Uri BuildStreamEditLinkUri(Uri baseUri, string streamPropertyName)
		{
			ExceptionUtils.CheckArgumentStringNotEmpty(streamPropertyName, "streamPropertyName");
			return null;
		}

		/// <summary>
		/// Builds the read link for a stream property.
		/// </summary>
		/// <param name="baseUri">The URI to append to.</param>
		/// <param name="streamPropertyName">
		/// The name of the stream property the link is computed for; 
		/// or null for the default media resource.
		/// </param>
		/// <returns>The read link for the stream.</returns>
		// Token: 0x06000850 RID: 2128 RVA: 0x0001B408 File Offset: 0x00019608
		internal virtual Uri BuildStreamReadLinkUri(Uri baseUri, string streamPropertyName)
		{
			ExceptionUtils.CheckArgumentStringNotEmpty(streamPropertyName, "streamPropertyName");
			return null;
		}

		/// <summary>
		/// Builds the navigation link for the navigation property.
		/// </summary>
		/// <param name="baseUri">The URI to append to.</param>
		/// <param name="navigationPropertyName">The name of the navigation property to get the navigation link URI for.</param>
		/// <returns>The navigation link URI for the navigation property.</returns>
		// Token: 0x06000851 RID: 2129 RVA: 0x0001B416 File Offset: 0x00019616
		internal virtual Uri BuildNavigationLinkUri(Uri baseUri, string navigationPropertyName)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(navigationPropertyName, "navigationPropertyName");
			return null;
		}

		/// <summary>
		/// Builds the association link for the navigation property.
		/// </summary>
		/// <param name="baseUri">The URI to append to.</param>
		/// <param name="navigationPropertyName">The name of the navigation property to get the association link URI for.</param>
		/// <returns>The association link URI for the navigation property.</returns>
		// Token: 0x06000852 RID: 2130 RVA: 0x0001B424 File Offset: 0x00019624
		internal virtual Uri BuildAssociationLinkUri(Uri baseUri, string navigationPropertyName)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(navigationPropertyName, "navigationPropertyName");
			return null;
		}

		/// <summary>
		/// Builds the operation target URI for the specified <paramref name="operationName" />.
		/// </summary>
		/// <param name="baseUri">The URI to append to.</param>
		/// <param name="operationName">The fully qualified name of the operation for which to get the target URI.</param>
		/// <param name="bindingParameterTypeName">The binding parameter type name to include in the target, or null/empty if there is none.</param>
		/// <returns>The target URI for the operation.</returns>
		// Token: 0x06000853 RID: 2131 RVA: 0x0001B432 File Offset: 0x00019632
		internal virtual Uri BuildOperationTargetUri(Uri baseUri, string operationName, string bindingParameterTypeName)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(operationName, "operationName");
			return null;
		}

		/// <summary>
		/// Builds a URI with the given type name appended as a new segment on the base URI.
		/// </summary>
		/// <param name="baseUri">The URI to append to.</param>
		/// <param name="typeName">The fully qualified type name to append.</param>
		/// <returns>The URI with the type segment appended.</returns>
		// Token: 0x06000854 RID: 2132 RVA: 0x0001B440 File Offset: 0x00019640
		internal virtual Uri AppendTypeSegment(Uri baseUri, string typeName)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(typeName, "typeName");
			return null;
		}
	}
}
