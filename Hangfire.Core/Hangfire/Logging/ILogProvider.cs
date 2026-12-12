using System;

namespace Hangfire.Logging
{
	/// <summary>
	/// Represents a way to get a <see cref="T:Hangfire.Logging.ILog" />
	/// </summary>
	// Token: 0x0200011A RID: 282
	public interface ILogProvider
	{
		// Token: 0x06000747 RID: 1863
		ILog GetLogger(string name);
	}
}
