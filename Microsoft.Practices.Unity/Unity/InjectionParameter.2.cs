using System;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// A generic version of <see cref="T:Microsoft.Practices.Unity.InjectionParameter" /> that makes it a
	/// little easier to specify the type of the parameter.
	/// </summary>
	/// <typeparam name="TParameter">Type of parameter.</typeparam>
	// Token: 0x02000086 RID: 134
	public class InjectionParameter<TParameter> : InjectionParameter
	{
		/// <summary>
		/// Create a new <see cref="T:Microsoft.Practices.Unity.InjectionParameter`1" />.
		/// </summary>
		/// <param name="parameterValue">Value for the parameter.</param>
		// Token: 0x06000270 RID: 624 RVA: 0x000080F8 File Offset: 0x000062F8
		public InjectionParameter(TParameter parameterValue)
			: base(typeof(TParameter), parameterValue)
		{
		}
	}
}
