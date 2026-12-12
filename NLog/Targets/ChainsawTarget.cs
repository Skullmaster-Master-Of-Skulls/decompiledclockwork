using System;

namespace NLog.Targets
{
	/// <summary>
	/// Sends log messages to the remote instance of Chainsaw application from log4j. 
	/// </summary>
	/// <seealso href="https://github.com/nlog/nlog/wiki/Chainsaw-target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/Chainsaw/NLog.config" />
	/// <p>
	/// This assumes just one target and a single rule. More configuration
	/// options are described <a href="config.html">here</a>.
	/// </p>
	/// <p>
	/// To set up the log target programmatically use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/Chainsaw/Simple/Example.cs" />
	/// <p>
	/// NOTE: If your receiver application is ever likely to be off-line, don't use TCP protocol
	/// or you'll get TCP timeouts and your application will crawl. 
	/// Either switch to UDP transport or use <a href="target.AsyncWrapper.html">AsyncWrapper</a> target
	/// so that your application threads will not be blocked by the timing-out connection attempts.
	/// </p>
	/// </example>
	// Token: 0x0200014A RID: 330
	[Target("Chainsaw")]
	public class ChainsawTarget : NLogViewerTarget
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.ChainsawTarget" /> class.
		/// </summary>
		// Token: 0x06000BCE RID: 3022 RVA: 0x0001B7EB File Offset: 0x000199EB
		public ChainsawTarget()
		{
			base.IncludeNLogData = false;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.ChainsawTarget" /> class with a name.
		/// </summary>
		/// <param name="name">Name of the target.</param>
		// Token: 0x06000BCF RID: 3023 RVA: 0x0001B7FA File Offset: 0x000199FA
		public ChainsawTarget(string name)
			: this()
		{
			base.Name = name;
		}
	}
}
