using System;
using System.Collections;

namespace Org.BouncyCastle.Utilities.Collections
{
	// Token: 0x02000618 RID: 1560
	public sealed class EmptyEnumerator : IEnumerator
	{
		// Token: 0x0600311C RID: 12572 RVA: 0x0010B188 File Offset: 0x0010A188
		private EmptyEnumerator()
		{
		}

		// Token: 0x0600311D RID: 12573 RVA: 0x0010B19C File Offset: 0x0010A19C
		public bool MoveNext()
		{
			return false;
		}

		// Token: 0x0600311E RID: 12574 RVA: 0x0010B1AC File Offset: 0x0010A1AC
		public void Reset()
		{
		}

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x0600311F RID: 12575 RVA: 0x0010B1BC File Offset: 0x0010A1BC
		public object Current
		{
			get
			{
				throw new InvalidOperationException("No elements");
			}
		}

		// Token: 0x0400182D RID: 6189
		public static readonly IEnumerator Instance = new EmptyEnumerator();
	}
}
