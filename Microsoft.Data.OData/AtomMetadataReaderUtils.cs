using System;
using Microsoft.Data.OData.Atom;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class with utility methods for reading ATOM metadata.
	/// </summary>
	// Token: 0x02000215 RID: 533
	internal static class AtomMetadataReaderUtils
	{
		/// <summary>
		/// Creates a new instance of ATOM entry metadata.
		/// </summary>
		/// <returns>The newly created ATOM entry metadata.</returns>
		// Token: 0x06001072 RID: 4210 RVA: 0x0003C770 File Offset: 0x0003A970
		internal static AtomEntryMetadata CreateNewAtomEntryMetadata()
		{
			return new AtomEntryMetadata
			{
				Authors = ReadOnlyEnumerable<AtomPersonMetadata>.Empty(),
				Categories = ReadOnlyEnumerable<AtomCategoryMetadata>.Empty(),
				Contributors = ReadOnlyEnumerable<AtomPersonMetadata>.Empty(),
				Links = ReadOnlyEnumerable<AtomLinkMetadata>.Empty()
			};
		}

		/// <summary>
		/// Creates a new instance of ATOM feed metadata.
		/// </summary>
		/// <returns>The newly created ATOM feed metadata.</returns>
		// Token: 0x06001073 RID: 4211 RVA: 0x0003C7B0 File Offset: 0x0003A9B0
		internal static AtomFeedMetadata CreateNewAtomFeedMetadata()
		{
			return new AtomFeedMetadata
			{
				Authors = ReadOnlyEnumerable<AtomPersonMetadata>.Empty(),
				Categories = ReadOnlyEnumerable<AtomCategoryMetadata>.Empty(),
				Contributors = ReadOnlyEnumerable<AtomPersonMetadata>.Empty(),
				Links = ReadOnlyEnumerable<AtomLinkMetadata>.Empty()
			};
		}

		/// <summary>
		/// Adds a new author to entry metadata.
		/// </summary>
		/// <param name="entryMetadata">The entry metadata to add the author to.</param>
		/// <param name="authorMetadata">The author metadata to add.</param>
		// Token: 0x06001074 RID: 4212 RVA: 0x0003C7F0 File Offset: 0x0003A9F0
		internal static void AddAuthor(this AtomEntryMetadata entryMetadata, AtomPersonMetadata authorMetadata)
		{
			entryMetadata.Authors = entryMetadata.Authors.ConcatToReadOnlyEnumerable("Authors", authorMetadata);
		}

		/// <summary>
		/// Adds a new contributor to entry metadata.
		/// </summary>
		/// <param name="entryMetadata">The entry metadata to add the contributor to.</param>
		/// <param name="contributorMetadata">The contributor metadata to add.</param>
		// Token: 0x06001075 RID: 4213 RVA: 0x0003C809 File Offset: 0x0003AA09
		internal static void AddContributor(this AtomEntryMetadata entryMetadata, AtomPersonMetadata contributorMetadata)
		{
			entryMetadata.Contributors = entryMetadata.Contributors.ConcatToReadOnlyEnumerable("Contributors", contributorMetadata);
		}

		/// <summary>
		/// Adds a new link to entry metadata.
		/// </summary>
		/// <param name="entryMetadata">The entry metadata to add the link to.</param>
		/// <param name="linkMetadata">The link metadata to add.</param>
		// Token: 0x06001076 RID: 4214 RVA: 0x0003C822 File Offset: 0x0003AA22
		internal static void AddLink(this AtomEntryMetadata entryMetadata, AtomLinkMetadata linkMetadata)
		{
			entryMetadata.Links = entryMetadata.Links.ConcatToReadOnlyEnumerable("Links", linkMetadata);
		}

		/// <summary>
		/// Adds a new link to feed metadata.
		/// </summary>
		/// <param name="feedMetadata">The feed metadata to add the link to.</param>
		/// <param name="linkMetadata">The link metadata to add.</param>
		// Token: 0x06001077 RID: 4215 RVA: 0x0003C83B File Offset: 0x0003AA3B
		internal static void AddLink(this AtomFeedMetadata feedMetadata, AtomLinkMetadata linkMetadata)
		{
			feedMetadata.Links = feedMetadata.Links.ConcatToReadOnlyEnumerable("Links", linkMetadata);
		}

		/// <summary>
		/// Adds a new category to entry metadata.
		/// </summary>
		/// <param name="entryMetadata">The entry metadata to add the category to.</param>
		/// <param name="categoryMetadata">The category metadata to add.</param>
		// Token: 0x06001078 RID: 4216 RVA: 0x0003C854 File Offset: 0x0003AA54
		internal static void AddCategory(this AtomEntryMetadata entryMetadata, AtomCategoryMetadata categoryMetadata)
		{
			entryMetadata.Categories = entryMetadata.Categories.ConcatToReadOnlyEnumerable("Categories", categoryMetadata);
		}

		/// <summary>
		/// Adds a new category to feed metadata.
		/// </summary>
		/// <param name="feedMetadata">The feed metadata to add the category to.</param>
		/// <param name="categoryMetadata">The category metadata to add.</param>
		// Token: 0x06001079 RID: 4217 RVA: 0x0003C86D File Offset: 0x0003AA6D
		internal static void AddCategory(this AtomFeedMetadata feedMetadata, AtomCategoryMetadata categoryMetadata)
		{
			feedMetadata.Categories = feedMetadata.Categories.ConcatToReadOnlyEnumerable("Categories", categoryMetadata);
		}

		/// <summary>
		/// Adds a new author to feed metadata.
		/// </summary>
		/// <param name="feedMetadata">The feed metadata to add the author to.</param>
		/// <param name="authorMetadata">The author metadata to add.</param>
		// Token: 0x0600107A RID: 4218 RVA: 0x0003C886 File Offset: 0x0003AA86
		internal static void AddAuthor(this AtomFeedMetadata feedMetadata, AtomPersonMetadata authorMetadata)
		{
			feedMetadata.Authors = feedMetadata.Authors.ConcatToReadOnlyEnumerable("Authors", authorMetadata);
		}

		/// <summary>
		/// Adds a new contributor to feed metadata.
		/// </summary>
		/// <param name="feedMetadata">The feed metadata to add the contributor to.</param>
		/// <param name="contributorMetadata">The author metadata to add.</param>
		// Token: 0x0600107B RID: 4219 RVA: 0x0003C89F File Offset: 0x0003AA9F
		internal static void AddContributor(this AtomFeedMetadata feedMetadata, AtomPersonMetadata contributorMetadata)
		{
			feedMetadata.Contributors = feedMetadata.Contributors.ConcatToReadOnlyEnumerable("Contributors", contributorMetadata);
		}
	}
}
