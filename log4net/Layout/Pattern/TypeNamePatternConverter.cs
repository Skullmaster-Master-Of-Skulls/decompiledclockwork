using System;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	/// <summary>
	/// Pattern converter for the class name
	/// </summary>
	/// <remarks>
	/// <para>
	/// Outputs the <see cref="P:log4net.Core.LocationInfo.ClassName" /> of the event.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x020000A3 RID: 163
	internal sealed class TypeNamePatternConverter : NamedPatternConverter
	{
		/// <summary>
		/// Gets the fully qualified name of the class
		/// </summary>
		/// <param name="loggingEvent">the event being logged</param>
		/// <returns>The fully qualified type name for the caller location</returns>
		/// <remarks>
		/// <para>
		/// Returns the <see cref="P:log4net.Core.LocationInfo.ClassName" /> of the <paramref name="loggingEvent" />.
		/// </para>
		/// </remarks>
		// Token: 0x060004D8 RID: 1240 RVA: 0x0000F59F File Offset: 0x0000D79F
		protected override string GetFullyQualifiedName(LoggingEvent loggingEvent)
		{
			return loggingEvent.LocationInformation.ClassName;
		}
	}
}
