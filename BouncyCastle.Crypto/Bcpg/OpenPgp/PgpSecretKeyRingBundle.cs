using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x020005AA RID: 1450
	public class PgpSecretKeyRingBundle
	{
		// Token: 0x06002D7A RID: 11642 RVA: 0x000F07B4 File Offset: 0x000EF7B4
		private PgpSecretKeyRingBundle(IDictionary secretRings, IList order)
		{
			this.secretRings = secretRings;
			this.order = order;
		}

		// Token: 0x06002D7B RID: 11643 RVA: 0x000F07D8 File Offset: 0x000EF7D8
		public PgpSecretKeyRingBundle(byte[] encoding)
			: this(new MemoryStream(encoding, false))
		{
		}

		// Token: 0x06002D7C RID: 11644 RVA: 0x000F07F4 File Offset: 0x000EF7F4
		public PgpSecretKeyRingBundle(Stream inputStream)
			: this(new PgpObjectFactory(inputStream).AllPgpObjects())
		{
		}

		// Token: 0x06002D7D RID: 11645 RVA: 0x000F0814 File Offset: 0x000EF814
		public PgpSecretKeyRingBundle(IEnumerable e)
		{
			this.secretRings = Platform.CreateHashtable();
			this.order = Platform.CreateArrayList();
			foreach (object obj in e)
			{
				PgpSecretKeyRing pgpSecretKeyRing = obj as PgpSecretKeyRing;
				if (pgpSecretKeyRing == null)
				{
					throw new PgpException(Platform.GetTypeName(obj) + " found where PgpSecretKeyRing expected");
				}
				long keyId = pgpSecretKeyRing.GetPublicKey().KeyId;
				this.secretRings.Add(keyId, pgpSecretKeyRing);
				this.order.Add(keyId);
			}
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06002D7E RID: 11646 RVA: 0x000F08D8 File Offset: 0x000EF8D8
		[Obsolete("Use 'Count' property instead")]
		public int Size
		{
			get
			{
				return this.order.Count;
			}
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06002D7F RID: 11647 RVA: 0x000F08F0 File Offset: 0x000EF8F0
		public int Count
		{
			get
			{
				return this.order.Count;
			}
		}

		// Token: 0x06002D80 RID: 11648 RVA: 0x000F0908 File Offset: 0x000EF908
		public IEnumerable GetKeyRings()
		{
			return new EnumerableProxy(this.secretRings.Values);
		}

		// Token: 0x06002D81 RID: 11649 RVA: 0x000F0928 File Offset: 0x000EF928
		public IEnumerable GetKeyRings(string userId)
		{
			return this.GetKeyRings(userId, false, false);
		}

		// Token: 0x06002D82 RID: 11650 RVA: 0x000F0940 File Offset: 0x000EF940
		public IEnumerable GetKeyRings(string userId, bool matchPartial)
		{
			return this.GetKeyRings(userId, matchPartial, false);
		}

		// Token: 0x06002D83 RID: 11651 RVA: 0x000F0958 File Offset: 0x000EF958
		public IEnumerable GetKeyRings(string userId, bool matchPartial, bool ignoreCase)
		{
			IList list = Platform.CreateArrayList();
			if (ignoreCase)
			{
				userId = Platform.ToUpperInvariant(userId);
			}
			foreach (object obj in this.GetKeyRings())
			{
				PgpSecretKeyRing pgpSecretKeyRing = (PgpSecretKeyRing)obj;
				foreach (object obj2 in pgpSecretKeyRing.GetSecretKey().UserIds)
				{
					string text = (string)obj2;
					string text2 = text;
					if (ignoreCase)
					{
						text2 = Platform.ToUpperInvariant(text2);
					}
					if (matchPartial)
					{
						if (Platform.IndexOf(text2, userId) > -1)
						{
							list.Add(pgpSecretKeyRing);
						}
					}
					else if (text2.Equals(userId))
					{
						list.Add(pgpSecretKeyRing);
					}
				}
			}
			return new EnumerableProxy(list);
		}

		// Token: 0x06002D84 RID: 11652 RVA: 0x000F0A68 File Offset: 0x000EFA68
		public PgpSecretKey GetSecretKey(long keyId)
		{
			foreach (object obj in this.GetKeyRings())
			{
				PgpSecretKeyRing pgpSecretKeyRing = (PgpSecretKeyRing)obj;
				PgpSecretKey secretKey = pgpSecretKeyRing.GetSecretKey(keyId);
				if (secretKey != null)
				{
					return secretKey;
				}
			}
			return null;
		}

		// Token: 0x06002D85 RID: 11653 RVA: 0x000F0ADC File Offset: 0x000EFADC
		public PgpSecretKeyRing GetSecretKeyRing(long keyId)
		{
			if (this.secretRings.Contains(keyId))
			{
				return (PgpSecretKeyRing)this.secretRings[keyId];
			}
			foreach (object obj in this.GetKeyRings())
			{
				PgpSecretKeyRing pgpSecretKeyRing = (PgpSecretKeyRing)obj;
				PgpSecretKey secretKey = pgpSecretKeyRing.GetSecretKey(keyId);
				if (secretKey != null)
				{
					return pgpSecretKeyRing;
				}
			}
			return null;
		}

		// Token: 0x06002D86 RID: 11654 RVA: 0x000F0B80 File Offset: 0x000EFB80
		public bool Contains(long keyID)
		{
			return this.GetSecretKey(keyID) != null;
		}

		// Token: 0x06002D87 RID: 11655 RVA: 0x000F0B9C File Offset: 0x000EFB9C
		public byte[] GetEncoded()
		{
			MemoryStream memoryStream = new MemoryStream();
			this.Encode(memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x06002D88 RID: 11656 RVA: 0x000F0BBC File Offset: 0x000EFBBC
		public void Encode(Stream outStr)
		{
			BcpgOutputStream bcpgOutputStream = BcpgOutputStream.Wrap(outStr);
			foreach (object obj in this.order)
			{
				long num = (long)obj;
				PgpSecretKeyRing pgpSecretKeyRing = (PgpSecretKeyRing)this.secretRings[num];
				pgpSecretKeyRing.Encode(bcpgOutputStream);
			}
		}

		// Token: 0x06002D89 RID: 11657 RVA: 0x000F0C44 File Offset: 0x000EFC44
		public static PgpSecretKeyRingBundle AddSecretKeyRing(PgpSecretKeyRingBundle bundle, PgpSecretKeyRing secretKeyRing)
		{
			long keyId = secretKeyRing.GetPublicKey().KeyId;
			if (bundle.secretRings.Contains(keyId))
			{
				throw new ArgumentException("Collection already contains a key with a keyId for the passed in ring.");
			}
			IDictionary dictionary = Platform.CreateHashtable(bundle.secretRings);
			IList list = Platform.CreateArrayList(bundle.order);
			dictionary[keyId] = secretKeyRing;
			list.Add(keyId);
			return new PgpSecretKeyRingBundle(dictionary, list);
		}

		// Token: 0x06002D8A RID: 11658 RVA: 0x000F0CB4 File Offset: 0x000EFCB4
		public static PgpSecretKeyRingBundle RemoveSecretKeyRing(PgpSecretKeyRingBundle bundle, PgpSecretKeyRing secretKeyRing)
		{
			long keyId = secretKeyRing.GetPublicKey().KeyId;
			if (!bundle.secretRings.Contains(keyId))
			{
				throw new ArgumentException("Collection does not contain a key with a keyId for the passed in ring.");
			}
			IDictionary dictionary = Platform.CreateHashtable(bundle.secretRings);
			IList list = Platform.CreateArrayList(bundle.order);
			dictionary.Remove(keyId);
			list.Remove(keyId);
			return new PgpSecretKeyRingBundle(dictionary, list);
		}

		// Token: 0x040016AC RID: 5804
		private readonly IDictionary secretRings;

		// Token: 0x040016AD RID: 5805
		private readonly IList order;
	}
}
