using System;
using System.Collections.Generic;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// OData JsonLight serializer for entity reference links.
	/// </summary>
	// Token: 0x0200018C RID: 396
	internal sealed class ODataJsonLightEntityReferenceLinkSerializer : ODataJsonLightSerializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="jsonLightOutputContext">The output context to write to.</param>
		// Token: 0x06000B3D RID: 2877 RVA: 0x000258FD File Offset: 0x00023AFD
		internal ODataJsonLightEntityReferenceLinkSerializer(ODataJsonLightOutputContext jsonLightOutputContext)
			: base(jsonLightOutputContext)
		{
			this.metadataUriBuilder = jsonLightOutputContext.CreateMetadataUriBuilder();
		}

		/// <summary>
		/// Writes a single top-level Uri in response to a $links query.
		/// </summary>
		/// <param name="link">The entity reference link to write out.</param>
		/// <param name="entitySet">The entity set of the navigation property</param>
		/// <param name="navigationProperty">The navigation property for which the entity reference link is being written, or null if none is available.</param>
		// Token: 0x06000B3E RID: 2878 RVA: 0x0002593C File Offset: 0x00023B3C
		internal void WriteEntityReferenceLink(ODataEntityReferenceLink link, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty)
		{
			base.WriteTopLevelPayload(delegate
			{
				this.WriteEntityReferenceLinkImplementation(link, entitySet, navigationProperty, true);
			});
		}

		/// <summary>
		/// Writes a set of links (Uris) in response to a $links query; includes optional count and next-page-link information.
		/// </summary>
		/// <param name="entityReferenceLinks">The set of entity reference links to write out.</param>
		/// <param name="entitySet">The entity set of the navigation property</param>
		/// <param name="navigationProperty">The navigation property for which the entity reference links are being written, or null if none is available.</param>
		// Token: 0x06000B3F RID: 2879 RVA: 0x000259A4 File Offset: 0x00023BA4
		internal void WriteEntityReferenceLinks(ODataEntityReferenceLinks entityReferenceLinks, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty)
		{
			base.WriteTopLevelPayload(delegate
			{
				this.WriteEntityReferenceLinksImplementation(entityReferenceLinks, entitySet, navigationProperty);
			});
		}

		/// <summary>
		/// Writes a single Uri in response to a $links query.
		/// </summary>
		/// <param name="entityReferenceLink">The entity reference link to write out.</param>
		/// <param name="entitySet">The entity set of the navigation property</param>
		/// <param name="navigationProperty">The navigation property for which the entity reference link is being written, or null if none is available.</param>
		/// <param name="isTopLevel">true if the entity reference link being written is at the top level of the payload.</param>
		// Token: 0x06000B40 RID: 2880 RVA: 0x000259E8 File Offset: 0x00023BE8
		private void WriteEntityReferenceLinkImplementation(ODataEntityReferenceLink entityReferenceLink, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty, bool isTopLevel)
		{
			WriterValidationUtils.ValidateEntityReferenceLink(entityReferenceLink);
			base.JsonWriter.StartObjectScope();
			Uri uri;
			if (isTopLevel && this.metadataUriBuilder.TryBuildEntityReferenceLinkMetadataUri(entityReferenceLink.SerializationInfo, entitySet, navigationProperty, out uri))
			{
				base.WriteMetadataUriProperty(uri);
			}
			base.JsonWriter.WriteName("url");
			base.JsonWriter.WriteValue(base.UriToString(entityReferenceLink.Url));
			base.JsonWriter.EndObjectScope();
		}

		/// <summary>
		/// Writes a set of links (Uris) in response to a $links query; includes optional count and next-page-link information.
		/// </summary>
		/// <param name="entityReferenceLinks">The set of entity reference links to write out.</param>
		/// <param name="entitySet">The entity set of the navigation property</param>
		/// <param name="navigationProperty">The navigation property for which the entity reference links are being written, or null if none is available.</param>
		// Token: 0x06000B41 RID: 2881 RVA: 0x00025A5C File Offset: 0x00023C5C
		private void WriteEntityReferenceLinksImplementation(ODataEntityReferenceLinks entityReferenceLinks, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty)
		{
			bool flag = false;
			bool flag2 = false;
			base.JsonWriter.StartObjectScope();
			Uri uri;
			if (this.metadataUriBuilder.TryBuildEntityReferenceLinksMetadataUri(entityReferenceLinks.SerializationInfo, entitySet, navigationProperty, out uri))
			{
				base.WriteMetadataUriProperty(uri);
			}
			if (entityReferenceLinks.Count != null)
			{
				flag2 = true;
				this.WriteCountAnnotation(entityReferenceLinks.Count.Value);
			}
			if (entityReferenceLinks.NextPageLink != null)
			{
				flag = true;
				this.WriteNextLinkAnnotation(entityReferenceLinks.NextPageLink);
			}
			base.JsonWriter.WriteValuePropertyName();
			base.JsonWriter.StartArrayScope();
			IEnumerable<ODataEntityReferenceLink> links = entityReferenceLinks.Links;
			if (links != null)
			{
				foreach (ODataEntityReferenceLink odataEntityReferenceLink in links)
				{
					WriterValidationUtils.ValidateEntityReferenceLinkNotNull(odataEntityReferenceLink);
					this.WriteEntityReferenceLinkImplementation(odataEntityReferenceLink, entitySet, null, false);
				}
			}
			base.JsonWriter.EndArrayScope();
			if (!flag2 && entityReferenceLinks.Count != null)
			{
				this.WriteCountAnnotation(entityReferenceLinks.Count.Value);
			}
			if (!flag && entityReferenceLinks.NextPageLink != null)
			{
				this.WriteNextLinkAnnotation(entityReferenceLinks.NextPageLink);
			}
			base.JsonWriter.EndObjectScope();
		}

		/// <summary>
		/// Writes the next link property, which consists of the property name and value.
		/// </summary>
		/// <param name="nextPageLink">The non-null value of the next link to write.</param>
		// Token: 0x06000B42 RID: 2882 RVA: 0x00025BA4 File Offset: 0x00023DA4
		private void WriteNextLinkAnnotation(Uri nextPageLink)
		{
			base.JsonWriter.WriteName("odata.nextLink");
			base.JsonWriter.WriteValue(base.UriToString(nextPageLink));
		}

		/// <summary>
		/// Writes the odata.count property, which consists of the property name and value.
		/// </summary>
		/// <param name="countValue">The value of the count property to write.</param>
		// Token: 0x06000B43 RID: 2883 RVA: 0x00025BC8 File Offset: 0x00023DC8
		private void WriteCountAnnotation(long countValue)
		{
			base.JsonWriter.WriteName("odata.count");
			base.JsonWriter.WriteValue(countValue);
		}

		/// <summary>The metadata uri builder to use.</summary>
		// Token: 0x04000418 RID: 1048
		private readonly ODataJsonLightMetadataUriBuilder metadataUriBuilder;
	}
}
