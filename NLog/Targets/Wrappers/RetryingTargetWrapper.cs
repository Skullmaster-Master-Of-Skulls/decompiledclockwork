using System;
using System.ComponentModel;
using System.Threading;
using NLog.Common;

namespace NLog.Targets.Wrappers
{
	/// <summary>
	/// Retries in case of write error.
	/// </summary>
	/// <seealso href="https://github.com/nlog/nlog/wiki/RetryingWrapper-target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>This example causes each write attempt to be repeated 3 times, 
	/// sleeping 1 second between attempts if first one fails.</p>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/RetryingWrapper/NLog.config" />
	/// <p>
	/// The above examples assume just one target and a single rule. See below for
	/// a programmatic configuration that's equivalent to the above config file:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/RetryingWrapper/Simple/Example.cs" />
	/// </example>
	// Token: 0x02000183 RID: 387
	[Target("RetryingWrapper", IsWrapper = true)]
	public class RetryingTargetWrapper : WrapperTargetBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.RetryingTargetWrapper" /> class.
		/// </summary>
		// Token: 0x06000E76 RID: 3702 RVA: 0x000233EF File Offset: 0x000215EF
		public RetryingTargetWrapper()
			: this(null, 3, 100)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.RetryingTargetWrapper" /> class.
		/// </summary>
		/// <param name="name">Name of the target.</param>
		/// <param name="wrappedTarget">The wrapped target.</param>
		/// <param name="retryCount">The retry count.</param>
		/// <param name="retryDelayMilliseconds">The retry delay milliseconds.</param>
		// Token: 0x06000E77 RID: 3703 RVA: 0x000233FB File Offset: 0x000215FB
		public RetryingTargetWrapper(string name, Target wrappedTarget, int retryCount, int retryDelayMilliseconds)
			: this(wrappedTarget, retryCount, retryDelayMilliseconds)
		{
			base.Name = name;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.RetryingTargetWrapper" /> class.
		/// </summary>
		/// <param name="wrappedTarget">The wrapped target.</param>
		/// <param name="retryCount">The retry count.</param>
		/// <param name="retryDelayMilliseconds">The retry delay milliseconds.</param>
		// Token: 0x06000E78 RID: 3704 RVA: 0x0002340E File Offset: 0x0002160E
		public RetryingTargetWrapper(Target wrappedTarget, int retryCount, int retryDelayMilliseconds)
		{
			base.WrappedTarget = wrappedTarget;
			this.RetryCount = retryCount;
			this.RetryDelayMilliseconds = retryDelayMilliseconds;
		}

		/// <summary>
		/// Gets or sets the number of retries that should be attempted on the wrapped target in case of a failure.
		/// </summary>
		/// <docgen category="Retrying Options" order="10" />
		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000E79 RID: 3705 RVA: 0x0002342B File Offset: 0x0002162B
		// (set) Token: 0x06000E7A RID: 3706 RVA: 0x00023433 File Offset: 0x00021633
		[DefaultValue(3)]
		public int RetryCount { get; set; }

		/// <summary>
		/// Gets or sets the time to wait between retries in milliseconds.
		/// </summary>
		/// <docgen category="Retrying Options" order="10" />
		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000E7B RID: 3707 RVA: 0x0002343C File Offset: 0x0002163C
		// (set) Token: 0x06000E7C RID: 3708 RVA: 0x00023444 File Offset: 0x00021644
		[DefaultValue(100)]
		public int RetryDelayMilliseconds { get; set; }

		/// <summary>
		/// Writes the specified log event to the wrapped target, retrying and pausing in case of an error.
		/// </summary>
		/// <param name="logEvent">The log event.</param>
		// Token: 0x06000E7D RID: 3709 RVA: 0x00023528 File Offset: 0x00021728
		protected override void Write(AsyncLogEventInfo logEvent)
		{
			AsyncContinuation continuation = null;
			int counter = 0;
			continuation = delegate(Exception ex)
			{
				if (ex == null)
				{
					logEvent.Continuation(null);
					return;
				}
				int num = Interlocked.Increment(ref counter);
				InternalLogger.Warn("Error while writing to '{0}': {1}. Try {2}/{3}", new object[] { this.WrappedTarget, ex, num, this.RetryCount });
				if (num >= this.RetryCount)
				{
					InternalLogger.Warn("Too many retries. Aborting.");
					logEvent.Continuation(ex);
					return;
				}
				Thread.Sleep(this.RetryDelayMilliseconds);
				this.WrappedTarget.WriteAsyncLogEvent(logEvent.LogEvent.WithContinuation(continuation));
			};
			base.WrappedTarget.WriteAsyncLogEvent(logEvent.LogEvent.WithContinuation(continuation));
		}
	}
}
