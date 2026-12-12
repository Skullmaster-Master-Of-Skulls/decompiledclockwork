using System;
using NLog.Common;

namespace NLog.Targets.Wrappers
{
	/// <summary>
	/// Distributes log events to targets in a round-robin fashion.
	/// </summary>
	/// <seealso href="https://github.com/nlog/nlog/wiki/RoundRobinGroup-target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>This example causes the messages to be written to either file1.txt or file2.txt.
	/// Each odd message is written to file2.txt, each even message goes to file1.txt.
	/// </p>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/RoundRobinGroup/NLog.config" />
	/// <p>
	/// The above examples assume just one target and a single rule. See below for
	/// a programmatic configuration that's equivalent to the above config file:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/RoundRobinGroup/Simple/Example.cs" />
	/// </example>
	// Token: 0x02000184 RID: 388
	[Target("RoundRobinGroup", IsCompound = true)]
	public class RoundRobinGroupTarget : CompoundTargetBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.RoundRobinGroupTarget" /> class.
		/// </summary>
		// Token: 0x06000E7E RID: 3710 RVA: 0x0002358A File Offset: 0x0002178A
		public RoundRobinGroupTarget()
			: this(new Target[0])
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.RoundRobinGroupTarget" /> class.
		/// </summary>
		/// <param name="name">Name of the target.</param>
		/// <param name="targets">The targets.</param>
		// Token: 0x06000E7F RID: 3711 RVA: 0x00023598 File Offset: 0x00021798
		public RoundRobinGroupTarget(string name, params Target[] targets)
			: this(targets)
		{
			base.Name = name;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.RoundRobinGroupTarget" /> class.
		/// </summary>
		/// <param name="targets">The targets.</param>
		// Token: 0x06000E80 RID: 3712 RVA: 0x000235A8 File Offset: 0x000217A8
		public RoundRobinGroupTarget(params Target[] targets)
			: base(targets)
		{
		}

		/// <summary>
		/// Forwards the write to one of the targets from
		/// the <see cref="N:NLog.Targets" /> collection.
		/// </summary>
		/// <param name="logEvent">The log event.</param>
		/// <remarks>
		/// The writes are routed in a round-robin fashion.
		/// The first log event goes to the first target, the second
		/// one goes to the second target and so on looping to the
		/// first target when there are no more targets available.
		/// In general request N goes to Targets[N % Targets.Count].
		/// </remarks>
		// Token: 0x06000E81 RID: 3713 RVA: 0x000235BC File Offset: 0x000217BC
		protected override void Write(AsyncLogEventInfo logEvent)
		{
			if (base.Targets.Count == 0)
			{
				logEvent.Continuation(null);
				return;
			}
			int num;
			lock (this.lockObject)
			{
				num = this.currentTarget;
				this.currentTarget = (this.currentTarget + 1) % base.Targets.Count;
			}
			base.Targets[num].WriteAsyncLogEvent(logEvent);
		}

		// Token: 0x0400041B RID: 1051
		private int currentTarget;

		// Token: 0x0400041C RID: 1052
		private object lockObject = new object();
	}
}
