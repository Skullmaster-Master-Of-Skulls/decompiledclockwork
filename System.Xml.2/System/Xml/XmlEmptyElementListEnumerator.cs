using System;
using System.Collections;

namespace System.Xml
{
	// Token: 0x0200010A RID: 266
	internal class XmlEmptyElementListEnumerator : IEnumerator
	{
		// Token: 0x060012C5 RID: 4805 RVA: 0x0004E0AA File Offset: 0x0004C2AA
		public XmlEmptyElementListEnumerator(XmlElementList list)
		{
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x0004E0B2 File Offset: 0x0004C2B2
		public bool MoveNext()
		{
			return false;
		}

		// Token: 0x060012C7 RID: 4807 RVA: 0x0004E0B5 File Offset: 0x0004C2B5
		public void Reset()
		{
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x060012C8 RID: 4808 RVA: 0x0004E0B7 File Offset: 0x0004C2B7
		public object Current
		{
			get
			{
				return null;
			}
		}
	}
}
