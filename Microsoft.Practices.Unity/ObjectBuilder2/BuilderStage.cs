using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// Enumeration to represent the object builder stages.
	/// </summary>
	/// <remarks>
	/// The order of the values in the enumeration is the order in which the stages are run.
	/// </remarks>
	// Token: 0x02000047 RID: 71
	public enum BuilderStage
	{
		/// <summary>
		/// Strategies in this stage run before creation. Typical work done in this stage might
		/// include strategies that use reflection to set policies into the context that other
		/// strategies would later use.
		/// </summary>
		// Token: 0x0400003D RID: 61
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", Justification = "Backwards compatibility")]
		PreCreation,
		/// <summary>
		/// Strategies in this stage create objects. Typically you will only have a single policy-driven
		/// creation strategy in this stage.
		/// </summary>
		// Token: 0x0400003E RID: 62
		Creation,
		/// <summary>
		/// Strategies in this stage work on created objects. Typical work done in this stage might
		/// include setter injection and method calls.
		/// </summary>
		// Token: 0x0400003F RID: 63
		Initialization,
		/// <summary>
		/// Strategies in this stage work on objects that are already initialized. Typical work done in
		/// this stage might include looking to see if the object implements some notification interface
		/// to discover when its initialization stage has been completed.
		/// </summary>
		// Token: 0x04000040 RID: 64
		PostInitialization
	}
}
