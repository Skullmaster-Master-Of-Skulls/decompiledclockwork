using System;
using Microsoft.Data.OData.Evaluation;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Interface used for substitutability, to answer basic questions regarding the type of the entry or feed.
	/// Metadata may come from a user-provided model or from the SetSerializationInfo() method on a feed or entry. The latter is considered the "no-model" case since only strings
	/// are provided, and there is no interconnectedness.  The goal of this interface is to provide a way to query the metadata information available on an entry or feed without
	/// needing to know where the metadata originated from.
	/// </summary>
	// Token: 0x0200010B RID: 267
	internal interface IODataFeedAndEntryTypeContext
	{
		/// <summary>
		/// The entity set name of the feed or entry.
		/// </summary>
		// Token: 0x170001CD RID: 461
		// (get) Token: 0x0600073A RID: 1850
		string EntitySetName { get; }

		/// <summary>
		/// The element type name of the entity set of the feed or entry.
		/// </summary>
		// Token: 0x170001CE RID: 462
		// (get) Token: 0x0600073B RID: 1851
		string EntitySetElementTypeName { get; }

		/// <summary>
		/// The expected entity type name of the entry.
		/// For example, in the request URI 'http://example.com/Service.svc/People/Namespace.VIP_Person', the expected entity type is Namespace.VIP_Person.
		/// (The entity set element type name in this example may be Person, and the actual entity type of a particular entity might be a type more derived than VIP_Person)
		/// </summary>
		// Token: 0x170001CF RID: 463
		// (get) Token: 0x0600073C RID: 1852
		string ExpectedEntityTypeName { get; }

		/// <summary>
		/// true if the entry is an MLE, false otherwise.
		/// </summary>
		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x0600073D RID: 1853
		bool IsMediaLinkEntry { get; }

		/// <summary>
		/// The Url convention to use for the entity set.
		/// </summary>
		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x0600073E RID: 1854
		UrlConvention UrlConvention { get; }
	}
}
