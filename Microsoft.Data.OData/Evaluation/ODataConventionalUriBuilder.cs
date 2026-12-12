using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace Microsoft.Data.OData.Evaluation
{
	/// <summary>
	/// Implementation of OData URI builder based on OData protocol conventions.
	/// </summary>
	// Token: 0x0200013A RID: 314
	internal sealed class ODataConventionalUriBuilder : ODataUriBuilder
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="serviceBaseUri">The base URI of the service. This will be used as the base URI for all entity containers.</param>
		/// <param name="urlConvention">The specific url convention to use.</param>
		// Token: 0x06000856 RID: 2134 RVA: 0x0001B456 File Offset: 0x00019656
		internal ODataConventionalUriBuilder(Uri serviceBaseUri, UrlConvention urlConvention)
		{
			this.serviceBaseUri = serviceBaseUri;
			this.urlConvention = urlConvention;
			this.keySerializer = KeySerializer.Create(this.urlConvention);
		}

		/// <summary>
		/// Builds the base URI for the entity container.
		/// </summary>
		/// <returns>
		/// The base URI for the entity container.
		/// This can be either an absolute URI,
		/// or relative URI which will be combined with the URI of the metadata document for the service.
		/// null if the model doesn't have the service base URI annotation.
		/// </returns>
		// Token: 0x06000857 RID: 2135 RVA: 0x0001B47D File Offset: 0x0001967D
		internal override Uri BuildBaseUri()
		{
			return this.serviceBaseUri;
		}

		/// <summary>
		/// Builds the URI for an entity set.
		/// </summary>
		/// <param name="baseUri">The URI to append to.</param>
		/// <param name="entitySetName">The entity set name.</param>
		/// <returns>The entity set URI.</returns>
		// Token: 0x06000858 RID: 2136 RVA: 0x0001B485 File Offset: 0x00019685
		internal override Uri BuildEntitySetUri(Uri baseUri, string entitySetName)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(entitySetName, "entitySetName");
			return ODataConventionalUriBuilder.AppendSegment(baseUri, entitySetName, true);
		}

		/// <summary>
		/// Builds the entity instance URI with the given key property values.
		/// </summary>
		/// <param name="baseUri">The URI to append to.</param>
		/// <param name="keyProperties">The list of name value pair for key properties.</param>
		/// <param name="entityTypeName">The full name of the entity type we are building the key expression for.</param>
		/// <returns>The entity instance URI.</returns>
		// Token: 0x06000859 RID: 2137 RVA: 0x0001B49C File Offset: 0x0001969C
		internal override Uri BuildEntityInstanceUri(Uri baseUri, ICollection<KeyValuePair<string, object>> keyProperties, string entityTypeName)
		{
			StringBuilder stringBuilder = new StringBuilder(UriUtilsCommon.UriToString(baseUri));
			this.AppendKeyExpression(stringBuilder, keyProperties, entityTypeName);
			return new Uri(stringBuilder.ToString(), UriKind.Absolute);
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
		// Token: 0x0600085A RID: 2138 RVA: 0x0001B4CA File Offset: 0x000196CA
		internal override Uri BuildStreamEditLinkUri(Uri baseUri, string streamPropertyName)
		{
			ExceptionUtils.CheckArgumentStringNotEmpty(streamPropertyName, "streamPropertyName");
			if (streamPropertyName == null)
			{
				return ODataConventionalUriBuilder.AppendSegment(baseUri, "$value", false);
			}
			return ODataConventionalUriBuilder.AppendSegment(baseUri, streamPropertyName, true);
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
		// Token: 0x0600085B RID: 2139 RVA: 0x0001B4EF File Offset: 0x000196EF
		internal override Uri BuildStreamReadLinkUri(Uri baseUri, string streamPropertyName)
		{
			ExceptionUtils.CheckArgumentStringNotEmpty(streamPropertyName, "streamPropertyName");
			if (streamPropertyName == null)
			{
				return ODataConventionalUriBuilder.AppendSegment(baseUri, "$value", false);
			}
			return ODataConventionalUriBuilder.AppendSegment(baseUri, streamPropertyName, true);
		}

		/// <summary>
		/// Builds the navigation link for the navigation property.
		/// </summary>
		/// <param name="baseUri">The URI to append to.</param>
		/// <param name="navigationPropertyName">The name of the navigation property to get the navigation link URI for.</param>
		/// <returns>The navigation link URI for the navigation property.</returns>
		// Token: 0x0600085C RID: 2140 RVA: 0x0001B514 File Offset: 0x00019714
		internal override Uri BuildNavigationLinkUri(Uri baseUri, string navigationPropertyName)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(navigationPropertyName, "navigationPropertyName");
			return ODataConventionalUriBuilder.AppendSegment(baseUri, navigationPropertyName, true);
		}

		/// <summary>
		/// Builds the association link for the navigation property.
		/// </summary>
		/// <param name="baseUri">The URI to append to.</param>
		/// <param name="navigationPropertyName">The name of the navigation property to get the association link URI for.</param>
		/// <returns>The association link URI for the navigation property.</returns>
		// Token: 0x0600085D RID: 2141 RVA: 0x0001B52C File Offset: 0x0001972C
		internal override Uri BuildAssociationLinkUri(Uri baseUri, string navigationPropertyName)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(navigationPropertyName, "navigationPropertyName");
			Uri uri = ODataConventionalUriBuilder.AppendSegment(baseUri, "$links/", false);
			return ODataConventionalUriBuilder.AppendSegment(uri, navigationPropertyName, true);
		}

		/// <summary>
		/// Builds the operation target URI for the specified <paramref name="operationName" />.
		/// </summary>
		/// <param name="baseUri">The URI to append to.</param>
		/// <param name="operationName">The fully qualified name of the operation for which to get the target URI.</param>
		/// <param name="bindingParameterTypeName">The binding parameter type name to include in the target, or null/empty if there is none.</param>
		/// <returns>The target URI for the operation.</returns>
		// Token: 0x0600085E RID: 2142 RVA: 0x0001B55C File Offset: 0x0001975C
		internal override Uri BuildOperationTargetUri(Uri baseUri, string operationName, string bindingParameterTypeName)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(operationName, "operationName");
			if (!string.IsNullOrEmpty(bindingParameterTypeName))
			{
				Uri uri = ODataConventionalUriBuilder.AppendSegment(baseUri, bindingParameterTypeName, true);
				return ODataConventionalUriBuilder.AppendSegment(uri, operationName, true);
			}
			return ODataConventionalUriBuilder.AppendSegment(baseUri, operationName, true);
		}

		/// <summary>
		/// Builds a URI with the given type name appended as a new segment on the base URI.
		/// </summary>
		/// <param name="baseUri">The URI to append to.</param>
		/// <param name="typeName">The fully qualified type name to append.</param>
		/// <returns>The URI with the type segment appended.</returns>
		// Token: 0x0600085F RID: 2143 RVA: 0x0001B596 File Offset: 0x00019796
		internal override Uri AppendTypeSegment(Uri baseUri, string typeName)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(typeName, "typeName");
			return ODataConventionalUriBuilder.AppendSegment(baseUri, typeName, true);
		}

		/// <summary>
		/// Validates the base URI parameter to be a non-null absolute URI.
		/// </summary>
		/// <param name="baseUri">The base URI parameter to validate.</param>
		// Token: 0x06000860 RID: 2144 RVA: 0x0001B5AB File Offset: 0x000197AB
		[Conditional("DEBUG")]
		private static void ValidateBaseUri(Uri baseUri)
		{
		}

		/// <summary>
		/// Appends a segment to the specified base URI.
		/// </summary>
		/// <param name="baseUri">The base Uri to append the segment to.</param>
		/// <param name="segment">The segment to append.</param>
		/// <param name="escapeSegment">True if the new segment should be escaped, otherwise False.</param>
		/// <returns>New URI with the appended segment and no trailing slash added.</returns>
		// Token: 0x06000861 RID: 2145 RVA: 0x0001B5B0 File Offset: 0x000197B0
		private static Uri AppendSegment(Uri baseUri, string segment, bool escapeSegment)
		{
			string text = UriUtilsCommon.UriToString(baseUri);
			if (escapeSegment)
			{
				segment = Uri.EscapeDataString(segment);
			}
			if (text[text.Length - 1] != '/')
			{
				return new Uri(text + "/" + segment, UriKind.Absolute);
			}
			return new Uri(baseUri, segment);
		}

		/// <summary>
		/// Gets the CLR value of a primitive key property.
		/// </summary>
		/// <param name="keyPropertyName">The key property name.</param>
		/// <param name="keyPropertyValue">The key property value.</param>
		/// <param name="entityTypeName">The entity type name we are validating the key value for.</param>
		/// <returns>The primitive value of the key property.</returns>
		// Token: 0x06000862 RID: 2146 RVA: 0x0001B5FB File Offset: 0x000197FB
		private static object ValidateKeyValue(string keyPropertyName, object keyPropertyValue, string entityTypeName)
		{
			if (keyPropertyValue == null)
			{
				throw new ODataException(Strings.ODataConventionalUriBuilder_NullKeyValue(keyPropertyName, entityTypeName));
			}
			return keyPropertyValue;
		}

		/// <summary>
		/// Appends the key expression for the given entity to the given <see cref="T:System.Text.StringBuilder" />
		/// </summary>
		/// <param name="builder">The builder to append onto.</param>
		/// <param name="keyProperties">The list of name value pair for key properties.</param>
		/// <param name="entityTypeName">The full name of the entity type we are building the key expression for.</param>
		// Token: 0x06000863 RID: 2147 RVA: 0x0001B63C File Offset: 0x0001983C
		private void AppendKeyExpression(StringBuilder builder, ICollection<KeyValuePair<string, object>> keyProperties, string entityTypeName)
		{
			if (!keyProperties.Any<KeyValuePair<string, object>>())
			{
				throw new ODataException(Strings.ODataConventionalUriBuilder_EntityTypeWithNoKeyProperties(entityTypeName));
			}
			this.keySerializer.AppendKeyExpression<KeyValuePair<string, object>>(builder, keyProperties, (KeyValuePair<string, object> p) => p.Key, (KeyValuePair<string, object> p) => ODataConventionalUriBuilder.ValidateKeyValue(p.Key, p.Value, entityTypeName));
		}

		/// <summary>The base URI of the service. This will be used as the base URI for all entity containers.</summary>
		// Token: 0x0400032E RID: 814
		private readonly Uri serviceBaseUri;

		/// <summary>The specific url-convention to use.</summary>
		// Token: 0x0400032F RID: 815
		private readonly UrlConvention urlConvention;

		/// <summary>The specific key-serializer to use based on the convention.</summary>
		// Token: 0x04000330 RID: 816
		private readonly KeySerializer keySerializer;
	}
}
