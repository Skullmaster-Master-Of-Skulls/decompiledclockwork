using System;

namespace NLog.Conditions
{
	/// <summary>
	/// Relational operators used in conditions.
	/// </summary>
	// Token: 0x0200003B RID: 59
	internal enum ConditionRelationalOperator
	{
		/// <summary>
		/// Equality (==).
		/// </summary>
		// Token: 0x04000044 RID: 68
		Equal,
		/// <summary>
		/// Inequality (!=).
		/// </summary>
		// Token: 0x04000045 RID: 69
		NotEqual,
		/// <summary>
		/// Less than (&lt;).
		/// </summary>
		// Token: 0x04000046 RID: 70
		Less,
		/// <summary>
		/// Greater than (&gt;).
		/// </summary>
		// Token: 0x04000047 RID: 71
		Greater,
		/// <summary>
		/// Less than or equal (&lt;=).
		/// </summary>
		// Token: 0x04000048 RID: 72
		LessOrEqual,
		/// <summary>
		/// Greater than or equal (&gt;=).
		/// </summary>
		// Token: 0x04000049 RID: 73
		GreaterOrEqual
	}
}
