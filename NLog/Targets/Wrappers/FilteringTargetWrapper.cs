using System;
using NLog.Common;
using NLog.Conditions;
using NLog.Config;

namespace NLog.Targets.Wrappers
{
	/// <summary>
	/// Filters log entries based on a condition.
	/// </summary>
	/// <seealso href="https://github.com/nlog/nlog/wiki/FilteringWrapper-target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>This example causes the messages not contains the string '1' to be ignored.</p>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/FilteringWrapper/NLog.config" />
	/// <p>
	/// The above examples assume just one target and a single rule. See below for
	/// a programmatic configuration that's equivalent to the above config file:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/FilteringWrapper/Simple/Example.cs" />
	/// </example>
	// Token: 0x0200017C RID: 380
	[Target("FilteringWrapper", IsWrapper = true)]
	public class FilteringTargetWrapper : WrapperTargetBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.FilteringTargetWrapper" /> class.
		/// </summary>
		// Token: 0x06000E42 RID: 3650 RVA: 0x00022CB2 File Offset: 0x00020EB2
		public FilteringTargetWrapper()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.FilteringTargetWrapper" /> class.
		/// </summary>
		/// <param name="name">Name of the target.</param>
		/// <param name="wrappedTarget">The wrapped target.</param>
		/// <param name="condition">The condition.</param>
		// Token: 0x06000E43 RID: 3651 RVA: 0x00022CBA File Offset: 0x00020EBA
		public FilteringTargetWrapper(string name, Target wrappedTarget, ConditionExpression condition)
			: this(wrappedTarget, condition)
		{
			base.Name = name;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.FilteringTargetWrapper" /> class.
		/// </summary>
		/// <param name="wrappedTarget">The wrapped target.</param>
		/// <param name="condition">The condition.</param>
		// Token: 0x06000E44 RID: 3652 RVA: 0x00022CCB File Offset: 0x00020ECB
		public FilteringTargetWrapper(Target wrappedTarget, ConditionExpression condition)
		{
			base.WrappedTarget = wrappedTarget;
			this.Condition = condition;
		}

		/// <summary>
		/// Gets or sets the condition expression. Log events who meet this condition will be forwarded 
		/// to the wrapped target.
		/// </summary>
		/// <docgen category="Filtering Options" order="10" />
		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000E45 RID: 3653 RVA: 0x00022CE1 File Offset: 0x00020EE1
		// (set) Token: 0x06000E46 RID: 3654 RVA: 0x00022CE9 File Offset: 0x00020EE9
		[RequiredParameter]
		public ConditionExpression Condition { get; set; }

		/// <summary>
		/// Checks the condition against the passed log event.
		/// If the condition is met, the log event is forwarded to
		/// the wrapped target.
		/// </summary>
		/// <param name="logEvent">Log event.</param>
		// Token: 0x06000E47 RID: 3655 RVA: 0x00022CF4 File Offset: 0x00020EF4
		protected override void Write(AsyncLogEventInfo logEvent)
		{
			object obj = this.Condition.Evaluate(logEvent.LogEvent);
			if (FilteringTargetWrapper.boxedBooleanTrue.Equals(obj))
			{
				base.WrappedTarget.WriteAsyncLogEvent(logEvent);
				return;
			}
			logEvent.Continuation(null);
		}

		// Token: 0x04000406 RID: 1030
		private static readonly object boxedBooleanTrue = true;
	}
}
