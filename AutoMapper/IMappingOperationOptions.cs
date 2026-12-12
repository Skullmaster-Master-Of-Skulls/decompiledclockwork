using System;
using System.Collections.Generic;

namespace AutoMapper
{
	/// <summary>
	/// Options for a single map operation
	/// </summary>
	// Token: 0x02000018 RID: 24
	public interface IMappingOperationOptions
	{
		/// <summary>
		/// Construct services using this callback. Use this for child/nested containers
		/// </summary>
		/// <param name="constructor"></param>
		// Token: 0x060000BA RID: 186
		void ConstructServicesUsing(Func<Type, object> constructor);

		/// <summary>
		/// Add context items to be accessed at map time inside an <see cref="T:AutoMapper.IValueResolver" /> or <see cref="T:AutoMapper.ITypeConverter`2" />
		/// </summary>
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000BB RID: 187
		IDictionary<string, object> Items { get; }

		/// <summary>
		/// Disable the cache used to re-use destination instances based on equality
		/// </summary>
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000BC RID: 188
		// (set) Token: 0x060000BD RID: 189
		bool DisableCache { get; set; }

		/// <summary>
		/// Execute a custom function to the source and/or destination types before member mapping
		/// </summary>
		/// <param name="beforeFunction">Callback for the source/destination types</param>
		// Token: 0x060000BE RID: 190
		void BeforeMap(Action<object, object> beforeFunction);

		/// <summary>
		/// Execute a custom function to the source and/or destination types after member mapping
		/// </summary>
		/// <param name="afterFunction">Callback for the source/destination types</param>
		// Token: 0x060000BF RID: 191
		void AfterMap(Action<object, object> afterFunction);
	}
}
