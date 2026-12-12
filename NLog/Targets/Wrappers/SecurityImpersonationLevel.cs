using System;

namespace NLog.Targets.Wrappers
{
	/// <summary>
	/// Impersonation level.
	/// </summary>
	// Token: 0x02000185 RID: 389
	public enum SecurityImpersonationLevel
	{
		/// <summary>
		/// Anonymous Level.
		/// </summary>
		// Token: 0x0400041E RID: 1054
		Anonymous,
		/// <summary>
		/// Identification Level.
		/// </summary>
		// Token: 0x0400041F RID: 1055
		Identification,
		/// <summary>
		/// Impersonation Level.
		/// </summary>
		// Token: 0x04000420 RID: 1056
		Impersonation,
		/// <summary>
		/// Delegation Level.
		/// </summary>
		// Token: 0x04000421 RID: 1057
		Delegation
	}
}
