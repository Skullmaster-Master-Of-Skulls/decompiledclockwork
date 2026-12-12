using System;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// The short date in a sortable format yyyy-MM-dd.
	/// </summary>
	// Token: 0x020000ED RID: 237
	[LayoutRenderer("shortdate")]
	[ThreadAgnostic]
	public class ShortDateLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Gets or sets a value indicating whether to output UTC time instead of local time.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060006D1 RID: 1745 RVA: 0x0000F4FC File Offset: 0x0000D6FC
		// (set) Token: 0x060006D2 RID: 1746 RVA: 0x0000F504 File Offset: 0x0000D704
		[DefaultValue(false)]
		public bool UniversalTime { get; set; }

		/// <summary>
		/// Renders the current short date string (yyyy-MM-dd) and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x060006D3 RID: 1747 RVA: 0x0000F510 File Offset: 0x0000D710
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			DateTime dateTime = logEvent.TimeStamp;
			if (this.UniversalTime)
			{
				dateTime = dateTime.ToUniversalTime();
				ShortDateLayoutRenderer.CachedUtcDate.AppendDate(builder, dateTime);
				return;
			}
			ShortDateLayoutRenderer.CachedLocalDate.AppendDate(builder, dateTime);
		}

		// Token: 0x040001ED RID: 493
		private static readonly ShortDateLayoutRenderer.DateData CachedUtcDate = new ShortDateLayoutRenderer.DateData();

		// Token: 0x040001EE RID: 494
		private static readonly ShortDateLayoutRenderer.DateData CachedLocalDate = new ShortDateLayoutRenderer.DateData();

		// Token: 0x020000EE RID: 238
		private class DateData
		{
			/// <summary>
			/// Appends a date in format yyyy-MM-dd to the StringBuilder.
			/// The DateTime.ToString() result is cached for future uses
			/// since it only changes once a day. This optimization yields a
			/// performance boost of 40% and makes the renderer allocation-free
			/// in must cases.
			/// </summary>
			/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the date to</param>
			/// <param name="timestamp">The date to append</param>
			// Token: 0x060006D6 RID: 1750 RVA: 0x0000F56C File Offset: 0x0000D76C
			public void AppendDate(StringBuilder builder, DateTime timestamp)
			{
				if (this.formattedDate == null || this.date.Day != timestamp.Day || this.date.Month != timestamp.Month || this.date.Year != timestamp.Year)
				{
					this.date = timestamp;
					this.formattedDate = timestamp.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
				}
				builder.Append(this.formattedDate);
			}

			// Token: 0x040001F0 RID: 496
			private DateTime date;

			// Token: 0x040001F1 RID: 497
			private string formattedDate;
		}
	}
}
