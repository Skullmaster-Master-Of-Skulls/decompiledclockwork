using System;
using System.Collections;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200050E RID: 1294
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	internal class ArraySubsetEnumerator : IEnumerator
	{
		// Token: 0x06003107 RID: 12551 RVA: 0x000DE42C File Offset: 0x000DC62C
		public ArraySubsetEnumerator(Array array, int count)
		{
			this.array = array;
			this.total = count;
			this.current = -1;
		}

		// Token: 0x06003108 RID: 12552 RVA: 0x000DE449 File Offset: 0x000DC649
		public bool MoveNext()
		{
			if (this.current < this.total - 1)
			{
				this.current++;
				return true;
			}
			return false;
		}

		// Token: 0x06003109 RID: 12553 RVA: 0x000DE46C File Offset: 0x000DC66C
		public void Reset()
		{
			this.current = -1;
		}

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x0600310A RID: 12554 RVA: 0x000DE475 File Offset: 0x000DC675
		public object Current
		{
			get
			{
				if (this.current == -1)
				{
					throw new InvalidOperationException();
				}
				return this.array.GetValue(this.current);
			}
		}

		// Token: 0x040028EA RID: 10474
		private Array array;

		// Token: 0x040028EB RID: 10475
		private int total;

		// Token: 0x040028EC RID: 10476
		private int current;
	}
}
