using System;
using log4net.Core;

namespace log4net.Util
{
	/// <summary>
	/// Implements log4net's default error handling policy which consists 
	/// of emitting a message for the first error in an appender and 
	/// ignoring all subsequent errors.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The error message is processed using the LogLog sub-system by default.
	/// </para>
	/// <para>
	/// This policy aims at protecting an otherwise working application
	/// from being flooded with error messages when logging fails.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	/// <author>Ron Grabowski</author>
	// Token: 0x0200010B RID: 267
	public class OnlyOnceErrorHandler : IErrorHandler
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Util.OnlyOnceErrorHandler" /> class.
		/// </para>
		/// </remarks>
		// Token: 0x060007AB RID: 1963 RVA: 0x00017C56 File Offset: 0x00015E56
		public OnlyOnceErrorHandler()
		{
			this.m_prefix = "";
		}

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="prefix">The prefix to use for each message.</param>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Util.OnlyOnceErrorHandler" /> class
		/// with the specified prefix.
		/// </para>
		/// </remarks>
		// Token: 0x060007AC RID: 1964 RVA: 0x00017C70 File Offset: 0x00015E70
		public OnlyOnceErrorHandler(string prefix)
		{
			this.m_prefix = prefix;
		}

		/// <summary>
		/// Reset the error handler back to its initial disabled state.
		/// </summary>
		// Token: 0x060007AD RID: 1965 RVA: 0x00017C86 File Offset: 0x00015E86
		public void Reset()
		{
			this.m_enabledDateUtc = DateTime.MinValue;
			this.m_errorCode = ErrorCode.GenericFailure;
			this.m_exception = null;
			this.m_message = null;
			this.m_firstTime = true;
		}

		/// <summary>
		/// Log an Error
		/// </summary>
		/// <param name="message">The error message.</param>
		/// <param name="e">The exception.</param>
		/// <param name="errorCode">The internal error code.</param>
		/// <remarks>
		/// <para>
		/// Invokes <see cref="M:log4net.Util.OnlyOnceErrorHandler.FirstError(System.String,System.Exception,log4net.Core.ErrorCode)" /> if and only if this is the first error or the first error after <see cref="M:log4net.Util.OnlyOnceErrorHandler.Reset" /> has been called.
		/// </para>
		/// </remarks>
		// Token: 0x060007AE RID: 1966 RVA: 0x00017CAF File Offset: 0x00015EAF
		public void Error(string message, Exception e, ErrorCode errorCode)
		{
			if (this.m_firstTime)
			{
				this.FirstError(message, e, errorCode);
			}
		}

		/// <summary>
		/// Log the very first error
		/// </summary>
		/// <param name="message">The error message.</param>
		/// <param name="e">The exception.</param>
		/// <param name="errorCode">The internal error code.</param>
		/// <remarks>
		/// <para>
		/// Sends the error information to <see cref="T:log4net.Util.LogLog" />'s Error method.
		/// </para>
		/// </remarks>
		// Token: 0x060007AF RID: 1967 RVA: 0x00017CC4 File Offset: 0x00015EC4
		public virtual void FirstError(string message, Exception e, ErrorCode errorCode)
		{
			this.m_enabledDateUtc = DateTime.UtcNow;
			this.m_errorCode = errorCode;
			this.m_exception = e;
			this.m_message = message;
			this.m_firstTime = false;
			if (LogLog.InternalDebugging && !LogLog.QuietMode)
			{
				LogLog.Error(OnlyOnceErrorHandler.declaringType, string.Concat(new string[]
				{
					"[",
					this.m_prefix,
					"] ErrorCode: ",
					errorCode.ToString(),
					". ",
					message
				}), e);
			}
		}

		/// <summary>
		/// Log an Error
		/// </summary>
		/// <param name="message">The error message.</param>
		/// <param name="e">The exception.</param>
		/// <remarks>
		/// <para>
		/// Invokes <see cref="M:log4net.Util.OnlyOnceErrorHandler.FirstError(System.String,System.Exception,log4net.Core.ErrorCode)" /> if and only if this is the first error or the first error after <see cref="M:log4net.Util.OnlyOnceErrorHandler.Reset" /> has been called.
		/// </para>
		/// </remarks>
		// Token: 0x060007B0 RID: 1968 RVA: 0x00017D51 File Offset: 0x00015F51
		public void Error(string message, Exception e)
		{
			this.Error(message, e, ErrorCode.GenericFailure);
		}

