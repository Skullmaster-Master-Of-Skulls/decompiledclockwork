using System;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Internal enumeration of kinds of query nodes. A superset of QueryNodeKind
	/// </summary>
	// Token: 0x020000D6 RID: 214
	internal enum InternalQueryNodeKind
	{
		/// <summary>
		/// none... default value.
		/// </summary>
		// Token: 0x0400020E RID: 526
		None,
		/// <summary>
		/// The constant value.
		/// </summary>
		// Token: 0x0400020F RID: 527
		Constant,
		/// <summary>
		/// A node that signifies the promotion of a primitive type.
		/// </summary>
		// Token: 0x04000210 RID: 528
		Convert,
		/// <summary>
		/// Non-entity node referencing a range variable.
		/// </summary>
		// Token: 0x04000211 RID: 529
		NonentityRangeVariableReference,
		/// <summary>
		/// Parameter node used to represent a binary operator.
		/// </summary>
		// Token: 0x04000212 RID: 530
		BinaryOperator,
		/// <summary>
		/// Parameter node used to represent a unary operator.
		/// </summary>
		// Token: 0x04000213 RID: 531
		UnaryOperator,
		/// <summary>
		/// Node describing access to a property which is a single (non-collection) non-entity value.
		/// </summary>
		// Token: 0x04000214 RID: 532
		SingleValuePropertyAccess,
		/// <summary>
		/// Node describing access to a property which is a non-entity collection value.
		/// </summary>
		// Token: 0x04000215 RID: 533
		CollectionPropertyAccess,
		/// <summary>
		/// Function call returning a single value.
		/// </summary>
		// Token: 0x04000216 RID: 534
		SingleValueFunctionCall,
		/// <summary>
		/// Any query.
		/// </summary>
		// Token: 0x04000217 RID: 535
		Any,
		/// <summary>
		/// Node for a navigation property with target multiplicity Many.
		/// </summary>
		// Token: 0x04000218 RID: 536
		CollectionNavigationNode,
		/// <summary>
		/// Node for a navigation property with target multiplicity ZeroOrOne or One.
		/// </summary>
		// Token: 0x04000219 RID: 537
		SingleNavigationNode,
		/// <summary>
		/// Single-value property access that refers to an open property.
		/// </summary>
		// Token: 0x0400021A RID: 538
		SingleValueOpenPropertyAccess,
		/// <summary>
		/// Cast on a single thing.
		/// </summary>
		// Token: 0x0400021B RID: 539
		SingleEntityCast,
		/// <summary>
		/// All query.
		/// </summary>
		// Token: 0x0400021C RID: 540
		All,
		/// <summary>
		/// Cast on a collection.
		/// </summary>
		// Token: 0x0400021D RID: 541
		EntityCollectionCast,
		/// <summary>
		/// Entity  node referencing a range variable.
		/// </summary>
		// Token: 0x0400021E RID: 542
		EntityRangeVariableReference,
		/// <summary>
		/// SingleEntityFunctionCall node.
		/// </summary>
		// Token: 0x0400021F RID: 543
		SingleEntityFunctionCall,
		/// <summary>
		/// Node that represents a function call that returns a collection.
		/// </summary>
		// Token: 0x04000220 RID: 544
		CollectionFunctionCall,
		/// <summary>
		/// Node that represents a funciton call that returns a collection of entities.
		/// </summary>
		// Token: 0x04000221 RID: 545
		EntityCollectionFunctionCall,
		/// <summary>
		/// Node that represents a named function parameter.
		/// </summary>
		// Token: 0x04000222 RID: 546
		NamedFunctionParameter,
		/// <summary>
		/// The entity set node.
		/// </summary>
		// Token: 0x04000223 RID: 547
		EntitySet,
		/// <summary>
		/// The key lookup on a collection.
		/// </summary>
		// Token: 0x04000224 RID: 548
		KeyLookup
	}
}
