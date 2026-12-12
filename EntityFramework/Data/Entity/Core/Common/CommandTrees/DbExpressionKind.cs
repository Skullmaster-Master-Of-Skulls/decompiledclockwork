using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>
	/// Contains values that each expression class uses to denote the operation it represents. The
	/// <see cref="P:System.Data.Entity.Core.Common.CommandTrees.DbExpression.ExpressionKind" />
	/// property of an
	/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" />
	/// can be retrieved to determine which operation that expression represents.
	/// </summary>
	// Token: 0x02000111 RID: 273
	public enum DbExpressionKind
	{
		/// <summary>
		/// True for all.
		/// </summary>
		// Token: 0x0400020A RID: 522
		All,
		/// <summary>
		/// Logical And.
		/// </summary>
		// Token: 0x0400020B RID: 523
		And,
		/// <summary>
		/// True for any.
		/// </summary>
		// Token: 0x0400020C RID: 524
		Any,
		/// <summary>
		/// Conditional case statement.
		/// </summary>
		// Token: 0x0400020D RID: 525
		Case,
		/// <summary>
		/// Polymorphic type cast.
		/// </summary>
		// Token: 0x0400020E RID: 526
		Cast,
		/// <summary>
		/// A constant value.
		/// </summary>
		// Token: 0x0400020F RID: 527
		Constant,
		/// <summary>
		/// Cross apply
		/// </summary>
		// Token: 0x04000210 RID: 528
		CrossApply,
		/// <summary>
		/// Cross join
		/// </summary>
		// Token: 0x04000211 RID: 529
		CrossJoin,
		/// <summary>
		/// Dereference.
		/// </summary>
		// Token: 0x04000212 RID: 530
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Deref")]
		Deref,
		/// <summary>
		/// Duplicate removal.
		/// </summary>
		// Token: 0x04000213 RID: 531
		Distinct,
		/// <summary>
		/// Division.
		/// </summary>
		// Token: 0x04000214 RID: 532
		Divide,
		/// <summary>
		/// Set to singleton conversion.
		/// </summary>
		// Token: 0x04000215 RID: 533
		Element,
		/// <summary>
		/// Entity ref value retrieval.
		/// </summary>
		// Token: 0x04000216 RID: 534
		EntityRef,
		/// <summary>
		/// Equality
		/// </summary>
		// Token: 0x04000217 RID: 535
		Equals,
		/// <summary>
		/// Set subtraction
		/// </summary>
		// Token: 0x04000218 RID: 536
		Except,
		/// <summary>
		/// Restriction.
		/// </summary>
		// Token: 0x04000219 RID: 537
		Filter,
		/// <summary>
		/// Full outer join
		/// </summary>
		// Token: 0x0400021A RID: 538
		FullOuterJoin,
		/// <summary>
		/// Invocation of a stand-alone function
		/// </summary>
		// Token: 0x0400021B RID: 539
		Function,
		/// <summary>
		/// Greater than.
		/// </summary>
		// Token: 0x0400021C RID: 540
		GreaterThan,
		/// <summary>
		/// Greater than or equal.
		/// </summary>
		// Token: 0x0400021D RID: 541
		GreaterThanOrEquals,
		/// <summary>
		/// Grouping.
		/// </summary>
		// Token: 0x0400021E RID: 542
		GroupBy,
		/// <summary>
		/// Inner join
		/// </summary>
		// Token: 0x0400021F RID: 543
		InnerJoin,
		/// <summary>
		/// Set intersection.
		/// </summary>
		// Token: 0x04000220 RID: 544
		Intersect,
		/// <summary>
		/// Empty set determination.
		/// </summary>
		// Token: 0x04000221 RID: 545
		IsEmpty,
		/// <summary>
		/// Null determination.
		/// </summary>
		// Token: 0x04000222 RID: 546
		IsNull,
		/// <summary>
		/// Type comparison (specified Type or Subtype).
		/// </summary>
		// Token: 0x04000223 RID: 547
		IsOf,
		/// <summary>
		/// Type comparison (specified Type only).
		/// </summary>
		// Token: 0x04000224 RID: 548
		IsOfOnly,
		/// <summary>
		/// Left outer join
		/// </summary>
		// Token: 0x04000225 RID: 549
		LeftOuterJoin,
		/// <summary>
		/// Less than.
		/// </summary>
		// Token: 0x04000226 RID: 550
		LessThan,
		/// <summary>
		/// Less than or equal.
		/// </summary>
		// Token: 0x04000227 RID: 551
		LessThanOrEquals,
		/// <summary>
		/// String comparison.
		/// </summary>
		// Token: 0x04000228 RID: 552
		Like,
		/// <summary>
		/// Result count restriction (TOP n).
		/// </summary>
		// Token: 0x04000229 RID: 553
		Limit,
		/// <summary>
		/// Subtraction.
		/// </summary>
		// Token: 0x0400022A RID: 554
		Minus,
		/// <summary>
		/// Modulo.
		/// </summary>
		// Token: 0x0400022B RID: 555
		Modulo,
		/// <summary>
		/// Multiplication.
		/// </summary>
		// Token: 0x0400022C RID: 556
		Multiply,
		/// <summary>
		/// Instance, row, and set construction.
		/// </summary>
		// Token: 0x0400022D RID: 557
		NewInstance,
		/// <summary>
		/// Logical Not.
		/// </summary>
		// Token: 0x0400022E RID: 558
		Not,
		/// <summary>
		/// Inequality.
		/// </summary>
		// Token: 0x0400022F RID: 559
		NotEquals,
		/// <summary>
		/// Null.
		/// </summary>
		// Token: 0x04000230 RID: 560
		Null,
		/// <summary>
		/// Set members by type (or subtype).
		/// </summary>
		// Token: 0x04000231 RID: 561
		OfType,
		/// <summary>
		/// Set members by (exact) type.
		/// </summary>
		// Token: 0x04000232 RID: 562
		OfTypeOnly,
		/// <summary>
		/// Logical Or.
		/// </summary>
		// Token: 0x04000233 RID: 563
		Or,
		/// <summary>
		/// Outer apply.
		/// </summary>
		// Token: 0x04000234 RID: 564
		OuterApply,
		/// <summary>
		/// A reference to a parameter.
		/// </summary>
		// Token: 0x04000235 RID: 565
		ParameterReference,
		/// <summary>
		/// Addition.
		/// </summary>
		// Token: 0x04000236 RID: 566
		Plus,
		/// <summary>
		/// Projection.
		/// </summary>
		// Token: 0x04000237 RID: 567
		Project,
		/// <summary>
		/// Retrieval of a static or instance property.
		/// </summary>
		// Token: 0x04000238 RID: 568
		Property,
		/// <summary>
		/// Reference.
		/// </summary>
		// Token: 0x04000239 RID: 569
		Ref,
		/// <summary>
		/// Ref key value retrieval.
		/// </summary>
		// Token: 0x0400023A RID: 570
		RefKey,
		/// <summary>
		/// Navigation of a (composition or association) relationship.
		/// </summary>
		// Token: 0x0400023B RID: 571
		RelationshipNavigation,
		/// <summary>
		/// Entity or relationship set scan.
		/// </summary>
		// Token: 0x0400023C RID: 572
		Scan,
		/// <summary>
		/// Skip elements of an ordered collection.
		/// </summary>
		// Token: 0x0400023D RID: 573
		Skip,
		/// <summary>
		/// Sorting.
		/// </summary>
		// Token: 0x0400023E RID: 574
		Sort,
		/// <summary>
		/// Type conversion.
		/// </summary>
		// Token: 0x0400023F RID: 575
		Treat,
		/// <summary>
		/// Negation.
		/// </summary>
		// Token: 0x04000240 RID: 576
		UnaryMinus,
		/// <summary>
		/// Set union (with duplicates).
		/// </summary>
		// Token: 0x04000241 RID: 577
		UnionAll,
		/// <summary>
		/// A reference to a variable.
		/// </summary>
		// Token: 0x04000242 RID: 578
		VariableReference,
		/// <summary>
		/// Application of a lambda function
		/// </summary>
		// Token: 0x04000243 RID: 579
		Lambda,
		/// <summary>
		/// In.
		/// </summary>
		// Token: 0x04000244 RID: 580
		In
	}
}
