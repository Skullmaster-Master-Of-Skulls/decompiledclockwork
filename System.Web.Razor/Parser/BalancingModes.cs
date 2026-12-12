using System;

namespace System.Web.Razor.Parser
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
	// Token: 0x02000034 RID: 52
	[Flags]
	public enum BalancingModes
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x0400008A RID: 138
		None = 0,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x0400008B RID: 139
		BacktrackOnFailure = 1,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x0400008C RID: 140
		NoErrorOnFailure = 2,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x0400008D RID: 141
		AllowCommentsAndTemplates = 4,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x0400008E RID: 142
		AllowEmbeddedTransitions = 8
	}
}
