using System;
using NLog.Common;

namespace NLog.Targets.Wrappers
{
	/// <summary>
	/// Sends log messages to a randomly selected target.
	/// </summary>
	/// <seealso href="https://github.com/nlog/nlog/wiki/RandomizeGroup-target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>This example causes the messages to be written to either file1.txt or file2.txt 
	/// chosen randomly on a per-message basis.
	/// </p>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/RandomizeGroup/NLog.config" />
	/// <p>
	/// The above examples assume just one target and a single rule. See below for
	/// a programmatic configuration that's equivalent to the above config file:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/RandomizeGroup/Simple/Example.cs" />
	/// </example>
	// Token: 0x02000181 RID: 385
	[Target("RandomizeGroup", IsCompound = true)]
	public class RandomizeGroupTarget : CompoundTargetBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.RandomizeGroupTarget" /> class.
		/// </summary>
		// Token: 0x06000E6C RID: 3692 RVA: 0x00023289 File Offset: 0x00021489
		public RandomizeGroupTarget()
			: this(new Target[0])
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.RandomizeGroupTarget" /> class.
		/// </summary>
		/// <param name="name">Name of the target.</param>
		/// <param name="targets">The targets.</param>
		// Token: 0x06000E6D RID: 3693 RVA: 0x00023297 File Offset: 0x00021497
		public RandomizeGroupTarget(string name, params Target[] targets)
			: this(targets)
		{
			base.Name = name;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.Wrappers.RandomizeGroupTarget" /> class.
		/// </summary>
		/// <param name="targets">The targets.</param>
		// Token: 0x06000E6E RID: 3694 RVA: 0x000232A7 File Offset: 0x000214A7
		public RandomizeGroupTarget(params Target[] targets)
			: base(targets)
		{
		}

		/// <summary>
		/// Forwards the log event to one of the sub-targets.
		/// The sub-target is randomly chosen.
		/// </summary>
		/// <param name="logEvent">The log event.</param>
		// Token: 0x06000E6F RID: 3695 RVA: 0x000232BC File Offset: 0x000214BC
		protected override void Write(AsyncLogEventInfo logEvent)
		{
			if (base.Targets.Count == 0)
			{
				logEvent.Continuation(null);
				return;
			}
			int num;
			lock (this.random)
			{
				num = this.random.Next(base.Targets.Count);
			}
			base.Targets[num].WriteAsyncLogEvent(logEvent);
		}

		// Token: 0x04000417 RID: 1047
		private readonly Random random = new Random();
	}
}
