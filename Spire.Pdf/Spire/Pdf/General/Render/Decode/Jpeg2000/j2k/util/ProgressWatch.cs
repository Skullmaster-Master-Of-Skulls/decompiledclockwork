using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util
{
	// Token: 0x02000CF0 RID: 3312
	public interface ProgressWatch
	{
		// Token: 0x06006470 RID: 25712
		void initProgressWatch(int min, int max, string info);

		// Token: 0x06006471 RID: 25713
		void updateProgressWatch(int val, string info);

		// Token: 0x06006472 RID: 25714
		void terminateProgressWatch();
	}
}
