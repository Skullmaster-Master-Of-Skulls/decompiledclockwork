using System;
using Google.Apis.Logging;

namespace Google
{
	/// <summary>Defines the context in which this library runs. It allows setting up custom loggers.</summary>
	// Token: 0x02000002 RID: 2
	public static class ApplicationContext
	{
		/// <summary>Returns the logger used within this application context.</summary>
		/// <remarks>It creates a <see cref="T:Google.Apis.Logging.NullLogger" /> if no logger was registered previously</remarks>
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static ILogger Logger
		{
			get
			{
				ILogger logger;
				if ((logger = ApplicationContext.logger) == null)
				{
					logger = (ApplicationContext.logger = new NullLogger());
				}
				return logger;
			}
		}

		/// <summary>Registers a logger with this application context.</summary>
		/// <exception cref="T:System.InvalidOperationException">Thrown if a logger was already registered.</exception>
		// Token: 0x06000002 RID: 2 RVA: 0x00002066 File Offset: 0x00000266
		public static void RegisterLogger(ILogger loggerToRegister)
		{
			if (ApplicationContext.logger != null && !(ApplicationContext.logger is NullLogger))
			{
				throw new InvalidOperationException("A logger was already registered with this context.");
			}
			ApplicationContext.logger = loggerToRegister;
		}

		// Token: 0x04000001 RID: 1
		private static ILogger logger;
	}
}
