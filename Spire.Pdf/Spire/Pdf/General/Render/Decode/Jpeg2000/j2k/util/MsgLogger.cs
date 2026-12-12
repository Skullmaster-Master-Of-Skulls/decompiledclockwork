using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util
{
	// Token: 0x02000CF7 RID: 3319
	public interface MsgLogger
	{
		// Token: 0x060064AE RID: 25774
		void printmsg(int sev, string msg);

		// Token: 0x060064AF RID: 25775
		void println(string str, int flind, int ind);

		// Token: 0x060064B0 RID: 25776
		void flush();
	}
}
