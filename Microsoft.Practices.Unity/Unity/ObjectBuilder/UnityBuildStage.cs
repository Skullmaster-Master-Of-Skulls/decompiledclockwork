using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Practices.Unity.ObjectBuilder
{
	/// <summary>
	/// The build stages we use in the Unity container
	/// strategy pipeline.
	/// </summary>
	// Token: 0x020000A2 RID: 162
	public enum UnityBuildStage
	{
		/// <summary>
		/// First stage. By default, nothing happens here.
		/// </summary>
		// Token: 0x040000A4 RID: 164
		Setup,
		/// <summary>
		/// Second stage. Type mapping occurs here.
		/// </summary>
		// Token: 0x040000A5 RID: 165
		TypeMapping,
		/// <summary>
		/// Third stage. lifetime managers are checked here,
		/// and if they're available the rest of the pipeline is skipped.
		/// </summary>
		// Token: 0x040000A6 RID: 166
		Lifetime,
		/// <summary>
		/// Fourth stage. Reflection over constructors, properties, etc. is
		/// performed here.
		/// </summary>
		// Token: 0x040000A7 RID: 167
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "PreCreation", Justification = "Kept for backward compatibility with ObjectBuilder")]
		PreCreation,
		/// <summary>
		/// Fifth stage. Instance creation happens here.
		/// </summary>
		// Token: 0x040000A8 RID: 168
		Creation,
		/// <summary>
		/// Sixth stage. Property sets and method injection happens here.
		/// </summary>
		// Token: 0x040000A9 RID: 169
		Initialization,
		/// <summary>
		/// Seventh and final stage. By default, nothing happens here.
		/// </summary>
		// Token: 0x040000AA RID: 170
		PostInitialization
	}
}
