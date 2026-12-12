using System;

namespace log4net.Core
{
	/// <summary>
	/// Implementation of the <see cref="T:log4net.Core.ILoggerWrapper" /> interface.
	/// </summary>
	/// <remarks>
	/// <para>
	/// This class should be used as the base for all wrapper implementations.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x0200006D RID: 109
	public abstract class LoggerWrapperImpl : ILoggerWrapper
	{
		/// <summary>
		/// Constructs a new wrapper for the specified logger.
		/// </summary>
		/// <param name="logger">The logger to wrap.</param>
		/// <remarks>
		/// <para>
		/// Constructs a new wrapper for the specified logger.
		/// </para>
		/// </remarks>
		// Token: 0x060003AF RID: 943 RVA: 0x0000C9DB File Offset: 0x0000ABDB
		protected LoggerWrapperImpl(ILogger logger)
		{
			this.m_logger = logger;
		}

		/// <summary>
		/// Gets the implementation behind this wrapper object.
		/// </summary>
		/// <value>
		/// The <see cref="T:log4net.Core.ILogger" /> object that this object is implementing.
		/// </value>
		/// <remarks>
		/// <para>
		/// The <c>Logger</c> object may not be the same object as this object 
		/// because of logger decorators.
		/// </para>
		/// <para>
		/// This gets the actual underlying objects that is used to process
		/// the log events.
		/// </para>
		/// </remarks>
		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060003B0 RID: 944 RVA: 0x0000C9EA File Offset: 0x0000ABEA
		public virtual ILogger Logger
		{
			get
			{
				return this.m_logger;
			}
		}

		/// <summary>
		/// The logger that this object is wrapping
		/// </summary>
		// Token: 0x0400019A RID: 410
		private readonly ILogger m_logger;
	}
}
