using System;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Enumeration of kinds of query tokens.
	/// </summary>
	// Token: 0x020000DA RID: 218
	internal enum QueryTokenKind
	{
		/// <summary>
		/// The binary operator.
		/// </summary>
		// Token: 0x0400022A RID: 554
		BinaryOperator = 3,
		/// <summary>
		/// The unary operator.
		/// </summary>
		// Token: 0x0400022B RID: 555
		UnaryOperator,
		/// <summary>
		/// The literal value.
		/// </summary>
		// Token: 0x0400022C RID: 556
		Literal,
		/// <summary>
		/// The function call.
		/// </summary>
		// Token: 0x0400022D RID: 557
		FunctionCall,
		/// <summary>
		/// The property access.
		/// </summary>
		// Token: 0x0400022E RID: 558
		EndPath,
		/// <summary>
		/// The order by operation.
		/// </summary>
		// Token: 0x0400022F RID: 559
		OrderBy,
		/// <summary>
		/// A query option.
		/// </summary>
		// Token: 0x04000230 RID: 560
		CustomQueryOption,
		/// <summary>
		/// The Select query.
		/// </summary>
		// Token: 0x04000231 RID: 561
		Select,
		/// <summary>
		/// The *.
		/// </summary>
		// Token: 0x04000232 RID: 562
		Star,
		/// <summary>
		/// The Expand query.
		/// </summary>
		// Token: 0x04000233 RID: 563
		Expand = 13,
		/// <summary>
		/// Type segment.
		/// </summary>
		// Token: 0x04000234 RID: 564
		TypeSegment,
		/// <summary>
		/// Any query.
		/// </summary>
		// Token: 0x04000235 RID: 565
		Any,
		/// <summary>
		/// Non root segment.
		/// </summary>
		// Token: 0x04000236 RID: 566
		InnerPath,
		/// <summary>
		/// type segment.
		/// </summary>
		// Token: 0x04000237 RID: 567
		DottedIdentifier,
		/// <summary>
		/// Parameter token.
		/// </summary>
		// Token: 0x04000238 RID: 568
		RangeVariable,
		/// <summary>
		/// All query.
		/// </summary>
		// Token: 0x04000239 RID: 569
		All,
		/// <summary>
		/// ExpandTerm Token
		/// </summary>
		// Token: 0x0400023A RID: 570
		ExpandTerm,
		/// <summary>
		/// FunctionParameterToken
		/// </summary>
		// Token: 0x0400023B RID: 571
		FunctionParameter,
		/// <summary>
		/// FunctionParameterAlias
		/// </summary>
		// Token: 0x0400023C RID: 572
		FunctionParameterAlias,
		/// <summary>
		/// RawFunctionParameterValue
		/// </summary>
		// Token: 0x0400023D RID: 573
		RawFunctionParameterValue
	}
}
