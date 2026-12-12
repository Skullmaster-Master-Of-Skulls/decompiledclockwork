using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// A convenience form of <see cref="T:Microsoft.Practices.Unity.ParameterOverride" /> that lets you
	/// specify multiple parameter overrides in one shot rather than having
	/// to construct multiple objects.
	/// </summary>
	// Token: 0x02000032 RID: 50
	[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "Not really a collection, only implements IEnumerable to get convenient initialization syntax.")]
	public class ParameterOverrides : OverrideCollection<ParameterOverride, string, object>
	{
		/// <summary>
		/// When implemented in derived classes, this method is called from the <see cref="M:Microsoft.Practices.Unity.OverrideCollection`3.Add(`1,`2)" />
		/// method to create the actual <see cref="T:Microsoft.Practices.Unity.ResolverOverride" /> objects.
		/// </summary>
		/// <param name="key">Key value to create the resolver.</param>
		/// <param name="value">Value to store in the resolver.</param>
		/// <returns>The created <see cref="T:Microsoft.Practices.Unity.ResolverOverride" />.</returns>
		// Token: 0x060000B7 RID: 183 RVA: 0x000037E0 File Offset: 0x000019E0
		protected override ParameterOverride MakeOverride(string key, object value)
		{
			return new ParameterOverride(key, value);
		}
	}
}
