using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x020005A9 RID: 1449
	public class PgpSecretKeyRing : PgpKeyRing
	{
		// Token: 0x06002D6B RID: 11627 RVA: 0x000F01EC File Offset: 0x000EF1EC
		internal PgpSecretKeyRing(IList keys)
			: this(keys, Platform.CreateArrayList())
		{
		}

		// Token: 0x06002D6C RID: 11628 RVA: 0x000F0208 File Offset: 0x000EF208
		private PgpSecretKeyRing(IList keys, IList extraPubKeys)
		{
			this.keys = keys;
			this.extraPubKeys = extraPubKeys;
		}

		// Token: 0x06002D6D RID: 11629 RVA: 0x000F022C File Offset: 0x000EF22C
		public PgpSecretKeyRing(byte[] encoding)
			: this(new MemoryStream(encoding))
		{
		}

		// Token: 0x06002D6E RID: 11630 RVA: 0x000F0248 File Offset: 0x000EF248
		public PgpSecretKeyRing(Stream inputStream)
		{
			this.keys = Platform.CreateArrayList();
			this.extraPubKeys = Platform.CreateArrayList();
			BcpgInputStream bcpgInputStream = BcpgInputStream.Wrap(inputStream);
			PacketTag packetTag = bcpgInputStream.NextPacketTag();
			if (packetTag != PacketTag.SecretKey && packetTag != PacketTag.SecretSubkey)
			{
				string text = "secret key ring doesn't start with secret key tag: tag 0x";
				int num = (int)packetTag;
				throw new IOException(text + num.ToString("X"));
			}
			SecretKeyPacket secretKeyPacket = (SecretKeyPacket)bcpgInputStream.ReadPacket();
			while (bcpgInputStream.NextPacketTag() == PacketTag.Experimental2)
			{
				bcpgInputStream.ReadPacket();
			}
			TrustPacket trustPacket = PgpKeyRing.ReadOptionalTrustPacket(bcpgInputStream);
			IList list = PgpKeyRing.ReadSignaturesAndTrust(bcpgInputStream);
			IList list2;
			IList list3;
			IList list4;
			PgpKeyRing.ReadUserIDs(bcpgInputStream, out list2, out list3, out list4);
			this.keys.Add(new PgpSecretKey(secretKeyPacket, new PgpPublicKey(secretKeyPacket.PublicKeyPacket, trustPacket, list, list2, list3, list4)));
			while (bcpgInputStream.NextPacketTag() == PacketTag.SecretSubkey || bcpgInputStream.NextPacketTag() == PacketTag.PublicSubkey)
			{
				if (bcpgInputStream.NextPacketTag() == PacketTag.SecretSubkey)
				{
					SecretSubkeyPacket secretSubkeyPacket = (SecretSubkeyPacket)bcpgInputStream.ReadPacket();
					while (bcpgInputStream.NextPacketTag() == PacketTag.Experimental2)
					{
						bcpgInputStream.ReadPacket();
					}
					TrustPacket trustPacket2 = PgpKeyRing.ReadOptionalTrustPacket(bcpgInputStream);
					IList list5 = PgpKeyRing.ReadSignaturesAndTrust(bcpgInputStream);
					this.keys.Add(new PgpSecretKey(secretSubkeyPacket, new PgpPublicKey(secretSubkeyPacket.PublicKeyPacket, trustPacket2, list5)));
				}
				else
				{
					PublicSubkeyPacket publicSubkeyPacket = (PublicSubkeyPacket)bcpgInputStream.ReadPacket();
					TrustPacket trustPacket3 = PgpKeyRing.ReadOptionalTrustPacket(bcpgInputStream);
					IList list6 = PgpKeyRing.ReadSignaturesAndTrust(bcpgInputStream);
					this.extraPubKeys.Add(new PgpPublicKey(publicSubkeyPacket, trustPacket3, list6));
				}
			}
		}

		// Token: 0x06002D6F RID: 11631 RVA: 0x000F03B8 File Offset: 0x000EF3B8
		public PgpPublicKey GetPublicKey()
		{
			return ((PgpSecretKey)this.keys[0]).PublicKey;
		}

		// Token: 0x06002D70 RID: 11632 RVA: 0x000F03DC File Offset: 0x000EF3DC
		public PgpSecretKey GetSecretKey()
		{
			return (PgpSecretKey)this.keys[0];
		}

		// Token: 0x06002D71 RID: 11633 RVA: 0x000F03FC File Offset: 0x000EF3FC
		public IEnumerable GetSecretKeys()
		{
			return new EnumerableProxy(this.keys);
		}

		// Token: 0x06002D72 RID: 11634 RVA: 0x000F0414 File Offset: 0x000EF414
		public PgpSecretKey GetSecretKey(long keyId)
		{
			foreach (object obj in this.keys)
			{
				PgpSecretKey pgpSecretKey = (PgpSecretKey)obj;
				if (keyId == pgpSecretKey.KeyId)
				{
					return pgpSecretKey;
				}
			}
			return null;
		}

		// Token: 0x06002D73 RID: 11635 RVA: 0x000F0484 File Offset: 0x000EF484
		public IEnumerable GetExtraPublicKeys()
		{
			return new EnumerableProxy(this.extraPubKeys);
		}

		// Token: 0x06002D74 RID: 11636 RVA: 0x000F049C File Offset: 0x000EF49C
		public byte[] GetEncoded()
		{
			MemoryStream memoryStream = new MemoryStream();
			this.Encode(memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x06002D75 RID: 11637 RVA: 0x000F04BC File Offset: 0x000EF4BC
		public void Encode(Stream outStr)
		{
			if (outStr == null)
			{
				throw new ArgumentNullException("outStr");
			}
			foreach (object obj in this.keys)
			{
				PgpSecretKey pgpSecretKey = (PgpSecretKey)obj;
				pgpSecretKey.Encode(outStr);
			}
			foreach (object obj2 in this.extraPubKeys)
			{
				PgpPublicKey pgpPublicKey = (PgpPublicKey)obj2;
				pgpPublicKey.Encode(outStr);
			}
		}

		// Token: 0x06002D76 RID: 11638 RVA: 0x000F0584 File Offset: 0x000EF584
		public static PgpSecretKeyRing ReplacePublicKeys(PgpSecretKeyRing secretRing, PgpPublicKeyRing publicRing)
		{
			IList list = Platform.CreateArrayList(secretRing.keys.Count);
			foreach (object obj in secretRing.keys)
			{
				PgpSecretKey pgpSecretKey = (PgpSecretKey)obj;
				PgpPublicKey publicKey = publicRing.GetPublicKey(pgpSecretKey.KeyId);
				list.Add(PgpSecretKey.ReplacePublicKey(pgpSecretKey, publicKey));
			}
			return new PgpSecretKeyRing(list);
		}

		// Token: 0x06002D77 RID: 11639 RVA: 0x000F0618 File Offset: 0x000EF618
		public static PgpSecretKeyRing CopyWithNewPassword(PgpSecretKeyRing ring, char[] oldPassPhrase, char[] newPassPhrase, SymmetricKeyAlgorithmTag newEncAlgorithm, SecureRandom rand)
		{
			IList list = Platform.CreateArrayList(ring.keys.Count);
			foreach (object obj in ring.GetSecretKeys())
			{
				PgpSecretKey pgpSecretKey = (PgpSecretKey)obj;
				if (pgpSecretKey.IsPrivateKeyEmpty)
				{
					list.Add(pgpSecretKey);
				}
				else
				{
					list.Add(PgpSecretKey.CopyWithNewPassword(pgpSecretKey, oldPassPhrase, newPassPhrase, newEncAlgorithm, rand));
				}
			}
			return new PgpSecretKeyRing(list, ring.extraPubKeys);
		}

		// Token: 0x06002D78 RID: 11640 RVA: 0x000F06B8 File Offset: 0x000EF6B8
		public static PgpSecretKeyRing InsertSecretKey(PgpSecretKeyRing secRing, PgpSecretKey secKey)
		{
			IList list = Platform.CreateArrayList(secRing.keys);
			bool flag = false;
			bool flag2 = false;
			for (int num = 0; num != list.Count; num++)
			{
				PgpSecretKey pgpSecretKey = (PgpSecretKey)list[num];
				if (pgpSecretKey.KeyId == secKey.KeyId)
				{
					flag = true;
					list[num] = secKey;
				}
				if (pgpSecretKey.IsMasterKey)
				{
					flag2 = true;
				}
			}
			if (!flag)
			{
				if (secKey.IsMasterKey)
				{
					if (flag2)
					{
						throw new ArgumentException("cannot add a master key to a ring that already has one");
					}
					list.Insert(0, secKey);
				}
				else
				{
					list.Add(secKey);
				}
			}
			return new PgpSecretKeyRing(list, secRing.extraPubKeys);
		}

		// Token: 0x06002D79 RID: 11641 RVA: 0x000F0750 File Offset: 0x000EF750
		public static PgpSecretKeyRing RemoveSecretKey(PgpSecretKeyRing secRing, PgpSecretKey secKey)
		{
			IList list = Platform.CreateArrayList(secRing.keys);
			bool flag = false;
			for (int i = 0; i < list.Count; i++)
			{
				PgpSecretKey pgpSecretKey = (PgpSecretKey)list[i];
				if (pgpSecretKey.KeyId == secKey.KeyId)
				{
					flag = true;
					list.RemoveAt(i);
				}
			}
			if (!flag)
			{
				return null;
			}
			return new PgpSecretKeyRing(list, secRing.extraPubKeys);
		}

		// Token: 0x040016AA RID: 5802
		private readonly IList keys;

		// Token: 0x040016AB RID: 5803
		private readonly IList extraPubKeys;
	}
}
