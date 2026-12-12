using System;
using System.Collections.Generic;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Evaluation;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// Interface representing a state of the JSON reader for entry.
	/// </summary>
	// Token: 0x02000181 RID: 385
	internal interface IODataJsonLightReaderEntryState
	{
		/// <summary>
		/// The entry being read.
		/// </summary>
		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000ACD RID: 2765
		ODataEntry Entry { get; }

		/// <summary>
		/// The entity type for the entry (if available)
		/// </summary>
		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000ACE RID: 2766
		IEdmEntityType EntityType { get; }

		/// <summary>
		/// The metadata builder instance for the entry.
		/// </summary>
		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000ACF RID: 2767
		// (set) Token: 0x06000AD0 RID: 2768
		ODataEntityMetadataBuilder MetadataBuilder { get; set; }

		/// <summary>
		/// Flag which indicates that during parsing of the entry represented by this state,
		/// any property which is not an instance annotation was found. This includes property annotations
		/// for property which is not present in the payload.
		/// </summary>
		/// <remarks>
		/// This is used to detect incorrect ordering of the payload (for example odata.id must not come after the first property).
		/// </remarks>
		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000AD1 RID: 2769
		// (set) Token: 0x06000AD2 RID: 2770
		bool AnyPropertyFound { get; set; }

		/// <summary>
		/// If the reader finds a navigation link to report, but it must first report the parent entry
		/// it will store the navigation link info in this property. So this will only ever store the first navigation link of an entry.
		/// </summary>
		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000AD3 RID: 2771
		// (set) Token: 0x06000AD4 RID: 2772
		ODataJsonLightReaderNavigationLinkInfo FirstNavigationLinkInfo { get; set; }

		/// <summary>
		/// The duplicate property names checker for the entry represented by the current state. May be null.
		/// </summary>
		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000AD5 RID: 2773
		DuplicatePropertyNamesChecker DuplicatePropertyNamesChecker { get; }

		/// <summary>
		/// The selected properties that should be expanded during template evaluation.
		/// </summary>
		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000AD6 RID: 2774
		SelectedPropertiesNode SelectedProperties { get; }

		/// <summary>
		/// The set of names of the navigation properties we have read so far while reading the entry.
		/// </summary>
		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000AD7 RID: 2775
		List<string> NavigationPropertiesRead { get; }

		/// <summary>
		/// true if we have started processing missing projected navigation links, false otherwise.
		/// </summary>
		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000AD8 RID: 2776
		// (set) Token: 0x06000AD9 RID: 2777
		bool ProcessingMissingProjectedNavigationLinks { get; set; }
	}
}
