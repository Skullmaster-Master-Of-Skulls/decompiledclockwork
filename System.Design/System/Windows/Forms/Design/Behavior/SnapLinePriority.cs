using System;

namespace System.Windows.Forms.Design.Behavior
{
	/// <summary>Specifies the relative importance of a snapline.</summary>
	// Token: 0x0200038F RID: 911
	public enum SnapLinePriority
	{
		/// <summary>The lowest priority category.</summary>
		// Token: 0x04001B18 RID: 6936
		Low = 1,
		/// <summary>The middle priority category.</summary>
		// Token: 0x04001B19 RID: 6937
		Medium,
		/// <summary>The highest priority category.</summary>
		// Token: 0x04001B1A RID: 6938
		High,
		/// <summary>The priority category that is equivalent to the highest priority of all the current snaplines. Indicates that this category of snapline should always be active.</summary>
		// Token: 0x04001B1B RID: 6939
		Always
	}
}
