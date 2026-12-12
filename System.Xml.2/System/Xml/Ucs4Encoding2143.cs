using System;

namespace System.Xml
{
	// Token: 0x02000087 RID: 135
	internal class Ucs4Encoding2143 : Ucs4Encoding
	{
		// Token: 0x060004EB RID: 1259 RVA: 0x000128CB File Offset: 0x00010ACB
		public Ucs4Encoding2143()
		{
			this.ucs4Decoder = new Ucs4Decoder2143();
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060004EC RID: 1260 RVA: 0x000128DE File Offset: 0x00010ADE
		public override string EncodingName
		{
			get
			{
				return "ucs-4 (order 2143)";
			}
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x000128E5 File Offset: 0x00010AE5
		public override byte[] GetPreamble()
		{
			return new byte[] { 0, 0, byte.MaxValue, 254 };
		}
	}
}
