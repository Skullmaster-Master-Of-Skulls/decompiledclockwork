using System;

namespace log4net.Util
{
	/// <summary>
	/// Delegate type used for LogicalThreadContextStack's callbacks.
	/// </summary>
	// Token: 0x020000FE RID: 254
	// (Invoke) Token: 0x06000754 RID: 1876
	public delegate void TwoArgAction<T1, T2>(T1 t1, T2 t2);
}
