using System;

namespace System.Data.Services.Common
{
	/// <summary>Enumeration type that is used to identify the syndication item element or attribute in the Open Data Protocol (OData) feed to which an entity property is mapped.</summary>
	/// <remarks>
	/// Potentially the following atom specific elements could also be considered:
	/// * Content?
	/// * Id
	/// * Source?
	/// </remarks>
	// Token: 0x020001EE RID: 494
	public enum SyndicationItemProperty
	{
		/// <summary>
		/// User specified a non-syndication property
		/// </summary>
		// Token: 0x0400053E RID: 1342
		CustomProperty,
		/// <summary>
		/// author/email
		/// </summary>
		// Token: 0x0400053F RID: 1343
		AuthorEmail,
		/// <summary>
		/// author/name
		/// </summary>
		// Token: 0x04000540 RID: 1344
		AuthorName,
		/// <summary>
		/// author/uri
		/// </summary>
		// Token: 0x04000541 RID: 1345
		AuthorUri,
		/// <summary>
		/// contributor/email
		/// </summary>
		// Token: 0x04000542 RID: 1346
		ContributorEmail,
		/// <summary>
		/// contributor/name
		/// </summary>
		// Token: 0x04000543 RID: 1347
		ContributorName,
		/// <summary>
		/// contributor/uri
		/// </summary>
		// Token: 0x04000544 RID: 1348
		ContributorUri,
		/// <summary>
		/// updated
		/// </summary>
		// Token: 0x04000545 RID: 1349
		Updated,
		/// <summary>
		/// published
		/// </summary>
		// Token: 0x04000546 RID: 1350
		Published,
		/// <summary>
		/// rights
		/// </summary>
		// Token: 0x04000547 RID: 1351
		Rights,
		/// <summary>
		/// summary
		/// </summary>
		// Token: 0x04000548 RID: 1352
		Summary,
		/// <summary>
		/// title
		/// </summary>
		// Token: 0x04000549 RID: 1353
		Title
	}
}
