using System;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000203 RID: 515
	public class UserAttributeSubpacket
	{
		// Token: 0x06000CE8 RID: 3304 RVA: 0x00032BC8 File Offset: 0x00031BC8
		protected internal UserAttributeSubpacket(UserAttributeSubpacketTag type, byte[] data)
			: this(type, false, data)
		{
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x00032BE0 File Offset: 0x00031BE0
		protected internal UserAttributeSubpacket(UserAttributeSubpacketTag type, bool forceLongLength, byte[] data)
		{
			this.type = type;
			this.longLength = forceLongLength;
			this.data = data;
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000CEA RID: 3306 RVA: 0x00032C08 File Offset: 0x00031C08
		public virtual UserAttributeSubpacketTag SubpacketType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x00032C1C File Offset: 0x00031C1C
		public virtual byte[] GetData()
		{
			return this.data;
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x00032C30 File Offset: 0x00031C30
		public virtual void Encode(Stream os)
		{
			int num = this.data.Length + 1;
			if (num < 192 && !this.longLength)
			{
				os.WriteByte((byte)num);
			}
			else if (num <= 8383 && !this.longLength)
			{
				num -= 192;
				os.WriteByte((byte)(((num >> 8) & 255) + 192));
				os.WriteByte((byte)num);
			}
			else
			{
				os.WriteByte(byte.MaxValue);
				os.WriteByte((byte)(num >> 24));
				os.WriteByte((byte)(num >> 16));
				os.WriteByte((byte)(num >> 8));
				os.WriteByte((byte)num);
			}
			os.WriteByte((byte)this.type);
			os.Write(this.data, 0, this.data.Length);
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x00032CF0 File Offset: 0x00031CF0
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			UserAttributeSubpacket userAttributeSubpacket = obj as UserAttributeSubpacket;
			return userAttributeSubpacket != null && this.type == userAttributeSubpacket.type && Arrays.AreEqual(this.data, userAttributeSubpacket.data);
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x00032D30 File Offset: 0x00031D30
		public override int GetHashCode()
		{
			return this.type.GetHashCode() ^ Arrays.GetHashCode(this.data);
		}

		// Token: 0x040007DF RID: 2015
		internal readonly UserAttributeSubpacketTag type;

		// Token: 0x040007E0 RID: 2016
		private readonly bool longLength;

		// Token: 0x040007E1 RID: 2017
		protected readonly byte[] data;
	}
}
