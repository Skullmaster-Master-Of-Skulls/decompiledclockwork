using System;
using System.Collections.Generic;
using System.Configuration.Provider;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This abstract class defines the TimeZoneProviderBase.
	/// </summary>
	// Token: 0x02000E6F RID: 3695
	public abstract class TimeZoneProviderBase : ProviderBase
	{
		/// <summary>
		/// Gets or sets the operation time zone.
		/// </summary>
		/// <value>The operation time zone.</value>
		// Token: 0x17002C52 RID: 11346
		// (get) Token: 0x06008C2B RID: 35883 RVA: 0x001FD148 File Offset: 0x001FB348
		// (set) Token: 0x06008C2C RID: 35884 RVA: 0x001FD150 File Offset: 0x001FB350
		public ITimeZoneModel OperationTimeZone { get; set; }

		/// <summary>
		/// Locals to UTC.
		/// </summary>
		/// <param name="local">The local.</param>
		/// <returns></returns>
		// Token: 0x06008C2D RID: 35885
		public abstract DateTime LocalToUtc(DateTime local);

		/// <summary>
		/// UTCs to local.
		/// </summary>
		/// <param name="utc">The UTC.</param>
		/// <returns></returns>
		// Token: 0x06008C2E RID: 35886
		public abstract DateTime UtcToLocal(DateTime utc);

		/// <summary>
		/// Gets list of all time zones available on the system.
		/// </summary>
		/// <returns>Returns list of all time zones available on the system.</returns>
		// Token: 0x06008C2F RID: 35887
		public abstract List<TimeZoneNamePair> GetAllTimeZones();

		// Token: 0x04002762 RID: 10082
		public const string TimeZoneIdKey = "timeZoneId";
	}
}
