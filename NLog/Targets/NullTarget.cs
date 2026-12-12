using System;
using System.ComponentModel;

namespace NLog.Targets
{
	/// <summary>
	/// Discards log messages. Used mainly for debugging and benchmarking.
	/// </summary>
	/// <seealso href="https://github.com/nlog/nlog/wiki/Null-target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/Null/NLog.config" />
	/// <p>
	/// This assumes just one target and a single rule. More configuration
	/// options are described <a href="config.html">here</a>.
	/// </p>
	/// <p>
	/// To set up the log target programmatically use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/Null/Simple/Example.cs" />
	/// </example>
	// Token: 0x0200016A RID: 362
	[Target("Null")]
	public sealed class NullTarget : TargetWithLayout
	{
		/// <summary>
		/// Gets or sets a value indicating whether to perform layout calculation.
		/// </summary>
		/// <docgen category="Layout Options" order="10" />
		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000DB5 RID: 3509 RVA: 0x0002103D File Offset: 0x0001F23D
		// (set) Token: 0x06000DB6 RID: 3510 RVA: 0x00021045 File Offset: 0x0001F245
		[DefaultValue(false)]
		public bool FormatMessage { get; set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.NullTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		// Token: 0x06000DB7 RID: 3511 RVA: 0x0002104E File Offset: 0x0001F24E
		public NullTarget()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.NullTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		/// <param name="name"></param>
		// Token: 0x06000DB8 RID: 3512 RVA: 0x00021056 File Offset: 0x0001F256
		public NullTarget(string name)
			: this()
		{
			base.Name = name;
		}

		/// <summary>
		/// Does nothing. Optionally it calculates the layout text but
		/// discards the results.
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		// Token: 0x06000DB9 RID: 3513 RVA: 0x00021065 File Offset: 0x0001F265
		protected override void Write(LogEventInfo logEvent)
		{
			if (this.FormatMessage)
			{
				this.Layout.Render(logEvent);
			}
		}
	}
}
