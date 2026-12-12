using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// OData Verbose JSON serializer for entity reference links.
	/// </summary>
	// Token: 0x020001C6 RID: 454
	internal sealed class ODataVerboseJsonEntityReferenceLinkSerializer : ODataVerboseJsonSerializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="verboseJsonOutputContext">The output context to write to.</param>
		// Token: 0x06000E09 RID: 3593 RVA: 0x000317CF File Offset: 0x0002F9CF
		internal ODataVerboseJsonEntityReferenceLinkSerializer(ODataVerboseJsonOutputContext verboseJsonOutputContext)
			: base(verboseJsonOutputContext)
		{
		}

		/// <summary>
		/// Writes a single top-level Uri in response to a $links query.
		/// </summary>
		/// <param name="link">The entity reference link to write out.</param>
		// Token: 0x06000E0A RID: 3594 RVA: 0x000317F4 File Offset: 0x0002F9F4
		internal void WriteEntityReferenceLink(ODataEntityReferenceLink link)
		{
			base.WriteTopLevelPayload(delegate
			{
				this.WriteEntityReferenceLinkImplementation(link);
			});
		}

		/// <summary>
		/// Writes a set of links (Uris) in response to a $links query; includes optional count and next-page-link information.
		/// </summary>
		/// <param name="entityReferenceLinks">The set of entity reference links to write out.</param>
		// Token: 0x06000E0B RID: 3595 RVA: 0x00031860 File Offset: 0x0002FA60
		internal void WriteEntityReferenceLinks(ODataEntityReferenceLinks entityReferenceLinks)
		{
			base.WriteTopLevelPayload(delegate
			{
				this.WriteEntityReferenceLinksImplementation(entityReferenceLinks, this.Version >= ODataVersion.V2 && this.WritingResponse);
			});
		}

		/// <summary>
		/// Writes a single Uri in response to a $links query.
		/// </summary>
		/// <param name="entityReferenceLink">The entity reference link to write out.</param>
		// Token: 0x06000E0C RID: 3596 RVA: 0x00031894 File Offset: 0x0002FA94
		private void WriteEntityReferenceLinkImplementation(ODataEntityReferenceLink entityReferenceLink)
		{
			WriterValidationUtils.ValidateEntityReferenceLink(entityReferenceLink);
			base.JsonWriter.StartObjectScope();
			base.JsonWriter.WriteName("uri");
			base.JsonWriter.WriteValue(base.UriToAbsoluteUriString(entityReferenceLink.Url));
			base.JsonWriter.EndObjectScope();
		}

		/// <summary>
		/// Writes a set of links (Uris) in response to a $links query; includes optional count and next-page-link information.
		/// </summary>
		/// <param name="entityReferenceLinks">The set of entity reference links to write out.</param>
		/// <param name="includeResultsWrapper">true if the 'results' wrapper should be included into the payload; otherwise false.</param>
		// Token: 0x06000E0D RID: 3597 RVA: 0x000318E4 File Offset: 0x0002FAE4
		private void WriteEntityReferenceLinksImplementation(ODataEntityReferenceLinks entityReferenceLinks, bool includeResultsWrapper)
		{
			if (includeResultsWrapper)
			{
				base.JsonWriter.StartObjectScope();
			}
			if (entityReferenceLinks.Count != null)
			{
				base.JsonWriter.WriteName("__count");
				base.JsonWriter.WriteValue(entityReferenceLinks.Count.Value);
			}
			if (includeResultsWrapper)
			{
				base.JsonWriter.WriteDataArrayName();
			}
			base.JsonWriter.StartArrayScope();
			IEnumerable<ODataEntityReferenceLink> links = entityReferenceLinks.Links;
			if (links != null)
			{
				foreach (ODataEntityReferenceLink odataEntityReferenceLink in links)
				{
					WriterValidationUtils.ValidateEntityReferenceLinkNotNull(odataEntityReferenceLink);
					this.WriteEntityReferenceLinkImplementation(odataEntityReferenceLink);
				}
			}
			base.JsonWriter.EndArrayScope();
			if (entityReferenceLinks.NextPageLink != null)
			{
				base.JsonWriter.WriteName("__next");
				base.JsonWriter.WriteValue(base.UriToAbsoluteUriString(entityReferenceLinks.NextPageLink));
			}
			if (includeResultsWrapper)
			{
				base.JsonWriter.EndObjectScope();
			}
		}
	}
}
