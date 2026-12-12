using System;
using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// Base class for return of selector policies that need
	/// to keep track of a set of parameter resolvers.
	/// </summary>
	// Token: 0x02000051 RID: 81
	public class SelectedMemberWithParameters
	{
		/// <summary>
		/// Adds the parameter resolver. Resolvers are assumed
		/// to be in the order of the parameters to the member.
		/// </summary>
		/// <param name="newResolver">The new resolver.</param>
		// Token: 0x06000150 RID: 336 RVA: 0x000047C5 File Offset: 0x000029C5
		public void AddParameterResolver(IDependencyResolverPolicy newResolver)
		{
			this.parameterResolvers.Add(newResolver);
		}

		/// <summary>
		/// Gets the parameter resolvers.
		/// </summary>
		/// <returns>An array with the parameter resolvers.</returns>
		// Token: 0x06000151 RID: 337 RVA: 0x000047D3 File Offset: 0x000029D3
		public IDependencyResolverPolicy[] GetParameterResolvers()
		{
			return this.parameterResolvers.ToArray();
		}

		// Token: 0x04000044 RID: 68
		private readonly List<IDependencyResolverPolicy> parameterResolvers = new List<IDependencyResolverPolicy>();
	}
}
