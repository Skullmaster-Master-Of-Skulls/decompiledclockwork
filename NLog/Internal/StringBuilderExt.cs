using System;
using System.Text;
using NLog.Config;

namespace NLog.Internal
{
	/// <summary>
	/// Helpers for <see cref="T:System.Text.StringBuilder" />, which is used in e.g. layout renderers.
	/// </summary>
	// Token: 0x020000B2 RID: 178
	internal static class StringBuilderExt
	{
		/// <summary>
		/// Append a value and use formatProvider of <paramref name="logEvent" /> or <paramref name="configuration" /> to convert to string.
		/// </summary>
		/// <param name="builder"></param>
		/// <param name="o">value to append.</param>
		/// <param name="logEvent">current logEvent for FormatProvider.</param>
		/// <param name="configuration">Configuration for DefaultCultureInfo</param>
		// Token: 0x06000568 RID: 1384 RVA: 0x0000C344 File Offset: 0x0000A544
		public static void Append(this StringBuilder builder, object o, LogEventInfo logEvent, LoggingConfiguration configuration)
		{
			IFormatProvider formatProvider = logEvent.FormatProvider;
			if (formatProvider == null && configuration != null)
			{
				formatProvider = configuration.DefaultCultureInfo;
			}
			builder.Append(Convert.ToString(o, formatProvider));
		}
	}
}
