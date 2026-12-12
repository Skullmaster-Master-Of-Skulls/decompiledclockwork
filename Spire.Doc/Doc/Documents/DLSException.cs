using System;
using Spire.CompoundFile.Doc;

namespace Spire.Doc.Documents
{
	// Token: 0x02000165 RID: 357
	public class DLSException : Exception
	{
		// Token: 0x06000A70 RID: 2672 RVA: 0x000864AC File Offset: 0x000854AC
		public DLSException()
		{
			int num = 15;
			base..ctor(ClipboardData.b("ぴ\u0f76\u1a78Ṻർ\u0b7e\ue880\uec82\ueb84Ꞇ\ue088\ue58a권쮎\udd90삒떔ﮖ\uf098連\uef9cﺞ펠\udaa2", num));
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x000864D8 File Offset: 0x000854D8
		public DLSException(Exception innerExc)
		{
			int num = 14;
			this..ctor(ClipboardData.b("ㅳ\u0e75᭷ό౻\u0a7d\ue97f\ued81\uea83ꚅ\ue187\ue489겋쪍\udc8f솑뒓歹\uf197\uf899\uee9bﾝ튟\udba1", num), innerExc);
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x00086504 File Offset: 0x00085504
		public DLSException(string message)
			: base(message)
		{
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x00086518 File Offset: 0x00085518
		public DLSException(string message, Exception innerExc)
			: base(message, innerExc)
		{
		}

		// Token: 0x040013C1 RID: 5057
		private int \u25D9\u0083\u00AD\u00AE;

		// Token: 0x040013C2 RID: 5058
		private const string ᜀ = "Exception in DLS library";
	}
}
