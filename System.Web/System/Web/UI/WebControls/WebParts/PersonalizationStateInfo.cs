using System;
using System.Web.Util;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>When overridden in a derived class, implements a representation of information about a set of Web Parts data for a page.</summary>
	// Token: 0x0200055E RID: 1374
	[Serializable]
	public abstract class PersonalizationStateInfo
	{
		// Token: 0x060045CE RID: 17870 RVA: 0x000E6006 File Offset: 0x000E4206
		internal PersonalizationStateInfo(string path, DateTime lastUpdatedDate, int size)
		{
			this._path = StringUtil.CheckAndTrimString(path, "path");
			PersonalizationProviderHelper.CheckNegativeInteger(size, "size");
			this._lastUpdatedDate = lastUpdatedDate.ToUniversalTime();
			this._size = size;
		}

		/// <summary>Gets the path to the page associated with the personalization state information.</summary>
		/// <returns>The path of the page associated with the personalization state information.</returns>
		// Token: 0x1700148E RID: 5262
		// (get) Token: 0x060045CF RID: 17871 RVA: 0x000E603E File Offset: 0x000E423E
		public string Path
		{
			get
			{
				return this._path;
			}
		}

		/// <summary>Gets the date and time that the personalization state was last updated.</summary>
		/// <returns>A <see cref="T:System.DateTime" /> indicating when the personalization state was last updated.</returns>
		// Token: 0x1700148F RID: 5263
		// (get) Token: 0x060045D0 RID: 17872 RVA: 0x000E6046 File Offset: 0x000E4246
		public DateTime LastUpdatedDate
		{
			get
			{
				return this._lastUpdatedDate.ToLocalTime();
			}
		}

		/// <summary>Gets the size of the personalization state information stored in the underlying data store.</summary>
		/// <returns>The size, in bytes, of the personalization state information.</returns>
		// Token: 0x17001490 RID: 5264
		// (get) Token: 0x060045D1 RID: 17873 RVA: 0x000E6053 File Offset: 0x000E4253
		public int Size
		{
			get
			{
				return this._size;
			}
		}

		// Token: 0x0400267B RID: 9851
		private string _path;

		// Token: 0x0400267C RID: 9852
		private DateTime _lastUpdatedDate;

		// Token: 0x0400267D RID: 9853
		private int _size;
	}
}
