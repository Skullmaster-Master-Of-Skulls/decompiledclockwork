using System;
using log4net.Core;

namespace log4net.Layout
{
	/// <summary>
	/// Extract the date from the <see cref="T:log4net.Core.LoggingEvent" />
	/// </summary>
	/// <remarks>
	/// <para>
	/// Extract the date from the <see cref="T:log4net.Core.LoggingEvent" />
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x020000B0 RID: 176
	public class RawTimeStampLayout : IRawLayout
	{
		/// <summary>
		/// Gets the <see cref="P:log4net.Core.LoggingEvent.TimeStamp" /> as a <see cref="T:System.DateTime" />.
		/// </summary>
		/// <param name="loggingEvent">The event to format</param>
		/// <returns>returns the time stamp</returns>
		/// <remarks>
		/// <para>
		/// Gets the <see cref="P:log4net.Core.LoggingEvent.TimeStamp" /> as a <see cref="T:System.DateTime" />.
		/// </para>
		/// <para>
		/// The time stamp is in local time. To format the time stamp
		/// in universal time use <see cref="T:log4net.Layout.RawUtcTimeStampLayout" />.
		/// </para>
		/// </remarks>
		// Token: 0x0600050F RID: 1295 RVA: 0x0000FF91 File Offset: 0x0000E191
		public virtual object Format(LoggingEvent loggingEvent)
		{
			return loggingEvent.TimeStamp;
		}
	}
}
