using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// An implementation of <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> that
	/// calls back into the build chain to build up the dependency, passing
	/// a type given at compile time as its build key.
	/// </summary>
	// Token: 0x0200006D RID: 109
	public class FixedTypeResolverPolicy : IDependencyResolverPolicy, IBuilderPolicy
	{
		/// <summary>
		/// Create a new instance storing the given type.
		/// </summary>
		/// <param name="typeToBuild">Type to resolve.</param>
		// Token: 0x060001CA RID: 458 RVA: 0x00006A8A File Offset: 0x00004C8A
		public FixedTypeResolverPolicy(Type typeToBuild)
		{
			this.keyToBuild = new NamedTypeBuildKey(typeToBuild);
		}

		/// <summary>
		/// Get the value for a dependency.
		/// </summary>
		/// <param name="context">Current build context.</param>
		/// <returns>The value for the dependency.</returns>
		// Token: 0x060001CB RID: 459 RVA: 0x00006A9E File Offset: 0x00004C9E
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation is done via Guard class")]
		public object Resolve(IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			return context.NewBuildUp(this.keyToBuild);
		}

		// Token: 0x0400006A RID: 106
		private readonly NamedTypeBuildKey keyToBuild;
	}
}
