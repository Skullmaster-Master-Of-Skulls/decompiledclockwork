using System;
using System.IO;
using Org.BouncyCastle.Bcpg.Sig;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Bcpg
{
	/// reader for signature sub-packets
	// Token: 0x0200035C RID: 860
	public class SignatureSubpacketsParser
	{
		// Token: 0x06001ED8 RID: 7896 RVA: 0x000B9D63 File Offset: 0x000B8D63
		public SignatureSubpacketsParser(Stream input)
		{
			this.input = input;
		}

		// Token: 0x06001ED9 RID: 7897 RVA: 0x000B9D74 File Offset: 0x000B8D74
		public SignatureSubpacket ReadPacket()
		{
			int num = this.input.ReadByte();
			if (num < 0)
			{
				return null;
			}
			int num2 = 0;
			if (num < 192)
			{
				num2 = num;
			}
			else if (num <= 223)
			{
				num2 = (num - 192 << 8) + this.input.ReadByte() + 192;
			}
			else if (num == 255)
			{
				num2 = (this.input.ReadByte() << 24) | (this.input.ReadByte() << 16) | (this.input.ReadByte() << 8) | this.input.ReadByte();
			}
			int num3 = this.input.ReadByte();
			if (num3 < 0)
			{
				throw new EndOfStreamException("unexpected EOF reading signature sub packet");
			}
			byte[] array = new byte[num2 - 1];
			if (Streams.ReadFully(this.input, array) < array.Length)
			{
				throw new EndOfStreamException();
			}
			bool flag = (num3 & 128) != 0;
			SignatureSubpacketTag signatureSubpacketTag = (SignatureSubpacketTag)(num3 & 127);
			switch (signatureSubpacketTag)
			{
			case SignatureSubpacketTag.CreationTime:
				return new SignatureCreationTime(flag, array);
			case SignatureSubpacketTag.ExpireTime:
				return new SignatureExpirationTime(flag, array);
			case SignatureSubpacketTag.Exportable:
				return new Exportable(flag, array);
			case SignatureSubpacketTag.TrustSig:
				return new TrustSignature(flag, array);
			case SignatureSubpacketTag.Revocable:
				return new Revocable(flag, array);
			case SignatureSubpacketTag.KeyExpireTime:
				return new KeyExpirationTime(flag, array);
			case SignatureSubpacketTag.PreferredSymmetricAlgorithms:
			case SignatureSubpacketTag.PreferredHashAlgorithms:
			case SignatureSubpacketTag.PreferredCompressionAlgorithms:
				return new PreferredAlgorithms(signatureSubpacketTag, flag, array);
			case SignatureSubpacketTag.IssuerKeyId:
				return new IssuerKeyId(flag, array);
			case SignatureSubpacketTag.NotationData:
				return new NotationData(flag, array);
			case SignatureSubpacketTag.PrimaryUserId:
				return new PrimaryUserId(flag, array);
			case SignatureSubpacketTag.KeyFlags:
				return new KeyFlags(flag, array);
			case SignatureSubpacketTag.SignerUserId:
				return new SignerUserId(flag, array);
			}
			return new SignatureSubpacket(signatureSubpacketTag, flag, array);
		}

		// Token: 0x04001557 RID: 5463
		private readonly Stream input;
	}
}
