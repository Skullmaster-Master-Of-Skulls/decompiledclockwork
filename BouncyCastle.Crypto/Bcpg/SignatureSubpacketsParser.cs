using System;
using System.IO;
using Org.BouncyCastle.Bcpg.Sig;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000241 RID: 577
	public class SignatureSubpacketsParser
	{
		// Token: 0x06000E40 RID: 3648 RVA: 0x0003800C File Offset: 0x0003700C
		public SignatureSubpacketsParser(Stream input)
		{
			this.input = input;
		}

		// Token: 0x06000E41 RID: 3649 RVA: 0x00038028 File Offset: 0x00037028
		public SignatureSubpacket ReadPacket()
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
					throw new IOException("unexpected length header");
				}
				flag = true;
				num2 = (this.input.ReadByte() << 24) | (this.input.ReadByte() << 16) | (this.input.ReadByte() << 8) | this.input.ReadByte();
			}
			int num3 = this.input.ReadByte();
			if (num3 < 0)
			{
				throw new EndOfStreamException("unexpected EOF reading signature sub packet");
			}
			byte[] array = new byte[num2 - 1];
			int num4 = Streams.ReadFully(this.input, array);
			bool flag2 = (num3 & 128) != 0;
			SignatureSubpacketTag signatureSubpacketTag = (SignatureSubpacketTag)(num3 & 127);
			if (num4 != array.Length)
			{
				SignatureSubpacketTag signatureSubpacketTag2 = signatureSubpacketTag;
				switch (signatureSubpacketTag2)
				{
				case SignatureSubpacketTag.CreationTime:
					array = this.CheckData(array, 4, num4, "Signature Creation Time");
					break;
				case SignatureSubpacketTag.ExpireTime:
					array = this.CheckData(array, 4, num4, "Signature Expiration Time");
					break;
				default:
					if (signatureSubpacketTag2 != SignatureSubpacketTag.KeyExpireTime)
					{
						if (signatureSubpacketTag2 != SignatureSubpacketTag.IssuerKeyId)
						{
							throw new EndOfStreamException("truncated subpacket data.");
						}
						array = this.CheckData(array, 8, num4, "Issuer");
					}
					else
					{
						array = this.CheckData(array, 4, num4, "Signature Key Expiration Time");
					}
					break;
				}
			}
			switch (signatureSubpacketTag)
			{
			case SignatureSubpacketTag.CreationTime:
				return new SignatureCreationTime(flag2, flag, array);
			case SignatureSubpacketTag.ExpireTime:
				return new SignatureExpirationTime(flag2, flag, array);
			case SignatureSubpacketTag.Exportable:
				return new Exportable(flag2, flag, array);
			case SignatureSubpacketTag.TrustSig:
				return new TrustSignature(flag2, flag, array);
			case SignatureSubpacketTag.Revocable:
				return new Revocable(flag2, flag, array);
			case SignatureSubpacketTag.KeyExpireTime:
				return new KeyExpirationTime(flag2, flag, array);
			case SignatureSubpacketTag.PreferredSymmetricAlgorithms:
			case SignatureSubpacketTag.PreferredHashAlgorithms:
			case SignatureSubpacketTag.PreferredCompressionAlgorithms:
				return new PreferredAlgorithms(signatureSubpacketTag, flag2, flag, array);
			case SignatureSubpacketTag.IssuerKeyId:
				return new IssuerKeyId(flag2, flag, array);
			case SignatureSubpacketTag.NotationData:
				return new NotationData(flag2, flag, array);
			case SignatureSubpacketTag.PrimaryUserId:
				return new PrimaryUserId(flag2, flag, array);
			case SignatureSubpacketTag.KeyFlags:
				return new KeyFlags(flag2, flag, array);
			case SignatureSubpacketTag.SignerUserId:
				return new SignerUserId(flag2, flag, array);
			}
			return new SignatureSubpacket(signatureSubpacketTag, flag2, flag, array);
		}

		// Token: 0x06000E42 RID: 3650 RVA: 0x000382AC File Offset: 0x000372AC
		private byte[] CheckData(byte[] data, int expected, int bytesRead, string name)
		{
			if (bytesRead != expected)
			{
				throw new EndOfStreamException("truncated " + name + " subpacket data.");
			}
			return Arrays.CopyOfRange(data, 0, expected);
		}

		// Token: 0x040008C1 RID: 2241
		private readonly Stream input;
	}
}
