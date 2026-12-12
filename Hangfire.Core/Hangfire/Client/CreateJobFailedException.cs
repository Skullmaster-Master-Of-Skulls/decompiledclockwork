using System;

namespace Hangfire.Client
{
	/// <summary>
	/// The exception that is thrown when a <see cref="T:Hangfire.BackgroundJobClient" /> class instance
	/// could not create a job due to another exception was thrown.
	/// </summary>
	// Token: 0x0200010F RID: 271
	[Obsolete("Please use the `BackgroundJobClientException` instead. Will be removed in 2.0.0.")]
	public class CreateJobFailedException : Exception
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.Client.CreateJobFailedException" />
		/// class with a specified error message and a reference to the
		/// inner exception that is the cause of this exception.
		/// </summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="inner">The exception that is the cause of this exception, not null.</param>
		// Token: 0x060006FE RID: 1790 RVA: 0x00017498 File Offset: 0x00015698
		public CreateJobFailedException(string message, Exception inner)
			: base(message, inner)
		{
		}
	}
}
