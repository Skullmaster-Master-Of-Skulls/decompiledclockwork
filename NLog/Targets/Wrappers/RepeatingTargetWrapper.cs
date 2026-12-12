using System;
using System.ComponentModel;
using NLog.Common;

namespace NLog.Targets.Wrappers
{
	/// <summary>
	/// Repeats each log event the specified number of times.
	/// </summary>
	/// <seealso href="https://github.com/nlog/nlog/wiki/RepeatingWrapper-target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>This example causes each log message to be repeated 3 times.</p>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/RepeatingWrapper/NLog.config" />
	/// <p>
	/// The above examples assume just one target and a single rule. See below for
	/// a programmatic configuration that's equivalent to the above config file:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/RepeatingWrapper/Simple/Example.cs" />
	/// </example>
	// Token: 0x02000182 RID: 386
	[Target("RepeatingWrapper", IsWrapper = true)]
	public class RepeatingTargetWrapper : WrapperTargetBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.RepeatingTargetWrapper" /> class.
		/// </summary>
		// Token: 0x06000E70 RID: 3696 RVA: 0x0002333C File Offset: 0x0002153C
		public RepeatingTargetWrapper()
			: this(null, 3)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.RepeatingTargetWrapper" /> class.
		/// </summary>
		/// <param name="name">Name of the target.</param>
		/// <param name="wrappedTarget">The wrapped target.</param>
		/// <param name="repeatCount">The repeat count.</param>
		// Token: 0x06000E71 RID: 3697 RVA: 0x00023346 File Offset: 0x00021546
		public RepeatingTargetWrapper(string name, Target wrappedTarget, int repeatCount)
			: this(wrappedTarget, repeatCount)
		{
			base.Name = name;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.RepeatingTargetWrapper" /> class.
		/// </summary>
		/// <param name="wrappedTarget">The wrapped target.</param>
		/// <param name="repeatCount">The repeat count.</param>
		// Token: 0x06000E72 RID: 3698 RVA: 0x00023357 File Offset: 0x00021557
		public RepeatingTargetWrapper(Target wrappedTarget, int repeatCount)
		{
			base.WrappedTarget = wrappedTarget;
			this.RepeatCount = repeatCount;
		}

		/// <summary>
		/// Gets or sets the number of times to repeat each log message.
		/// </summary>
		/// <docgen category="Repeating Options" order="10" />
		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000E73 RID: 3699 RVA: 0x0002336D File Offset: 0x0002156D
		// (set) Token: 0x06000E74 RID: 3700 RVA: 0x00023375 File Offset: 0x00021575
		[DefaultValue(3)]
		public int RepeatCount { get; set; }

		/// <summary>
		/// Forwards the log message to the <see cref="P:NLog.Targets.Wrappers.WrapperTargetBase.WrappedTarget" /> by calling the <see cref="M:NLog.Targets.Target.Write(NLog.LogEventInfo)" /> method <see cref="P:NLog.Targets.Wrappers.RepeatingTargetWrapper.RepeatCount" /> times.
		/// </summary>
		/// <param name="logEvent">The log event.</param>
		// Token: 0x06000E75 RID: 3701 RVA: 0x000233AC File Offset: 0x000215AC
		protected override void Write(AsyncLogEventInfo logEvent)
		{
			AsyncHelpers.Repeat(this.RepeatCount, logEvent.Continuation, delegate(AsyncContinuation cont)
			{
				this.WrappedTarget.WriteAsyncLogEvent(logEvent.LogEvent.WithContinuation(cont));
			});
		}
	}
}
