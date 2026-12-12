using System;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Helper methods used by the OData writer to write ATOM metadata.
	/// </summary>
	// Token: 0x02000284 RID: 644
	internal static class ODataAtomWriterMetadataUtils
	{
		/// <summary>
		/// Creates a new <see cref="T:Microsoft.Data.OData.Atom.AtomLinkMetadata" /> instance by merging the given
		/// <paramref name="metadata" /> (if any) with the specified <paramref name="href" />,
		/// <paramref name="relation" /> and (optional) <paramref name="title" />.
		/// </summary>
		/// <param name="metadata">The metadata to merge with the <paramref name="href" />, <paramref name="relation" /> and (optional) <paramref name="title" />.</param>
		/// <param name="relation">The relation to use in the merged metadata.</param>
		/// <param name="href">The href to use in the merged metadata.</param>
		/// <param name="title">The (optional) title to use in the merged metadata.</param>
		/// <param name="mediaType">The (optional) media type to use in the merged metadata.</param>
		/// <returns>A new <see cref="T:Microsoft.Data.OData.Atom.AtomLinkMetadata" /> instance created by merging all the arguments.</returns>
		/// <remarks>
		/// If the <paramref name="metadata" /> already holds values for <paramref name="href" />,
		/// <paramref name="relation" />, <paramref name="title" />, or <paramref name="mediaType" /> this method validates that they
		/// are the same as the ones specified in the method arguments.
		/// </remarks>
		// Token: 0x06001569 RID: 5481 RVA: 0x0004E920 File Offset: 0x0004CB20
		internal static AtomLinkMetadata MergeLinkMetadata(AtomLinkMetadata metadata, string relation, Uri href, string title, string mediaType)
		{
			AtomLinkMetadata atomLinkMetadata = new AtomLinkMetadata(metadata);
			string relation2 = atomLinkMetadata.Relation;
			if (relation2 != null)
			{
				if (string.CompareOrdinal(relation, relation2) != 0)
				{
					throw new ODataException(Strings.ODataAtomWriterMetadataUtils_LinkRelationsMustMatch(relation, relation2));
				}
			}
			else
			{
				atomLinkMetadata.Relation = relation;
			}
			if (href != null)
			{
				Uri href2 = atomLinkMetadata.Href;
				if (href2 != null)
				{
					if (!href.Equals(href2))
					{
						throw new ODataException(Strings.ODataAtomWriterMetadataUtils_LinkHrefsMustMatch(href, href2));
					}
				}
				else
				{
					atomLinkMetadata.Href = href;
				}
			}
			if (title != null)
			{
				string title2 = atomLinkMetadata.Title;
				if (title2 != null)
				{
					if (string.CompareOrdinal(title, title2) != 0)
					{
						throw new ODataException(Strings.ODataAtomWriterMetadataUtils_LinkTitlesMustMatch(title, title2));
					}
				}
				else
				{
					atomLinkMetadata.Title = title;
				}
			}
			if (mediaType != null)
			{
				string mediaType2 = atomLinkMetadata.MediaType;
				if (mediaType2 != null)
				{
					if (!HttpUtils.CompareMediaTypeNames(mediaType, mediaType2))
					{
						throw new ODataException(Strings.ODataAtomWriterMetadataUtils_LinkMediaTypesMustMatch(mediaType, mediaType2));
					}
				}
				else
				{
					atomLinkMetadata.MediaType = mediaType;
				}
			}
			return atomLinkMetadata;
		}

		/// <summary>
		/// Creates a new <see cref="T:Microsoft.Data.OData.Atom.AtomCategoryMetadata" /> instance by merging the given
		/// <paramref name="categoryMetadata" /> (if any) with the specified <paramref name="term" /> and <paramref name="scheme" />.
		/// </summary>
		/// <param name="categoryMetadata">The metadata to merge with the <paramref name="term" /> and <paramref name="scheme" />.</param>
		/// <param name="term">The term to use in the merged metadata.</param>
		/// <param name="scheme">The scheme to use in the merged metadata.</param>
		/// <returns>A new <see cref="T:Microsoft.Data.OData.Atom.AtomCategoryMetadata" /> instance created by merging all the arguments.</returns>
		/// <remarks>
		/// If the <paramref name="categoryMetadata" /> already holds values for <paramref name="term" /> or <paramref name="scheme" />
		/// this method validates that they are the same as the ones specified in the method arguments.
		/// </remarks>
		// Token: 0x0600156A RID: 5482 RVA: 0x0004E9F0 File Offset: 0x0004CBF0
		internal static AtomCategoryMetadata MergeCategoryMetadata(AtomCategoryMetadata categoryMetadata, string term, string scheme)
		{
			AtomCategoryMetadata atomCategoryMetadata = new AtomCategoryMetadata(categoryMetadata);
			string term2 = atomCategoryMetadata.Term;
			if (term2 != null)
			{
				if (string.CompareOrdinal(term, term2) != 0)
				{
					throw new ODataException(Strings.ODataAtomWriterMetadataUtils_CategoryTermsMustMatch(term, term2));
				}
			}
			else
			{
				atomCategoryMetadata.Term = term;
			}
			string scheme2 = atomCategoryMetadata.Scheme;
			if (scheme2 != null)
			{
				if (string.CompareOrdinal(scheme, scheme2) != 0)
				{
					throw new ODataException(Strings.ODataAtomWriterMetadataUtils_CategorySchemesMustMatch(scheme, scheme2));
				}
			}
			else
			{
				atomCategoryMetadata.Scheme = scheme;
			}
			return atomCategoryMetadata;
		}
	}
}
