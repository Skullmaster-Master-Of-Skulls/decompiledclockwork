using System;

namespace Org.BouncyCastle.Utilities.IO
{
	// Token: 0x02000635 RID: 1589
	internal class NullOutputStream : BaseOutputStream
	{
		// Token: 0x060031FE RID: 12798 RVA: 0x0010D248 File Offset: 0x0010C248
		public override void WriteByte(byte b)
		{
		}

		// Token: 0x060031FF RID: 12799 RVA: 0x0010D258 File Offset: 0x0010C258
		public override void Write(byte[] buffer, int offset, int count)
		{
		}
	}
}
