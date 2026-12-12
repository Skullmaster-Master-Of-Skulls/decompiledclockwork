using System;
using System.Linq.Expressions;

namespace AutoMapper
{
	/// <summary>
	/// Custom resolver options
	/// </summary>
	/// <typeparam name="TSource">Source type</typeparam>
	/// <typeparam name="TValueResolver">Value resolver type</typeparam>
	// Token: 0x02000027 RID: 39
	public interface IResolverConfigurationExpression<TSource, TValueResolver> where TValueResolver : IValueResolver
	{
		/// <summary>
		/// Use the specified member as the input to the resolver instead of the root <typeparamref name="TSource" /> object
		/// </summary>
		/// <param name="sourceMember">Expression for the source member</param>
		/// <returns>Itself</returns>
		// Token: 0x0600011E RID: 286
		IResolverConfigurationExpression<TSource, TValueResolver> FromMember(Expression<Func<TSource, object>> sourceMember);

		/// <summary>
		/// Use the specified member as the input to the resolver instead of the root <typeparamref name="TSource" /> object
		/// </summary>
		/// <param name="sourcePropertyName">Name of the source member</param>
		/// <returns>Itself</returns>
		// Token: 0x0600011F RID: 287
		IResolverConfigurationExpression<TSource, TValueResolver> FromMember(string sourcePropertyName);

		/// <summary>
		/// Construct the value resolver with the supplied constructor function
		/// </summary>
		/// <param name="constructor">Value resolver constructor function</param>
		/// <returns>Itself</returns>
		// Token: 0x06000120 RID: 288
		IResolverConfigurationExpression<TSource, TValueResolver> ConstructedBy(Func<TValueResolver> constructor);
	}
}
