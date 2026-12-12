using System;

namespace System.Data.Entity.Migrations.Infrastructure
{
	/// <summary>
	/// Base class for loggers that can be used for the migrations process.
	/// </summary>
	// Token: 0x020006D7 RID: 1751
	public abstract class MigrationsLogger : MarshalByRefObject
	{
		/// <summary>
		/// Logs an informational message.
		/// </summary>
		/// <param name="message"> The message to be logged. </param>
		// Token: 0x0600464F RID: 17999
		public abstract void Info(string message);

		/// <summary>
		/// Logs a warning that the user should be made aware of.
		/// </summary>
		/// <param name="message"> The message to be logged. </param>
		// Token: 0x06004650 RID: 18000
		public abstract void Warning(string message);

		/// <summary>
		/// Logs some additional information that should only be presented to the user if they request verbose output.
		/// </summary>
		/// <param name="message"> The message to be logged. </param>
		// Token: 0x06004651 RID: 18001
		public abstract void Verbose(string message);
	}
}
