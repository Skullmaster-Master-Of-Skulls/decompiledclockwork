using System;
using System.Collections;

namespace System.Xml
{
	// Token: 0x020000FE RID: 254
	internal sealed class XmlChildEnumerator : IEnumerator
	{
		// Token: 0x0600118D RID: 4493 RVA: 0x00049DD5 File Offset: 0x00047FD5
		internal XmlChildEnumerator(XmlNode container)
		{
			this.container = container;
			this.child = container.FirstChild;
			this.isFirst = true;
		}

		// Token: 0x0600118E RID: 4494 RVA: 0x00049DF7 File Offset: 0x00047FF7
		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		// Token: 0x0600118F RID: 4495 RVA: 0x00049E00 File Offset: 0x00048000
		internal bool MoveNext()
		{
			if (this.isFirst)
			{
				this.child = this.container.FirstChild;
				this.isFirst = false;
			}
			else if (this.child != null)
			{
				this.child = this.child.NextSibling;
			}
			return this.child != null;
		}

		// Token: 0x06001190 RID: 4496 RVA: 0x00049E51 File Offset: 0x00048051
		void IEnumerator.Reset()
		{
			this.isFirst = true;
			this.child = this.container.FirstChild;
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06001191 RID: 4497 RVA: 0x00049E6B File Offset: 0x0004806B
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06001192 RID: 4498 RVA: 0x00049E73 File Offset: 0x00048073
		internal XmlNode Current
		{
			get
			{
				if (this.isFirst || this.child == null)
				{
					throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
				}
				return this.child;
			}
		}

		// Token: 0x040004D2 RID: 1234
		internal XmlNode container;

		// Token: 0x040004D3 RID: 1235
		internal XmlNode child;

		// Token: 0x040004D4 RID: 1236
		internal bool isFirst;
	}
}
