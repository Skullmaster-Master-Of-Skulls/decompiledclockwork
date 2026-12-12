using System;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// A generic version of <see cref="T:Microsoft.Practices.Unity.OptionalParameter"></see> that lets you
	/// specify the type of the dependency using generics syntax.
	/// </summary>
	/// <typeparam name="T">Type of the dependency.</typeparam>
	// Token: 0x0200001C RID: 28
	public class OptionalParameter<T> : OptionalParameter
	{
		/// <summary>
		/// Construct a new <see cref="T:Microsoft.Practices.Unity.OptionalParameter`1" />.
		/// </summary>
		// Token: 0x06000062 RID: 98 RVA: 0x00003000 File Offset: 0x00001200
		public OptionalParameter()
			: base(typeof(T))
		{
		}

		/// <summary>
		/// Construct a new <see cref="T:Microsoft.Practices.Unity.OptionalParameter`1" /> with the given
		/// <paramref name="name" />.
		/// </summary>
		/// <param name="name">Name of the dependency.</param>
		// Token: 0x06000063 RID: 99 RVA: 0x00003012 File Offset: 0x00001212
		public OptionalParameter(string name)
			: base(typeof(T), name)
		{
		}
	}
}
