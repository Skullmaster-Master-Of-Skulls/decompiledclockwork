using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// A builder policy used to create lifetime policy instances.
	/// Used by the LifetimeStrategy when instantiating open
	/// generic types.
	/// </summary>
	// Token: 0x02000070 RID: 112
	public interface ILifetimeFactoryPolicy : IBuilderPolicy
	{
		/// <summary>
		/// Create a new instance of <see cref="T:Microsoft.Practices.ObjectBuilder2.ILifetimePolicy" />.
		/// </summary>
		/// <returns>The new instance.</returns>
		// Token: 0x060001D0 RID: 464
		ILifetimePolicy CreateLifetimePolicy();

		/// <summary>
		/// The type of Lifetime manager that will be created by this factory.
		/// </summary>
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060001D1 RID: 465
		Type LifetimeType { get; }
	}
}
