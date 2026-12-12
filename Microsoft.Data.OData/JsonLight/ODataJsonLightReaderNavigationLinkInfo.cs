using System;
using System.Collections.Generic;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// Class which holds information about navigation link to be reported by the reader.
	/// </summary>
	// Token: 0x02000164 RID: 356
	internal sealed class ODataJsonLightReaderNavigationLinkInfo
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="navigationLink">The navigation link to report.</param>
		/// <param name="navigationProperty">The navigation property for which the link will be reported.</param>
		/// <param name="isExpanded">true if the navigation link is expanded.</param>
		// Token: 0x060009C0 RID: 2496 RVA: 0x0001EFBE File Offset: 0x0001D1BE
		private ODataJsonLightReaderNavigationLinkInfo(ODataNavigationLink navigationLink, IEdmNavigationProperty navigationProperty, bool isExpanded)
		{
			this.navigationLink = navigationLink;
			this.navigationProperty = navigationProperty;
			this.isExpanded = isExpanded;
		}

		/// <summary>
		/// The navigation link to report.
		/// </summary>
		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060009C1 RID: 2497 RVA: 0x0001EFDB File Offset: 0x0001D1DB
		internal ODataNavigationLink NavigationLink
		{
			get
			{
				return this.navigationLink;
			}
		}

		/// <summary>
		/// The navigation property for which the link will be reported.
		/// </summary>
		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060009C2 RID: 2498 RVA: 0x0001EFE3 File Offset: 0x0001D1E3
		internal IEdmNavigationProperty NavigationProperty
		{
			get
			{
				return this.navigationProperty;
			}
		}

		/// <summary>
		/// true if the navigation link is expanded (has a value).
		/// </summary>
		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060009C3 RID: 2499 RVA: 0x0001EFEB File Offset: 0x0001D1EB
		internal bool IsExpanded
		{
			get
			{
				return this.isExpanded;
			}
		}

		/// <summary>
		/// The expanded feed for expanded navigation link to be reported.
		/// </summary>
		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060009C4 RID: 2500 RVA: 0x0001EFF3 File Offset: 0x0001D1F3
		internal ODataFeed ExpandedFeed
		{
			get
			{
				return this.expandedFeed;
			}
		}

		/// <summary>
		/// true if the link info has entity reference link which was not yet reported, false otherwise.
		/// </summary>
		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060009C5 RID: 2501 RVA: 0x0001EFFB File Offset: 0x0001D1FB
		internal bool HasEntityReferenceLink
		{
			get
			{
				return this.entityReferenceLinks != null && this.entityReferenceLinks.First != null;
			}
		}

		/// <summary>
		/// Creates a navigation link info for a deferred link.
		/// </summary>
		/// <param name="navigationLink">The navigation link to report.</param>
		/// <param name="navigationProperty">The navigation property for which the link will be reported.</param>
		/// <returns>The navigation link info created.</returns>
		// Token: 0x060009C6 RID: 2502 RVA: 0x0001F018 File Offset: 0x0001D218
		internal static ODataJsonLightReaderNavigationLinkInfo CreateDeferredLinkInfo(ODataNavigationLink navigationLink, IEdmNavigationProperty navigationProperty)
		{
			return new ODataJsonLightReaderNavigationLinkInfo(navigationLink, navigationProperty, false);
		}

		/// <summary>
		/// Creates a navigation link info for an expanded entry link.
		/// </summary>
		/// <param name="navigationLink">The navigation link to report.</param>
		/// <param name="navigationProperty">The navigation property for which the link will be reported.</param>
		/// <returns>The navigation link info created.</returns>
		// Token: 0x060009C7 RID: 2503 RVA: 0x0001F024 File Offset: 0x0001D224
		internal static ODataJsonLightReaderNavigationLinkInfo CreateExpandedEntryLinkInfo(ODataNavigationLink navigationLink, IEdmNavigationProperty navigationProperty)
		{
			return new ODataJsonLightReaderNavigationLinkInfo(navigationLink, navigationProperty, true);
		}

		/// <summary>
		/// Creates a navigation link info for an expanded feed link.
		/// </summary>
		/// <param name="navigationLink">The navigation link to report.</param>
		/// <param name="navigationProperty">The navigation property for which the link will be reported.</param>
		/// <param name="expandedFeed">The expanded feed for the navigation link to report.</param>
		/// <returns>The navigation link info created.</returns>
		// Token: 0x060009C8 RID: 2504 RVA: 0x0001F03C File Offset: 0x0001D23C
		internal static ODataJsonLightReaderNavigationLinkInfo CreateExpandedFeedLinkInfo(ODataNavigationLink navigationLink, IEdmNavigationProperty navigationProperty, ODataFeed expandedFeed)
		{
			return new ODataJsonLightReaderNavigationLinkInfo(navigationLink, navigationProperty, true)
			{
				expandedFeed = expandedFeed
			};
		}

		/// <summary>
		/// Creates a navigation link info for a singleton entity reference link.
		/// </summary>
		/// <param name="navigationLink">The navigation link to report.</param>
		/// <param name="navigationProperty">The navigation property for which the link will be reported.</param>
		/// <param name="entityReferenceLink">The entity reference link for the navigation link to report.</param>
		/// <param name="isExpanded">true if the navigation link is expanded.</param>
		/// <returns>The navigation link info created.</returns>
		// Token: 0x060009C9 RID: 2505 RVA: 0x0001F05C File Offset: 0x0001D25C
		internal static ODataJsonLightReaderNavigationLinkInfo CreateSingletonEntityReferenceLinkInfo(ODataNavigationLink navigationLink, IEdmNavigationProperty navigationProperty, ODataEntityReferenceLink entityReferenceLink, bool isExpanded)
		{
			ODataJsonLightReaderNavigationLinkInfo odataJsonLightReaderNavigationLinkInfo = new ODataJsonLightReaderNavigationLinkInfo(navigationLink, navigationProperty, isExpanded);
			if (entityReferenceLink != null)
			{
				odataJsonLightReaderNavigationLinkInfo.entityReferenceLinks = new LinkedList<ODataEntityReferenceLink>();
				odataJsonLightReaderNavigationLinkInfo.entityReferenceLinks.AddFirst(entityReferenceLink);
			}
			return odataJsonLightReaderNavigationLinkInfo;
		}

		/// <summary>
		/// Creates a navigation link info for a collection of entity reference links.
		/// </summary>
		/// <param name="navigationLink">The navigation link to report.</param>
		/// <param name="navigationProperty">The navigation property for which the link will be reported.</param>
		/// <param name="entityReferenceLinks">The entity reference links for the navigation link to report.</param>
		/// <param name="isExpanded">true if the navigation link is expanded.</param>
		/// <returns>The navigation link info created.</returns>
		// Token: 0x060009CA RID: 2506 RVA: 0x0001F090 File Offset: 0x0001D290
		internal static ODataJsonLightReaderNavigationLinkInfo CreateCollectionEntityReferenceLinksInfo(ODataNavigationLink navigationLink, IEdmNavigationProperty navigationProperty, LinkedList<ODataEntityReferenceLink> entityReferenceLinks, bool isExpanded)
		{
			return new ODataJsonLightReaderNavigationLinkInfo(navigationLink, navigationProperty, isExpanded)
			{
				entityReferenceLinks = entityReferenceLinks
			};
		}

		/// <summary>
		/// Creates a navigation link info for a projected navigation link that is missing from the payload.
		/// </summary>
		/// <param name="navigationProperty">The navigation property for which the link will be reported.</param>
		/// <returns>The navigation link info created.</returns>
		// Token: 0x060009CB RID: 2507 RVA: 0x0001F0B0 File Offset: 0x0001D2B0
		internal static ODataJsonLightReaderNavigationLinkInfo CreateProjectedNavigationLinkInfo(IEdmNavigationProperty navigationProperty)
		{
			ODataNavigationLink odataNavigationLink = new ODataNavigationLink
			{
				Name = navigationProperty.Name,
				IsCollection = new bool?(navigationProperty.Type.IsCollection())
			};
			return new ODataJsonLightReaderNavigationLinkInfo(odataNavigationLink, navigationProperty, false);
		}

		/// <summary>
		/// Gets the next entity reference link to report and removes it from the internal storage.
		/// </summary>
		/// <returns>The entity reference link to report or null.</returns>
		// Token: 0x060009CC RID: 2508 RVA: 0x0001F0F4 File Offset: 0x0001D2F4
		internal ODataEntityReferenceLink ReportEntityReferenceLink()
		{
			if (this.entityReferenceLinks != null && this.entityReferenceLinks.First != null)
			{
				ODataEntityReferenceLink value = this.entityReferenceLinks.First.Value;
				this.entityReferenceLinks.RemoveFirst();
				return value;
			}
			return null;
		}

		/// <summary>
		/// The navigation link to report.
		/// </summary>
		// Token: 0x04000399 RID: 921
		private readonly ODataNavigationLink navigationLink;

		/// <summary>
		/// The navigation property for which the link will be reported.
		/// </summary>
		// Token: 0x0400039A RID: 922
		private readonly IEdmNavigationProperty navigationProperty;

		/// <summary>
		/// true if the navigation link has a value (is expanded).
		/// </summary>
		// Token: 0x0400039B RID: 923
		private readonly bool isExpanded;

		/// <summary>
		/// The expanded feed for expanded navigation link to be reported.
		/// </summary>
		// Token: 0x0400039C RID: 924
		private ODataFeed expandedFeed;

		/// <summary>
		/// List of entity reference links to be reported to the navigation link.
		/// </summary>
		/// <remarks>
		/// If the navigation link is a singleton this will hold up to 1 item.
		/// If the navigation link is a collection this will hold any number of items.
		/// When the entity reference link is reported it is removed from this list.
		/// </remarks>
		// Token: 0x0400039D RID: 925
		private LinkedList<ODataEntityReferenceLink> entityReferenceLinks;
	}
}
