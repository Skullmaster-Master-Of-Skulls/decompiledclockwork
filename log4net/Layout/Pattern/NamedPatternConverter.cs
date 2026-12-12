using System;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	/// <summary>
	/// Converter to output and truncate <c>'.'</c> separated strings
	/// </summary>
	/// <remarks>
	/// <para>
	/// This abstract class supports truncating a <c>'.'</c> separated string
	/// to show a specified number of elements from the right hand side.
	/// This is used to truncate class names that are fully qualified.
	/// </para>
	/// <para>
	/// Subclasses should override the <see cref="M:log4net.Layout.Pattern.NamedPatternConverter.GetFullyQualifiedName(log4net.Core.LoggingEvent)" /> method to
	/// return the fully qualified string.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x02000099 RID: 153
	public abstract class NamedPatternConverter : PatternLayoutConverter, IOptionHandler
	{
		/// <summary>
		/// Initialize the converter 
		/// </summary>
		/// <remarks>
		/// <para>
		/// This is part of the <see cref="T:log4net.Core.IOptionHandler" /> delayed object
		/// activation scheme. The <see cref="M:log4net.Layout.Pattern.NamedPatternConverter.ActivateOptions" /> method must 
		/// be called on this object after the configuration properties have
		/// been set. Until <see cref="M:log4net.Layout.Pattern.NamedPatternConverter.ActivateOptions" /> is called this
		/// object is in an undefined state and must not be used. 
		/// </para>
		/// <para>
		/// If any of the configuration properties are modified then 
		/// <see cref="M:log4net.Layout.Pattern.NamedPatternConverter.ActivateOptions" /> must be called again.
		/// </para>
		/// </remarks>
		// Token: 0x060004BC RID: 1212 RVA: 0x0000F13C File Offset: 0x0000D33C
		public void ActivateOptions()
		{
			this.m_precision = 0;
			if (this.Option != null)
			{
				string text = this.Option.Trim();
				if (text.Length > 0)
				{
					int num;
					if (SystemInfo.TryParse(text, out num))
					{
						if (num <= 0)
						{
							LogLog.Error(NamedPatternConverter.declaringType, "NamedPatternConverter: Precision option (" + text + ") isn't a positive integer.");
							return;
						}
						this.m_precision = num;
						return;
					}
					else
					{
						LogLog.Error(NamedPatternConverter.declaringType, "NamedPatternConverter: Precision option \"" + text + "\" not a decimal integer.");
					}
				}
			}
		}

		/// <summary>
		/// Get the fully qualified string data
		/// </summary>
		/// <param name="loggingEvent">the event being logged</param>
		/// <returns>the fully qualified name</returns>
		/// <remarks>
		/// <para>
		/// Overridden by subclasses to get the fully qualified name before the
		/// precision is applied to it.
		/// </para>
		/// <para>
		/// Return the fully qualified <c>'.'</c> (dot/period) separated string.
		/// </para>
		/// </remarks>
		// Token: 0x060004BD RID: 1213
		protected abstract string GetFullyQualifiedName(LoggingEvent loggingEvent);

		/// <summary>
		/// Convert the pattern to the rendered message
		/// </summary>
		/// <param name="writer"><see cref="T:System.IO.TextWriter" /> that will receive the formatted result.</param>
		/// <param name="loggingEvent">the event being logged</param>
		/// <remarks>
		/// Render the <see cref="M:log4net.Layout.Pattern.NamedPatternConverter.GetFullyQualifiedName(log4net.Core.LoggingEvent)" /> to the precision
		/// specified by the <see cref="P:log4net.Util.PatternConverter.Option" /> property.
		/// </remarks>
		// Token: 0x060004BE RID: 1214 RVA: 0x0000F1B8 File Offset: 0x0000D3B8
		protected sealed override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			string text = this.GetFullyQualifiedName(loggingEvent);
			if (this.m_precision <= 0 || text == null || text.Length < 2)
			{
				writer.Write(text);
				return;
			}
			int num = text.Length;
			string text2 = string.Empty;
			if (text.EndsWith("."))
			{
				text2 = ".";
				text = text.Substring(0, num - 1);
				num--;
			}
			int num2 = text.LastIndexOf(".");
			int num3 = 1;
			while (num2 > 0 && num3 < this.m_precision)
			{
				num2 = text.LastIndexOf('.', num2 - 1);
				num3++;
			}
			if (num2 == -1)
			{
				writer.Write(text + text2);
				return;
			}
			writer.Write(text.Substring(num2 + 1, num - num2 - 1) + text2);
		}

		// Token: 0x04000200 RID: 512
		private const string DOT = ".";

		// Token: 0x04000201 RID: 513
		private int m_precision;

		/// <summary>
		/// The fully qualified type of the NamedPatternConverter class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x04000202 RID: 514
		private static readonly Type declaringType = typeof(NamedPatternConverter);
	}
}
