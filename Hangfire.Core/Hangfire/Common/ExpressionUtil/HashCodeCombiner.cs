using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace Hangfire.Common.ExpressionUtil
{
	// Token: 0x02000102 RID: 258
	[ExcludeFromCodeCoverage]
	internal class HashCodeCombiner
	{
		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060006D2 RID: 1746 RVA: 0x00016EE0 File Offset: 0x000150E0
		public int CombinedHash
		{
			get
			{
				return this._combinedHash64.GetHashCode();
			}
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x00016EF0 File Offset: 0x000150F0
		public void AddFingerprint(ExpressionFingerprint fingerprint)
		{
			if (fingerprint != null)
			{
				fingerprint.AddToHashCodeCombiner(this);
				return;
			}
			this.AddInt32(0);
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x00016F08 File Offset: 0x00015108
		public void AddEnumerable(IEnumerable e)
		{
			if (e == null)
			{
				this.AddInt32(0);
				return;
			}
			int num = 0;
			foreach (object obj in e)
			{
				this.AddObject(obj);
				num++;
			}
			this.AddInt32(num);
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x00016F7C File Offset: 0x0001517C
		public void AddInt32(int i)
		{
			this._combinedHash64 = ((this._combinedHash64 << 5) + this._combinedHash64) ^ (long)i;
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x00016F98 File Offset: 0x00015198
		public void AddObject(object o)
		{
			int num = ((o != null) ? o.GetHashCode() : 0);
			this.AddInt32(num);
		}

		// Token: 0x0400021D RID: 541
		private long _combinedHash64 = 5381L;
	}
}
