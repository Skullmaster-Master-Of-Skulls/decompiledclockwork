using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// A <see cref="T:Microsoft.Practices.Unity.InjectionParameterValue" /> that lets you specify that
	/// an instance of a generic type parameter should be resolved, providing the <see langword="null" />
	/// value if resolving fails.
	/// </summary>
	// Token: 0x02000017 RID: 23
	public class OptionalGenericParameter : GenericParameterBase
	{
		/// <summary>
		/// Create a new <see cref="T:Microsoft.Practices.Unity.GenericParameter" /> instance that specifies
		/// that the given named generic parameter should be resolved.
		/// </summary>
		/// <param name="genericParameterName">The generic parameter name to resolve.</param>
		// Token: 0x06000052 RID: 82 RVA: 0x00002E1E File Offset: 0x0000101E
		public OptionalGenericParameter(string genericParameterName)
			: base(genericParameterName)
		{
		}

		/// <summary>
		/// Create a new <see cref="T:Microsoft.Practices.Unity.GenericParameter" /> instance that specifies
		/// that the given named generic parameter should be resolved.
		/// </summary>
		/// <param name="genericParameterName">The generic parameter name to resolve.</param>
		/// <param name="resolutionKey">name to use when looking up in the container.</param>
		// Token: 0x06000053 RID: 83 RVA: 0x00002E27 File Offset: 0x00001027
		public OptionalGenericParameter(string genericParameterName, string resolutionKey)
			: base(genericParameterName, resolutionKey)
		{
		}

		/// <summary>
		/// Return a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> instance that will
		/// return this types value for the parameter.
		/// </summary>
		/// <param name="typeToResolve">The actual type to resolve.</param>
		/// <param name="resolutionKey">The resolution key.</param>
		/// <returns>The <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" />.</returns>
		// Token: 0x06000054 RID: 84 RVA: 0x00002E31 File Offset: 0x00001031
		protected override IDependencyResolverPolicy DoGetResolverPolicy(Type typeToResolve, string resolutionKey)
		{
			return new OptionalDependencyResolverPolicy(typeToResolve, resolutionKey);
		}
	}
}
