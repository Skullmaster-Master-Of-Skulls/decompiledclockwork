using System;
using NLog.Config;

namespace NLog.Time
{
	/// <summary>
	/// Defines source of current time.
	/// </summary>
	// Token: 0x02000189 RID: 393
	[NLogConfigurationItem]
	public abstract class TimeSource
	{
		/// <summary>
		/// Gets current time.
		/// </summary>
		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000E8A RID: 3722
		public abstract DateTime Time { get; }

		/// <summary>
		/// Gets or sets current global time source used in all log events.
		/// </summary>
		/// <remarks>
		/// Default time source is <see cref="T:NLog.Time.FastLocalTimeSource" />.
		/// </remarks>
		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000E8B RID: 3723 RVA: 0x00023940 File Offset: 0x00021B40
		// (set) Token: 0x06000E8C RID: 3724 RVA: 0x00023947 File Offset: 0x00021B47
		public static TimeSource Current
		{
			get
			{
				return TimeSource.currentSource;
			}
			set
			{
				TimeSource.currentSource = value;
			}
		}

		/// <summary>
		/// Returns a <see cref="T:System.String" /> that represents this instance.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.String" /> that represents this instance.
		/// </returns>
		// Token: 0x06000E8D RID: 3725 RVA: 0x00023950 File Offset: 0x00021B50
		public override string ToString()
		{
			TimeSourceAttribute timeSourceAttribute = (TimeSourceAttribute)Attribute.GetCustomAttribute(base.GetType(), typeof(TimeSourceAttribute));
			if (timeSourceAttribute != null)
			{
				return timeSourceAttribute.Name + " (time source)";
			}
			return base.GetType().Name;
		}

		/// <summary>
		///  Converts the specified system time to the same form as the time value originated from this time source.
		/// </summary>
		/// <param name="systemTime">The system originated time value to convert.</param>
		/// <returns>
		///  The value of <paramref name="systemTime" /> converted to the same form 
		///  as time values originated from this source.
		/// </returns>
		/// <remarks>
		///  <para>
		///   There are situations when NLog have to compare the time originated from TimeSource 
		///   to the time originated externally in the system.
		///   To be able to provide meaningful result of such comparisons the system time must be expressed in 
		///   the same form as TimeSource time.
		/// </para>
		/// <para>
		///   Examples:
		///    - If the TimeSource provides time values of local time, it should also convert the provided 
		///      <paramref name="systemTime" /> to the local time.
		///    - If the TimeSource shifts or skews its time values, it should also apply 
		///      the same transform to the given <paramref name="systemTime" />.
		/// </para>
		/// </remarks>
		// Token: 0x06000E8E RID: 3726
		public abstract DateTime FromSystemTime(DateTime systemTime);

		// Token: 0x04000429 RID: 1065
		private static TimeSource currentSource = new FastLocalTimeSource();
	}
}
