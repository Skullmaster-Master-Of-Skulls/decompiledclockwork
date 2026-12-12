using System;

namespace Org.BouncyCastle.Utilities
{
	// Token: 0x020002BC RID: 700
	public interface IMemoable
	{
		// Token: 0x0600111B RID: 4379
		IMemoable Copy();

		// Token: 0x0600111C RID: 4380
		void Reset(IMemoable other);
	}
}
