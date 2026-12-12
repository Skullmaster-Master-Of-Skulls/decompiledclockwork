using System;

namespace Google.Apis.Logging
{
	/// <summary>Describes a logging interface which is used for outputting messages.</summary>
	// Token: 0x0200001A RID: 26
	public interface ILogger
	{
		/// <summary>Gets an indication whether debug output is logged or not.</summary>
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600008C RID: 140
		bool IsDebugEnabled { get; }

		/// <summary>Returns a logger which will be associated with the specified type.</summary>
		/// <param name="type">Type to which this logger belongs.</param>
		/// <returns>A type-associated logger.</returns>
		// Token: 0x0600008D RID: 141
		ILogger ForType(Type type);

		/// <summary>Returns a logger which will be associated with the specified type.</summary>
		/// <returns>A type-associated logger.</returns>
		// Token: 0x0600008E RID: 142
		ILogger ForType<T>();

		/// <summary>Logs a debug message.</summary>
		/// <param name="message">The message to log.</param>
		/// <param name="formatArgs">String.Format arguments (if applicable).</param>
		// Token: 0x0600008F RID: 143
		void Debug(string message, params object[] formatArgs);

		/// <summary>Logs an info message.</summary>
		/// <param name="message">The message to log.</param>
		/// <param name="formatArgs">String.Format arguments (if applicable).</param>
		// Token: 0x06000090 RID: 144
		void Info(string message, params object[] formatArgs);

		/// <summary>Logs a warning.</summary>
		/// <param name="message">The message to log.</param>
		/// <param name="formatArgs">String.Format arguments (if applicable).</param>
		// Token: 0x06000091 RID: 145
		void Warning(string message, params object[] formatArgs);

		/// <summary>Logs an error message resulting from an exception.</summary>
		/// <param name="exception"></param>
		/// <param name="message">The message to log.</param>
		/// <param name="formatArgs">String.Format arguments (if applicable).</param>
		// Token: 0x06000092 RID: 146
		void Error(Exception exception, string message, params object[] formatArgs);

		/// <summary>Logs an error message.</summary>
		/// <param name="message">The message to log.</param>
		/// <param name="formatArgs">String.Format arguments (if applicable).</param>
		// Token: 0x06000093 RID: 147
		void Error(string message, params object[] formatArgs);
	}
}
