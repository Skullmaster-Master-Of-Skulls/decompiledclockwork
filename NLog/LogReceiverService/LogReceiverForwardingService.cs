using System;

namespace NLog.LogReceiverService
{
	/// <summary>
	/// Implementation of <see cref="T:NLog.LogReceiverService.ILogReceiverServer" /> which forwards received logs through <see cref="T:NLog.LogManager" /> or a given <see cref="T:NLog.LogFactory" />.
	/// </summary>
	// Token: 0x02000130 RID: 304
	public class LogReceiverForwardingService : BaseLogReceiverForwardingService, ILogReceiverServer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogReceiverService.LogReceiverForwardingService" /> class.
		/// </summary>
		// Token: 0x06000A8A RID: 2698 RVA: 0x00018EA6 File Offset: 0x000170A6
		public LogReceiverForwardingService()
			: this(null)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogReceiverService.LogReceiverForwardingService" /> class.
		/// </summary>
		/// <param name="logFactory">The log factory.</param>
		// Token: 0x06000A8B RID: 2699 RVA: 0x00018EAF File Offset: 0x000170AF
		public LogReceiverForwardingService(LogFactory logFactory)
			: base(logFactory)
		{
		}
	}
}
