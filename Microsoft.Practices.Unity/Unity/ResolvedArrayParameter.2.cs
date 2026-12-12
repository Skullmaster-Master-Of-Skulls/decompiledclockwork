using System;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// A generic version of <see cref="T:Microsoft.Practices.Unity.ResolvedArrayParameter" /> for convenience
	/// when creating them by hand.
	/// </summary>
	/// <typeparam name="TElement">Type of the elements for the array of the parameter.</typeparam>
	// Token: 0x02000089 RID: 137
	public class ResolvedArrayParameter<TElement> : ResolvedArrayParameter
	{
		/// <summary>
		/// Construct a new <see cref="T:Microsoft.Practices.Unity.ResolvedArrayParameter`1" /> that
		/// resolves to the given element generic type with the given element values.
		/// </summary>
		/// <param name="elementValues">The values for the elements, that will
		/// be converted to <see cref="T:Microsoft.Practices.Unity.InjectionParameterValue" /> objects.</param>
		// Token: 0x06000280 RID: 640 RVA: 0x000084FF File Offset: 0x000066FF
		public ResolvedArrayParameter(params object[] elementValues)
			: base(typeof(TElement[]), typeof(TElement), elementValues)
		{
		}
	}
}
