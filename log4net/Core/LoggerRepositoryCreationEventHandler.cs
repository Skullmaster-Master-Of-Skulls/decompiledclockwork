using System;

namespace log4net.Core
{
	/// <summary>
	/// Delegate used to handle logger repository creation event notifications
	/// </summary>
	/// <param name="sender">The <see cref="T:log4net.Core.IRepositorySelector" /> which created the repository.</param>
	/// <param name="e">The <see cref="T:log4net.Core.LoggerRepositoryCreationEventArgs" /> event args
	/// that holds the <see cref="T:log4net.Repository.ILoggerRepository" /> instance that has been created.</param>
	/// <remarks>
	/// <para>
	/// Delegate used to handle logger repository creation event notifications.
	/// </para>
	/// </remarks>
	// Token: 0x02000061 RID: 97
	// (Invoke) Token: 0x06000319 RID: 793
	public delegate void LoggerRepositoryCreationEventHandler(object sender, LoggerRepositoryCreationEventArgs e);
}
