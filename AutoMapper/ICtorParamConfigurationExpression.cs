using System;
using System.Linq.Expressions;

namespace AutoMapper
{
	// Token: 0x0200000F RID: 15
	public interface ICtorParamConfigurationExpression<TSource>
	{
		/// <summary>
		/// Map constructor parameter from member expression
		/// </summary>
		/// <typeparam name="TMember">Member type</typeparam>
		/// <param name="sourceMember">Member expression</param>
		// Token: 0x06000067 RID: 103
		void MapFrom<TMember>(Expression<Func<TSource, TMember>> sourceMember);
	}
}
