using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Interface representing a state of the ATOM reader for entry.
	/// </summary>
	// Token: 0x02000218 RID: 536
	internal interface IODataAtomReaderEntryState
	{
		/// <summary>
		/// The entry being read.
		/// </summary>
		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06001089 RID: 4233
		ODataEntry Entry { get; }

		/// <summary>
		/// The entity type for the entry (if available)
		/// </summary>
		// Token: 0x1700037F RID: 895
		// (get) Token: 0x0600108A RID: 4234
		IEdmEntityType EntityType { get; }

		/// <summary>
		/// Flag which indicates that the ATOM entry element representing the entry is empty.
		/// </summary>
		// Token: 0x17000380 RID: 896
		// (get) Token: 0x0600108B RID: 4235
		// (set) Token: 0x0600108C RID: 4236
		bool EntryElementEmpty { get; set; }

		/// <summary>
		/// Flag which indicates whether we have found a read link for this empty (even if it had a null URI value).
		/// </summary>
		// Token: 0x17000381 RID: 897
		// (get) Token: 0x0600108D RID: 4237
		// (set) Token: 0x0600108E RID: 4238
		bool HasReadLink { get; set; }

		/// <summary>
		/// Flag which indicates whether we have found an edit link for this empty (even if it had a null URI value).
		/// </summary>
		// Token: 0x17000382 RID: 898
		// (get) Token: 0x0600108F RID: 4239
		// (set) Token: 0x06001090 RID: 4240
		bool HasEditLink { get; set; }

		/// <summary>
		/// Flag which indicates whether we have found an edit-media link for this empty (even if it had a null URI value).
		/// </summary>
		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06001091 RID: 4241
		// (set) Token: 0x06001092 RID: 4242
		bool HasEditMediaLink { get; set; }

		/// <summary>
		/// Flag which indicates whether we have found an id element.
		/// </summary>
		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06001093 RID: 4243
		// (set) Token: 0x06001094 RID: 4244
		bool HasId { get; set; }

		/// <summary>
		/// Flag which indicates whether we have found a content element .
		/// </summary>
		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06001095 RID: 4245
		// (set) Token: 0x06001096 RID: 4246
		bool HasContent { get; set; }

		/// <summary>
		/// Flag which indicates whether we have found a category element with the required type name.
		/// </summary>
		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06001097 RID: 4247
		// (set) Token: 0x06001098 RID: 4248
		bool HasTypeNameCategory { get; set; }

		/// <summary>
		/// Flag which indicates whether we have found a m:properties element.
		/// </summary>
		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06001099 RID: 4249
		// (set) Token: 0x0600109A RID: 4250
		bool HasProperties { get; set; }

		/// <summary>
		/// Flag indicating if we have already made a decision about the current entry and its being MLE or not.
		/// If this property has a null value, we don't know for sure yet (both are possible), if it has non-null value
		/// then we already know for sure and if we find something different we should fail.
		/// </summary>
		// Token: 0x17000388 RID: 904
		// (get) Token: 0x0600109B RID: 4251
		// (set) Token: 0x0600109C RID: 4252
		bool? MediaLinkEntry { get; set; }

		/// <summary>
		/// If the reader finds a navigation link to report, but it must first report the parent entry
		/// it will store the navigation link descriptor in this property. So this will only ever store the first navigation link of an entry.
		/// </summary>
		// Token: 0x17000389 RID: 905
		// (get) Token: 0x0600109D RID: 4253
		// (set) Token: 0x0600109E RID: 4254
		ODataAtomReaderNavigationLinkDescriptor FirstNavigationLinkDescriptor { get; set; }

		/// <summary>
		/// The duplicate property names checker for the entry represented by the current state.
		/// </summary>
		// Token: 0x1700038A RID: 906
		// (get) Token: 0x0600109F RID: 4255
		DuplicatePropertyNamesChecker DuplicatePropertyNamesChecker { get; }

		/// <summary>
		/// The EPM information for the entry, or null if there's no EPM for this entry.
		/// </summary>
		// Token: 0x1700038B RID: 907
		// (get) Token: 0x060010A0 RID: 4256
		ODataEntityPropertyMappingCache CachedEpm { get; }

		/// <summary>
		/// The ATOM entry metadata to fill as we read the content of the entry.
		/// </summary>
		// Token: 0x1700038C RID: 908
		// (get) Token: 0x060010A1 RID: 4257
		AtomEntryMetadata AtomEntryMetadata { get; }

		/// <summary>
		/// The cache for values read from custom EPM.
		/// </summary>
		/// <remarks>
		/// This should only be accessed if there's CachedEpm available for this entry.
		/// </remarks>
		// Token: 0x1700038D RID: 909
		// (get) Token: 0x060010A2 RID: 4258
		EpmCustomReaderValueCache EpmCustomReaderValueCache { get; }
	}
}
