using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// Base class for all override objects passed in the
	/// <see cref="M:Microsoft.Practices.Unity.IUnityContainer.Resolve(System.Type,System.String,Microsoft.Practices.Unity.ResolverOverride[])" /> method.
	/// </summary>
	// Token: 0x0200000D RID: 13
	public abstract class ResolverOverride
	{
		/// <summary>
		/// Return a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> that can be used to give a value
		/// for the given desired dependency.
		/// </summary>
		/// <param name="context">Current build context.</param>
		/// <param name="dependencyType">Type of dependency desired.</param>
		/// <returns>a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> object if this override applies, null if not.</returns>
		// Token: 0x0600001F RID: 31
		public abstract IDependencyResolverPolicy GetResolver(IBuilderContext context, Type dependencyType);

		/// <summary>
		/// Wrap this resolver in one that verifies the type of the object being built.
		/// This allows you to narrow any override down to a specific type easily.
		/// </summary>
		/// <typeparam name="T">Type to constrain the override to.</typeparam>
		/// <returns>The new override.</returns>
		// Token: 0x06000020 RID: 32 RVA: 0x000025E0 File Offset: 0x000007E0
		[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "As designed")]
		public ResolverOverride OnType<T>()
		{
			return new TypeBasedOverride<T>(this);
		}

		/// <summary>
		/// Wrap this resolver in one that verifies the type of the object being built.
		/// This allows you to narrow any override down to a specific type easily.
		/// </summary>
		/// <param name="typeToOverride">Type to constrain the override to.</param>
		/// <returns>The new override.</returns>
		// Token: 0x06000021 RID: 33 RVA: 0x000025E8 File Offset: 0x000007E8
		public ResolverOverride OnType(Type typeToOverride)
		{
			return new TypeBasedOverride(typeToOverride, this);
		}
	}
}
