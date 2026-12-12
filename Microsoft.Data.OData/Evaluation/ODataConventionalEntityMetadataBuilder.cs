using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.JsonLight;

namespace Microsoft.Data.OData.Evaluation
{
	/// <summary>
	/// Implementation of OData entity metadata builder based on OData protocol conventions.
	/// </summary>
	// Token: 0x02000138 RID: 312
	internal sealed class ODataConventionalEntityMetadataBuilder : ODataEntityMetadataBuilder
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="entryMetadataContext">The context to answer basic metadata questions about the entry.</param>
		/// <param name="metadataContext">The metadata context.</param>
		/// <param name="uriBuilder">The uri builder to use.</param>
		// Token: 0x06000834 RID: 2100 RVA: 0x0001AD3C File Offset: 0x00018F3C
		internal ODataConventionalEntityMetadataBuilder(IODataEntryMetadataContext entryMetadataContext, IODataMetadataContext metadataContext, ODataUriBuilder uriBuilder)
		{
			this.entryMetadataContext = entryMetadataContext;
			this.uriBuilder = uriBuilder;
			this.metadataContext = metadataContext;
			this.processedNavigationLinks = new HashSet<string>(StringComparer.Ordinal);
		}

		/// <summary>
		/// Lazy evaluated computed entity Id. This is always a computed value and never comes from the entry.
		/// </summary>
		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000835 RID: 2101 RVA: 0x0001AD69 File Offset: 0x00018F69
		private string ComputedId
		{
			get
			{
				this.ComputeAndCacheId();
				return this.computedId;
			}
		}

		/// <summary>
		/// Lazy evaluated computed entity instance uri. This is always a computed value and never comes from the entry.
		/// </summary>
		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000836 RID: 2102 RVA: 0x0001AD77 File Offset: 0x00018F77
		private Uri ComputedEntityInstanceUri
		{
			get
			{
				this.ComputeAndCacheId();
				return this.computedEntityInstanceUri;
			}
		}

		/// <summary>
		/// The missig operation generator for the current entry.
		/// </summary>
		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000837 RID: 2103 RVA: 0x0001AD88 File Offset: 0x00018F88
		private ODataMissingOperationGenerator MissingOperationGenerator
		{
			get
			{
				ODataMissingOperationGenerator odataMissingOperationGenerator;
				if ((odataMissingOperationGenerator = this.missingOperationGenerator) == null)
				{
					odataMissingOperationGenerator = (this.missingOperationGenerator = new ODataMissingOperationGenerator(this.entryMetadataContext, this.metadataContext));
				}
				return odataMissingOperationGenerator;
			}
		}

		/// <summary>
		/// Gets the edit link of the entity.
		/// </summary>
		/// <returns>
		/// The absolute URI of the edit link for the entity.
		/// Or null if it is not possible to determine the edit link.
		/// </returns>
		// Token: 0x06000838 RID: 2104 RVA: 0x0001ADBC File Offset: 0x00018FBC
		internal override Uri GetEditLink()
		{
			Uri nonComputedEditLink;
			if (!this.entryMetadataContext.Entry.HasNonComputedEditLink)
			{
				if ((nonComputedEditLink = this.computedEditLink) == null)
				{
					return this.computedEditLink = this.ComputeEditLink();
				}
			}
			else
			{
				nonComputedEditLink = this.entryMetadataContext.Entry.NonComputedEditLink;
			}
			return nonComputedEditLink;
		}

		/// <summary>
		/// Gets the read link of the entity.
		/// </summary>
		/// <returns>
		/// The absolute URI of the read link for the entity.
		/// Or null if it is not possible to determine the read link.
		/// </returns>
		// Token: 0x06000839 RID: 2105 RVA: 0x0001AE08 File Offset: 0x00019008
		internal override Uri GetReadLink()
		{
			Uri nonComputedReadLink;
			if (!this.entryMetadataContext.Entry.HasNonComputedReadLink)
			{
				if ((nonComputedReadLink = this.computedReadLink) == null)
				{
					return this.computedReadLink = this.GetEditLink();
				}
			}
			else
			{
				nonComputedReadLink = this.entryMetadataContext.Entry.NonComputedReadLink;
			}
			return nonComputedReadLink;
		}

		/// <summary>
		/// Gets the ID of the entity.
		/// </summary>
		/// <returns>
		/// The ID for the entity.
		/// Or null if it is not possible to determine the ID.
		/// </returns>
		// Token: 0x0600083A RID: 2106 RVA: 0x0001AE54 File Offset: 0x00019054
		internal override string GetId()
		{
			if (this.entryMetadataContext.Entry.HasNonComputedId)
			{
				return this.entryMetadataContext.Entry.NonComputedId;
			}
			if (this.entryMetadataContext.Entry.HasNonComputedReadLink)
			{
				return UriUtilsCommon.UriToString(this.entryMetadataContext.Entry.NonComputedReadLink);
			}
			if (this.entryMetadataContext.Entry.NonComputedEditLink != null)
			{
				return UriUtilsCommon.UriToString(this.entryMetadataContext.Entry.NonComputedEditLink);
			}
			return this.ComputedId;
		}

