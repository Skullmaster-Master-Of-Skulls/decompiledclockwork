using System;

namespace System.Data.SqlClient
{
	/// <summary>Represents a SQL client logger.</summary>
	// Token: 0x020001E1 RID: 481
	public class SqlClientLogger
	{
		/// <summary>Logs information through a specified method of the current instance type.</summary>
		/// <param name="type">The type to be logged.</param>
		/// <param name="method">The logging method.</param>
		/// <param name="message">The message to be logged.</param>
		// Token: 0x06001E20 RID: 7712 RVA: 0x000D3B30 File Offset: 0x000D2F30
		public void LogInfo(string type, string method, string message)
		{
			Bid.Trace(string.Format("<sc|{0}|{1}|{2}>{3}\n", new object[]
			{
				type,
				method,
				SqlClientLogger.LogLevel.Info,
				message
			}));
		}

		/// <summary>Logs an error through a specified method of the current instance type.</summary>
		/// <param name="type">The type to be logged.</param>
		/// <param name="method">The logging method.</param>
		/// <param name="message">The message to be logged.</param>
		// Token: 0x06001E21 RID: 7713 RVA: 0x000D3B68 File Offset: 0x000D2F68
		public void LogError(string type, string method, string message)
		{
			Bid.Trace(string.Format("<sc|{0}|{1}|{2}>{3}\n", new object[]
			{
				type,
				method,
				SqlClientLogger.LogLevel.Error,
				message
			}));
		}

		/// <summary>Logs the specified message if <paramref name="value" /> is <see langword="false" />.</summary>
		/// <param name="value">
		///   <see langword="false" /> to log the message; otherwise, <see langword="true" />.</param>
		/// <param name="type">The type to be logged.</param>
		/// <param name="method">The logging method.</param>
		/// <param name="message">The message to be logged.</param>
		/// <returns>
		///   <see langword="true" /> if the message is not logged; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001E22 RID: 7714 RVA: 0x000D3BA0 File Offset: 0x000D2FA0
		public bool LogAssert(bool value, string type, string method, string message)
		{
			if (!value)
			{
				this.LogError(type, method, message);
			}
			return value;
		}

		/// <summary>Gets a value that indicates whether bid tracing is enabled.</summary>
		/// <returns>
		///   <see langword="true" /> if bid tracing is enabled; otherwise, <see langword="false" />.</returns>
		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06001E23 RID: 7715 RVA: 0x000D3BBC File Offset: 0x000D2FBC
		public bool IsLoggingEnabled
		{
			get
			{
				return Bid.TraceOn;
			}
		}

		// Token: 0x020003CC RID: 972
		internal enum LogLevel
		{
			// Token: 0x040020EB RID: 8427
			Info,
			// Token: 0x040020EC RID: 8428
			Error
		}
	}
}
