using System;

namespace a.a
{
	// Token: 0x020003E8 RID: 1000
	internal class a : bf
	{
		// Token: 0x0600239C RID: 9116 RVA: 0x0009552A File Offset: 0x0009452A
		public a(bool A_0, bool A_1, bool A_2)
			: base(A_0)
		{
			this.a = A_1;
			this.b = A_2;
		}

		// Token: 0x0600239D RID: 9117 RVA: 0x00095541 File Offset: 0x00094541
		public a(bool A_0)
			: this(A_0, false, true)
		{
		}

		// Token: 0x04001784 RID: 6020
		public bool a;

		// Token: 0x04001785 RID: 6021
		public bool b;
	}
}
