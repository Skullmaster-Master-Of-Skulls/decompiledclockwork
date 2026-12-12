using System;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Specifies the available states upon deactivating a 3D annotation. 
	/// </summary>
	// Token: 0x020000CB RID: 203
	public enum Pdf3DDeactivationState
	{
		/// <summary>
		/// Represents the initial state of the artwork before it has been used in any way.
		/// </summary>
		// Token: 0x040006A1 RID: 1697
		Uninstantiated,
		/// <summary>
		/// Represents that the state in which the artwork has been read and a run-time instance of 
		/// the artwork has been created. In this state, it can be rendered but script-driven 
		/// real-time modifications (that is, animations) are disabled.
		/// </summary>
		// Token: 0x040006A2 RID: 1698
		Instantiated,
		/// <summary>
		/// Represents that the artwork is instantiated, and it is being modified in real time to 
		/// achieve some animation effect. In the case of keyframe animation, the artwork is 
		/// live while it is playing and then reverts to an instantiated state when playing 
		/// completes or is stopped.
		/// </summary>
		// Token: 0x040006A3 RID: 1699
		Live
	}
}
