using System;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Specifies an activation state of the 3D annotation.
	/// </summary>
	// Token: 0x020000C8 RID: 200
	public enum Pdf3DActivationState
	{
		/// <summary>
		/// Represents that the state in which the artwork has been read and a run-time instance of 
		/// the artwork has been created. In this state, it can be rendered but script-driven 
		/// real-time modifications (that is, animations) are disabled.
		/// </summary>
		// Token: 0x04000696 RID: 1686
		Instantiated,
		/// <summary>
		/// Represents that the artwork is instantiated, and it is being modified in real time to 
		/// achieve some animation effect. In the case of keyframe animation, the artwork is 
		/// live while it is playing and then reverts to an instantiated state when playing 
		/// completes or is stopped.
		/// </summary>
		// Token: 0x04000697 RID: 1687
		Live
	}
}
