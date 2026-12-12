using System;
using System.Threading;
using NLog.Common;

namespace NLog.Internal
{
	/// <summary>
	/// Helper class for dealing with exceptions.
	/// </summary>
	// Token: 0x0200007F RID: 127
	internal static class ExceptionHelper
	{
		/// <summary>
		/// Mark this exception as logged to the <see cref="T:NLog.Common.InternalLogger" />.
		/// </summary>
		/// <param name="exception"></param>
		/// <returns></returns>
		// Token: 0x0600042B RID: 1067 RVA: 0x0000947C File Offset: 0x0000767C
		public static void MarkAsLoggedToInternalLogger(this Exception exception)
		{
			if (exception != null)
			{
				exception.Data["NLog.ExceptionLoggedToInternalLogger"] = true;
			}
		}

		/// <summary>
		/// Is this exception logged to the <see cref="T:NLog.Common.InternalLogger" />? 
		/// </summary>
		/// <param name="exception"></param>
		/// <returns><c>true</c>if the <paramref name="exception" /> has been logged to the <see cref="T:NLog.Common.InternalLogger" />.</returns>
		// Token: 0x0600042C RID: 1068 RVA: 0x00009498 File Offset: 0x00007698
		public static bool IsLoggedToInternalLogger(this Exception exception)
		{
			return exception != null && ((exception.Data["NLog.ExceptionLoggedToInternalLogger"] as bool?) ?? false);
		}

		/// <summary>
		/// Determines whether the exception must be rethrown and logs the error to the <see cref="T:NLog.Common.InternalLogger" /> if <see cref="M:NLog.Internal.ExceptionHelper.IsLoggedToInternalLogger(System.Exception)" /> is <c>false</c>.
		///
		/// Advised to log first the error to the <see cref="T:NLog.Common.InternalLogger" /> before calling this method.
		/// </summary>
		/// <param name="exception">The exception to check.</param>
		/// <returns><c>true</c>if the <paramref name="exception" /> must be rethrown, <c>false</c> otherwise.</returns>
		// Token: 0x0600042D RID: 1069 RVA: 0x000094D8 File Offset: 0x000076D8
		public static bool MustBeRethrown(this Exception exception)
		{
			if (exception.MustBeRethrownImmediately())
			{
				return true;
			}
			bool flag = exception is NLogConfigurationException;
			if (!exception.IsLoggedToInternalLogger())
			{
				LogLevel logLevel = (flag ? LogLevel.Warn : LogLevel.Error);
				InternalLogger.Log(exception, logLevel, "Error has been raised.");
			}
			return flag ? (LogManager.ThrowConfigExceptions ?? LogManager.ThrowExceptions) : LogManager.ThrowExceptions;
		}

		/// <summary>
		/// Determines whether the exception must be rethrown immediately, without logging the error to the <see cref="T:NLog.Common.InternalLogger" />.
		///
		/// Only used this method in special cases.
		/// </summary>
		/// <param name="exception">The exception to check.</param>
		/// <returns><c>true</c>if the <paramref name="exception" /> must be rethrown, <c>false</c> otherwise.</returns>
		// Token: 0x0600042E RID: 1070 RVA: 0x00009546 File Offset: 0x00007746
		public static bool MustBeRethrownImmediately(this Exception exception)
		{
			return exception is StackOverflowException || exception is ThreadAbortException || exception is OutOfMemoryException;
		}

		// Token: 0x040000D5 RID: 213
		private const string LoggedKey = "NLog.ExceptionLoggedToInternalLogger";
	}
}
