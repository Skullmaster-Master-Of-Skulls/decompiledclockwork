using System;

namespace NLog.LogReceiverService
{
	/// <summary>
	/// Implementation of <see cref="T:NLog.LogReceiverService.ILogReceiverOneWayServer" /> which forwards received logs through <see cref="T:NLog.LogManager" /> or a given <see cref="T:NLog.LogFactory" />.
	/// </summary>
	// Token: 0x02000131 RID: 305
	public class LogReceiverOneWayForwardingService : BaseLogReceiverForwardingService, ILogReceiverOneWayServer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogReceiverService.LogReceiverOneWayForwardingService" /> class.
		/// </summary>
		// Token: 0x06000A8C RID: 2700 RVA: 0x00018EB8 File Offset: 0x000170B8
		public LogReceiverOneWayForwardingService()
			: this(null)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogReceiverService.LogReceiverOneWayForwardingService" /> class.
		/// </summary>
		/// <param name="logFactory">The log factory.</param>
		// Token: 0x06000A8D RID: 2701 RVA: 0x00018EC1 File Offset: 0x000170C1
		public LogReceiverOneWayForwardingService(LogFactory logFactory)
			: base(logFactory)
		{
		}
	}
}
