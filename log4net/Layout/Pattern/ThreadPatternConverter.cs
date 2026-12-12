using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	/// <summary>
	/// Converter to include event thread name
	/// </summary>
	/// <remarks>
	/// <para>
	/// Writes the <see cref="P:log4net.Core.LoggingEvent.ThreadName" /> to the output.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x020000A2 RID: 162
	internal sealed class ThreadPatternConverter : PatternLayoutConverter
	{
		/// <summary>
		/// Write the ThreadName to the output
		/// </summary>
		/// <param name="writer"><see cref="T:System.IO.TextWriter" /> that will receive the formatted result.</param>
		/// <param name="loggingEvent">the event being logged</param>
		/// <remarks>
		/// <para>
		/// Writes the <see cref="P:log4net.Core.LoggingEvent.ThreadName" /> to the <paramref name="writer" />.
		/// </para>
		/// </remarks>
		// Token: 0x060004D6 RID: 1238 RVA: 0x0000F589 File Offset: 0x0000D789
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.ThreadName);
		}
	}
}
