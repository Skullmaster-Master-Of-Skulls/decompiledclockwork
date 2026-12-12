using System;
using System.IO;
using Org.BouncyCastle.Bcpg.Attr;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000249 RID: 585
	public class UserAttributeSubpacketsParser
	{
		// Token: 0x06000E54 RID: 3668 RVA: 0x000385CC File Offset: 0x000375CC
		public UserAttributeSubpacketsParser(Stream input)
		{
			this.input = input;
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x000385E8 File Offset: 0x000375E8
		public virtual UserAttributeSubpacket ReadPacket()
		{
			int num = this.input.ReadByte();
			if (num < 0)
			{
				return null;
			}
			bool flag = false;
			int num2;
			if (num < 192)
			{
				num2 = num;
			}
			else if (num <= 223)
			{
				num2 = (num - 192 << 8) + this.input.ReadByte() + 192;
			}
			else
			{
				if (num != 255)
				{
					throw new IOException("unrecognised length reading user attribute sub packet");
				}
				num2 = (this.input.ReadByte() << 24) | (this.input.ReadByte() << 16) | (this.input.ReadByte() << 8) | this.input.ReadByte();
				flag = true;
			}
			int num3 = this.input.ReadByte();
			if (num3 < 0)
			{
				throw new EndOfStreamException("unexpected EOF reading user attribute sub packet");
			}
			byte[] array = new byte[num2 - 1];
			if (Streams.ReadFully(this.input, array) < array.Length)
			{
				throw new EndOfStreamException();
			}
			UserAttributeSubpacketTag userAttributeSubpacketTag = (UserAttributeSubpacketTag)num3;
			UserAttributeSubpacketTag userAttributeSubpacketTag2 = userAttributeSubpacketTag;
			if (userAttributeSubpacketTag2 == UserAttributeSubpacketTag.ImageAttribute)
			{
				return new ImageAttrib(flag, array);
			}
			return new UserAttributeSubpacket(userAttributeSubpacketTag, flag, array);
		}

		// Token: 0x040008F1 RID: 2289
		private readonly Stream input;
	}
}
