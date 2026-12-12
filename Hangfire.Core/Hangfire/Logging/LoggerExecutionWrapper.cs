using System;

namespace Hangfire.Logging
{
	// Token: 0x0200011C RID: 284
	internal class LoggerExecutionWrapper : ILog
	{
		// Token: 0x17000226 RID: 550
		// (get) Token: 0x0600074F RID: 1871 RVA: 0x00017EB0 File Offset: 0x000160B0
		public ILog WrappedLogger
		{
			get
			{
				return this._logger;
			}
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x00017EB8 File Offset: 0x000160B8
		public LoggerExecutionWrapper(ILog logger)
		{
			this._logger = logger;
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x00017EC8 File Offset: 0x000160C8
		public bool Log(LogLevel logLevel, Func<string> messageFunc, Exception exception = null)
		{
			if (messageFunc == null)
			{
				return this._logger.Log(logLevel, null, null);
			}
			Func<string> func = delegate
			{
				try
				{
					return messageFunc();
				}
				catch (Exception ex)
				{
					this.Log(LogLevel.Error, () => "Failed to generate log message", ex);
				}
				return null;
			};
			return this._logger.Log(logLevel, func, exception);
		}

		// Token: 0x0400023F RID: 575
		private readonly ILog _logger;

		// Token: 0x04000240 RID: 576
		public const string FailedToGenerateLogMessage = "Failed to generate log message";
	}
}
