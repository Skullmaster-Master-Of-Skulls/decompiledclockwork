using System;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// A convenience version of <see cref="T:Microsoft.Practices.Unity.DependencyOverride" /> that lets you
	/// specify the dependency type using generic syntax.
	/// </summary>
	/// <typeparam name="T">Type of the dependency to override.</typeparam>
	// Token: 0x02000011 RID: 17
	public class DependencyOverride<T> : DependencyOverride
	{
		/// <summary>
		/// Construct a new <see cref="T:Microsoft.Practices.Unity.DependencyOverride`1" /> object that will
		/// override the given dependency, and pass the given value.
		/// </summary>
		// Token: 0x06000037 RID: 55 RVA: 0x0000282E File Offset: 0x00000A2E
		public DependencyOverride(object dependencyValue)
			: base(typeof(T), dependencyValue)
		{
		}
	}
}
