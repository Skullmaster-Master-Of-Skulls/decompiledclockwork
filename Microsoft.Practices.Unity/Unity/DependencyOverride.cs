using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// A <see cref="T:Microsoft.Practices.Unity.ResolverOverride" /> class that overrides
	/// the value injected whenever there is a dependency of the
	/// given type, regardless of where it appears in the object graph.
	/// </summary>
	// Token: 0x02000010 RID: 16
	public class DependencyOverride : ResolverOverride
	{
		/// <summary>
		/// Create an instance of <see cref="T:Microsoft.Practices.Unity.DependencyOverride" /> to override
		/// the given type with the given value.
		/// </summary>
		/// <param name="typeToConstruct">Type of the dependency.</param>
		/// <param name="dependencyValue">Value to use.</param>
		// Token: 0x06000035 RID: 53 RVA: 0x000027EB File Offset: 0x000009EB
		public DependencyOverride(Type typeToConstruct, object dependencyValue)
		{
			this.typeToConstruct = typeToConstruct;
			this.dependencyValue = InjectionParameterValue.ToParameter(dependencyValue);
		}

		/// <summary>
		/// Return a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> that can be used to give a value
		/// for the given desired dependency.
		/// </summary>
		/// <param name="context">Current build context.</param>
		/// <param name="dependencyType">Type of dependency desired.</param>
		/// <returns>a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> object if this override applies, null if not.</returns>
		// Token: 0x06000036 RID: 54 RVA: 0x00002808 File Offset: 0x00000A08
		public override IDependencyResolverPolicy GetResolver(IBuilderContext context, Type dependencyType)
		{
			IDependencyResolverPolicy dependencyResolverPolicy = null;
			if (dependencyType == this.typeToConstruct)
			{
				dependencyResolverPolicy = this.dependencyValue.GetResolverPolicy(dependencyType);
			}
			return dependencyResolverPolicy;
		}

		// Token: 0x0400000E RID: 14
		private readonly InjectionParameterValue dependencyValue;

		// Token: 0x0400000F RID: 15
		private readonly Type typeToConstruct;
	}
}
