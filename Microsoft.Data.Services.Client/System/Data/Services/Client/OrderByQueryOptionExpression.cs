using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace System.Data.Services.Client
{
	/// <summary>
	/// An resource specific expression representing a OrderBy query option.
	/// </summary>
	// Token: 0x020000CB RID: 203
	internal class OrderByQueryOptionExpression : QueryOptionExpression
	{
		/// <summary>
		/// Creates a OrderByQueryOptionExpression expression
		/// </summary>
		/// <param name="type">the return type of the expression</param>
		/// <param name="selectors">selectors for orderby expression</param>
		// Token: 0x06000673 RID: 1651 RVA: 0x00019D25 File Offset: 0x00017F25
		internal OrderByQueryOptionExpression(Type type, List<OrderByQueryOptionExpression.Selector> selectors)
			: base(type)
		{
			this.selectors = selectors;
		}

		/// <summary>
		/// The <see cref="T:System.Linq.Expressions.ExpressionType" /> of the <see cref="T:System.Linq.Expressions.Expression" />.
		/// </summary>
		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x00019D35 File Offset: 0x00017F35
		public override ExpressionType NodeType
		{
			get
			{
				return (ExpressionType)10005;
			}
		}

		/// <summary>
		/// Selectors for OrderBy expression
		/// </summary>
		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x00019D3C File Offset: 0x00017F3C
		internal List<OrderByQueryOptionExpression.Selector> Selectors
		{
			get
			{
				return this.selectors;
			}
		}

		/// <summary> selectors for OrderBy query option</summary>
		// Token: 0x0400040F RID: 1039
		private List<OrderByQueryOptionExpression.Selector> selectors;

		/// <summary>
		/// Structure for selectors.  Holds lambda expression + flag indicating desc.
		/// </summary>
		// Token: 0x020000CC RID: 204
		internal struct Selector
		{
			/// <summary>
			/// Creates a Selector
			/// </summary>
			/// <param name="e">lambda expression for selector</param>
			/// <param name="descending">flag indicating if descending</param>
			// Token: 0x06000676 RID: 1654 RVA: 0x00019D44 File Offset: 0x00017F44
			internal Selector(Expression e, bool descending)
			{
				this.Expression = e;
				this.Descending = descending;
			}

			/// <summary>
			/// lambda expression for selector
			/// </summary>
			// Token: 0x04000410 RID: 1040
			internal readonly Expression Expression;

			/// <summary>
			/// flag indicating if descending
			/// </summary>
			// Token: 0x04000411 RID: 1041
			internal readonly bool Descending;
		}
	}
}
