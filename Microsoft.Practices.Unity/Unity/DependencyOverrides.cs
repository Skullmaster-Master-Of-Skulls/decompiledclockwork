using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// A convenience form of <see cref="T:Microsoft.Practices.Unity.DependencyOverride" /> that lets you
	/// specify multiple parameter overrides in one shot rather than having
	/// to construct multiple objects.
	/// </summary>
	/// <remarks>
	/// This class isn't really a collection, it just implements IEnumerable
	/// so that we get use of the nice C# collection initializer syntax.
	/// </remarks>
	// Token: 0x02000013 RID: 19
	[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "Not really a collection, only implements IEnumerable to get convenient initialization syntax.")]
	public class DependencyOverrides : OverrideCollection<DependencyOverride, Type, object>
	{
		/// <summary>
		/// When implemented in derived classes, this method is called from the <see cref="M:Microsoft.Practices.Unity.OverrideCollection`3.Add(`1,`2)" />
		/// method to create the actual <see cref="T:Microsoft.Practices.Unity.ResolverOverride" /> objects.
		/// </summary>
		/// <param name="key">Key value to create the resolver.</param>
		/// <param name="value">Value to store in the resolver.</param>
		/// <returns>The created <see cref="T:Microsoft.Practices.Unity.ResolverOverride" />.</returns>
		// Token: 0x0600003E RID: 62 RVA: 0x000029DF File Offset: 0x00000BDF
		protected override DependencyOverride MakeOverride(Type key, object value)
		{
			return new DependencyOverride(key, value);
		}
	}
}
