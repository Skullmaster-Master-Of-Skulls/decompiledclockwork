using System;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	/// <summary>
	/// Write the caller stack frames to the output
	/// </summary>
	/// <remarks>
	/// <para>
	/// Writes the <see cref="P:log4net.Core.LocationInfo.StackFrames" /> to the output writer, using format:
	/// type3.MethodCall3 &gt; type2.MethodCall2 &gt; type1.MethodCall1
	/// </para>
	/// </remarks>
	/// <author>Michael Cromwell</author>
	// Token: 0x020000A0 RID: 160
	internal class StackTracePatternConverter : PatternLayoutConverter, IOptionHandler
	{
		/// <summary>
		/// Initialize the converter
		/// </summary>
		/// <remarks>
		/// <para>
		/// This is part of the <see cref="T:log4net.Core.IOptionHandler" /> delayed object
		/// activation scheme. The <see cref="M:log4net.Layout.Pattern.StackTracePatternConverter.ActivateOptions" /> method must 
		/// be called on this object after the configuration properties have
		/// been set. Until <see cref="M:log4net.Layout.Pattern.StackTracePatternConverter.ActivateOptions" /> is called this
		/// object is in an undefined state and must not be used. 
		/// </para>
		/// <para>
		/// If any of the configuration properties are modified then 
		/// <see cref="M:log4net.Layout.Pattern.StackTracePatternConverter.ActivateOptions" /> must be called again.
		/// </para>
		/// </remarks>
		// Token: 0x060004CE RID: 1230 RVA: 0x0000F390 File Offset: 0x0000D590
		public void ActivateOptions()
		{
			if (this.Option == null)
			{
				return;
			}
			string text = this.Option.Trim();
			if (text.Length != 0)
			{
				int num;
				if (SystemInfo.TryParse(text, out num))
				{
					if (num <= 0)
					{
						LogLog.Error(StackTracePatternConverter.declaringType, "StackTracePatternConverter: StackeFrameLevel option (" + text + ") isn't a positive integer.");
						return;
					}
					this.m_stackFrameLevel = num;
					return;
				}
				else
				{
					LogLog.Error(StackTracePatternConverter.declaringType, "StackTracePatternConverter: StackFrameLevel option \"" + text + "\" not a decimal integer.");
				}
			}
		}

		/// <summary>
		/// Write the strack frames to the output
		/// </summary>
		/// <param name="writer"><see cref="T:System.IO.TextWriter" /> that will receive the formatted result.</param>
		/// <param name="loggingEvent">the event being logged</param>
		/// <remarks>
		/// <para>
		/// Writes the <see cref="P:log4net.Core.LocationInfo.StackFrames" /> to the output writer.
		/// </para>
		/// </remarks>
		// Token: 0x060004CF RID: 1231 RVA: 0x0000F408 File Offset: 0x0000D608
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			StackFrameItem[] stackFrames = loggingEvent.LocationInformation.StackFrames;
			if (stackFrames == null || stackFrames.Length <= 0)
			{
				LogLog.Error(StackTracePatternConverter.declaringType, "loggingEvent.LocationInformation.StackFrames was null or empty.");
				return;
			}
			int i = this.m_stackFrameLevel - 1;
			while (i >= 0)
			{
				if (i >= stackFrames.Length)
				{
					i--;
				}
				else
				{
					StackFrameItem stackFrameItem = stackFrames[i];
					writer.Write("{0}.{1}", stackFrameItem.ClassName, this.GetMethodInformation(stackFrameItem.Method));
					if (i > 0)
					{
						writer.Write(" > ");
					}
					i--;
				}
			}
		}

		/// <summary>
		/// Returns the Name of the method
		/// </summary>
		/// <param name="method"></param>
		/// <remarks>This method was created, so this class could be used as a base class for StackTraceDetailPatternConverter</remarks>
		/// <returns>string</returns>
		// Token: 0x060004D0 RID: 1232 RVA: 0x0000F489 File Offset: 0x0000D689
		internal virtual string GetMethodInformation(MethodItem method)
		{
			return method.Name;
		}

		// Token: 0x04000203 RID: 515
		private int m_stackFrameLevel = 1;

		/// <summary>
		/// The fully qualified type of the StackTracePatternConverter class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x04000204 RID: 516
		private static readonly Type declaringType = typeof(StackTracePatternConverter);
	}
}
