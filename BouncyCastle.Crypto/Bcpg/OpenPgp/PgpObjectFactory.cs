using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x0200059E RID: 1438
	public class PgpObjectFactory
	{
		// Token: 0x06002CBB RID: 11451 RVA: 0x000EBDD4 File Offset: 0x000EADD4
		public PgpObjectFactory(Stream inputStream)
		{
			this.bcpgIn = BcpgInputStream.Wrap(inputStream);
		}

		// Token: 0x06002CBC RID: 11452 RVA: 0x000EBDF4 File Offset: 0x000EADF4
		public PgpObjectFactory(byte[] bytes)
			: this(new MemoryStream(bytes, false))
		{
		}

		// Token: 0x06002CBD RID: 11453 RVA: 0x000EBE10 File Offset: 0x000EAE10
		public PgpObject NextPgpObject()
		{
			PacketTag packetTag = this.bcpgIn.NextPacketTag();
			if (packetTag == (PacketTag)(-1))
			{
				return null;
			}
			PacketTag packetTag2 = packetTag;
			switch (packetTag2)
			{
			case PacketTag.PublicKeyEncryptedSession:
			case PacketTag.SymmetricKeyEncryptedSessionKey:
				return new PgpEncryptedDataList(this.bcpgIn);
			case PacketTag.Signature:
			{
				IList list = Platform.CreateArrayList();
				while (this.bcpgIn.NextPacketTag() == PacketTag.Signature)
				{
					try
					{
						list.Add(new PgpSignature(this.bcpgIn));
					}
					catch (PgpException ex)
					{
						throw new IOException("can't create signature object: " + ex);
					}
				}
				PgpSignature[] array = new PgpSignature[list.Count];
				for (int i = 0; i < list.Count; i++)
				{
					array[i] = (PgpSignature)list[i];
				}
				return new PgpSignatureList(array);
			}
			case PacketTag.OnePassSignature:
			{
				IList list2 = Platform.CreateArrayList();
				while (this.bcpgIn.NextPacketTag() == PacketTag.OnePassSignature)
				{
					try
					{
						list2.Add(new PgpOnePassSignature(this.bcpgIn));
					}
					catch (PgpException ex2)
					{
						throw new IOException("can't create one pass signature object: " + ex2);
					}
				}
				PgpOnePassSignature[] array2 = new PgpOnePassSignature[list2.Count];
				for (int j = 0; j < list2.Count; j++)
				{
					array2[j] = (PgpOnePassSignature)list2[j];
				}
				return new PgpOnePassSignatureList(array2);
			}
			case PacketTag.SecretKey:
				try
				{
					return new PgpSecretKeyRing(this.bcpgIn);
				}
				catch (PgpException ex3)
				{
					throw new IOException("can't create secret key object: " + ex3);
				}
				break;
			case PacketTag.PublicKey:
				break;
			case PacketTag.SecretSubkey:
			case PacketTag.SymmetricKeyEncrypted:
				goto IL_01CB;
			case PacketTag.CompressedData:
				return new PgpCompressedData(this.bcpgIn);
			case PacketTag.Marker:
				return new PgpMarker(this.bcpgIn);
			case PacketTag.LiteralData:
				return new PgpLiteralData(this.bcpgIn);
			default:
				switch (packetTag2)
				{
				case PacketTag.Experimental1:
				case PacketTag.Experimental2:
				case PacketTag.Experimental3:
				case PacketTag.Experimental4:
					return new PgpExperimental(this.bcpgIn);
				default:
					goto IL_01CB;
				}
				break;
			}
			return new PgpPublicKeyRing(this.bcpgIn);
			IL_01CB:
			throw new IOException("unknown object in stream " + this.bcpgIn.NextPacketTag());
		}

		// Token: 0x06002CBE RID: 11454 RVA: 0x000EC058 File Offset: 0x000EB058
		[Obsolete("Use NextPgpObject() instead")]
		public object NextObject()
		{
			return this.NextPgpObject();
		}

		// Token: 0x06002CBF RID: 11455 RVA: 0x000EC06C File Offset: 0x000EB06C
		public IList AllPgpObjects()
		{
			IList list = Platform.CreateArrayList();
			PgpObject pgpObject;
			while ((pgpObject = this.NextPgpObject()) != null)
			{
				list.Add(pgpObject);
			}
			return list;
		}

		// Token: 0x0400168F RID: 5775
		private readonly BcpgInputStream bcpgIn;
	}
}
