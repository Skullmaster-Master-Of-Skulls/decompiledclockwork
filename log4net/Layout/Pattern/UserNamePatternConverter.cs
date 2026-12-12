using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	/// <summary>
	/// Converter to include event user name
	/// </summary>
	/// <author>Douglas de la Torre</author>
	/// <author>Nicko Cadell</author>
	// Token: 0x020000A4 RID: 164
	internal sealed class UserNamePatternConverter : PatternLayoutConverter
	{
		/// <summary>
		/// Convert the pattern to the rendered message
		/// </summary>
		/// <param name="writer"><see cref="T:System.IO.TextWriter" /> that will receive the formatted result.</param>
		/// <param name="loggingEvent">the event being logged</param>
		// Token: 0x060004DA RID: 1242 RVA: 0x0000F5B4 File Offset: 0x0000D7B4
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.UserName);
		}
	}
}
