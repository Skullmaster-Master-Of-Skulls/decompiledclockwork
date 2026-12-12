using System;
using System.IO;
using Org.BouncyCastle.Utilities.Date;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x0200059B RID: 1435
	public class PgpLiteralData : PgpObject
	{
		// Token: 0x06002CAC RID: 11436 RVA: 0x000EBB24 File Offset: 0x000EAB24
		public PgpLiteralData(BcpgInputStream bcpgInput)
		{
			this.data = (LiteralDataPacket)bcpgInput.ReadPacket();
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06002CAD RID: 11437 RVA: 0x000EBB48 File Offset: 0x000EAB48
		public int Format
		{
			get
			{
				return this.data.Format;
			}
		}

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x06002CAE RID: 11438 RVA: 0x000EBB60 File Offset: 0x000EAB60
		public string FileName
		{
			get
			{
				return this.data.FileName;
			}
		}

		// Token: 0x06002CAF RID: 11439 RVA: 0x000EBB78 File Offset: 0x000EAB78
		public byte[] GetRawFileName()
		{
			return this.data.GetRawFileName();
		}

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06002CB0 RID: 11440 RVA: 0x000EBB90 File Offset: 0x000EAB90
		public DateTime ModificationTime
		{
			get
			{
				return DateTimeUtilities.UnixMsToDateTime(this.data.ModificationTime);
			}
		}

		// Token: 0x06002CB1 RID: 11441 RVA: 0x000EBBB0 File Offset: 0x000EABB0
		public Stream GetInputStream()
		{
			return this.data.GetInputStream();
		}

		// Token: 0x06002CB2 RID: 11442 RVA: 0x000EBBC8 File Offset: 0x000EABC8
		public Stream GetDataStream()
		{
			return this.GetInputStream();
		}

		// Token: 0x04001683 RID: 5763
		public const char Binary = 'b';

		// Token: 0x04001684 RID: 5764
		public const char Text = 't';

		// Token: 0x04001685 RID: 5765
		public const char Utf8 = 'u';

		// Token: 0x04001686 RID: 5766
		public const string Console = "_CONSOLE";

		// Token: 0x04001687 RID: 5767
		private LiteralDataPacket data;
	}
}
