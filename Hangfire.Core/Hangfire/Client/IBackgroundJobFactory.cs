using System;
using Hangfire.Annotations;

namespace Hangfire.Client
{
	/// <summary>
	/// This interface acts as extensibility point for the process
	/// of job creation. See the default implementation in the
	/// <see cref="T:Hangfire.Client.BackgroundJobFactory" /> class.
	/// </summary>
	// Token: 0x0200010E RID: 270
	public interface IBackgroundJobFactory
	{
		/// <summary>
		/// Runs the process of job creation with the specified context.
		/// </summary>
		// Token: 0x060006FD RID: 1789
		[CanBeNull]
		BackgroundJob Create([NotNull] CreateContext context);
	}
}
