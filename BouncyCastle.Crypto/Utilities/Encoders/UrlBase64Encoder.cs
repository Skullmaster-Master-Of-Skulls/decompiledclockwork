using System;

namespace Org.BouncyCastle.Utilities.Encoders
{
	// Token: 0x02000630 RID: 1584
	public class UrlBase64Encoder : Base64Encoder
	{
		// Token: 0x060031ED RID: 12781 RVA: 0x0010D04C File Offset: 0x0010C04C
		public UrlBase64Encoder()
		{
			this.encodingTable[this.encodingTable.Length - 2] = 45;
			this.encodingTable[this.encodingTable.Length - 1] = 95;
			this.padding = 46;
			base.InitialiseDecodingTable();
		}
	}
}
