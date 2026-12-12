using System;
using System.IO;
using System.Text;

namespace Org.BouncyCastle.Bcpg.Sig
{
	// Token: 0x0200020D RID: 525
	public class NotationData : SignatureSubpacket
	{
		// Token: 0x06000D15 RID: 3349 RVA: 0x000334C4 File Offset: 0x000324C4
		public NotationData(bool critical, bool isLongLength, byte[] data)
			: base(SignatureSubpacketTag.NotationData, critical, isLongLength, data)
		{
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x000334DC File Offset: 0x000324DC
		public NotationData(bool critical, bool humanReadable, string notationName, string notationValue)
			: base(SignatureSubpacketTag.NotationData, critical, false, NotationData.CreateData(humanReadable, notationName, notationValue))
		{
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x000334FC File Offset: 0x000324FC
		private static byte[] CreateData(bool humanReadable, string notationName, string notationValue)
		{
			MemoryStream memoryStream = new MemoryStream();
			memoryStream.WriteByte(humanReadable ? 128 : 0);
			memoryStream.WriteByte(0);
			memoryStream.WriteByte(0);
			memoryStream.WriteByte(0);
			byte[] bytes = Encoding.UTF8.GetBytes(notationName);
			int num = Math.Min(bytes.Length, 255);
			byte[] bytes2 = Encoding.UTF8.GetBytes(notationValue);
			int num2 = Math.Min(bytes2.Length, 255);
			memoryStream.WriteByte((byte)(num >> 8));
			memoryStream.WriteByte((byte)num);
			memoryStream.WriteByte((byte)(num2 >> 8));
			memoryStream.WriteByte((byte)num2);
			memoryStream.Write(bytes, 0, num);
			memoryStream.Write(bytes2, 0, num2);
			return memoryStream.ToArray();
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000D18 RID: 3352 RVA: 0x000335AC File Offset: 0x000325AC
		public bool IsHumanReadable
		{
			get
			{
				return this.data[0] == 128;
			}
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x000335C8 File Offset: 0x000325C8
		public string GetNotationName()
		{
			int num = ((int)this.data[4] << 8) + (int)this.data[5];
			int num2 = 8;
			return Encoding.UTF8.GetString(this.data, num2, num);
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x00033600 File Offset: 0x00032600
		public string GetNotationValue()
		{
			int num = ((int)this.data[4] << 8) + (int)this.data[5];
			int num2 = ((int)this.data[6] << 8) + (int)this.data[7];
			int num3 = 8 + num;
			return Encoding.UTF8.GetString(this.data, num3, num2);
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x0003364C File Offset: 0x0003264C
		public byte[] GetNotationValueBytes()
		{
			int num = ((int)this.data[4] << 8) + (int)this.data[5];
			int num2 = ((int)this.data[6] << 8) + (int)this.data[7];
			int num3 = 8 + num;
			byte[] array = new byte[num2];
			Array.Copy(this.data, num3, array, 0, num2);
			return array;
		}

		// Token: 0x040007F5 RID: 2037
		public const int HeaderFlagLength = 4;

		// Token: 0x040007F6 RID: 2038
		public const int HeaderNameLength = 2;

		// Token: 0x040007F7 RID: 2039
		public const int HeaderValueLength = 2;
	}
}
