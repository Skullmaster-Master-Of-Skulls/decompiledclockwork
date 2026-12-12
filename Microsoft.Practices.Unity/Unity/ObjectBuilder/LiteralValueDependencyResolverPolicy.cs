using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity.ObjectBuilder
{
	/// <summary>
	/// A <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> implementation that returns
	/// the value set in the constructor.
	/// </summary>
	// Token: 0x02000094 RID: 148
	public class LiteralValueDependencyResolverPolicy : IDependencyResolverPolicy, IBuilderPolicy
	{
		/// <summary>
		/// Create a new instance of <see cref="T:Microsoft.Practices.Unity.ObjectBuilder.LiteralValueDependencyResolverPolicy" />
		/// which will return the given value when resolved.
		/// </summary>
		/// <param name="dependencyValue">The value to return.</param>
		// Token: 0x060002AD RID: 685 RVA: 0x000088E2 File Offset: 0x00006AE2
		public LiteralValueDependencyResolverPolicy(object dependencyValue)
		{
			this.dependencyValue = dependencyValue;
		}

		/// <summary>
		/// Get the value for a dependency.
		/// </summary>
		/// <param name="context">Current build context.</param>
		/// <returns>The value for the dependency.</returns>
		// Token: 0x060002AE RID: 686 RVA: 0x000088F1 File Offset: 0x00006AF1
		public object Resolve(IBuilderContext context)
		{
			return this.dependencyValue;
		}

		// Token: 0x04000093 RID: 147
		private object dependencyValue;
	}
}
