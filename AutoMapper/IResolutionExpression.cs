using System;
using System.Linq.Expressions;

namespace AutoMapper
{
	/// <summary>
	/// Custom resolver options
	/// </summary>
	/// <typeparam name="TSource">Source type</typeparam>
	// Token: 0x02000024 RID: 36
	public interface IResolutionExpression<TSource> : IResolutionExpression
	{
		/// <summary>
		/// Use the specified member as the input to the resolver instead of the root <typeparamref name="TSource" /> object
		/// </summary>
		/// <param name="sourceMember">Expression for the source member</param>
		// Token: 0x0600011B RID: 283
		void FromMember(Expression<Func<TSource, object>> sourceMember);
	}
}
