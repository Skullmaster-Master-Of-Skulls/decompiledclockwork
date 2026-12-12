using System;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	/// <summary>
	/// Property pattern converter
	/// </summary>
	/// <remarks>
	/// <para>
	/// Writes out the value of a named property. The property name
	/// should be set in the <see cref="P:log4net.Util.PatternConverter.Option" />
	/// property.
	/// </para>
	/// <para>
	/// If the <see cref="P:log4net.Util.PatternConverter.Option" /> is set to <c>null</c>
	/// then all the properties are written as key value pairs.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x0200009E RID: 158
	internal sealed class PropertyPatternConverter : PatternLayoutConverter
	{
		/// <summary>
		/// Write the property value to the output
		/// </summary>
		/// <param name="writer"><see cref="T:System.IO.TextWriter" /> that will receive the formatted result.</param>
		/// <param name="loggingEvent">the event being logged</param>
		/// <remarks>
		/// <para>
		/// Writes out the value of a named property. The property name
		/// should be set in the <see cref="P:log4net.Util.PatternConverter.Option" />
		/// property.
		/// </para>
		/// <para>
		/// If the <see cref="P:log4net.Util.PatternConverter.Option" /> is set to <c>null</c>
		/// then all the properties are written as key value pairs.
		/// </para>
		/// </remarks>
		// Token: 0x060004C9 RID: 1225 RVA: 0x0000F2EC File Offset: 0x0000D4EC
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			if (this.Option != null)
			{
				PatternConverter.WriteObject(writer, loggingEvent.Repository, loggingEvent.LookupProperty(this.Option));
				return;
			}
			PatternConverter.WriteDictionary(writer, loggingEvent.Repository, loggingEvent.GetProperties());
		}
	}
}
