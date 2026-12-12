using System;
using Microsoft.Data.Edm.Values;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Extensibility point for customizing how OData uri's are built.
	/// </summary>
	// Token: 0x02000005 RID: 5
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
		// Token: 0x06000015 RID: 21 RVA: 0x0000260A File Offset: 0x0000080A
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
		// Token: 0x06000016 RID: 22 RVA: 0x0000260D File Offset: 0x0000080D
		internal virtual Uri BuildEntitySetUri(Uri baseUri, string entitySetName)
		{
			Util.CheckArgumentNullAndEmpty(entitySetName, "entitySetName");
			return null;
		}

		/// <summary>
		/// Appends to create the entity instance URI for the specified <paramref name="entityInstance" />.
		/// </summary>
		/// <param name="baseUri">The URI to append to</param>
		/// <param name="entityInstance">The entity instance to use.</param>
		/// <returns>
		/// The entity instance URI.
		/// </returns>
		// Token: 0x06000017 RID: 23 RVA: 0x0000261B File Offset: 0x0000081B
		internal virtual Uri BuildEntityInstanceUri(Uri baseUri, IEdmStructuredValue entityInstance)
		{
			Util.CheckArgumentNull<IEdmStructuredValue>(entityInstance, "entityInstance");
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
		// Token: 0x06000018 RID: 24 RVA: 0x0000262A File Offset: 0x0000082A
		internal virtual Uri BuildStreamEditLinkUri(Uri baseUri, string streamPropertyName)
		{
			Util.CheckArgumentNotEmpty(streamPropertyName, "streamPropertyName");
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
		// Token: 0x06000019 RID: 25 RVA: 0x00002638 File Offset: 0x00000838
		internal virtual Uri BuildStreamReadLinkUri(Uri baseUri, string streamPropertyName)
		{
			Util.CheckArgumentNotEmpty(streamPropertyName, "streamPropertyName");
			return null;
		}

		/// <summary>
		/// Builds the navigation link for the navigation property.
		/// </summary>
		/// <param name="baseUri">The URI to append to.</param>
		/// <param name="navigationPropertyName">The name of the navigation property to get the navigation link URI for.</param>
		/// <returns>The navigation link URI for the navigation property.</returns>
		// Token: 0x0600001A RID: 26 RVA: 0x00002646 File Offset: 0x00000846
		internal virtual Uri BuildNavigationLinkUri(Uri baseUri, string navigationPropertyName)
		{
			Util.CheckArgumentNullAndEmpty(navigationPropertyName, "navigationPropertyName");
			return null;
		}

		/// <summary>
		/// Builds the association link for the navigation property.
		/// </summary>
		/// <param name="baseUri">The URI to append to.</param>
		/// <param name="navigationPropertyName">The name of the navigation property to get the association link URI for.</param>
		/// <returns>The association link URI for the navigation property.</returns>
		// Token: 0x0600001B RID: 27 RVA: 0x00002654 File Offset: 0x00000854
		internal virtual Uri BuildAssociationLinkUri(Uri baseUri, string navigationPropertyName)
		{
			Util.CheckArgumentNullAndEmpty(navigationPropertyName, "navigationPropertyName");
			return null;
		}

		/// <summary>
		/// Builds the operation target URI for the specified <paramref name="operationName" />.
		/// </summary>
		/// <param name="baseUri">The URI to append to.</param>
		/// <param name="operationName">The fully qualified name of the operation for which to get the target URI.</param>
		/// <param name="bindingParameterTypeName">The binding parameter type name to include in the target, or null/empty if there is none.</param>
		/// <returns>The target URI for the operation.</returns>
		// Token: 0x0600001C RID: 28 RVA: 0x00002662 File Offset: 0x00000862
		internal virtual Uri BuildOperationTargetUri(Uri baseUri, string operationName, string bindingParameterTypeName)
		{
			Util.CheckArgumentNullAndEmpty(operationName, "operationName");
			return null;
		}

		/// <summary>
		/// Builds a URI with the given type name appended as a new segment on the base URI.
		/// </summary>
		/// <param name="baseUri">The URI to append to.</param>
		/// <param name="typeName">The fully qualified type name to append.</param>
		/// <returns>The URI with the type segment appended.</returns>
		// Token: 0x0600001D RID: 29 RVA: 0x00002670 File Offset: 0x00000870
		internal virtual Uri AppendTypeSegment(Uri baseUri, string typeName)
		{
			Util.CheckArgumentNullAndEmpty(typeName, "typeName");
			return null;
		}
	}
}
