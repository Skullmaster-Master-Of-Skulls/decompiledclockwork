using System;

namespace System.Web.Util
{
	// Token: 0x020001FE RID: 510
	internal struct FileTimeInfo
	{
		// Token: 0x06001911 RID: 6417 RVA: 0x0004D8EC File Offset: 0x0004BAEC
		internal FileTimeInfo(long lastWriteTime, long size)
		{
			this.LastWriteTime = lastWriteTime;
			this.Size = size;
		}

		// Token: 0x06001912 RID: 6418 RVA: 0x0004D8FC File Offset: 0x0004BAFC
		public override bool Equals(object obj)
		{
			if (obj is FileTimeInfo)
			{
				FileTimeInfo fileTimeInfo = (FileTimeInfo)obj;
				return this.LastWriteTime == fileTimeInfo.LastWriteTime && this.Size == fileTimeInfo.Size;
			}
			return false;
		}

		// Token: 0x06001913 RID: 6419 RVA: 0x0004D938 File Offset: 0x0004BB38
		public static bool operator ==(FileTimeInfo value1, FileTimeInfo value2)
		{
			return value1.LastWriteTime == value2.LastWriteTime && value1.Size == value2.Size;
		}

		// Token: 0x06001914 RID: 6420 RVA: 0x0004D958 File Offset: 0x0004BB58
		public static bool operator !=(FileTimeInfo value1, FileTimeInfo value2)
		{
			return !(value1 == value2);
		}

		// Token: 0x06001915 RID: 6421 RVA: 0x0004D964 File Offset: 0x0004BB64
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes(this.LastWriteTime.GetHashCode(), this.Size.GetHashCode());
		}

		// Token: 0x040017A8 RID: 6056
		internal long LastWriteTime;

		// Token: 0x040017A9 RID: 6057
		internal long Size;

		// Token: 0x040017AA RID: 6058
		internal static readonly FileTimeInfo MinValue = new FileTimeInfo(0L, 0L);
	}
}
