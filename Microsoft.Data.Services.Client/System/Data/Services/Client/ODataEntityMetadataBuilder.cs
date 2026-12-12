using System;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Extensibility point for customizing how OData entity metadata (edit-links, IDs, ETags, etc) is built.
	/// </summary>
	// Token: 0x02000004 RID: 4
	internal abstract class ODataEntityMetadataBuilder
	{
		/// <summary>
		/// Gets the edit link of the entity.
		/// </summary>
		/// <returns>
		/// The absolute URI of the edit link for the entity.
		/// Or null if it is not possible to determine the edit link.
		/// </returns>
		// Token: 0x0600000A RID: 10
		internal abstract Uri GetEditLink();

		/// <summary>
		/// Gets the read link of the entity.
		/// </summary>
		/// <returns>
		/// The absolute URI of the read link for the entity.
		/// Or null if it is not possible to determine the read link.
		/// </returns>
		// Token: 0x0600000B RID: 11
		internal abstract Uri GetReadLink();

		/// <summary>
		/// Gets the ID of the entity.
		/// </summary>
		/// <returns>
		/// The ID for the entity.
		/// Or null if it is not possible to determine the ID.
		/// </returns>
		// Token: 0x0600000C RID: 12
		internal abstract string GetId();

		/// <summary>
		/// Gets the ETag of the entity.
		/// </summary>
		/// <returns>
		/// The ETag for the entity.
		/// Or null if it is not possible to determine the ETag.
		/// </returns>
		// Token: 0x0600000D RID: 13
		internal abstract string GetETag();

		/// <summary>
		/// Gets the edit link of a stream value.
		/// </summary>
		/// <param name="streamPropertyName">The name of the stream property the edit link is computed for; 
		/// or null for the default media resource.</param>
		/// <returns>
		/// The absolute URI of the edit link for the specified stream property or the default media resource.
		/// Or null if it is not possible to determine the stream edit link.
		/// </returns>
		// Token: 0x0600000E RID: 14 RVA: 0x000025AE File Offset: 0x000007AE
		internal virtual Uri GetStreamEditLink(string streamPropertyName)
		{
			Util.CheckArgumentNotEmpty(streamPropertyName, "streamPropertyName");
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
		// Token: 0x0600000F RID: 15 RVA: 0x000025BC File Offset: 0x000007BC
		internal virtual Uri GetStreamReadLink(string streamPropertyName)
		{
			Util.CheckArgumentNotEmpty(streamPropertyName, "streamPropertyName");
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
		// Token: 0x06000010 RID: 16 RVA: 0x000025CA File Offset: 0x000007CA
		internal virtual Uri GetNavigationLinkUri(string navigationPropertyName, Uri navigationLinkUrl, bool hasNavigationLinkUrl)
		{
			Util.CheckArgumentNullAndEmpty(navigationPropertyName, "navigationPropertyName");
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
		// Token: 0x06000011 RID: 17 RVA: 0x000025D8 File Offset: 0x000007D8
		internal virtual Uri GetAssociationLinkUri(string navigationPropertyName, Uri associationLinkUrl, bool hasAssociationLinkUrl)
		{
			Util.CheckArgumentNullAndEmpty(navigationPropertyName, "navigationPropertyName");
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
		// Token: 0x06000012 RID: 18 RVA: 0x000025E6 File Offset: 0x000007E6
		internal virtual Uri GetOperationTargetUri(string operationName, string bindingParameterTypeName)
		{
			Util.CheckArgumentNullAndEmpty(operationName, "operationName");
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
		// Token: 0x06000013 RID: 19 RVA: 0x000025F4 File Offset: 0x000007F4
		internal virtual string GetOperationTitle(string operationName)
		{
			Util.CheckArgumentNullAndEmpty(operationName, "operationName");
			return null;
		}
	}
}
