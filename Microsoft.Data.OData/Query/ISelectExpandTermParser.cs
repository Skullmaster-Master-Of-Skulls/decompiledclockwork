using System;
using Microsoft.Data.OData.Query.SyntacticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Interface for the SelectExpandTermParsing strategy
	/// </summary>
	// Token: 0x02000024 RID: 36
	internal interface ISelectExpandTermParser
	{
		/// <summary>
		/// Parses a full $select expression.
		/// </summary>
		/// <returns>The lexical token representing the select.</returns>
		// Token: 0x060000E8 RID: 232
		SelectToken ParseSelect();

		/// <summary>
		/// Parses a full $expand expression.
		/// </summary>
		/// <returns>The lexical token representing the select.</returns>
		// Token: 0x060000E9 RID: 233
		ExpandToken ParseExpand();

		/// <summary>
		/// Parses a single term in a comma seperated list of things to select.
		/// </summary>
		/// <param name="isInnerTerm">is this an inner or outer select term</param>
		/// <returns>A token representing thing to select.</returns>
		// Token: 0x060000EA RID: 234
		PathSegmentToken ParseSingleSelectTerm(bool isInnerTerm);

		/// <summary>
		/// Parses a single term in a comma seperated list of things to expand.
		/// </summary>
		/// <param name="isInnerTerm">is this an inner or outer term.</param>
		/// <returns>A token representing thing to expand.</returns>
		// Token: 0x060000EB RID: 235
		ExpandTermToken ParseSingleExpandTerm(bool isInnerTerm);
	}
}
