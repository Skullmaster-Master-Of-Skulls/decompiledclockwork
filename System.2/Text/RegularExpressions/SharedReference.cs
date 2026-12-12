using System;
using System.Threading;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000688 RID: 1672
	internal sealed class SharedReference
	{
		// Token: 0x06003DC9 RID: 15817 RVA: 0x000FCCB8 File Offset: 0x000FAEB8
		internal object Get()
		{
			if (Interlocked.Exchange(ref this._locked, 1) == 0)
			{
				object target = this._ref.Target;
				this._locked = 0;
				return target;
			}
			return null;
		}

		// Token: 0x06003DCA RID: 15818 RVA: 0x000FCCE9 File Offset: 0x000FAEE9
		internal void Cache(object obj)
		{
			if (Interlocked.Exchange(ref this._locked, 1) == 0)
			{
				this._ref.Target = obj;
				this._locked = 0;
			}
		}

		// Token: 0x04002CD3 RID: 11475
		private WeakReference _ref = new WeakReference(null);

		// Token: 0x04002CD4 RID: 11476
		private int _locked;
	}
}
