using System;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000224 RID: 548
	public class Crc24
	{
		// Token: 0x06000D93 RID: 3475 RVA: 0x000359A8 File Offset: 0x000349A8
		public void Update(int b)
		{
			this.crc ^= b << 16;
			for (int i = 0; i < 8; i++)
			{
				this.crc <<= 1;
				if ((this.crc & 16777216) != 0)
				{
					this.crc ^= 25578747;
				}
			}
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x00035A00 File Offset: 0x00034A00
		[Obsolete("Use 'Value' property instead")]
		public int GetValue()
		{
			return this.crc;
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000D95 RID: 3477 RVA: 0x00035A14 File Offset: 0x00034A14
		public int Value
		{
			get
			{
				return this.crc;
			}
		}

		// Token: 0x06000D96 RID: 3478 RVA: 0x00035A28 File Offset: 0x00034A28
		public void Reset()
		{
			this.crc = 11994318;
		}

		// Token: 0x04000835 RID: 2101
		private const int Crc24Init = 11994318;

		// Token: 0x04000836 RID: 2102
		private const int Crc24Poly = 25578747;

		// Token: 0x04000837 RID: 2103
		private int crc = 11994318;
	}
}
