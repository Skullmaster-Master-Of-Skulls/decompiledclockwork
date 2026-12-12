using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// Base class for objects that can be used to configure what
	/// class members get injected by the container.
	/// </summary>
	// Token: 0x02000018 RID: 24
	public abstract class InjectionMember
	{
		/// <summary>
		/// Add policies to the <paramref name="policies" /> to configure the
		/// container to call this constructor with the appropriate parameter values.
		/// </summary>
		/// <param name="typeToCreate">Type to register.</param>
		/// <param name="policies">Policy list to add policies to.</param>
		// Token: 0x06000055 RID: 85 RVA: 0x00002E3A File Offset: 0x0000103A
		public void AddPolicies(Type typeToCreate, IPolicyList policies)
		{
			this.AddPolicies(null, typeToCreate, null, policies);
		}

		/// <summary>
		/// Add policies to the <paramref name="policies" /> to configure the
		/// container to call this constructor with the appropriate parameter values.
		/// </summary>
		/// <param name="serviceType">Type of interface being registered. If no interface,
		/// this will be null.</param>
		/// <param name="implementationType">Type of concrete type being registered.</param>
		/// <param name="name">Name used to resolve the type object.</param>
		/// <param name="policies">Policy list to add policies to.</param>
		// Token: 0x06000056 RID: 86
		public abstract void AddPolicies(Type serviceType, Type implementationType, string name, IPolicyList policies);
	}
}
