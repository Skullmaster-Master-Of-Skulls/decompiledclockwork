using System;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Public enumeration of kinds of query nodes. A subset of InternalQueryNodeKind
	/// </summary>
	// Token: 0x020000D5 RID: 213
	public enum QueryNodeKind
	{
		/// <summary>
		/// No query node kind...  the default value.
		/// </summary>
		// Token: 0x040001F8 RID: 504
		None,
		/// <summary>
		/// A constant value.
		/// </summary>
		// Token: 0x040001F9 RID: 505
		Constant,
		/// <summary>
		/// A node that represents conversion from one type to another.
		/// </summary>
		// Token: 0x040001FA RID: 506
		Convert,
		/// <summary>
		/// Non-entity node referencing a range variable.
		/// </summary>
		// Token: 0x040001FB RID: 507
		NonentityRangeVariableReference,
		/// <summary>
		/// Node used to represent a binary operator.
		/// </summary>
		// Token: 0x040001FC RID: 508
		BinaryOperator,
		/// <summary>
		/// Node used to represent a unary operator.
		/// </summary>
		// Token: 0x040001FD RID: 509
		UnaryOperator,
		/// <summary>
		/// Node describing access to a property which is a single (non-collection) non-entity value.
		/// </summary>
		// Token: 0x040001FE RID: 510
		SingleValuePropertyAccess,
		/// <summary>
		/// Node describing access to a property which is a non-entity collection value.
		/// </summary>
		// Token: 0x040001FF RID: 511
		CollectionPropertyAccess,
		/// <summary>
		/// Function call returning a single value.
		/// </summary>
		// Token: 0x04000200 RID: 512
		SingleValueFunctionCall,
		/// <summary>
		/// Any query.
		/// </summary>
		// Token: 0x04000201 RID: 513
		Any,
		/// <summary>
		/// Node for a navigation property with target multiplicity Many.
		/// </summary>
		// Token: 0x04000202 RID: 514
		CollectionNavigationNode,
		/// <summary>
		/// Node for a navigation property with target multiplicity ZeroOrOne or One.
		/// </summary>
		// Token: 0x04000203 RID: 515
		SingleNavigationNode,
		/// <summary>
		/// Single-value property access that refers to an open property.
		/// </summary>
		// Token: 0x04000204 RID: 516
		SingleValueOpenPropertyAccess,
		/// <summary>
		/// Cast on a single thing.
		/// </summary>
		// Token: 0x04000205 RID: 517
		SingleEntityCast,
		/// <summary>
		/// All query.
		/// </summary>
		// Token: 0x04000206 RID: 518
		All,
		/// <summary>
		/// Cast on a collection of entities.
		/// </summary>
		// Token: 0x04000207 RID: 519
		EntityCollectionCast,
		/// <summary>
		/// Placeholder node referencing a rangeVariable on the binding stack that references an entity.
		/// </summary>
		// Token: 0x04000208 RID: 520
		EntityRangeVariableReference,
		/// <summary>
		/// Node the represents a function call that returns a single entity.
		/// </summary>
		// Token: 0x04000209 RID: 521
		SingleEntityFunctionCall,
		/// <summary>
		/// Node that represents a function call that returns a collection.
		/// </summary>
		// Token: 0x0400020A RID: 522
		CollectionFunctionCall,
		/// <summary>
		/// Node that represents a funciton call that returns a collection of entities.
		/// </summary>
		// Token: 0x0400020B RID: 523
		EntityCollectionFunctionCall,
		/// <summary>
		/// Node that represents a named function parameter. 
		/// </summary>
		// Token: 0x0400020C RID: 524
		NamedFunctionParameter
	}
}
