using System;

namespace log4net.Repository.Hierarchy
{
	/// <summary>
	/// Provides data for the <see cref="E:log4net.Repository.Hierarchy.Hierarchy.LoggerCreatedEvent" /> event.
	/// </summary>
	/// <remarks>
	/// <para>
	/// A <see cref="E:log4net.Repository.Hierarchy.Hierarchy.LoggerCreatedEvent" /> event is raised every time a
	/// <see cref="P:log4net.Repository.Hierarchy.LoggerCreationEventArgs.Logger" /> is created.
	/// </para>
	/// </remarks>
	// Token: 0x020000C8 RID: 200
	public class LoggerCreationEventArgs : EventArgs
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="log">The <see cref="P:log4net.Repository.Hierarchy.LoggerCreationEventArgs.Logger" /> that has been created.</param>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Repository.Hierarchy.LoggerCreationEventArgs" /> event argument 
		/// class,with the specified <see cref="P:log4net.Repository.Hierarchy.LoggerCreationEventArgs.Logger" />.
		/// </para>
		/// </remarks>
		// Token: 0x060005C5 RID: 1477 RVA: 0x00011E92 File Offset: 0x00010092
		public LoggerCreationEventArgs(Logger log)
		{
			this.m_log = log;
		}

		/// <summary>
		/// Gets the <see cref="P:log4net.Repository.Hierarchy.LoggerCreationEventArgs.Logger" /> that has been created.
		/// </summary>
		/// <value>
		/// The <see cref="P:log4net.Repository.Hierarchy.LoggerCreationEventArgs.Logger" /> that has been created.
		/// </value>
		/// <remarks>
		/// <para>
		/// The <see cref="P:log4net.Repository.Hierarchy.LoggerCreationEventArgs.Logger" /> that has been created.
		/// </para>
		/// </remarks>
		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x00011EA1 File Offset: 0x000100A1
		public Logger Logger
		{
			get
			{
				return this.m_log;
			}
		}

		/// <summary>
		/// The <see cref="P:log4net.Repository.Hierarchy.LoggerCreationEventArgs.Logger" /> created
		/// </summary>
		// Token: 0x04000253 RID: 595
		private Logger m_log;
	}
}