		/// <summary>
		/// Log an error
		/// </summary>
		/// <param name="message">The error message.</param>
		/// <remarks>
		/// <para>
		/// Invokes <see cref="M:log4net.Util.OnlyOnceErrorHandler.FirstError(System.String,System.Exception,log4net.Core.ErrorCode)" /> if and only if this is the first error or the first error after <see cref="M:log4net.Util.OnlyOnceErrorHandler.Reset" /> has been called.
		/// </para>
		/// </remarks>
		// Token: 0x060007B1 RID: 1969 RVA: 0x00017D5C File Offset: 0x00015F5C
		public void Error(string message)
		{
			this.Error(message, null, ErrorCode.GenericFailure);
		}

		/// <summary>
		/// Is error logging enabled
		/// </summary>
		/// <remarks>
		/// <para>
		/// Is error logging enabled. Logging is only enabled for the
		/// first error delivered to the <see cref="T:log4net.Util.OnlyOnceErrorHandler" />.
		/// </para>
		/// </remarks>
		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x00017D67 File Offset: 0x00015F67
		public bool IsEnabled
		{
			get
			{
				return this.m_firstTime;
			}
		}

		/// <summary>
		/// The date the first error that trigged this error handler occurred, or <see cref="F:System.DateTime.MinValue" /> if it has not been triggered.
		/// </summary>
		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060007B3 RID: 1971 RVA: 0x00017D6F File Offset: 0x00015F6F
		public DateTime EnabledDate
		{
			get
			{
				if (this.m_enabledDateUtc == DateTime.MinValue)
				{
					return DateTime.MinValue;
				}
				return this.m_enabledDateUtc.ToLocalTime();
			}
		}

		/// <summary>
		/// The UTC date the first error that trigged this error handler occured, or <see cref="F:System.DateTime.MinValue" /> if it has not been triggered.
		/// </summary>
		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x00017D94 File Offset: 0x00015F94
		public DateTime EnabledDateUtc
		{
			get
			{
				return this.m_enabledDateUtc;
			}
		}

		/// <summary>
		/// The message from the first error that trigged this error handler.
		/// </summary>
		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060007B5 RID: 1973 RVA: 0x00017D9C File Offset: 0x00015F9C
		public string ErrorMessage
		{
			get
			{
				return this.m_message;
			}
		}

		/// <summary>
		/// The exception from the first error that trigged this error handler.
		/// </summary>
		/// <remarks>
		/// May be <see langword="null" />.
		/// </remarks>
		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x00017DA4 File Offset: 0x00015FA4
		public Exception Exception
		{
			get
			{
				return this.m_exception;
			}
		}

		/// <summary>
		/// The error code from the first error that trigged this error handler.
		/// </summary>
		/// <remarks>
		/// Defaults to <see cref="F:log4net.Core.ErrorCode.GenericFailure" />
		/// </remarks>
		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060007B7 RID: 1975 RVA: 0x00017DAC File Offset: 0x00015FAC
		public ErrorCode ErrorCode
		{
			get
			{
				return this.m_errorCode;
			}
		}

		/// <summary>
		/// The UTC date the error was recorded.
		/// </summary>
		// Token: 0x040002D6 RID: 726
		private DateTime m_enabledDateUtc;

		/// <summary>
		/// Flag to indicate if it is the first error
		/// </summary>
		// Token: 0x040002D7 RID: 727
		private bool m_firstTime = true;

		/// <summary>
		/// The message recorded during the first error.
		/// </summary>
		// Token: 0x040002D8 RID: 728
		private string m_message;

		/// <summary>
		/// The exception recorded during the first error.
		/// </summary>
		// Token: 0x040002D9 RID: 729
		private Exception m_exception;

		/// <summary>
		/// The error code recorded during the first error.
		/// </summary>
		// Token: 0x040002DA RID: 730
		private ErrorCode m_errorCode;

		/// <summary>
		/// String to prefix each message with
		/// </summary>
		// Token: 0x040002DB RID: 731
		private readonly string m_prefix;

		/// <summary>
		/// The fully qualified type of the OnlyOnceErrorHandler class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x040002DC RID: 732
		private static readonly Type declaringType = typeof(OnlyOnceErrorHandler);
	}
}
