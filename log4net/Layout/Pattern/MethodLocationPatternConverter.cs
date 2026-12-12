using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	/// <summary>
	/// Write the method name to the output
	/// </summary>
	/// <remarks>
	/// <para>
	/// Writes the caller location <see cref="P:log4net.Core.LocationInfo.MethodName" /> to
	/// the output.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x0200009C RID: 156
	internal sealed class MethodLocationPatternConverter : PatternLayoutConverter
	{
		/// <summary>
		/// Write the method name to the output
		/// </summary>
		/// <param name="writer"><see cref="T:System.IO.TextWriter" /> that will receive the formatted result.</param>
		/// <param name="loggingEvent">the event being logged</param>
		/// <remarks>
		/// <para>
		/// Writes the caller location <see cref="P:log4net.Core.LocationInfo.MethodName" /> to
		/// the output.
		/// </para>
		/// </remarks>
		// Token: 0x060004C5 RID: 1221 RVA: 0x0000F2B0 File Offset: 0x0000D4B0
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.LocationInformation.MethodName);
		}
	}
}
