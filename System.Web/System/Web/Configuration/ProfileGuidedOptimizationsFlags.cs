using System;

namespace System.Web.Configuration
{
	/// <summary>Specifies the optimization mode for an application deployment environment.</summary>
	// Token: 0x02000731 RID: 1841
	[Flags]
	public enum ProfileGuidedOptimizationsFlags
	{
		/// <summary>No optimizations are performed based on the deployment environment of the application.</summary>
		// Token: 0x04002F2D RID: 12077
		None = 0,
		/// <summary>All optimizations are performed based on the deployment environment of the application.</summary>
		// Token: 0x04002F2E RID: 12078
		All = 1
	}
}
