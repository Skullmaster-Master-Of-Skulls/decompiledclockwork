using System;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Constant values related to the URI query syntax.
	/// </summary>
	// Token: 0x020000DD RID: 221
	internal static class UriQueryConstants
	{
		/// <summary>A segment name in a URI that indicates metadata is being requested.</summary>
		// Token: 0x04000243 RID: 579
		internal const string MetadataSegment = "$metadata";

		/// <summary>A segment name in a URI that indicates a plain primitive value is being requested.</summary>
		// Token: 0x04000244 RID: 580
		internal const string ValueSegment = "$value";

		/// <summary>A segment name in a URI that indicates batch is being requested.</summary>
		// Token: 0x04000245 RID: 581
		internal const string BatchSegment = "$batch";

		/// <summary>A segment name in a URI that indicates that this is an entity reference link operation.</summary>
		// Token: 0x04000246 RID: 582
		internal const string LinkSegment = "$links";

		/// <summary>A segment name in a URI that indicates that this is a count operation.</summary>
		// Token: 0x04000247 RID: 583
		internal const string CountSegment = "$count";

		/// <summary>A filter query option name.</summary>
		// Token: 0x04000248 RID: 584
		internal const string FilterQueryOption = "$filter";

		/// <summary>An order by query option name.</summary>
		// Token: 0x04000249 RID: 585
		internal const string OrderByQueryOption = "$orderby";

		/// <summary>A select query option name.</summary>
		// Token: 0x0400024A RID: 586
		internal const string SelectQueryOption = "$select";

		/// <summary>An expand query option name.</summary>
		// Token: 0x0400024B RID: 587
		internal const string ExpandQueryOption = "$expand";

		/// <summary>A skip query option name.</summary>
		// Token: 0x0400024C RID: 588
		internal const string SkipQueryOption = "$skip";

		/// <summary>A valid value to denote all-properties access.</summary>
		// Token: 0x0400024D RID: 589
		internal const string Star = "*";

		/// <summary>A top query option name.</summary>
		// Token: 0x0400024E RID: 590
		internal const string TopQueryOption = "$top";

		/// <summary>A inline-count query option name.</summary>
		// Token: 0x0400024F RID: 591
		internal const string InlineCountQueryOption = "$inlinecount";

		/// <summary>A format query option name.</summary>
		// Token: 0x04000250 RID: 592
		internal const string FormatQueryOption = "$format";
	}
}
