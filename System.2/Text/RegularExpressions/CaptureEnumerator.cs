using System;
using System.Collections;

namespace System.Text.RegularExpressions
{
	// Token: 0x0200068C RID: 1676
	[Serializable]
	internal class CaptureEnumerator : IEnumerator
	{
		// Token: 0x06003DE2 RID: 15842 RVA: 0x000FD41F File Offset: 0x000FB61F
		internal CaptureEnumerator(CaptureCollection rcc)
		{
			this._curindex = -1;
			this._rcc = rcc;
		}

		// Token: 0x06003DE3 RID: 15843 RVA: 0x000FD438 File Offset: 0x000FB638
		public bool MoveNext()
		{
			int count = this._rcc.Count;
			if (this._curindex >= count)
			{
				return false;
			}
			this._curindex++;
			return this._curindex < count;
		}

		// Token: 0x17000EAC RID: 3756
		// (get) Token: 0x06003DE4 RID: 15844 RVA: 0x000FD473 File Offset: 0x000FB673
		public object Current
		{
			get
			{
				return this.Capture;
			}
		}

		// Token: 0x17000EAD RID: 3757
		// (get) Token: 0x06003DE5 RID: 15845 RVA: 0x000FD47B File Offset: 0x000FB67B
		public Capture Capture
		{
			get
			{
				if (this._curindex < 0 || this._curindex >= this._rcc.Count)
				{
					throw new InvalidOperationException(SR.GetString("EnumNotStarted"));
				}
				return this._rcc[this._curindex];
			}
		}

		// Token: 0x06003DE6 RID: 15846 RVA: 0x000FD4BA File Offset: 0x000FB6BA
		public void Reset()
		{
			this._curindex = -1;
		}

		// Token: 0x04002CE5 RID: 11493
		internal CaptureCollection _rcc;

		// Token: 0x04002CE6 RID: 11494
		internal int _curindex;
	}
}
