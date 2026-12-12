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
	// Token: 0x020000B1 RID: 177
	public class RawUtcTimeStampLayout : IRawLayout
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
		/// The time stamp is in universal time. To format the time stamp
		/// in local time use <see cref="T:log4net.Layout.RawTimeStampLayout" />.
		/// </para>
		/// </remarks>
		// Token: 0x06000511 RID: 1297 RVA: 0x0000FFA6 File Offset: 0x0000E1A6
		public virtual object Format(LoggingEvent loggingEvent)
		{
			return loggingEvent.TimeStampUtc;
		}
	}
}
