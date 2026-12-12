using System;
using NLog.Common;

namespace NLog.Targets.Wrappers
{
	/// <summary>
	/// Provides fallback-on-error.
	/// </summary>
	/// <seealso href="https://github.com/nlog/nlog/wiki/FallbackGroup-target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>This example causes the messages to be written to server1, 
	/// and if it fails, messages go to server2.</p>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/FallbackGroup/NLog.config" />
	/// <p>
	/// The above examples assume just one target and a single rule. See below for
	/// a programmatic configuration that's equivalent to the above config file:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/FallbackGroup/Simple/Example.cs" />
	/// </example>
	// Token: 0x0200017A RID: 378
	[Target("FallbackGroup", IsCompound = true)]
	public class FallbackGroupTarget : CompoundTargetBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.FallbackGroupTarget" /> class.
		/// </summary>
		// Token: 0x06000E36 RID: 3638 RVA: 0x000229B8 File Offset: 0x00020BB8
		public FallbackGroupTarget()
			: this(new Target[0])
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.FallbackGroupTarget" /> class.
		/// </summary>
		/// <param name="name">Name of the target.</param>
		/// <param name="targets">The targets.</param>
		// Token: 0x06000E37 RID: 3639 RVA: 0x000229C6 File Offset: 0x00020BC6
		public FallbackGroupTarget(string name, params Target[] targets)
			: this(targets)
		{
			base.Name = name;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.FallbackGroupTarget" /> class.
		/// </summary>
		/// <param name="targets">The targets.</param>
		// Token: 0x06000E38 RID: 3640 RVA: 0x000229D6 File Offset: 0x00020BD6
		public FallbackGroupTarget(params Target[] targets)
			: base(targets)
		{
		}

		/// <summary>
		/// Gets or sets a value indicating whether to return to the first target after any successful write.
		/// </summary>
		/// <docgen category="Fallback Options" order="10" />
		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000E39 RID: 3641 RVA: 0x000229EA File Offset: 0x00020BEA
		// (set) Token: 0x06000E3A RID: 3642 RVA: 0x000229F2 File Offset: 0x00020BF2
		public bool ReturnToFirstOnSuccess { get; set; }

		/// <summary>
		/// Forwards the log event to the sub-targets until one of them succeeds.
		/// </summary>
		/// <param name="logEvent">The log event.</param>
		/// <remarks>
		/// The method remembers the last-known-successful target
		/// and starts the iteration from it.
		/// If <see cref="P:NLog.Targets.Wrappers.FallbackGroupTarget.ReturnToFirstOnSuccess" /> is set, the method
		/// resets the target to the first target
		/// stored in <see cref="N:NLog.Targets" />.
		/// </remarks>
		// Token: 0x06000E3B RID: 3643 RVA: 0x00022BC8 File Offset: 0x00020DC8
		protected override void Write(AsyncLogEventInfo logEvent)
		{
			AsyncContinuation continuation = null;
			int tryCounter = 0;
			int targetToInvoke;
			continuation = delegate(Exception ex)
			{
				if (ex == null)
				{
					lock (this.lockObject)
					{
						if (this.currentTarget != 0 && this.ReturnToFirstOnSuccess)
						{
							InternalLogger.Debug("Fallback: target '{0}' succeeded. Returning to the first one.", new object[] { this.Targets[this.currentTarget] });
							this.currentTarget = 0;
						}
					}
					logEvent.Continuation(null);
					return;
				}
				lock (this.lockObject)
				{
					InternalLogger.Warn(ex, "Fallback: target '{0}' failed. Proceeding to the next one.", new object[] { this.Targets[this.currentTarget] });
					this.currentTarget = (this.currentTarget + 1) % this.Targets.Count;
					tryCounter++;
					targetToInvoke = this.currentTarget;
					if (tryCounter >= this.Targets.Count)
					{
						targetToInvoke = -1;
					}
				}
				if (targetToInvoke >= 0)
				{
					this.Targets[targetToInvoke].WriteAsyncLogEvent(logEvent.LogEvent.WithContinuation(continuation));
					return;
				}
				logEvent.Continuation(ex);
			};
			lock (this.lockObject)
			{
				targetToInvoke = this.currentTarget;
			}
			base.Targets[targetToInvoke].WriteAsyncLogEvent(logEvent.LogEvent.WithContinuation(continuation));
		}

		// Token: 0x04000401 RID: 1025
		private int currentTarget;

		// Token: 0x04000402 RID: 1026
		private object lockObject = new object();
	}
}
