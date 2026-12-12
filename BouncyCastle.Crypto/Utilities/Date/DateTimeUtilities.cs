using System;

namespace Org.BouncyCastle.Utilities.Date
{
	// Token: 0x02000625 RID: 1573
	public class DateTimeUtilities
	{
		// Token: 0x060031A9 RID: 12713 RVA: 0x0010BDBC File Offset: 0x0010ADBC
		private DateTimeUtilities()
		{
		}

		// Token: 0x060031AA RID: 12714 RVA: 0x0010BDD0 File Offset: 0x0010ADD0
		public static long DateTimeToUnixMs(DateTime dateTime)
		{
			if (dateTime.CompareTo(DateTimeUtilities.UnixEpoch) < 0)
			{
				throw new ArgumentException("DateTime value may not be before the epoch", "dateTime");
			}
			return (dateTime.Ticks - DateTimeUtilities.UnixEpoch.Ticks) / 10000L;
		}

		// Token: 0x060031AB RID: 12715 RVA: 0x0010BE20 File Offset: 0x0010AE20
		public static DateTime UnixMsToDateTime(long unixMs)
		{
			return new DateTime(unixMs * 10000L + DateTimeUtilities.UnixEpoch.Ticks);
		}

		// Token: 0x060031AC RID: 12716 RVA: 0x0010BE48 File Offset: 0x0010AE48
		public static long CurrentUnixMs()
		{
			return DateTimeUtilities.DateTimeToUnixMs(DateTime.UtcNow);
		}

		// Token: 0x04001838 RID: 6200
		public static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1);
	}
}
