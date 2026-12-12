using System;
using Org.BouncyCastle.Bcpg.Attr;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x020005B0 RID: 1456
	public class PgpUserAttributeSubpacketVector
	{
		// Token: 0x06002DF4 RID: 11764 RVA: 0x000F22D8 File Offset: 0x000F12D8
		internal PgpUserAttributeSubpacketVector(UserAttributeSubpacket[] packets)
		{
			this.packets = packets;
		}

		// Token: 0x06002DF5 RID: 11765 RVA: 0x000F22F4 File Offset: 0x000F12F4
		public UserAttributeSubpacket GetSubpacket(UserAttributeSubpacketTag type)
		{
			for (int num = 0; num != this.packets.Length; num++)
			{
				if (this.packets[num].SubpacketType == type)
				{
					return this.packets[num];
				}
			}
			return null;
		}

		// Token: 0x06002DF6 RID: 11766 RVA: 0x000F2330 File Offset: 0x000F1330
		public ImageAttrib GetImageAttribute()
		{
			UserAttributeSubpacket subpacket = this.GetSubpacket(UserAttributeSubpacketTag.ImageAttribute);
			if (subpacket != null)
			{
				return (ImageAttrib)subpacket;
			}
			return null;
		}

		// Token: 0x06002DF7 RID: 11767 RVA: 0x000F2350 File Offset: 0x000F1350
		internal UserAttributeSubpacket[] ToSubpacketArray()
		{
			return this.packets;
		}

		// Token: 0x06002DF8 RID: 11768 RVA: 0x000F2364 File Offset: 0x000F1364
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			PgpUserAttributeSubpacketVector pgpUserAttributeSubpacketVector = obj as PgpUserAttributeSubpacketVector;
			if (pgpUserAttributeSubpacketVector == null)
			{
				return false;
			}
			if (pgpUserAttributeSubpacketVector.packets.Length != this.packets.Length)
			{
				return false;
			}
			for (int num = 0; num != this.packets.Length; num++)
			{
				if (!pgpUserAttributeSubpacketVector.packets[num].Equals(this.packets[num]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002DF9 RID: 11769 RVA: 0x000F23C4 File Offset: 0x000F13C4
		public override int GetHashCode()
		{
			int num = 0;
			foreach (UserAttributeSubpacket obj in this.packets)
			{
				num ^= obj.GetHashCode();
			}
			return num;
		}

		// Token: 0x040016CE RID: 5838
		private readonly UserAttributeSubpacket[] packets;
	}
}
