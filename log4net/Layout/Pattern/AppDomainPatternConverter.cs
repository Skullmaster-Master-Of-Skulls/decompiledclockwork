using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	/// <summary>
	/// Write the event appdomain name to the output
	/// </summary>
	/// <remarks>
	/// <para>
	/// Writes the <see cref="P:log4net.Core.LoggingEvent.Domain" /> to the output writer.
	/// </para>
	/// </remarks>
	/// <author>Daniel Cazzulino</author>
	/// <author>Nicko Cadell</author>
	// Token: 0x0200008C RID: 140
	internal sealed class AppDomainPatternConverter : PatternLayoutConverter
	{
		/// <summary>
		/// Write the event appdomain name to the output
		/// </summary>
		/// <param name="writer"><see cref="T:System.IO.TextWriter" /> that will receive the formatted result.</param>
		/// <param name="loggingEvent">the event being logged</param>
		/// <remarks>
		/// <para>
		/// Writes the <see cref="P:log4net.Core.LoggingEvent.Domain" /> to the output <paramref name="writer" />.
		/// </para>
		/// </remarks>
		// Token: 0x0600049F RID: 1183 RVA: 0x0000ECB0 File Offset: 0x0000CEB0
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.Domain);
		}
	}
}
