using System;
using System.IO;
using log4net.Core;
using log4net.DateFormatter;

namespace log4net.Util.PatternStringConverters
{
	/// <summary>
	/// Write the current date to the output
	/// </summary>
	/// <remarks>
	/// <para>
	/// Date pattern converter, uses a <see cref="T:log4net.DateFormatter.IDateFormatter" /> to format 
	/// the current date and time to the writer as a string.
	/// </para>
	/// <para>
	/// The value of the <see cref="P:log4net.Util.PatternConverter.Option" /> determines 
	/// the formatting of the date. The following values are allowed:
	/// <list type="definition">
	/// 	<listheader>
	/// 		<term>Option value</term>
	/// 		<description>Output</description>
	/// 	</listheader>
	/// 	<item>
	/// 		<term>ISO8601</term>
	/// 		<description>
	/// 		Uses the <see cref="T:log4net.DateFormatter.Iso8601DateFormatter" /> formatter. 
	/// 		Formats using the <c>"yyyy-MM-dd HH:mm:ss,fff"</c> pattern.
	/// 		</description>
	/// 	</item>
	/// 	<item>
	/// 		<term>DATE</term>
	/// 		<description>
	/// 		Uses the <see cref="T:log4net.DateFormatter.DateTimeDateFormatter" /> formatter. 
	/// 		Formats using the <c>"dd MMM yyyy HH:mm:ss,fff"</c> for example, <c>"06 Nov 1994 15:49:37,459"</c>.
	/// 		</description>
	/// 	</item>
	/// 	<item>
	/// 		<term>ABSOLUTE</term>
	/// 		<description>
	/// 		Uses the <see cref="T:log4net.DateFormatter.AbsoluteTimeDateFormatter" /> formatter. 
	/// 		Formats using the <c>"HH:mm:ss,fff"</c> for example, <c>"15:49:37,459"</c>.
	/// 		</description>
	/// 	</item>
	/// 	<item>
	/// 		<term>other</term>
	/// 		<description>
	/// 		Any other pattern string uses the <see cref="T:log4net.DateFormatter.SimpleDateFormatter" /> formatter. 
	/// 		This formatter passes the pattern string to the <see cref="T:System.DateTime" /> 
	/// 		<see cref="M:DateTime.ToString(string)" /> method.
	/// 		For details on valid patterns see 
	/// 		<a href="http://msdn.microsoft.com/library/default.asp?url=/library/en-us/cpref/html/frlrfsystemglobalizationdatetimeformatinfoclasstopic.asp">DateTimeFormatInfo Class</a>.
	/// 		</description>
	/// 	</item>
	/// </list>
	/// </para>
	/// <para>
	/// The date and time is in the local time zone and is rendered in that zone.
	/// To output the time in Universal time see <see cref="T:log4net.Util.PatternStringConverters.UtcDatePatternConverter" />.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x020000DA RID: 218
	internal class DatePatternConverter : PatternConverter, IOptionHandler
	{
		/// <summary>
		/// Initialize the converter options
		/// </summary>
		/// <remarks>
		/// <para>
		/// This is part of the <see cref="T:log4net.Core.IOptionHandler" /> delayed object
		/// activation scheme. The <see cref="M:log4net.Util.PatternStringConverters.DatePatternConverter.ActivateOptions" /> method must 
		/// be called on this object after the configuration properties have
		/// been set. Until <see cref="M:log4net.Util.PatternStringConverters.DatePatternConverter.ActivateOptions" /> is called this
		/// object is in an undefined state and must not be used. 
		/// </para>
		/// <para>
		/// If any of the configuration properties are modified then 
		/// <see cref="M:log4net.Util.PatternStringConverters.DatePatternConverter.ActivateOptions" /> must be called again.
		/// </para>
		/// </remarks>
		// Token: 0x06000667 RID: 1639 RVA: 0x00014858 File Offset: 0x00012A58
		public void ActivateOptions()
		{
			string text = this.Option;
			if (text == null)
			{
				text = "ISO8601";
			}
			if (SystemInfo.EqualsIgnoringCase(text, "ISO8601"))
			{
				this.m_dateFormatter = new Iso8601DateFormatter();
				return;
			}
			if (SystemInfo.EqualsIgnoringCase(text, "ABSOLUTE"))
			{
				this.m_dateFormatter = new AbsoluteTimeDateFormatter();
				return;
			}
			if (SystemInfo.EqualsIgnoringCase(text, "DATE"))
			{
				this.m_dateFormatter = new DateTimeDateFormatter();
				return;
			}
			try
			{
				this.m_dateFormatter = new SimpleDateFormatter(text);
			}
			catch (Exception ex)
			{
				LogLog.Error(DatePatternConverter.declaringType, "Could not instantiate SimpleDateFormatter with [" + text + "]", ex);
				this.m_dateFormatter = new Iso8601DateFormatter();
			}
		}

		/// <summary>
		/// Write the current date to the output
		/// </summary>
		/// <param name="writer"><see cref="T:System.IO.TextWriter" /> that will receive the formatted result.</param>
		/// <param name="state">null, state is not set</param>
		/// <remarks>
		/// <para>
		/// Pass the current date and time to the <see cref="T:log4net.DateFormatter.IDateFormatter" />
		/// for it to render it to the writer.
		/// </para>
		/// <para>
		/// The date and time passed is in the local time zone.
		/// </para>
		/// </remarks>
		// Token: 0x06000668 RID: 1640 RVA: 0x00014908 File Offset: 0x00012B08
		protected override void Convert(TextWriter writer, object state)
		{
			try
			{
				this.m_dateFormatter.FormatDate(DateTime.Now, writer);
			}
			catch (Exception ex)
			{
				LogLog.Error(DatePatternConverter.declaringType, "Error occurred while converting date.", ex);
			}
		}

		/// <summary>
		/// The <see cref="T:log4net.DateFormatter.IDateFormatter" /> used to render the date to a string
		/// </summary>
		/// <remarks>
		/// <para>
		/// The <see cref="T:log4net.DateFormatter.IDateFormatter" /> used to render the date to a string
		/// </para>
		/// </remarks>
		// Token: 0x0400028B RID: 651
		protected IDateFormatter m_dateFormatter;

		/// <summary>
		/// The fully qualified type of the DatePatternConverter class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x0400028C RID: 652
		private static readonly Type declaringType = typeof(DatePatternConverter);
	}
}
