using System;

namespace AutoMapper
{
	// Token: 0x02000019 RID: 25
	public interface IMappingOperationOptions<TSource, TDestination> : IMappingOperationOptions
	{
		/// <summary>
		/// Execute a custom function to the source and/or destination types before member mapping
		/// </summary>
		/// <param name="beforeFunction">Callback for the source/destination types</param>
		// Token: 0x060000C0 RID: 192
		void BeforeMap(Action<TSource, TDestination> beforeFunction);

		/// <summary>
		/// Execute a custom function to the source and/or destination types after member mapping
		/// </summary>
		/// <param name="afterFunction">Callback for the source/destination types</param>
		// Token: 0x060000C1 RID: 193
		void AfterMap(Action<TSource, TDestination> afterFunction);
	}
}
