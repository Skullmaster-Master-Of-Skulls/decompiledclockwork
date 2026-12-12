using System;
using Hangfire.Annotations;

namespace Hangfire.Server
{
	/// <summary>
	/// Provides methods for defining processes that will be executed in a
	/// background thread by <see cref="T:Hangfire.Server.BackgroundProcessingServer" />.
	/// </summary>
	///
	/// <remarks>
	/// Needs a wait.
	/// Cancellation token
	/// Connection disposal
	/// </remarks>
	///
	/// <seealso cref="T:Hangfire.Server.BackgroundProcessingServer" />
	// Token: 0x02000072 RID: 114
	public interface IBackgroundProcess : IServerProcess
	{
		/// <summary>
		///
		/// </summary>
		/// <param name="context">Context for a background process.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="context" /> is null.</exception>
		// Token: 0x060003B4 RID: 948
		void Execute([NotNull] BackgroundProcessContext context);
	}
}
