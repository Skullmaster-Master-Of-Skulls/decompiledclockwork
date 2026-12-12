using System;
using System.Diagnostics;
using System.Linq.Expressions;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Represents a reference to a bound resource set in the resource path.
	/// The type of the input reference is the element type of the set.
	/// </summary>
	/// <remarks>
	/// Because the type of the input reference is the element type of the set,
	/// it can be used to indicate what a range variable ranges over.
	///
	/// For example, in input.Select(b =&gt; b.id), 'input' is an IQueryable of T,
	/// and 'b' is a parameter of type T. 'b' can be rebound as an input reference
	/// to 'input' by the InputBinder, which helps in query analysis and
	/// translation.
	/// </remarks>
	// Token: 0x020000BF RID: 191
	[DebuggerDisplay("InputReferenceExpression -> {Type}")]
	internal sealed class InputReferenceExpression : Expression
	{
		/// <summary>
		/// Constructs a new input reference expression that refers to the specified resource set
		/// </summary>
		/// <param name="target">The target resource set that the new expression will reference</param>
		// Token: 0x0600062C RID: 1580 RVA: 0x0001890E File Offset: 0x00016B0E
		internal InputReferenceExpression(ResourceExpression target)
		{
			this.target = target;
		}

		/// <summary>
		/// The <see cref="P:System.Data.Services.Client.InputReferenceExpression.Type" /> of the value represented by this <see cref="T:System.Linq.Expressions.Expression" />.
		/// </summary>
		// Token: 0x1700017E RID: 382
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x0001891D File Offset: 0x00016B1D
		public override Type Type
		{
			get
			{
				return this.target.ResourceType;
			}
		}

		/// <summary>
		/// The <see cref="T:System.Linq.Expressions.ExpressionType" /> of the <see cref="T:System.Linq.Expressions.Expression" />.
		/// </summary>
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x0001892A File Offset: 0x00016B2A
		public override ExpressionType NodeType
		{
			get
			{
				return (ExpressionType)10007;
			}
		}

		/// <summary>
		/// Retrieves the resource set referred to by this input reference expression
		/// </summary>
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x00018931 File Offset: 0x00016B31
		internal ResourceExpression Target
		{
			get
			{
				return this.target;
			}
		}

		/// <summary>
		/// Retargets this input reference to point to the resource set specified by <paramref name="newTarget" />.
		/// </summary>
		/// <param name="newTarget">The <see cref="T:System.Data.Services.Client.ResourceSetExpression" /> that this input reference should use as its target</param>
		// Token: 0x06000630 RID: 1584 RVA: 0x00018939 File Offset: 0x00016B39
		internal void OverrideTarget(ResourceSetExpression newTarget)
		{
			this.target = newTarget;
		}

		/// <summary>The resource or set referred to by this input reference expression</summary>
		// Token: 0x040003F0 RID: 1008
		private ResourceExpression target;
	}
}
