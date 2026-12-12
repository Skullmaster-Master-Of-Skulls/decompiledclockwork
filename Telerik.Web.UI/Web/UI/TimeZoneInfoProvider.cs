using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using Telerik.Web.UI.Scheduler.TimeZones;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This Class defines the TimeZoneInfoProvider that 
	/// implements the TimeZoneProviderBase and IDisposable.
	/// </summary>
	// Token: 0x02000E71 RID: 3697
	public class TimeZoneInfoProvider : TimeZoneProviderBase, IDisposable
	{
		// Token: 0x06008C34 RID: 35892 RVA: 0x001FD1A6 File Offset: 0x001FB3A6
		public TimeZoneInfoProvider()
		{
		}

		// Token: 0x06008C35 RID: 35893 RVA: 0x001FD1AE File Offset: 0x001FB3AE
		public TimeZoneInfoProvider(string timeZoneId)
		{
			this.InitOperationZones(timeZoneId);
		}

		/// <summary>
		/// Initializes the provider.
		/// </summary>
		/// <param name="name">The friendly name of the provider.</param>
		/// <param name="config">A collection of the name/value pairs representing the provider-specific
		/// attributes specified in the configuration for this provider.</param>
		/// <exception cref="T:System.ArgumentNullException">The name of the provider is
		/// null.</exception>
		/// <exception cref="T:System.ArgumentException">The name of the provider has a length
		/// of zero.</exception>
		/// <exception cref="T:System.InvalidOperationException">An attempt is made to call
		/// <see cref="M:System.Configuration.Provider.ProviderBase.Initialize(System.String,System.Collections.Specialized.NameValueCollection)" />
		/// on a provider after the provider has already been initialized.</exception>
		// Token: 0x06008C36 RID: 35894 RVA: 0x001FD1BD File Offset: 0x001FB3BD
		public override void Initialize(string name, NameValueCollection config)
		{
			base.Initialize(name, config);
			this.InitOperationZones(config["timeZoneId"]);
		}

		// Token: 0x06008C37 RID: 35895 RVA: 0x001FD1D8 File Offset: 0x001FB3D8
		private void InitOperationZones(string id)
		{
			if (!string.IsNullOrEmpty(id))
			{
				base.OperationTimeZone = new TimeZoneInfoModel(this.GetTimeZoneInfoById(id));
				return;
			}
			base.OperationTimeZone = new TimeZoneInfoModel(TimeZoneInfo.Utc);
		}

		// Token: 0x06008C38 RID: 35896 RVA: 0x001FD220 File Offset: 0x001FB420
		internal static TimeZoneInfoModel GetTimeZoneModelById(string id)
		{
			TimeZoneInfoModel timeZoneInfoModel;
			try
			{
				if (string.IsNullOrEmpty(id))
				{
					id = TimeZoneInfo.Utc.Id;
				}
				timeZoneInfoModel = new TimeZoneInfoModel(TimeZoneInfo.GetSystemTimeZones().First<TimeZoneInfo>((TimeZoneInfo timeZoneInfo) => timeZoneInfo.Id == id));
			}
			catch (InvalidOperationException ex)
			{
				throw new TimeZoneNotFoundException("Time Zone with the provided Id was not found", ex);
			}
			catch (Exception ex2)
			{
				throw new TimeZoneNotFoundException("Time Zone with the provided Id was not found", ex2);
			}
			return timeZoneInfoModel;
		}

		// Token: 0x06008C39 RID: 35897 RVA: 0x001FD2B8 File Offset: 0x001FB4B8
		internal static DateTime LocalToUtc(DateTime local, ITimeZoneModel timeZone)
		{
			TimeSpan utcOffset = timeZone.GetUtcOffset(local);
			return new DateTime(local.Add(-utcOffset).Ticks, DateTimeKind.Utc);
		}

		// Token: 0x06008C3A RID: 35898 RVA: 0x001FD2E8 File Offset: 0x001FB4E8
		internal static DateTime UtcToLocal(DateTime utc, ITimeZoneModel timeZone)
		{
			TimeSpan utcOffset = timeZone.GetUtcOffset(utc);
			return new DateTime(utc.Add(utcOffset).Ticks, DateTimeKind.Unspecified);
		}

		// Token: 0x06008C3B RID: 35899 RVA: 0x001FD330 File Offset: 0x001FB530
		internal TimeZoneInfo GetTimeZoneInfoById(string id)
		{
			TimeZoneInfo timeZoneInfo2;
			try
			{
				timeZoneInfo2 = TimeZoneInfo.GetSystemTimeZones().First<TimeZoneInfo>((TimeZoneInfo timeZoneInfo) => timeZoneInfo.Id == id);
			}
			catch (InvalidOperationException ex)
			{
				throw new TimeZoneNotFoundException("Time Zone with the provided Id was not found", ex);
			}
			return timeZoneInfo2;
		}

		/// <summary>
		/// UTCs to local.
		/// </summary>
		/// <param name="utc">The UTC.</param>
		/// <returns></returns>
		// Token: 0x06008C3C RID: 35900 RVA: 0x001FD388 File Offset: 0x001FB588
		public override DateTime UtcToLocal(DateTime utc)
		{
			return TimeZoneInfoProvider.UtcToLocal(utc, base.OperationTimeZone);
		}

		/// <summary>
		/// Locals to UTC.
		/// </summary>
		/// <param name="local">The local.</param>
		/// <returns></returns>
		// Token: 0x06008C3D RID: 35901 RVA: 0x001FD396 File Offset: 0x001FB596
		public override DateTime LocalToUtc(DateTime local)
		{
			return TimeZoneInfoProvider.LocalToUtc(local, base.OperationTimeZone);
		}

		/// <summary>
		/// Gets list of all time zones available on the system.
		/// </summary>
		/// <returns>Returns list of all time zones available on the system.</returns>
		// Token: 0x06008C3E RID: 35902 RVA: 0x001FD3D0 File Offset: 0x001FB5D0
		public override List<TimeZoneNamePair> GetAllTimeZones()
		{
			return (from timeZoneInfo in TimeZoneInfo.GetSystemTimeZones()
				select new TimeZoneNamePair
				{
					Id = timeZoneInfo.Id,
					DisplayName = timeZoneInfo.DisplayName
				}).ToList<TimeZoneNamePair>();
		}

		/// <summary>
		/// Performs application-defined tasks associated with freeing, releasing,
		/// or resetting unmanaged resources.
		/// </summary>
		// Token: 0x06008C3F RID: 35903 RVA: 0x001FD3FE File Offset: 0x001FB5FE
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06008C40 RID: 35904 RVA: 0x001FD40D File Offset: 0x001FB60D
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				base.OperationTimeZone = null;
			}
		}
	}
}
