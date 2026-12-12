using System;
using System.Globalization;
using Hangfire.Annotations;
using Newtonsoft.Json;

namespace Hangfire.Common
{
	// Token: 0x020000F9 RID: 249
	public static class JobHelper
	{
		// Token: 0x0600068C RID: 1676 RVA: 0x000165A0 File Offset: 0x000147A0
		public static void SetSerializerSettings(JsonSerializerSettings setting)
		{
			JobHelper._serializerSettings = setting;
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x000165A8 File Offset: 0x000147A8
		public static string ToJson(object value)
		{
			if (value == null)
			{
				return null;
			}
			return JsonConvert.SerializeObject(value, JobHelper._serializerSettings);
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x000165C0 File Offset: 0x000147C0
		public static T FromJson<T>(string value)
		{
			if (value == null)
			{
				return default(T);
			}
			return JsonConvert.DeserializeObject<T>(value, JobHelper._serializerSettings);
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x000165EC File Offset: 0x000147EC
		public static object FromJson(string value, [NotNull] Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (value == null)
			{
				return null;
			}
			return JsonConvert.DeserializeObject(value, type, JobHelper._serializerSettings);
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x0001661C File Offset: 0x0001481C
		public static long ToTimestamp(DateTime value)
		{
			return (long)(value - JobHelper.Epoch).TotalSeconds;
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x00016644 File Offset: 0x00014844
		public static DateTime FromTimestamp(long value)
		{
			return JobHelper.Epoch.AddSeconds((double)value);
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x00016664 File Offset: 0x00014864
		public static string SerializeDateTime(DateTime value)
		{
			return value.ToString("o", CultureInfo.InvariantCulture);
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x00016678 File Offset: 0x00014878
		public static DateTime DeserializeDateTime(string value)
		{
			long num;
			if (long.TryParse(value, out num))
			{
				return JobHelper.FromTimestamp(num);
			}
			return DateTime.Parse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x000166B0 File Offset: 0x000148B0
		public static DateTime? DeserializeNullableDateTime(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return null;
			}
			return new DateTime?(JobHelper.DeserializeDateTime(value));
		}

		// Token: 0x04000213 RID: 531
		private static JsonSerializerSettings _serializerSettings;

		// Token: 0x04000214 RID: 532
		private static readonly DateTime Epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
	}
}
