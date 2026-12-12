using System;

namespace Hangfire.Common
{
	/// <summary>
	/// The exception that is thrown when a job could not
	/// be loaded from the storage due to missing or incorrect 
	/// information about its type or method.
	/// </summary>
	// Token: 0x020000ED RID: 237
	public class JobLoadException : Exception
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.Common.JobLoadException" />
		/// class with a given message and information about inner exception.
		/// </summary>
		// Token: 0x06000657 RID: 1623 RVA: 0x00015F88 File Offset: 0x00014188
		public JobLoadException(string message, Exception inner)
			: base(message, inner)
		{
		}
	}
}
