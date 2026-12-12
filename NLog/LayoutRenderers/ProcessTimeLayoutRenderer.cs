using System;
using System.Globalization;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// The process time in format HH:mm:ss.mmm.
	/// </summary>
	// Token: 0x020000E9 RID: 233
	[LayoutRenderer("processtime")]
	[ThreadAgnostic]
	public class ProcessTimeLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Renders the current process running time and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x060006AC RID: 1708 RVA: 0x0000EECC File Offset: 0x0000D0CC
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			TimeSpan timeSpan = logEvent.TimeStamp.ToUniversalTime() - LogEventInfo.ZeroDate;
			CultureInfo culture = base.GetCulture(logEvent, null);
			ProcessTimeLayoutRenderer.WritetTimestamp(builder, timeSpan, culture);
		}

		/// <summary>
		/// Write timestamp to builder with format hh:mm:ss:fff
		/// </summary>
		/// <param name="builder"></param>
		/// <param name="ts"></param>
		/// <param name="culture"></param>
		// Token: 0x060006AD RID: 1709 RVA: 0x0000EF04 File Offset: 0x0000D104
		internal static void WritetTimestamp(StringBuilder builder, TimeSpan ts, CultureInfo culture)
		{
			string text;
			string text2;
			if (culture != null)
			{
				text = culture.DateTimeFormat.TimeSeparator;
				text2 = culture.NumberFormat.NumberDecimalSeparator;
			}
			else
			{
				text = ":";
				text2 = ".";
			}
			if (ts.Hours < 10)
			{
				builder.Append('0');
			}
			builder.Append(ts.Hours);
			builder.Append(text);
			if (ts.Minutes < 10)
			{
				builder.Append('0');
			}
			builder.Append(ts.Minutes);
			builder.Append(text);
			if (ts.Seconds < 10)
			{
				builder.Append('0');
			}
			builder.Append(ts.Seconds);
			builder.Append(text2);
			if (ts.Milliseconds < 100)
			{
				builder.Append('0');
				if (ts.Milliseconds < 10)
				{
					builder.Append('0');
					if (ts.Milliseconds < 0)
					{
						builder.Append('0');
						return;
					}
				}
			}
			builder.Append(ts.Milliseconds);
		}
	}
}
