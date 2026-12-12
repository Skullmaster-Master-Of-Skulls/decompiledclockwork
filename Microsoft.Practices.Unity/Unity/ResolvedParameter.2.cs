using System;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// A generic version of <see cref="T:Microsoft.Practices.Unity.ResolvedParameter" /> for convenience
	/// when creating them by hand.
	/// </summary>
	/// <typeparam name="TParameter">Type of the parameter</typeparam>
	// Token: 0x0200009E RID: 158
	public class ResolvedParameter<TParameter> : ResolvedParameter
	{
		/// <summary>
		/// Create a new <see cref="T:Microsoft.Practices.Unity.ResolvedParameter`1" /> for the given
		/// generic type and the default name.
		/// </summary>
		// Token: 0x060002D0 RID: 720 RVA: 0x0000939A File Offset: 0x0000759A
		public ResolvedParameter()
			: base(typeof(TParameter))
		{
		}

		/// <summary>
		/// Create a new <see cref="T:Microsoft.Practices.Unity.ResolvedParameter`1" /> for the given
		/// generic type and name.
		/// </summary>
		/// <param name="name">Name to use to resolve this parameter.</param>
		// Token: 0x060002D1 RID: 721 RVA: 0x000093AC File Offset: 0x000075AC
		public ResolvedParameter(string name)
			: base(typeof(TParameter), name)
		{
		}
	}
}
