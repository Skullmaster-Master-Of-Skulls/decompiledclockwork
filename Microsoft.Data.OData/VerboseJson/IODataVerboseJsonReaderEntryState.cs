using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// Interface representing a state of the Verbose JSON reader for entry.
	/// </summary>
	// Token: 0x0200020D RID: 525
	internal interface IODataVerboseJsonReaderEntryState
	{
		/// <summary>
		/// The entry being read.
		/// </summary>
		// Token: 0x17000356 RID: 854
		// (get) Token: 0x0600100C RID: 4108
		ODataEntry Entry { get; }

		/// <summary>
		/// The entity type for the entry (if available)
		/// </summary>
		// Token: 0x17000357 RID: 855
		// (get) Token: 0x0600100D RID: 4109
		IEdmEntityType EntityType { get; }

		/// <summary>
		/// Flag which indicates that during parsing of the entry represented by this state,
		/// the __metadata property was already found.
		/// </summary>
		// Token: 0x17000358 RID: 856
		// (get) Token: 0x0600100E RID: 4110
		// (set) Token: 0x0600100F RID: 4111
		bool MetadataPropertyFound { get; set; }

		/// <summary>
		/// If the reader finds a navigation link to report, but it must first report the parent entry
		/// it will store the navigation link in this property. So this will only ever store the first navigation link of an entry.
		/// </summary>
		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06001010 RID: 4112
		// (set) Token: 0x06001011 RID: 4113
		ODataNavigationLink FirstNavigationLink { get; set; }

		/// <summary>
		/// If the reader finds a navigation link to report, but it must first report the parent entry
		/// it will store the navigation property in this property. So this will only ever store the first navigation proeprty of an entry.
		/// </summary>
		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06001012 RID: 4114
		// (set) Token: 0x06001013 RID: 4115
		IEdmNavigationProperty FirstNavigationProperty { get; set; }

		/// <summary>
		/// The duplicate property names checker for the entry represented by the current state.
		/// </summary>
		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06001014 RID: 4116
		DuplicatePropertyNamesChecker DuplicatePropertyNamesChecker { get; }
	}
}
