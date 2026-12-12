using System;

namespace Google.Apis.Logging
{
	/// <summary>
	/// The supported logging levels.
	/// </summary>
	// Token: 0x0200001B RID: 27
	public enum LogLevel
	{
		/// <summary>
		/// A value lower than all logging levels.
		/// </summary>
		// Token: 0x04000031 RID: 49
		All,
		/// <summary>
		/// Debug logging.
		/// </summary>
		// Token: 0x04000032 RID: 50
		Debug = 100,
		/// <summary>
		/// Info logging.
		/// </summary>
		// Token: 0x04000033 RID: 51
		Info = 200,
		/// <summary>
		/// Warning logging.
		/// </summary>
		// Token: 0x04000034 RID: 52
		Warning = 300,
		/// <summary>
		/// Error logging.
		/// </summary>
		// Token: 0x04000035 RID: 53
		Error = 400,
		/// <summary>
		/// A value higher than all logging levels.
		/// </summary>
		// Token: 0x04000036 RID: 54
		None = 1000
	}
}
