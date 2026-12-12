using System;
using NLog.Config;

namespace NLog.Internal
{
	/// <summary>
	/// Supports object initialization and termination.
	/// </summary>
	// Token: 0x02000094 RID: 148
	internal interface ISupportsInitialize
	{
		/// <summary>
		/// Initializes this instance.
		/// </summary>
		/// <param name="configuration">The configuration.</param>
		// Token: 0x060004C2 RID: 1218
		void Initialize(LoggingConfiguration configuration);

		/// <summary>
		/// Closes this instance.
		/// </summary>
		// Token: 0x060004C3 RID: 1219
		void Close();
	}
}
