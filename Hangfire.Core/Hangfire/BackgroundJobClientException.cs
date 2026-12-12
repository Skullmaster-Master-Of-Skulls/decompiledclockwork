using System;
using Hangfire.Client;

namespace Hangfire
{
	/// <summary>
	/// The exception that is thrown when an instance of the class that 
	/// implements the <see cref="T:Hangfire.IBackgroundJobClient" /> interface is unable
	/// to perform an operation due to an error.
	/// </summary>
	// Token: 0x02000015 RID: 21
	public class BackgroundJobClientException : CreateJobFailedException
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.BackgroundJobClientException" />
		/// class with a specified error message and a reference to the inner exception
		/// that is the cause of this exception.
		/// </summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="inner">The exception that is the cause of this exception, not null.</param>
		// Token: 0x060000A1 RID: 161 RVA: 0x00003ED4 File Offset: 0x000020D4
		public BackgroundJobClientException(string message, Exception inner)
			: base(message, inner)
		{
		}
	}
}
