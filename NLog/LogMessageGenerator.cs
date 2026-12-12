using System;

namespace NLog
{
	/// <summary>
	/// Returns a log message. Used to defer calculation of 
	/// the log message until it's actually needed.
	/// </summary>
	/// <returns>Log message.</returns>
	// Token: 0x02000128 RID: 296
	// (Invoke) Token: 0x06000A67 RID: 2663
	public delegate string LogMessageGenerator();
}
