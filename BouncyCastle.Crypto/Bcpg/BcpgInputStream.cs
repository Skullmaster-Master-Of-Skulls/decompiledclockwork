using System;
using System.IO;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x0200021B RID: 539
	public class BcpgInputStream : BaseInputStream
	{
		// Token: 0x06000D62 RID: 3426 RVA: 0x00034BBC File Offset: 0x00033BBC
		internal static BcpgInputStream Wrap(Stream inStr)
		{
			if (inStr is BcpgInputStream)
			{
				return (BcpgInputStream)inStr;
			}
			return new BcpgInputStream(inStr);
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x00034BE0 File Offset: 0x00033BE0
		private BcpgInputStream(Stream inputStream)
		{
			this.m_in = inputStream;
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x00034C04 File Offset: 0x00033C04
		public override int ReadByte()
		{
			if (this.next)
			{
				this.next = false;
				return this.nextB;
			}
			return this.m_in.ReadByte();
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x00034C34 File Offset: 0x00033C34
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (!this.next)
			{
				return this.m_in.Read(buffer, offset, count);
			}
			if (this.nextB < 0)
			{
				return 0;
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			buffer[offset] = (byte)this.nextB;
			this.next = false;
			return 1;
		}

		// Token: 0x06000D66 RID: 3430 RVA: 0x00034C84 File Offset: 0x00033C84
		public byte[] ReadAll()
		{
			return Streams.ReadAll(this);
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x00034C98 File Offset: 0x00033C98
		public void ReadFully(byte[] buffer, int off, int len)
		{
			if (Streams.ReadFully(this, buffer, off, len) < len)
			{
				throw new EndOfStreamException();
			}
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x00034CB8 File Offset: 0x00033CB8
		public void ReadFully(byte[] buffer)
		{
			this.ReadFully(buffer, 0, buffer.Length);
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x00034CD0 File Offset: 0x00033CD0
		public PacketTag NextPacketTag()
		{
			if (!this.next)
			{
				try
				{
					this.nextB = this.m_in.ReadByte();
				}
				catch (EndOfStreamException)
				{
					this.nextB = -1;
				}
				this.next = true;
			}
			if (this.nextB < 0)
			{
				return (PacketTag)this.nextB;
			}
			int num = this.nextB & 63;
			if ((this.nextB & 64) == 0)
			{
				num >>= 2;
			}
			return (PacketTag)num;
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x00034D50 File Offset: 0x00033D50
		public Packet ReadPacket()
		{
			int num = this.ReadByte();
			if (num < 0)
			{
				return null;
			}
			if ((num & 128) == 0)
			{
				throw new IOException("invalid header encountered");
			}
			bool flag = (num & 64) != 0;
			int num2 = 0;
			bool flag2 = false;
			PacketTag packetTag;
			if (flag)
			{
				packetTag = (PacketTag)(num & 63);
				int num3 = this.ReadByte();
				if (num3 < 192)
				{
					num2 = num3;
				}
				else if (num3 <= 223)
				{
					int num4 = this.m_in.ReadByte();
					num2 = (num3 - 192 << 8) + num4 + 192;
				}
				else if (num3 == 255)
				{
					num2 = (this.m_in.ReadByte() << 24) | (this.m_in.ReadByte() << 16) | (this.m_in.ReadByte() << 8) | this.m_in.ReadByte();
				}
				else
				{
					flag2 = true;
					num2 = 1 << num3;
				}
			}
			else
			{
				int num5 = num & 3;
				packetTag = (PacketTag)((num & 63) >> 2);
				switch (num5)
				{
				case 0:
					num2 = this.ReadByte();
					break;
				case 1:
					num2 = (this.ReadByte() << 8) | this.ReadByte();
					break;
				case 2:
					num2 = (this.ReadByte() << 24) | (this.ReadByte() << 16) | (this.ReadByte() << 8) | this.ReadByte();
					break;
				case 3:
					flag2 = true;
					break;
				default:
					throw new IOException("unknown length type encountered");
				}
			}
			BcpgInputStream bcpgInputStream;
			if (num2 == 0 && flag2)
			{
				bcpgInputStream = this;
			}
			else
			{
				BcpgInputStream.PartialInputStream partialInputStream = new BcpgInputStream.PartialInputStream(this, flag2, num2);
				bcpgInputStream = new BcpgInputStream(partialInputStream);
			}
			PacketTag packetTag2 = packetTag;
			switch (packetTag2)
			{
			case PacketTag.Reserved:
				return new InputStreamPacket(bcpgInputStream);
			case PacketTag.PublicKeyEncryptedSession:
				return new PublicKeyEncSessionPacket(bcpgInputStream);
			case PacketTag.Signature:
				return new SignaturePacket(bcpgInputStream);
			case PacketTag.SymmetricKeyEncryptedSessionKey:
				return new SymmetricKeyEncSessionPacket(bcpgInputStream);
			case PacketTag.OnePassSignature:
				return new OnePassSignaturePacket(bcpgInputStream);
			case PacketTag.SecretKey:
				return new SecretKeyPacket(bcpgInputStream);
			case PacketTag.PublicKey:
				return new PublicKeyPacket(bcpgInputStream);
			case PacketTag.SecretSubkey:
				return new SecretSubkeyPacket(bcpgInputStream);
			case PacketTag.CompressedData:
				return new CompressedDataPacket(bcpgInputStream);
			case PacketTag.SymmetricKeyEncrypted:
				return new SymmetricEncDataPacket(bcpgInputStream);
			case PacketTag.Marker:
				return new MarkerPacket(bcpgInputStream);
			case PacketTag.LiteralData:
				return new LiteralDataPacket(bcpgInputStream);
			case PacketTag.Trust:
				return new TrustPacket(bcpgInputStream);
			case PacketTag.UserId:
				return new UserIdPacket(bcpgInputStream);
			case PacketTag.PublicSubkey:
				return new PublicSubkeyPacket(bcpgInputStream);
			case (PacketTag)15:
			case (PacketTag)16:
				break;
			case PacketTag.UserAttribute:
				return new UserAttributePacket(bcpgInputStream);
			case PacketTag.SymmetricEncryptedIntegrityProtected:
				return new SymmetricEncIntegrityPacket(bcpgInputStream);
			case PacketTag.ModificationDetectionCode:
				return new ModDetectionCodePacket(bcpgInputStream);
			default:
				switch (packetTag2)
				{
				case PacketTag.Experimental1:
				case PacketTag.Experimental2:
				case PacketTag.Experimental3:
				case PacketTag.Experimental4:
					return new ExperimentalPacket(packetTag, bcpgInputStream);
				}
				break;
			}
			throw new IOException("unknown packet type encountered: " + packetTag);
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x00034FFC File Offset: 0x00033FFC
		public override void Close()
		{
			Platform.Dispose(this.m_in);
			base.Close();
		}

		// Token: 0x04000822 RID: 2082
		private Stream m_in;

		// Token: 0x04000823 RID: 2083
		private bool next = false;

		// Token: 0x04000824 RID: 2084
		private int nextB;

		// Token: 0x0200021C RID: 540
		private class PartialInputStream : BaseInputStream
		{
			// Token: 0x06000D6C RID: 3436 RVA: 0x0003501C File Offset: 0x0003401C
			internal PartialInputStream(BcpgInputStream bcpgIn, bool partial, int dataLength)
			{
				this.m_in = bcpgIn;
				this.partial = partial;
				this.dataLength = dataLength;
			}

			// Token: 0x06000D6D RID: 3437 RVA: 0x00035044 File Offset: 0x00034044
			public override int ReadByte()
			{
				while (this.dataLength == 0)
				{
					if (!this.partial || this.ReadPartialDataLength() < 0)
					{
						return -1;
					}
				}
				int num = this.m_in.ReadByte();
				if (num < 0)
				{
					throw new EndOfStreamException("Premature end of stream in PartialInputStream");
				}
				this.dataLength--;
				return num;
			}

			// Token: 0x06000D6E RID: 3438 RVA: 0x00035098 File Offset: 0x00034098
			public override int Read(byte[] buffer, int offset, int count)
			{
				while (this.dataLength == 0)
				{
					if (!this.partial || this.ReadPartialDataLength() < 0)
					{
						return 0;
					}
				}
				int num = ((this.dataLength > count || this.dataLength < 0) ? count : this.dataLength);
				int num2 = this.m_in.Read(buffer, offset, num);
				if (num2 < 1)
				{
					throw new EndOfStreamException("Premature end of stream in PartialInputStream");
				}
				this.dataLength -= num2;
				return num2;
			}

			// Token: 0x06000D6F RID: 3439 RVA: 0x0003510C File Offset: 0x0003410C
			private int ReadPartialDataLength()
			{
				int num = this.m_in.ReadByte();
				if (num < 0)
				{
					return -1;
				}
				this.partial = false;
				if (num < 192)
				{
					this.dataLength = num;
				}
				else if (num <= 223)
				{
					this.dataLength = (num - 192 << 8) + this.m_in.ReadByte() + 192;
				}
				else if (num == 255)
				{
					this.dataLength = (this.m_in.ReadByte() << 24) | (this.m_in.ReadByte() << 16) | (this.m_in.ReadByte() << 8) | this.m_in.ReadByte();
				}
				else
				{
					this.partial = true;
					this.dataLength = 1 << num;
				}
				return 0;
			}

			// Token: 0x04000825 RID: 2085
			private BcpgInputStream m_in;

			// Token: 0x04000826 RID: 2086
			private bool partial;

			// Token: 0x04000827 RID: 2087
			private int dataLength;
		}
	}
}