		/// <summary>
		/// Gets the ETag of the entity.
		/// </summary>
		/// <returns>
		/// The ETag for the entity.
		/// Or null if it is not possible to determine the ETag.
		/// </returns>
		// Token: 0x0600083B RID: 2107 RVA: 0x0001AEE0 File Offset: 0x000190E0
		internal override string GetETag()
		{
			if (this.entryMetadataContext.Entry.HasNonComputedETag)
			{
				return this.entryMetadataContext.Entry.NonComputedETag;
			}
			if (!this.etagComputed)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (KeyValuePair<string, object> keyValuePair in this.entryMetadataContext.ETagProperties)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(',');
					}
					else
					{
						stringBuilder.Append("W/\"");
					}
					string text;
					if (keyValuePair.Value == null)
					{
						text = "null";
					}
					else
					{
						text = LiteralFormatter.ForConstants.Format(keyValuePair.Value);
					}
					stringBuilder.Append(text);
				}
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append('"');
					this.computedETag = stringBuilder.ToString();
				}
				this.etagComputed = true;
			}
			return this.computedETag;
		}

		/// <summary>
		/// Gets the default media resource of the entity.
		/// </summary>
		/// <returns>
		/// The the default media resource of the entity.
		/// Or null if the entity is not an MLE.
		/// </returns>
		// Token: 0x0600083C RID: 2108 RVA: 0x0001AFD8 File Offset: 0x000191D8
		internal override ODataStreamReferenceValue GetMediaResource()
		{
			if (this.entryMetadataContext.Entry.NonComputedMediaResource != null)
			{
				return this.entryMetadataContext.Entry.NonComputedMediaResource;
			}
			if (this.computedMediaResource == null && this.entryMetadataContext.TypeContext.IsMediaLinkEntry)
			{
				this.computedMediaResource = new ODataStreamReferenceValue();
				this.computedMediaResource.SetMetadataBuilder(this, null);
			}
			return this.computedMediaResource;
		}

		/// <summary>
		/// Gets the entity properties.
		/// </summary>
		/// <param name="nonComputedProperties">Non-computed properties from the entity.</param>
		/// <returns>The the computed and non-computed entity properties.</returns>
		// Token: 0x0600083D RID: 2109 RVA: 0x0001B040 File Offset: 0x00019240
		internal override IEnumerable<ODataProperty> GetProperties(IEnumerable<ODataProperty> nonComputedProperties)
		{
			return ODataUtilsInternal.ConcatEnumerables<ODataProperty>(nonComputedProperties, this.GetComputedStreamProperties(nonComputedProperties));
		}

		/// <summary>
		/// Gets the list of computed and non-computed actions for the entity.
		/// </summary>
		/// <returns>The list of computed and non-computed actions for the entity.</returns>
		// Token: 0x0600083E RID: 2110 RVA: 0x0001B04F File Offset: 0x0001924F
		internal override IEnumerable<ODataAction> GetActions()
		{
			return ODataUtilsInternal.ConcatEnumerables<ODataAction>(this.entryMetadataContext.Entry.NonComputedActions, this.MissingOperationGenerator.GetComputedActions());
		}

		/// <summary>
		/// Gets the list of computed and non-computed functions for the entity.
		/// </summary>
		/// <returns>The list of computed and non-computed functions for the entity.</returns>
		// Token: 0x0600083F RID: 2111 RVA: 0x0001B071 File Offset: 0x00019271
		internal override IEnumerable<ODataFunction> GetFunctions()
		{
			return ODataUtilsInternal.ConcatEnumerables<ODataFunction>(this.entryMetadataContext.Entry.NonComputedFunctions, this.MissingOperationGenerator.GetComputedFunctions());
		}

		/// <summary>
		/// Marks the given navigation link as processed.
		/// </summary>
		/// <param name="navigationPropertyName">The navigation link we've already processed.</param>
		// Token: 0x06000840 RID: 2112 RVA: 0x0001B093 File Offset: 0x00019293
		internal override void MarkNavigationLinkProcessed(string navigationPropertyName)
		{
			this.processedNavigationLinks.Add(navigationPropertyName);
		}

		/// <summary>
		/// Returns the next unprocessed navigation link or null if there's no more navigation links to process.
		/// </summary>
		/// <returns>Returns the next unprocessed navigation link or null if there's no more navigation links to process.</returns>
		// Token: 0x06000841 RID: 2113 RVA: 0x0001B0B8 File Offset: 0x000192B8
		internal override ODataJsonLightReaderNavigationLinkInfo GetNextUnprocessedNavigationLink()
		{
			if (this.unprocessedNavigationLinks == null)
			{
				this.unprocessedNavigationLinks = this.entryMetadataContext.SelectedNavigationProperties.Where<IEdmNavigationProperty>((IEdmNavigationProperty p) => !this.processedNavigationLinks.Contains(p.Name)).Select<IEdmNavigationProperty, ODataJsonLightReaderNavigationLinkInfo>(new Func<IEdmNavigationProperty, ODataJsonLightReaderNavigationLinkInfo>(ODataJsonLightReaderNavigationLinkInfo.CreateProjectedNavigationLinkInfo)).GetEnumerator();
			}
			if (this.unprocessedNavigationLinks.MoveNext())
			{
				return this.unprocessedNavigationLinks.Current;
			}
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
		// Token: 0x06000842 RID: 2114 RVA: 0x0001B126 File Offset: 0x00019326
		internal override Uri GetStreamEditLink(string streamPropertyName)
		{
			ExceptionUtils.CheckArgumentStringNotEmpty(streamPropertyName, "streamPropertyName");
			return this.uriBuilder.BuildStreamEditLinkUri(this.GetEditLink(), streamPropertyName);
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
		// Token: 0x06000843 RID: 2115 RVA: 0x0001B145 File Offset: 0x00019345
		internal override Uri GetStreamReadLink(string streamPropertyName)
		{
			ExceptionUtils.CheckArgumentStringNotEmpty(streamPropertyName, "streamPropertyName");
			return this.uriBuilder.BuildStreamReadLinkUri(this.GetReadLink(), streamPropertyName);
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
		// Token: 0x06000844 RID: 2116 RVA: 0x0001B164 File Offset: 0x00019364
		internal override Uri GetNavigationLinkUri(string navigationPropertyName, Uri navigationLinkUrl, bool hasNavigationLinkUrl)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(navigationPropertyName, "navigationPropertyName");
			if (!hasNavigationLinkUrl)
			{
				return this.uriBuilder.BuildNavigationLinkUri(this.GetEditLink(), navigationPropertyName);
			}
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
		// Token: 0x06000845 RID: 2117 RVA: 0x0001B188 File Offset: 0x00019388
		internal override Uri GetAssociationLinkUri(string navigationPropertyName, Uri associationLinkUrl, bool hasAssociationLinkUrl)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(navigationPropertyName, "navigationPropertyName");
			if (!hasAssociationLinkUrl)
			{
				return this.uriBuilder.BuildAssociationLinkUri(this.GetEditLink(), navigationPropertyName);
			}
			return associationLinkUrl;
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
		// Token: 0x06000846 RID: 2118 RVA: 0x0001B1AC File Offset: 0x000193AC
		internal override Uri GetOperationTargetUri(string operationName, string bindingParameterTypeName)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(operationName, "operationName");
			Uri editLink;
			if (string.IsNullOrEmpty(bindingParameterTypeName) || this.entryMetadataContext.Entry.NonComputedEditLink != null)
			{
				editLink = this.GetEditLink();
			}
			else
			{
				editLink = this.ComputedEntityInstanceUri;
			}
			return this.uriBuilder.BuildOperationTargetUri(editLink, operationName, bindingParameterTypeName);
		}

		/// <summary>
		/// Get the operation title for the specified <paramref name="operationName" />.
		/// </summary>
		/// <param name="operationName">The fully qualified name of the operation for which to get the target URI.</param>
		/// <returns>
		/// The title for the operation.
		/// null if it is not possible to determine the title for the specified operation.
		/// </returns>
		// Token: 0x06000847 RID: 2119 RVA: 0x0001B202 File Offset: 0x00019402
		internal override string GetOperationTitle(string operationName)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(operationName, "operationName");
			return operationName;
		}

		/// <summary>
		/// Computes the edit link.
		/// </summary>
		/// <returns>Uri that was computed based on the computed Id and possible type segment.</returns>
		// Token: 0x06000848 RID: 2120 RVA: 0x0001B210 File Offset: 0x00019410
		private Uri ComputeEditLink()
		{
			Uri uri = this.ComputedEntityInstanceUri;
			if (this.entryMetadataContext.ActualEntityTypeName != this.entryMetadataContext.TypeContext.EntitySetElementTypeName)
			{
				uri = this.uriBuilder.AppendTypeSegment(uri, this.entryMetadataContext.ActualEntityTypeName);
			}
			return uri;
		}

		/// <summary>
		/// Computes and sets the field for the computed Id.
		/// </summary>
		// Token: 0x06000849 RID: 2121 RVA: 0x0001B260 File Offset: 0x00019460
		private void ComputeAndCacheId()
		{
			if (this.computedEntityInstanceUri == null)
			{
				Uri uri = this.uriBuilder.BuildBaseUri();
				uri = this.uriBuilder.BuildEntitySetUri(uri, this.entryMetadataContext.TypeContext.EntitySetName);
				uri = this.uriBuilder.BuildEntityInstanceUri(uri, this.entryMetadataContext.KeyProperties, this.entryMetadataContext.ActualEntityTypeName);
				this.computedEntityInstanceUri = uri;
				this.computedId = UriUtilsCommon.UriToString(uri);
			}
		}

		/// <summary>
		/// Computes all projected or missing stream properties.
		/// </summary>
		/// <param name="nonComputedProperties">Non-computed properties from the entity.</param>
		/// <returns>The the computed stream properties for the entry.</returns>
		// Token: 0x0600084A RID: 2122 RVA: 0x0001B2DC File Offset: 0x000194DC
		private IEnumerable<ODataProperty> GetComputedStreamProperties(IEnumerable<ODataProperty> nonComputedProperties)
		{
			if (this.computedStreamProperties == null)
			{
				IDictionary<string, IEdmStructuralProperty> selectedStreamProperties = this.entryMetadataContext.SelectedStreamProperties;
				if (nonComputedProperties != null)
				{
					foreach (ODataProperty odataProperty in nonComputedProperties)
					{
						selectedStreamProperties.Remove(odataProperty.Name);
					}
				}
				this.computedStreamProperties = new List<ODataProperty>();
				if (selectedStreamProperties.Count > 0)
				{
					foreach (string text in selectedStreamProperties.Keys)
					{
						ODataStreamReferenceValue odataStreamReferenceValue = new ODataStreamReferenceValue();
						odataStreamReferenceValue.SetMetadataBuilder(this, text);
						this.computedStreamProperties.Add(new ODataProperty
						{
							Name = text,
							Value = odataStreamReferenceValue
						});
					}
				}
			}
			return this.computedStreamProperties;
		}

		/// <summary>The URI builder to use.</summary>
		// Token: 0x04000320 RID: 800
		private readonly ODataUriBuilder uriBuilder;

		/// <summary>The context to answer basic metadata questions about the entry.</summary>
		// Token: 0x04000321 RID: 801
		private readonly IODataEntryMetadataContext entryMetadataContext;

		/// <summary>The metadata context.</summary>
		// Token: 0x04000322 RID: 802
		private readonly IODataMetadataContext metadataContext;

		/// <summary>The list of navigation links that have been processed.</summary>
		// Token: 0x04000323 RID: 803
		private readonly HashSet<string> processedNavigationLinks;

		/// <summary>The edit link.</summary>
		/// <remarks>This is lazily evaluated. It may be retrieved from the entry or computed.</remarks>
		// Token: 0x04000324 RID: 804
		private Uri computedEditLink;

		/// <summary>The read link.</summary>
		/// <remarks>This is lazily evaluated. It may be retrieved from the entry or computed.</remarks>
		// Token: 0x04000325 RID: 805
		private Uri computedReadLink;

		/// <summary>The computed ETag.</summary>
		// Token: 0x04000326 RID: 806
		private string computedETag;

		/// <summary>true if the etag value has been computed, false otherwise.</summary>
		// Token: 0x04000327 RID: 807
		private bool etagComputed;

		/// <summary>The computed ID of this entity instance.</summary>
		/// <remarks>
		/// This is always built from the key properties, and never comes from the entry.
		/// </remarks>
		// Token: 0x04000328 RID: 808
		private string computedId;

		/// <summary>A computed uri that is equivalent to the ID or the edit-link without a type segment.</summary>
		// Token: 0x04000329 RID: 809
		private Uri computedEntityInstanceUri;

		/// <summary>The computed MediaResource for MLEs.</summary>
		// Token: 0x0400032A RID: 810
		private ODataStreamReferenceValue computedMediaResource;

		/// <summary>The list of computed stream properties.</summary>
		// Token: 0x0400032B RID: 811
		private List<ODataProperty> computedStreamProperties;

		/// <summary>The enumerator for unprocessed navigation links.</summary>
		// Token: 0x0400032C RID: 812
		private IEnumerator<ODataJsonLightReaderNavigationLinkInfo> unprocessedNavigationLinks;

		/// <summary>The missing operation generator for the current entry.</summary>
		// Token: 0x0400032D RID: 813
		private ODataMissingOperationGenerator missingOperationGenerator;
	}
}
