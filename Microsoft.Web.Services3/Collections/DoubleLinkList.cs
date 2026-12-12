using System;

namespace Microsoft.Web.Services3.Collections
{
	// Token: 0x02000062 RID: 98
	internal class DoubleLinkList : DoubleLink
	{
		// Token: 0x0600039A RID: 922 RVA: 0x0000E6CC File Offset: 0x0000D6CC
		internal DoubleLinkList()
		{
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0000E6D4 File Offset: 0x0000D6D4
		internal virtual void InsertHead(DoubleLink entry)
		{
			entry.InsertAfter(this);
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0000E6DD File Offset: 0x0000D6DD
		internal virtual void InsertTail(DoubleLink entry)
		{
			entry.InsertBefore(this);
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0000E6E6 File Offset: 0x0000D6E6
		internal DoubleLinkListEnumerator GetEnumerator()
		{
			return new DoubleLinkListEnumerator(this);
		}
	}
}
