using System;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	/// <summary>
	/// Write the exception text to the output
	/// </summary>
	/// <remarks>
	/// <para>
	/// If an exception object is stored in the logging event
	/// it will be rendered into the pattern output with a
	/// trailing newline.
	/// </para>
	/// <para>
	/// If there is no exception then nothing will be output
	/// and no trailing newline will be appended.
	/// It is typical to put a newline before the exception
	/// and to have the exception as the last data in the pattern.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x02000093 RID: 147
	internal sealed class ExceptionPatternConverter : PatternLayoutConverter
	{
		/// <summary>
		/// Default constructor
		/// </summary>
		// Token: 0x060004B0 RID: 1200 RVA: 0x0000EF91 File Offset: 0x0000D191
		public ExceptionPatternConverter()
		{
			this.IgnoresException = false;
		}

		/// <summary>
		/// Write the exception text to the output
		/// </summary>
		/// <param name="writer"><see cref="T:System.IO.TextWriter" /> that will receive the formatted result.</param>
		/// <param name="loggingEvent">the event being logged</param>
		/// <remarks>
		/// <para>
		/// If an exception object is stored in the logging event
		/// it will be rendered into the pattern output with a
		/// trailing newline.
		/// </para>
		/// <para>
		/// If there is no exception or the exception property specified
		/// by the Option value does not exist then nothing will be output
		/// and no trailing newline will be appended.
		/// It is typical to put a newline before the exception
		/// and to have the exception as the last data in the pattern.
		/// </para>
		/// <para>
		/// Recognized values for the Option parameter are:
		/// </para>
		/// <list type="bullet">
		/// 	<item>
		/// 		<description>Message</description>
		/// 	</item>
		/// 	<item>
		/// 		<description>Source</description>
		/// 	</item>
		/// 	<item>
		/// 		<description>StackTrace</description>
		/// 	</item>
		/// 	<item>
		/// 		<description>TargetSite</description>
		/// 	</item>
		/// 	<item>
		/// 		<description>HelpLink</description>
		/// 	</item>		
		/// </list>
		/// </remarks>
		// Token: 0x060004B1 RID: 1201 RVA: 0x0000EFA0 File Offset: 0x0000D1A0
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			if (loggingEvent.ExceptionObject != null && this.Option != null && this.Option.Length > 0)
			{
				string text;
				if ((text = this.Option.ToLower()) != null)
				{
					if (text == "message")
					{
						PatternConverter.WriteObject(writer, loggingEvent.Repository, loggingEvent.ExceptionObject.Message);
						return;
					}
					if (text == "source")
					{
						PatternConverter.WriteObject(writer, loggingEvent.Repository, loggingEvent.ExceptionObject.Source);
						return;
					}
					if (text == "stacktrace")
					{
						PatternConverter.WriteObject(writer, loggingEvent.Repository, loggingEvent.ExceptionObject.StackTrace);
						return;
					}
					if (text == "targetsite")
					{
						PatternConverter.WriteObject(writer, loggingEvent.Repository, loggingEvent.ExceptionObject.TargetSite);
						return;
					}
					if (!(text == "helplink"))
					{
						return;
					}
					PatternConverter.WriteObject(writer, loggingEvent.Repository, loggingEvent.ExceptionObject.HelpLink);
					return;
				}
			}
			else
			{
				string exceptionString = loggingEvent.GetExceptionString();
				if (exceptionString != null && exceptionString.Length > 0)
				{
					writer.WriteLine(exceptionString);
				}
			}
		}
	}
}
