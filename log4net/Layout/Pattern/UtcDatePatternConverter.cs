using System;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	/// <summary>
	/// Write the TimeStamp to the output
	/// </summary>
	/// <remarks>
	/// <para>
	/// Date pattern converter, uses a <see cref="T:log4net.DateFormatter.IDateFormatter" /> to format 
	/// the date of a <see cref="T:log4net.Core.LoggingEvent" />.
	/// </para>
	/// <para>
	/// Uses a <see cref="T:log4net.DateFormatter.IDateFormatter" /> to format the <see cref="P:log4net.Core.LoggingEvent.TimeStamp" /> 
	/// in Universal time.
	/// </para>
	/// <para>
	/// See the <see cref="T:log4net.Layout.Pattern.DatePatternConverter" /> for details on the date pattern syntax.
	/// </para>
	/// </remarks>
	/// <seealso cref="T:log4net.Layout.Pattern.DatePatternConverter" />
	/// <author>Nicko Cadell</author>
	// Token: 0x020000A5 RID: 165
	internal class UtcDatePatternConverter : DatePatternConverter
	{
		/// <summary>
		/// Write the TimeStamp to the output
		/// </summary>
		/// <param name="writer"><see cref="T:System.IO.TextWriter" /> that will receive the formatted result.</param>
		/// <param name="loggingEvent">the event being logged</param>
		/// <remarks>
		/// <para>
		/// Pass the <see cref="P:log4net.Core.LoggingEvent.TimeStamp" /> to the <see cref="T:log4net.DateFormatter.IDateFormatter" />
		/// for it to render it to the writer.
		/// </para>
		/// <para>
		/// The <see cref="P:log4net.Core.LoggingEvent.TimeStamp" /> passed is in the local time zone, this is converted
		/// to Universal time before it is rendered.
		/// </para>
		/// </remarks>
		/// <seealso cref="T:log4net.Layout.Pattern.DatePatternConverter" />
		// Token: 0x060004DC RID: 1244 RVA: 0x0000F5CC File Offset: 0x0000D7CC
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			try
			{
				this.m_dateFormatter.FormatDate(loggingEvent.TimeStampUtc, writer);
			}
			catch (Exception ex)
			{
				LogLog.Error(UtcDatePatternConverter.declaringType, "Error occurred while converting date.", ex);
			}
		}

		/// <summary>
		/// The fully qualified type of the UtcDatePatternConverter class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x04000206 RID: 518
		private static readonly Type declaringType = typeof(UtcDatePatternConverter);
	}
}
