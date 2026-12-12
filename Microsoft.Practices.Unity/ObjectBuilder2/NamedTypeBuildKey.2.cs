using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// A generic version of <see cref="T:Microsoft.Practices.ObjectBuilder2.NamedTypeBuildKey" /> so that
	/// you can new up a key using generic syntax.
	/// </summary>
	/// <typeparam name="T">Type for the key.</typeparam>
	// Token: 0x02000075 RID: 117
	public class NamedTypeBuildKey<T> : NamedTypeBuildKey
	{
		/// <summary>
		/// Construct a new <see cref="T:Microsoft.Practices.ObjectBuilder2.NamedTypeBuildKey`1" /> that
		/// specifies the given type.
		/// </summary>
		// Token: 0x060001F4 RID: 500 RVA: 0x00007237 File Offset: 0x00005437
		public NamedTypeBuildKey()
			: base(typeof(T), null)
		{
		}

		/// <summary>
		/// Construct a new <see cref="T:Microsoft.Practices.ObjectBuilder2.NamedTypeBuildKey`1" /> that
		/// specifies the given type and name.
		/// </summary>
		/// <param name="name">Name for the key.</param>
		// Token: 0x060001F5 RID: 501 RVA: 0x0000724A File Offset: 0x0000544A
		public NamedTypeBuildKey(string name)
			: base(typeof(T), name)
		{
		}
	}
}
