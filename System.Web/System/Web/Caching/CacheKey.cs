using System;

namespace System.Web.Caching
{
	// Token: 0x0200087E RID: 2174
	internal class CacheKey
	{
		// Token: 0x06006654 RID: 26196 RVA: 0x001688F8 File Offset: 0x00166AF8
		internal CacheKey(string key, bool isPublic)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this._key = key;
			if (isPublic)
			{
				this._bits = 32;
				return;
			}
			if (key[0] == "a"[0])
			{
				this._bits |= 64;
			}
		}

		// Token: 0x17001C9B RID: 7323
		// (get) Token: 0x06006655 RID: 26197 RVA: 0x00168950 File Offset: 0x00166B50
		internal string Key
		{
			get
			{
				return this._key;
			}
		}

		// Token: 0x17001C9C RID: 7324
		// (get) Token: 0x06006656 RID: 26198 RVA: 0x00168958 File Offset: 0x00166B58
		internal bool IsOutputCache
		{
			get
			{
				return (this._bits & 64) > 0;
			}
		}

		// Token: 0x17001C9D RID: 7325
		// (get) Token: 0x06006657 RID: 26199 RVA: 0x00168966 File Offset: 0x00166B66
		internal bool IsPublic
		{
			get
			{
				return (this._bits & 32) > 0;
			}
		}

		// Token: 0x06006658 RID: 26200 RVA: 0x00168974 File Offset: 0x00166B74
		public override int GetHashCode()
		{
			if (this._hashCode == 0)
			{
				this._hashCode = this._key.GetHashCode();
			}
			return this._hashCode;
		}

		// Token: 0x040034B5 RID: 13493
		protected const byte BitPublic = 32;

		// Token: 0x040034B6 RID: 13494
		protected const byte BitOutputCache = 64;

		// Token: 0x040034B7 RID: 13495
		protected string _key;

		// Token: 0x040034B8 RID: 13496
		protected byte _bits;

		// Token: 0x040034B9 RID: 13497
		private int _hashCode;
	}
}
