using System;
using System.Collections;
using System.IO;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	/// <remarks>
	/// General class for reading a PGP object stream.
	/// <p>
	/// Note: if this class finds a PgpPublicKey or a PgpSecretKey it
	/// will create a PgpPublicKeyRing, or a PgpSecretKeyRing for each
	/// key found. If all you are trying to do is read a key ring file use
	/// either PgpPublicKeyRingBundle or PgpSecretKeyRingBundle.</p>
	/// </remarks>
	// Token: 0x02000235 RID: 565
	public class PgpObjectFactory
	{
		// Token: 0x06001616 RID: 5654 RVA: 0x00081818 File Offset: 0x00080818
		public PgpObjectFactory(Stream inputStream)
		{
			this.bcpgIn = BcpgInputStream.Wrap(inputStream);
		}

		// Token: 0x06001617 RID: 5655 RVA: 0x0008182C File Offset: 0x0008082C
		public PgpObjectFactory(byte[] bytes)
			: this(new MemoryStream(bytes, false))
		{
		}

		/// <summary>Return the next object in the stream, or null if the end is reached.</summary>
		/// <exception cref="T:System.IO.IOException">On a parse error</exception>
		// Token: 0x06001618 RID: 5656 RVA: 0x0008183C File Offset: 0x0008083C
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
				ArrayList arrayList = new ArrayList();
				while (this.bcpgIn.NextPacketTag() == PacketTag.Signature)
				{
					try
					{
						arrayList.Add(new PgpSignature(this.bcpgIn));
					}
					catch (PgpException ex)
					{
						throw new IOException("can't create signature object: " + ex);
					}
				}
				return new PgpSignatureList((PgpSignature[])arrayList.ToArray(typeof(PgpSignature)));
			}
			case PacketTag.OnePassSignature:
			{
				ArrayList arrayList2 = new ArrayList();
				while (this.bcpgIn.NextPacketTag() == PacketTag.OnePassSignature)
				{
					try
					{
						arrayList2.Add(new PgpOnePassSignature(this.bcpgIn));
					}
					catch (PgpException ex2)
					{
						throw new IOException("can't create one pass signature object: " + ex2);
					}
				}
				return new PgpOnePassSignatureList((PgpOnePassSignature[])arrayList2.ToArray(typeof(PgpOnePassSignature)));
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
				goto IL_0188;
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
					goto IL_0188;
				}
				break;
			}
			return new PgpPublicKeyRing(this.bcpgIn);
			IL_0188:
			throw new IOException("unknown object in stream " + this.bcpgIn.NextPacketTag());
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x00081A1C File Offset: 0x00080A1C
		[Obsolete("Use NextPgpObject() instead")]
		public object NextObject()
		{
			return this.NextPgpObject();
		}

		/// <summary>
		/// Return all available objects in a list.
		/// </summary>
		/// <returns>An <c>IList</c> containing all objects from this factory, in order.</returns>
		// Token: 0x0600161A RID: 5658 RVA: 0x00081A24 File Offset: 0x00080A24
		public IList AllPgpObjects()
		{
			ArrayList arrayList = new ArrayList();
			PgpObject pgpObject;
			while ((pgpObject = this.NextPgpObject()) != null)
			{
				arrayList.Add(pgpObject);
			}
			return arrayList;
		}

		// Token: 0x04000F3F RID: 3903
		private readonly BcpgInputStream bcpgIn;
	}
}
