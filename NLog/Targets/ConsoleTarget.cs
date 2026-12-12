using System;
using System.ComponentModel;
using System.Text;

namespace NLog.Targets
{
	/// <summary>
	/// Writes log messages to the console.
	/// </summary>
	/// <seealso href="https://github.com/nlog/nlog/wiki/Console-target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/Console/NLog.config" />
	/// <p>
	/// This assumes just one target and a single rule. More configuration
	/// options are described <a href="config.html">here</a>.
	/// </p>
	/// <p>
	/// To set up the log target programmatically use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/Console/Simple/Example.cs" />
	/// </example>
	// Token: 0x02000150 RID: 336
	[Target("Console")]
	public sealed class ConsoleTarget : TargetWithLayoutHeaderAndFooter
	{
		/// <summary>
		/// Gets or sets a value indicating whether to send the log messages to the standard error instead of the standard output.
		/// </summary>
		/// <docgen category="Console Options" order="10" />
		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000BFC RID: 3068 RVA: 0x0001BED0 File Offset: 0x0001A0D0
		// (set) Token: 0x06000BFD RID: 3069 RVA: 0x0001BED8 File Offset: 0x0001A0D8
		[DefaultValue(false)]
		public bool Error { get; set; }

		/// <summary>
		/// The encoding for writing messages to the <see cref="T:System.Console" />.
		///  </summary>
		/// <remarks>Has side effect</remarks>
		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000BFE RID: 3070 RVA: 0x0001BEE1 File Offset: 0x0001A0E1
		// (set) Token: 0x06000BFF RID: 3071 RVA: 0x0001BEE8 File Offset: 0x0001A0E8
		public Encoding Encoding
		{
			get
			{
				return Console.OutputEncoding;
			}
			set
			{
				Console.OutputEncoding = value;
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.ConsoleTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		// Token: 0x06000C00 RID: 3072 RVA: 0x0001BEF0 File Offset: 0x0001A0F0
		public ConsoleTarget()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.ConsoleTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		/// <param name="name">Name of the target.</param>
		// Token: 0x06000C01 RID: 3073 RVA: 0x0001BEF8 File Offset: 0x0001A0F8
		public ConsoleTarget(string name)
			: this()
		{
			base.Name = name;
		}

		/// <summary>
		/// Initializes the target.
		/// </summary>
		// Token: 0x06000C02 RID: 3074 RVA: 0x0001BF07 File Offset: 0x0001A107
		protected override void InitializeTarget()
		{
			base.InitializeTarget();
			if (base.Header != null)
			{
				this.Output(base.Header.Render(LogEventInfo.CreateNullEvent()));
			}
		}

		/// <summary>
		/// Closes the target and releases any unmanaged resources.
		/// </summary>
		// Token: 0x06000C03 RID: 3075 RVA: 0x0001BF2D File Offset: 0x0001A12D
		protected override void CloseTarget()
		{
			if (base.Footer != null)
			{
				this.Output(base.Footer.Render(LogEventInfo.CreateNullEvent()));
			}
			base.CloseTarget();
		}

		/// <summary>
		/// Writes the specified logging event to the Console.Out or
		/// Console.Error depending on the value of the Error flag.
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		/// <remarks>
		/// Note that the Error option is not supported on .NET Compact Framework.
		/// </remarks>
		// Token: 0x06000C04 RID: 3076 RVA: 0x0001BF53 File Offset: 0x0001A153
		protected override void Write(LogEventInfo logEvent)
		{
			this.Output(this.Layout.Render(logEvent));
		}

		/// <summary>
		/// Write to output
		/// </summary>
		/// <param name="textLine">text to be written.</param>
		// Token: 0x06000C05 RID: 3077 RVA: 0x0001BF67 File Offset: 0x0001A167
		private void Output(string textLine)
		{
			if (this.Error)
			{
				Console.Error.WriteLine(textLine);
				return;
			}
			Console.Out.WriteLine(textLine);
		}
	}
}
