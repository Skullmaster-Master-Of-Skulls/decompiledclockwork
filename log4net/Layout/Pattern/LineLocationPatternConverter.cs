using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	/// <summary>
	/// Write the caller location line number to the output
	/// </summary>
	/// <remarks>
	/// <para>
	/// Writes the value of the <see cref="P:log4net.Core.LocationInfo.LineNumber" /> for
	/// the event to the output writer.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x02000098 RID: 152
	internal sealed class LineLocationPatternConverter : PatternLayoutConverter
	{
		/// <summary>
		/// Write the caller location line number to the output
		/// </summary>
		/// <param name="writer"><see cref="T:System.IO.TextWriter" /> that will receive the formatted result.</param>
		/// <param name="loggingEvent">the event being logged</param>
		/// <remarks>
		/// <para>
		/// Writes the value of the <see cref="P:log4net.Core.LocationInfo.LineNumber" /> for
		/// the <paramref name="loggingEvent" /> to the output <paramref name="writer" />.
		/// </para>
		/// </remarks>
		// Token: 0x060004BA RID: 1210 RVA: 0x0000F121 File Offset: 0x0000D321
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.LocationInformation.LineNumber);
		}
	}
}
