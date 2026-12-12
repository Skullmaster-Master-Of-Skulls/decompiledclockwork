using System;
using System.Collections;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000698 RID: 1688
	internal class GroupEnumerator : IEnumerator
	{
		// Token: 0x06003EBE RID: 16062 RVA: 0x00104EF4 File Offset: 0x001030F4
		internal GroupEnumerator(GroupCollection rgc)
		{
			this._curindex = -1;
			this._rgc = rgc;
		}

		// Token: 0x06003EBF RID: 16063 RVA: 0x00104F0C File Offset: 0x0010310C
		public bool MoveNext()
		{
			int count = this._rgc.Count;
			if (this._curindex >= count)
			{
				return false;
			}
			this._curindex++;
			return this._curindex < count;
		}

		// Token: 0x17000EC2 RID: 3778
		// (get) Token: 0x06003EC0 RID: 16064 RVA: 0x00104F47 File Offset: 0x00103147
		public object Current
		{
			get
			{
				return this.Capture;
			}
		}

		// Token: 0x17000EC3 RID: 3779
		// (get) Token: 0x06003EC1 RID: 16065 RVA: 0x00104F4F File Offset: 0x0010314F
		public Capture Capture
		{
			get
			{
				if (this._curindex < 0 || this._curindex >= this._rgc.Count)
				{
					throw new InvalidOperationException(SR.GetString("EnumNotStarted"));
				}
				return this._rgc[this._curindex];
			}
		}

		// Token: 0x06003EC2 RID: 16066 RVA: 0x00104F8E File Offset: 0x0010318E
		public void Reset()
		{
			this._curindex = -1;
		}

		// Token: 0x04002DC3 RID: 11715
		internal GroupCollection _rgc;

		// Token: 0x04002DC4 RID: 11716
		internal int _curindex;
	}
}
