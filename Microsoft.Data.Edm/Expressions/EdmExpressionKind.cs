using System;

namespace Microsoft.Data.Edm.Expressions
{
	/// <summary>
	/// Defines EDM expression kinds.
	/// </summary>
	// Token: 0x0200012C RID: 300
	public enum EdmExpressionKind
	{
		/// <summary>
		/// Represents an expression with unknown or error kind.
		/// </summary>
		// Token: 0x0400021F RID: 543
		None,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmBinaryConstantExpression" />.
		/// </summary>
		// Token: 0x04000220 RID: 544
		BinaryConstant,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmBooleanConstantExpression" />.
		/// </summary>
		// Token: 0x04000221 RID: 545
		BooleanConstant,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmDateTimeConstantExpression" />.
		/// </summary>
		// Token: 0x04000222 RID: 546
		DateTimeConstant,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmDateTimeOffsetConstantExpression" />.
		/// </summary>
		// Token: 0x04000223 RID: 547
		DateTimeOffsetConstant,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmDecimalConstantExpression" />.
		/// </summary>
		// Token: 0x04000224 RID: 548
		DecimalConstant,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmFloatingConstantExpression" />.
		/// </summary>
		// Token: 0x04000225 RID: 549
		FloatingConstant,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmGuidConstantExpression" />.
		/// </summary>
		// Token: 0x04000226 RID: 550
		GuidConstant,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmIntegerConstantExpression" />.
		/// </summary>
		// Token: 0x04000227 RID: 551
		IntegerConstant,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmStringConstantExpression" />.
		/// </summary>
		// Token: 0x04000228 RID: 552
		StringConstant,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmTimeConstantExpression" />.
		/// </summary>
		// Token: 0x04000229 RID: 553
		TimeConstant,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmNullExpression" />.
		/// </summary>
		// Token: 0x0400022A RID: 554
		Null,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmRecordExpression" />.
		/// </summary>
		// Token: 0x0400022B RID: 555
		Record,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmCollectionExpression" />.
		/// </summary>
		// Token: 0x0400022C RID: 556
		Collection,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmPathExpression" />.
		/// </summary>
		// Token: 0x0400022D RID: 557
		Path,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmParameterReferenceExpression" />.
		/// </summary>
		// Token: 0x0400022E RID: 558
		ParameterReference,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmFunctionReferenceExpression" />.
		/// </summary>
		// Token: 0x0400022F RID: 559
		FunctionReference,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmPropertyReferenceExpression" />.
		/// </summary>
		// Token: 0x04000230 RID: 560
		PropertyReference,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmValueTermReferenceExpression" />.
		/// </summary>
		// Token: 0x04000231 RID: 561
		ValueTermReference,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmEntitySetReferenceExpression" />.
		/// </summary>
		// Token: 0x04000232 RID: 562
		EntitySetReference,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmEnumMemberReferenceExpression" />.
		/// </summary>
		// Token: 0x04000233 RID: 563
		EnumMemberReference,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmIfExpression" />.
		/// </summary>
		// Token: 0x04000234 RID: 564
		If,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmAssertTypeExpression" />.
		/// </summary>
		// Token: 0x04000235 RID: 565
		AssertType,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmIsTypeExpression" />.
		/// </summary>
		// Token: 0x04000236 RID: 566
		IsType,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmApplyExpression" />.
		/// </summary>
		// Token: 0x04000237 RID: 567
		FunctionApplication,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmLabeledExpressionReferenceExpression" />.
		/// </summary>
		// Token: 0x04000238 RID: 568
		LabeledExpressionReference,
		/// <summary>
		/// Represents an expression implementing <see cref="T:Microsoft.Data.Edm.Expressions.IEdmLabeledExpression" />
		/// </summary>
		// Token: 0x04000239 RID: 569
		Labeled
	}
}
