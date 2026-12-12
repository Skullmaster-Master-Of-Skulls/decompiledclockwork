using System;

namespace System.Configuration.Internal
{
	// Token: 0x020000AC RID: 172
	internal class FileVersion
	{
		// Token: 0x060006E6 RID: 1766 RVA: 0x0001F901 File Offset: 0x0001DB01
		internal FileVersion(bool exists, long fileSize, DateTime utcCreationTime, DateTime utcLastWriteTime)
		{
			this._exists = exists;
			this._fileSize = fileSize;
			this._utcCreationTime = utcCreationTime;
			this._utcLastWriteTime = utcLastWriteTime;
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0001F928 File Offset: 0x0001DB28
		public override bool Equals(object obj)
		{
			FileVersion fileVersion = obj as FileVersion;
			return fileVersion != null && this._exists == fileVersion._exists && this._fileSize == fileVersion._fileSize && this._utcCreationTime == fileVersion._utcCreationTime && this._utcLastWriteTime == fileVersion._utcLastWriteTime;
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x0001F981 File Offset: 0x0001DB81
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0400044D RID: 1101
		private bool _exists;

		// Token: 0x0400044E RID: 1102
		private long _fileSize;

		// Token: 0x0400044F RID: 1103
		private DateTime _utcCreationTime;

		// Token: 0x04000450 RID: 1104
		private DateTime _utcLastWriteTime;
	}
}
