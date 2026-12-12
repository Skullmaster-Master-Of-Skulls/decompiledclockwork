using System;
using log4net.Util;

namespace log4net.Core
{
	/// <summary>
	/// Portable data structure used by <see cref="T:log4net.Core.LoggingEvent" />
	/// </summary>
	/// <remarks>
	/// <para>
	/// Portable data structure used by <see cref="T:log4net.Core.LoggingEvent" />
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x0200006E RID: 110
	public struct LoggingEventData
	{
		/// <summary>
		/// Gets or sets the UTC time the event was logged
		/// </summary>
		/// <remarks>
		/// <para>
		/// The TimeStamp is stored in the UTC time zone.
		/// </para>
		/// </remarks>
		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x0000C9F4 File Offset: 0x0000ABF4
		// (set) Token: 0x060003B2 RID: 946 RVA: 0x0000CA3F File Offset: 0x0000AC3F
		public DateTime TimeStampUtc
		{
			get
			{
				if (this.TimeStamp != default(DateTime) && this._timeStampUtc == default(DateTime))
				{
					return this.TimeStamp.ToUniversalTime();
				}
				return this._timeStampUtc;
			}
			set
			{
				this._timeStampUtc = value;
				this.TimeStamp = this._timeStampUtc.ToLocalTime();
			}
		}

		/// <summary>
		/// The logger name.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The logger name.
		/// </para>
		/// </remarks>
		// Token: 0x0400019B RID: 411
		public string LoggerName;

		/// <summary>
		/// Level of logging event.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Level of logging event. Level cannot be Serializable
		/// because it is a flyweight.  Due to its special serialization it
		/// cannot be declared final either.
		/// </para>
		/// </remarks>
		// Token: 0x0400019C RID: 412
		public Level Level;

		/// <summary>
		/// The application supplied message.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The application supplied message of logging event.
		/// </para>
		/// </remarks>
		// Token: 0x0400019D RID: 413
		public string Message;

		/// <summary>
		/// The name of thread
		/// </summary>
		/// <remarks>
		/// <para>
		/// The name of thread in which this logging event was generated
		/// </para>
		/// </remarks>
		// Token: 0x0400019E RID: 414
		public string ThreadName;

		/// <summary>
		/// Gets or sets the local time the event was logged
		/// </summary>
		/// <remarks>
		/// <para>
		/// Prefer using the <see cref="P:log4net.Core.LoggingEventData.TimeStampUtc" /> setter, since local time can be ambiguous.
		/// </para>
		/// </remarks>
		// Token: 0x0400019F RID: 415
		[Obsolete("Prefer using TimeStampUtc, since local time can be ambiguous in time zones with daylight savings time.")]
		public DateTime TimeStamp;

		// Token: 0x040001A0 RID: 416
		private DateTime _timeStampUtc;

		/// <summary>
		/// Location information for the caller.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Location information for the caller.
		/// </para>
		/// </remarks>
		// Token: 0x040001A1 RID: 417
		public LocationInfo LocationInfo;

		/// <summary>
		/// String representation of the user
		/// </summary>
		/// <remarks>
		/// <para>
		/// String representation of the user's windows name,
		/// like DOMAIN\username
		/// </para>
		/// </remarks>
		// Token: 0x040001A2 RID: 418
		public string UserName;

		/// <summary>
		/// String representation of the identity.
		/// </summary>
		/// <remarks>
		/// <para>
		/// String representation of the current thread's principal identity.
		/// </para>
		/// </remarks>
		// Token: 0x040001A3 RID: 419
		public string Identity;

		/// <summary>
		/// The string representation of the exception
		/// </summary>
		/// <remarks>
		/// <para>
		/// The string representation of the exception
		/// </para>
		/// </remarks>
		// Token: 0x040001A4 RID: 420
		public string ExceptionString;

		/// <summary>
		/// String representation of the AppDomain.
		/// </summary>
		/// <remarks>
		/// <para>
		/// String representation of the AppDomain.
		/// </para>
		/// </remarks>
		// Token: 0x040001A5 RID: 421
		public string Domain;

		/// <summary>
		/// Additional event specific properties
		/// </summary>
		/// <remarks>
		/// <para>
		/// A logger or an appender may attach additional
		/// properties to specific events. These properties
		/// have a string key and an object value.
		/// </para>
		/// </remarks>
		// Token: 0x040001A6 RID: 422
		public PropertiesDictionary Properties;
	}
}
