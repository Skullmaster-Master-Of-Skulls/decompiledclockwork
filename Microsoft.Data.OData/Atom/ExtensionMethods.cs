using System;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Atom specific extension methods.
	/// </summary>
	// Token: 0x02000286 RID: 646
	public static class ExtensionMethods
	{
		/// <summary>Determines an extension method to get the <see cref="T:Microsoft.Data.OData.Atom.AtomEntryMetadata" /> for an annotatable entry.</summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.Atom.AtomEntryMetadata" /> instance or null if no annotation of that type exists.</returns>
		/// <param name="entry">The entry instance to get the annotation from.</param>
		// Token: 0x0600157B RID: 5499 RVA: 0x0004EB28 File Offset: 0x0004CD28
		public static AtomEntryMetadata Atom(this ODataEntry entry)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataEntry>(entry, "entry");
			AtomEntryMetadata atomEntryMetadata = entry.GetAnnotation<AtomEntryMetadata>();
			if (atomEntryMetadata == null)
			{
				atomEntryMetadata = new AtomEntryMetadata();
				entry.SetAnnotation<AtomEntryMetadata>(atomEntryMetadata);
			}
			return atomEntryMetadata;
		}

		/// <summary>Determines an extension method to get the <see cref="T:Microsoft.Data.OData.Atom.AtomFeedMetadata" /> for an annotatable feed.</summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.Atom.AtomFeedMetadata" /> instance or null if no annotation of that type exists.</returns>
		/// <param name="feed">The feed instance to get the annotation from.</param>
		// Token: 0x0600157C RID: 5500 RVA: 0x0004EB58 File Offset: 0x0004CD58
		public static AtomFeedMetadata Atom(this ODataFeed feed)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataFeed>(feed, "feed");
			AtomFeedMetadata atomFeedMetadata = feed.GetAnnotation<AtomFeedMetadata>();
			if (atomFeedMetadata == null)
			{
				atomFeedMetadata = new AtomFeedMetadata();
				feed.SetAnnotation<AtomFeedMetadata>(atomFeedMetadata);
			}
			return atomFeedMetadata;
		}

		/// <summary>Determines an extension method to get the <see cref="T:Microsoft.Data.OData.Atom.AtomLinkMetadata" /> for an annotatable navigation link.</summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.Atom.AtomLinkMetadata" /> instance or null if no annotation of that type exists.</returns>
		/// <param name="navigationLink">The navigation link instance to get the annotation from.</param>
		// Token: 0x0600157D RID: 5501 RVA: 0x0004EB88 File Offset: 0x0004CD88
		public static AtomLinkMetadata Atom(this ODataNavigationLink navigationLink)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataNavigationLink>(navigationLink, "navigationLink");
			AtomLinkMetadata atomLinkMetadata = navigationLink.GetAnnotation<AtomLinkMetadata>();
			if (atomLinkMetadata == null)
			{
				atomLinkMetadata = new AtomLinkMetadata();
				navigationLink.SetAnnotation<AtomLinkMetadata>(atomLinkMetadata);
			}
			return atomLinkMetadata;
		}

		/// <summary>Determines an extension method to get the <see cref="T:System.Data.OData.Atom.AtomWorkspaceMetadata" /> for an annotatable workspace.</summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.Atom.AtomWorkspaceMetadata" /> instance or null if no annotation of that type exists.</returns>
		/// <param name="workspace">The workspace to get the annotation from.</param>
		// Token: 0x0600157E RID: 5502 RVA: 0x0004EBB8 File Offset: 0x0004CDB8
		public static AtomWorkspaceMetadata Atom(this ODataWorkspace workspace)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataWorkspace>(workspace, "workspace");
			AtomWorkspaceMetadata atomWorkspaceMetadata = workspace.GetAnnotation<AtomWorkspaceMetadata>();
			if (atomWorkspaceMetadata == null)
			{
				atomWorkspaceMetadata = new AtomWorkspaceMetadata();
				workspace.SetAnnotation<AtomWorkspaceMetadata>(atomWorkspaceMetadata);
			}
			return atomWorkspaceMetadata;
		}

		/// <summary>Determines an extension method to get the <see cref="T:Microsoft.Data.OData.Atom.AtomResourceCollectionMetadata" /> for an annotatable (resource) collection.</summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.Atom.AtomResourceCollectionMetadata" /> instance or null if no annotation of that type exists.</returns>
		/// <param name="collection">The (resource) collection to get the annotation from.</param>
		// Token: 0x0600157F RID: 5503 RVA: 0x0004EBE8 File Offset: 0x0004CDE8
		public static AtomResourceCollectionMetadata Atom(this ODataResourceCollectionInfo collection)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataResourceCollectionInfo>(collection, "collection");
			AtomResourceCollectionMetadata atomResourceCollectionMetadata = collection.GetAnnotation<AtomResourceCollectionMetadata>();
			if (atomResourceCollectionMetadata == null)
			{
				atomResourceCollectionMetadata = new AtomResourceCollectionMetadata();
				collection.SetAnnotation<AtomResourceCollectionMetadata>(atomResourceCollectionMetadata);
			}
			return atomResourceCollectionMetadata;
		}

		/// <summary>Determines an extension method to get the <see cref="T:Microsoft.Data.OData.Atom.AtomLinkMetadata" /> for an annotatable association link.</summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.Atom.AtomLinkMetadata" /> instance or null if no annotation of that type exists.</returns>
		/// <param name="associationLink">The association link to get the annotation from.</param>
		// Token: 0x06001580 RID: 5504 RVA: 0x0004EC18 File Offset: 0x0004CE18
		public static AtomLinkMetadata Atom(this ODataAssociationLink associationLink)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataAssociationLink>(associationLink, "associationLink");
			AtomLinkMetadata atomLinkMetadata = associationLink.GetAnnotation<AtomLinkMetadata>();
			if (atomLinkMetadata == null)
			{
				atomLinkMetadata = new AtomLinkMetadata();
				associationLink.SetAnnotation<AtomLinkMetadata>(atomLinkMetadata);
			}
			return atomLinkMetadata;
		}
	}
}
