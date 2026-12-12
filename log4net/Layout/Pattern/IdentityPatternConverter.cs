using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	/// <summary>
	/// Writes the event identity to the output
	/// </summary>
	/// <remarks>
	/// <para>
	/// Writes the value of the <see cref="P:log4net.Core.LoggingEvent.Identity" /> to
	/// the output writer.
	/// </para>
	/// </remarks>
	/// <author>Daniel Cazzulino</author>
	/// <author>Nicko Cadell</author>
	// Token: 0x02000096 RID: 150
	internal sealed class IdentityPatternConverter : PatternLayoutConverter
	{
		/// <summary>
		/// Writes the event identity to the output
		/// </summary>
		/// <param name="writer"><see cref="T:System.IO.TextWriter" /> that will receive the formatted result.</param>
		/// <param name="loggingEvent">the event being logged</param>
		/// <remarks>
		/// <para>
		/// Writes the value of the <paramref name="loggingEvent" /> 
		/// <see cref="P:log4net.Core.LoggingEvent.Identity" /> to
		/// the output <paramref name="writer" />.
		/// </para>
		/// </remarks>
		// Token: 0x060004B6 RID: 1206 RVA: 0x0000F0F0 File Offset: 0x0000D2F0
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.Identity);
		}
	}
}
