using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x020005A6 RID: 1446
	public class PgpPublicKeyRing : PgpKeyRing
	{
		// Token: 0x06002D1B RID: 11547 RVA: 0x000EE2E4 File Offset: 0x000ED2E4
		public PgpPublicKeyRing(byte[] encoding)
			: this(new MemoryStream(encoding, false))
		{
		}

		// Token: 0x06002D1C RID: 11548 RVA: 0x000EE300 File Offset: 0x000ED300
		internal PgpPublicKeyRing(IList pubKeys)
		{
			this.keys = pubKeys;
		}

		// Token: 0x06002D1D RID: 11549 RVA: 0x000EE31C File Offset: 0x000ED31C
		public PgpPublicKeyRing(Stream inputStream)
		{
			this.keys = Platform.CreateArrayList();
			BcpgInputStream bcpgInputStream = BcpgInputStream.Wrap(inputStream);
			PacketTag packetTag = bcpgInputStream.NextPacketTag();
			if (packetTag != PacketTag.PublicKey && packetTag != PacketTag.PublicSubkey)
			{
				string text = "public key ring doesn't start with public key tag: tag 0x";
				int num = (int)packetTag;
				throw new IOException(text + num.ToString("X"));
			}
			PublicKeyPacket publicKeyPacket = (PublicKeyPacket)bcpgInputStream.ReadPacket();
			TrustPacket trustPacket = PgpKeyRing.ReadOptionalTrustPacket(bcpgInputStream);
			IList list = PgpKeyRing.ReadSignaturesAndTrust(bcpgInputStream);
			IList list2;
			IList list3;
			IList list4;
			PgpKeyRing.ReadUserIDs(bcpgInputStream, out list2, out list3, out list4);
			this.keys.Add(new PgpPublicKey(publicKeyPacket, trustPacket, list, list2, list3, list4));
			while (bcpgInputStream.NextPacketTag() == PacketTag.PublicSubkey)
			{
				this.keys.Add(PgpPublicKeyRing.ReadSubkey(bcpgInputStream));
			}
		}

		// Token: 0x06002D1E RID: 11550 RVA: 0x000EE3D0 File Offset: 0x000ED3D0
		public virtual PgpPublicKey GetPublicKey()
		{
			return (PgpPublicKey)this.keys[0];
		}

		// Token: 0x06002D1F RID: 11551 RVA: 0x000EE3F0 File Offset: 0x000ED3F0
		public virtual PgpPublicKey GetPublicKey(long keyId)
		{
			foreach (object obj in this.keys)
			{
				PgpPublicKey pgpPublicKey = (PgpPublicKey)obj;
				if (keyId == pgpPublicKey.KeyId)
				{
					return pgpPublicKey;
				}
			}
			return null;
		}

		// Token: 0x06002D20 RID: 11552 RVA: 0x000EE460 File Offset: 0x000ED460
		public virtual IEnumerable GetPublicKeys()
		{
			return new EnumerableProxy(this.keys);
		}

		// Token: 0x06002D21 RID: 11553 RVA: 0x000EE478 File Offset: 0x000ED478
		public virtual byte[] GetEncoded()
		{
			MemoryStream memoryStream = new MemoryStream();
			this.Encode(memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x06002D22 RID: 11554 RVA: 0x000EE498 File Offset: 0x000ED498
		public virtual void Encode(Stream outStr)
		{
			if (outStr == null)
			{
				throw new ArgumentNullException("outStr");
			}
			foreach (object obj in this.keys)
			{
				PgpPublicKey pgpPublicKey = (PgpPublicKey)obj;
				pgpPublicKey.Encode(outStr);
			}
		}

		// Token: 0x06002D23 RID: 11555 RVA: 0x000EE50C File Offset: 0x000ED50C
		public static PgpPublicKeyRing InsertPublicKey(PgpPublicKeyRing pubRing, PgpPublicKey pubKey)
		{
			IList list = Platform.CreateArrayList(pubRing.keys);
			bool flag = false;
			bool flag2 = false;
			for (int num = 0; num != list.Count; num++)
			{
				PgpPublicKey pgpPublicKey = (PgpPublicKey)list[num];
				if (pgpPublicKey.KeyId == pubKey.KeyId)
				{
					flag = true;
					list[num] = pubKey;
				}
				if (pgpPublicKey.IsMasterKey)
				{
					flag2 = true;
				}
			}
			if (!flag)
			{
				if (pubKey.IsMasterKey)
				{
					if (flag2)
					{
						throw new ArgumentException("cannot add a master key to a ring that already has one");
					}
					list.Insert(0, pubKey);
				}
				else
				{
					list.Add(pubKey);
				}
			}
			return new PgpPublicKeyRing(list);
		}

		// Token: 0x06002D24 RID: 11556 RVA: 0x000EE5A0 File Offset: 0x000ED5A0
		public static PgpPublicKeyRing RemovePublicKey(PgpPublicKeyRing pubRing, PgpPublicKey pubKey)
		{
			IList list = Platform.CreateArrayList(pubRing.keys);
			bool flag = false;
			for (int i = 0; i < list.Count; i++)
			{
				PgpPublicKey pgpPublicKey = (PgpPublicKey)list[i];
				if (pgpPublicKey.KeyId == pubKey.KeyId)
				{
					flag = true;
					list.RemoveAt(i);
				}
			}
			if (!flag)
			{
				return null;
			}
			return new PgpPublicKeyRing(list);
		}

		// Token: 0x06002D25 RID: 11557 RVA: 0x000EE5FC File Offset: 0x000ED5FC
		internal static PgpPublicKey ReadSubkey(BcpgInputStream bcpgInput)
		{
			PublicKeyPacket publicKeyPacket = (PublicKeyPacket)bcpgInput.ReadPacket();
			TrustPacket trustPacket = PgpKeyRing.ReadOptionalTrustPacket(bcpgInput);
			IList list = PgpKeyRing.ReadSignaturesAndTrust(bcpgInput);
			return new PgpPublicKey(publicKeyPacket, trustPacket, list);
		}

		// Token: 0x040016A5 RID: 5797
		private readonly IList keys;
	}
}
