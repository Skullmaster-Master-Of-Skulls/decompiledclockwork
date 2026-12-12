using System;
using System.Collections.Generic;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Evaluation
{
	/// <summary>
	/// Interface used for substitutability of the metadata-centric responsibilities of an entry.
	/// Metadata may come from a user-provided model or from the SetSerializationInfo() method on a feed or entry. The latter is considered the "no-model" case since only strings
	/// are provided, and there is no interconnectedness. The goal of this interface is to provide a way to query the metadata information available on an entry without
	/// needing to know where the metadata originated from.
	/// </summary>
	// Token: 0x02000101 RID: 257
	internal interface IODataEntryMetadataContext
	{
		/// <summary>
		/// The entry instance.
		/// </summary>
		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060006DA RID: 1754
		ODataEntry Entry { get; }

		/// <summary>
		/// The context object to answer basic questions regarding the type of the entry.
		/// </summary>
		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060006DB RID: 1755
		IODataFeedAndEntryTypeContext TypeContext { get; }

		/// <summary>
		/// The actual entity type of the entry, i.e. ODataEntry.TypeName.
		/// </summary>
		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060006DC RID: 1756
		string ActualEntityTypeName { get; }

		/// <summary>
		/// The key property name and value pairs of the entry.
		/// </summary>
		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060006DD RID: 1757
		ICollection<KeyValuePair<string, object>> KeyProperties { get; }

		/// <summary>
		/// The ETag property name and value pairs of the entry.
		/// </summary>
		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060006DE RID: 1758
		IEnumerable<KeyValuePair<string, object>> ETagProperties { get; }

		/// <summary>
		/// The selected navigation properties.
		/// </summary>
		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060006DF RID: 1759
		IEnumerable<IEdmNavigationProperty> SelectedNavigationProperties { get; }

		/// <summary>
		/// The selected stream properties.
		/// </summary>
		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060006E0 RID: 1760
		IDictionary<string, IEdmStructuralProperty> SelectedStreamProperties { get; }

		/// <summary>
		/// The selected always bindable operations.
		/// </summary>
		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060006E1 RID: 1761
		IEnumerable<IEdmFunctionImport> SelectedAlwaysBindableOperations { get; }
	}
}
