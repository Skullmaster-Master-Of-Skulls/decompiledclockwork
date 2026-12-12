using System;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	/// <summary>
	/// Converter for logger name
	/// </summary>
	/// <remarks>
	/// <para>
	/// Outputs the <see cref="P:log4net.Core.LoggingEvent.LoggerName" /> of the event.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x0200009A RID: 154
	internal sealed class LoggerPatternConverter : NamedPatternConverter
	{
		/// <summary>
		/// Gets the fully qualified name of the logger
		/// </summary>
		/// <param name="loggingEvent">the event being logged</param>
		/// <returns>The fully qualified logger name</returns>
		/// <remarks>
		/// <para>
		/// Returns the <see cref="P:log4net.Core.LoggingEvent.LoggerName" /> of the <paramref name="loggingEvent" />.
		/// </para>
		/// </remarks>
		// Token: 0x060004C1 RID: 1217 RVA: 0x0000F28F File Offset: 0x0000D48F
		protected override string GetFullyQualifiedName(LoggingEvent loggingEvent)
		{
			return loggingEvent.LoggerName;
		}
	}
}
