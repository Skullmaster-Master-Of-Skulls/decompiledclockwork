using System;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x020006D9 RID: 1753
	internal class FileDetails
	{
		// Token: 0x0600545C RID: 21596 RVA: 0x0012776A File Offset: 0x0012596A
		internal FileDetails(bool exists, long fileSize, DateTime utcCreationTime, DateTime utcLastWriteTime)
		{
			this._exists = exists;
			this._fileSize = fileSize;
			this._utcCreationTime = utcCreationTime;
			this._utcLastWriteTime = utcLastWriteTime;
		}

		// Token: 0x0600545D RID: 21597 RVA: 0x00127790 File Offset: 0x00125990
		public override bool Equals(object obj)
		{
			FileDetails fileDetails = obj as FileDetails;
			return fileDetails != null && this._exists == fileDetails._exists && this._fileSize == fileDetails._fileSize && this._utcCreationTime == fileDetails._utcCreationTime && this._utcLastWriteTime == fileDetails._utcLastWriteTime;
		}

		// Token: 0x0600545E RID: 21598 RVA: 0x001277E9 File Offset: 0x001259E9
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes(this._exists.GetHashCode(), this._fileSize.GetHashCode(), this._utcCreationTime.GetHashCode(), this._utcLastWriteTime.GetHashCode());
		}

		// Token: 0x04002C48 RID: 11336
		private bool _exists;

		// Token: 0x04002C49 RID: 11337
		private long _fileSize;

		// Token: 0x04002C4A RID: 11338
		private DateTime _utcCreationTime;

		// Token: 0x04002C4B RID: 11339
		private DateTime _utcLastWriteTime;
	}
}
