using System;
using NLog.Internal;

namespace NLog.Targets
{
	/// <summary>
	/// Outputs log messages through the <c>OutputDebugString()</c> Win32 API.
	/// </summary>
	/// <seealso href="https://github.com/nlog/nlog/wiki/OutputDebugString-target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/OutputDebugString/NLog.config" />
	/// <p>
	/// This assumes just one target and a single rule. More configuration
	/// options are described <a href="config.html">here</a>.
	/// </p>
	/// <p>
	/// To set up the log target programmatically use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/OutputDebugString/Simple/Example.cs" />
	/// </example>
	// Token: 0x0200016B RID: 363
	[Target("OutputDebugString")]
	public sealed class OutputDebugStringTarget : TargetWithLayout
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.OutputDebugStringTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		// Token: 0x06000DBA RID: 3514 RVA: 0x0002107C File Offset: 0x0001F27C
		public OutputDebugStringTarget()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.OutputDebugStringTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		/// <param name="name">Name of the target.</param>
		// Token: 0x06000DBB RID: 3515 RVA: 0x00021084 File Offset: 0x0001F284
		public OutputDebugStringTarget(string name)
			: this()
		{
			base.Name = name;
		}

		/// <summary>
		/// Outputs the rendered logging event through the <c>OutputDebugString()</c> Win32 API.
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		// Token: 0x06000DBC RID: 3516 RVA: 0x00021093 File Offset: 0x0001F293
		protected override void Write(LogEventInfo logEvent)
		{
			NativeMethods.OutputDebugString(this.Layout.Render(logEvent));
		}
	}
}
