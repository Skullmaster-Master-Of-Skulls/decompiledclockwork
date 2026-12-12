using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	/// <summary>
	/// Writes the caller location file name to the output
	/// </summary>
	/// <remarks>
	/// <para>
	/// Writes the value of the <see cref="P:log4net.Core.LocationInfo.FileName" /> for
	/// the event to the output writer.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x02000094 RID: 148
	internal sealed class FileLocationPatternConverter : PatternLayoutConverter
	{
		/// <summary>
		/// Write the caller location file name to the output
		/// </summary>
		/// <param name="writer"><see cref="T:System.IO.TextWriter" /> that will receive the formatted result.</param>
		/// <param name="loggingEvent">the event being logged</param>
		/// <remarks>
		/// <para>
		/// Writes the value of the <see cref="P:log4net.Core.LocationInfo.FileName" /> for
		/// the <paramref name="loggingEvent" /> to the output <paramref name="writer" />.
		/// </para>
		/// </remarks>
		// Token: 0x060004B2 RID: 1202 RVA: 0x0000F0BA File Offset: 0x0000D2BA
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.LocationInformation.FileName);
		}
	}
}
