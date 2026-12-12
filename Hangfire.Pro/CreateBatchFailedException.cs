using System;
using Hangfire.Annotations;

namespace Hangfire
{
	/// <summary>
	/// The exception that is thrown when a <see cref="T:Hangfire.BatchJobClient" /> class instance
	/// can not create a batch due to an exception.
	/// </summary>
	// Token: 0x02000008 RID: 8
	[Serializable]
	public class CreateBatchFailedException : Exception
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.CreateBatchFailedException" />
		/// class with a specified error message and a reference to the
		/// inner exception that is the cause of this exception.
		/// </summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="inner">The exception that is the cause of this exception, not null.</param>
		// Token: 0x0600002E RID: 46 RVA: 0x00002ED4 File Offset: 0x000010D4
		public CreateBatchFailedException([NotNull] string message, [NotNull] Exception inner)
			: base(message, inner)
		{
		}
	}
}
