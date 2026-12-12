using System;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// A convenience version of <see cref="T:Microsoft.Practices.Unity.TypeBasedOverride" /> that lets you
	/// specify the type to construct via generics syntax.
	/// </summary>
	/// <typeparam name="T">Type to check for.</typeparam>
	// Token: 0x0200007A RID: 122
	public class TypeBasedOverride<T> : TypeBasedOverride
	{
		/// <summary>
		/// Create an instance of <see cref="T:Microsoft.Practices.Unity.TypeBasedOverride`1" />.
		/// </summary>
		/// <param name="innerOverride">Inner override to check after type matches.</param>
		// Token: 0x06000204 RID: 516 RVA: 0x000074A4 File Offset: 0x000056A4
		public TypeBasedOverride(ResolverOverride innerOverride)
			: base(typeof(T), innerOverride)
		{
		}
	}
}
