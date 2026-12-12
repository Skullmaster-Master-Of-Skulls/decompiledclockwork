using System;
using System.Collections.Generic;

namespace NLog.Targets
{
	/// <summary>
	/// Writes log messages to an ArrayList in memory for programmatic retrieval.
	/// </summary>
	/// <seealso href="https://github.com/nlog/nlog/wiki/Memory-target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/Memory/NLog.config" />
	/// <p>
	/// This assumes just one target and a single rule. More configuration
	/// options are described <a href="config.html">here</a>.
	/// </p>
	/// <p>
	/// To set up the log target programmatically use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/Memory/Simple/Example.cs" />
	/// </example>
	// Token: 0x02000163 RID: 355
	[Target("Memory")]
	public sealed class MemoryTarget : TargetWithLayout
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.MemoryTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		// Token: 0x06000D8E RID: 3470 RVA: 0x00020C86 File Offset: 0x0001EE86
		public MemoryTarget()
		{
			this.Logs = new List<string>();
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.MemoryTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		/// <param name="name">Name of the target.</param>
		// Token: 0x06000D8F RID: 3471 RVA: 0x00020C99 File Offset: 0x0001EE99
		public MemoryTarget(string name)
			: this()
		{
			base.Name = name;
		}

		/// <summary>
		/// Gets the list of logs gathered in the <see cref="T:NLog.Targets.MemoryTarget" />.
		/// </summary>
		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000D90 RID: 3472 RVA: 0x00020CA8 File Offset: 0x0001EEA8
		// (set) Token: 0x06000D91 RID: 3473 RVA: 0x00020CB0 File Offset: 0x0001EEB0
		public IList<string> Logs { get; private set; }

		/// <summary>
		/// Renders the logging event message and adds it to the internal ArrayList of log messages.
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		// Token: 0x06000D92 RID: 3474 RVA: 0x00020CBC File Offset: 0x0001EEBC
		protected override void Write(LogEventInfo logEvent)
		{
			string text = this.Layout.Render(logEvent);
			this.Logs.Add(text);
		}
	}
}
