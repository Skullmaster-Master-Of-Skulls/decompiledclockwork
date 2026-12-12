using System;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// An implementation of <see cref="T:Microsoft.Practices.Unity.ResolverOverride" /> that
	/// acts as a decorator over another <see cref="T:Microsoft.Practices.Unity.ResolverOverride" />.
	/// This checks to see if the current type being built is the
	/// right one before checking the inner <see cref="T:Microsoft.Practices.Unity.ResolverOverride" />.
	/// </summary>
	// Token: 0x02000079 RID: 121
	public class TypeBasedOverride : ResolverOverride
	{
		/// <summary>
		/// Create an instance of <see cref="T:Microsoft.Practices.Unity.TypeBasedOverride" />
		/// </summary>
		/// <param name="targetType">Type to check for.</param>
		/// <param name="innerOverride">Inner override to check after type matches.</param>
		// Token: 0x06000202 RID: 514 RVA: 0x00007432 File Offset: 0x00005632
		public TypeBasedOverride(Type targetType, ResolverOverride innerOverride)
		{
			Guard.ArgumentNotNull(targetType, "targetType");
			Guard.ArgumentNotNull(innerOverride, "innerOverride");
			this.targetType = targetType;
			this.innerOverride = innerOverride;
		}

		/// <summary>
		/// Return a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> that can be used to give a value
		/// for the given desired dependency.
		/// </summary>
		/// <param name="context">Current build context.</param>
		/// <param name="dependencyType">Type of dependency desired.</param>
		/// <returns>a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> object if this override applies, null if not.</returns>
		// Token: 0x06000203 RID: 515 RVA: 0x00007460 File Offset: 0x00005660
		public override IDependencyResolverPolicy GetResolver(IBuilderContext context, Type dependencyType)
		{
			Guard.ArgumentNotNull(context, "context");
			BuildOperation buildOperation = context.CurrentOperation as BuildOperation;
			if (buildOperation != null && buildOperation.TypeBeingConstructed == this.targetType)
			{
				return this.innerOverride.GetResolver(context, dependencyType);
			}
			return null;
		}

		// Token: 0x04000075 RID: 117
		private readonly Type targetType;

		// Token: 0x04000076 RID: 118
		private readonly ResolverOverride innerOverride;
	}
}
