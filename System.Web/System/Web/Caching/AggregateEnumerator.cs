using System;
using System.Collections;

namespace System.Web.Caching
{
	// Token: 0x02000873 RID: 2163
	internal class AggregateEnumerator : IDictionaryEnumerator, IEnumerator
	{
		// Token: 0x060065E6 RID: 26086 RVA: 0x001672C6 File Offset: 0x001654C6
		internal AggregateEnumerator(IDictionaryEnumerator[] enumerators)
		{
			this._enumerators = enumerators;
		}

		// Token: 0x060065E7 RID: 26087 RVA: 0x001672D8 File Offset: 0x001654D8
		public bool MoveNext()
		{
			bool flag;
			for (;;)
			{
				flag = this._enumerators[this._iCurrent].MoveNext();
				if (flag || this._iCurrent == this._enumerators.Length - 1)
				{
					break;
				}
				this._iCurrent++;
			}
			return flag;
		}

		// Token: 0x060065E8 RID: 26088 RVA: 0x00167320 File Offset: 0x00165520
		public void Reset()
		{
			for (int i = 0; i <= this._iCurrent; i++)
			{
				this._enumerators[i].Reset();
			}
			this._iCurrent = 0;
		}

		// Token: 0x17001C88 RID: 7304
		// (get) Token: 0x060065E9 RID: 26089 RVA: 0x00167352 File Offset: 0x00165552
		public object Current
		{
			get
			{
				return this._enumerators[this._iCurrent].Current;
			}
		}

		// Token: 0x17001C89 RID: 7305
		// (get) Token: 0x060065EA RID: 26090 RVA: 0x00167366 File Offset: 0x00165566
		public object Key
		{
			get
			{
				return this._enumerators[this._iCurrent].Key;
			}
		}

		// Token: 0x17001C8A RID: 7306
		// (get) Token: 0x060065EB RID: 26091 RVA: 0x0016737A File Offset: 0x0016557A
		public object Value
		{
			get
			{
				return this._enumerators[this._iCurrent].Value;
			}
		}

		// Token: 0x17001C8B RID: 7307
		// (get) Token: 0x060065EC RID: 26092 RVA: 0x0016738E File Offset: 0x0016558E
		public DictionaryEntry Entry
		{
			get
			{
				return this._enumerators[this._iCurrent].Entry;
			}
		}

		// Token: 0x04003485 RID: 13445
		private IDictionaryEnumerator[] _enumerators;

		// Token: 0x04003486 RID: 13446
		private int _iCurrent;
	}
}
