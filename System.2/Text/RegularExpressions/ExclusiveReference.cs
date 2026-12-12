using System;
using System.Threading;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000687 RID: 1671
	internal sealed class ExclusiveReference
	{
		// Token: 0x06003DC6 RID: 15814 RVA: 0x000FCC10 File Offset: 0x000FAE10
		internal object Get()
		{
			if (Interlocked.Exchange(ref this._locked, 1) != 0)
			{
				return null;
			}
			object @ref = this._ref;
			if (@ref == null)
			{
				this._locked = 0;
				return null;
			}
			this._obj = @ref;
			return @ref;
		}

		// Token: 0x06003DC7 RID: 15815 RVA: 0x000FCC48 File Offset: 0x000FAE48
		internal void Release(object obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (this._obj == obj)
			{
				this._obj = null;
				this._locked = 0;
				return;
			}
			if (this._obj == null && Interlocked.Exchange(ref this._locked, 1) == 0)
			{
				if (this._ref == null)
				{
					this._ref = (RegexRunner)obj;
				}
				this._locked = 0;
				return;
			}
		}

		// Token: 0x04002CD0 RID: 11472
		private RegexRunner _ref;

		// Token: 0x04002CD1 RID: 11473
		private object _obj;

		// Token: 0x04002CD2 RID: 11474
		private int _locked;
	}
}
