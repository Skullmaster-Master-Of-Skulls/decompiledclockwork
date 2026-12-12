using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// An <see cref="T:Microsoft.Practices.Unity.DependencyResolutionAttribute" /> used to mark a dependency
	/// as optional - the container will try to resolve it, and return null
	/// if the resolution fails rather than throw.
	/// </summary>
	// Token: 0x0200000C RID: 12
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter, AllowMultiple = false)]
	public sealed class OptionalDependencyAttribute : DependencyResolutionAttribute
	{
		/// <summary>
		/// Construct a new <see cref="T:Microsoft.Practices.Unity.OptionalDependencyAttribute" /> object.
		/// </summary>
		// Token: 0x0600001B RID: 27 RVA: 0x000025B2 File Offset: 0x000007B2
		public OptionalDependencyAttribute()
			: this(null)
		{
		}

		/// <summary>
		/// Construct a new <see cref="T:Microsoft.Practices.Unity.OptionalDependencyAttribute" /> object that
		/// specifies a named dependency.
		/// </summary>
		/// <param name="name">Name of the dependency.</param>
		// Token: 0x0600001C RID: 28 RVA: 0x000025BB File Offset: 0x000007BB
		public OptionalDependencyAttribute(string name)
		{
			this.name = name;
		}

		/// <summary>
		/// Name of the dependency.
		/// </summary>
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600001D RID: 29 RVA: 0x000025CA File Offset: 0x000007CA
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>
		/// Create an instance of <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> that
		/// will be used to get the value for the member this attribute is
		/// applied to.
		/// </summary>
		/// <param name="typeToResolve">Type of parameter or property that
		/// this attribute is decoration.</param>
		/// <returns>The resolver object.</returns>
		// Token: 0x0600001E RID: 30 RVA: 0x000025D2 File Offset: 0x000007D2
		public override IDependencyResolverPolicy CreateResolver(Type typeToResolve)
		{
			return new OptionalDependencyResolverPolicy(typeToResolve, this.name);
		}

		// Token: 0x04000008 RID: 8
		private readonly string name;
	}
}
