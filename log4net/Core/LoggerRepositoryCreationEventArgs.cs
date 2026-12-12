using System;
using log4net.Repository;

namespace log4net.Core
{
	/// <summary>
	/// Provides data for the <see cref="E:log4net.Core.IRepositorySelector.LoggerRepositoryCreatedEvent" /> event.
	/// </summary>
	/// <remarks>
	/// <para>
	/// A <see cref="E:log4net.Core.IRepositorySelector.LoggerRepositoryCreatedEvent" /> 
	/// event is raised every time a <see cref="T:log4net.Repository.ILoggerRepository" /> is created.
	/// </para>
	/// </remarks>
	// Token: 0x02000062 RID: 98
	public class LoggerRepositoryCreationEventArgs : EventArgs
	{
		/// <summary>
		/// Construct instance using <see cref="T:log4net.Repository.ILoggerRepository" /> specified
		/// </summary>
		/// <param name="repository">the <see cref="T:log4net.Repository.ILoggerRepository" /> that has been created</param>
		/// <remarks>
		/// <para>
		/// Construct instance using <see cref="T:log4net.Repository.ILoggerRepository" /> specified
		/// </para>
		/// </remarks>
		// Token: 0x0600031C RID: 796 RVA: 0x0000B38C File Offset: 0x0000958C
		public LoggerRepositoryCreationEventArgs(ILoggerRepository repository)
		{
			this.m_repository = repository;
		}

		/// <summary>
		/// The <see cref="T:log4net.Repository.ILoggerRepository" /> that has been created
		/// </summary>
		/// <value>
		/// The <see cref="T:log4net.Repository.ILoggerRepository" /> that has been created
		/// </value>
		/// <remarks>
		/// <para>
		/// The <see cref="T:log4net.Repository.ILoggerRepository" /> that has been created
		/// </para>
		/// </remarks>
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600031D RID: 797 RVA: 0x0000B39B File Offset: 0x0000959B
		public ILoggerRepository LoggerRepository
		{
			get
			{
				return this.m_repository;
			}
		}

		/// <summary>
		/// The <see cref="T:log4net.Repository.ILoggerRepository" /> created
		/// </summary>
		// Token: 0x0400016E RID: 366
		private ILoggerRepository m_repository;
	}
}
