using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x020005A7 RID: 1447
	public class PgpPublicKeyRingBundle
	{
		// Token: 0x06002D26 RID: 11558 RVA: 0x000EE62C File Offset: 0x000ED62C
		private PgpPublicKeyRingBundle(IDictionary pubRings, IList order)
		{
			this.pubRings = pubRings;
			this.order = order;
		}

		// Token: 0x06002D27 RID: 11559 RVA: 0x000EE650 File Offset: 0x000ED650
		public PgpPublicKeyRingBundle(byte[] encoding)
			: this(new MemoryStream(encoding, false))
		{
		}

		// Token: 0x06002D28 RID: 11560 RVA: 0x000EE66C File Offset: 0x000ED66C
		public PgpPublicKeyRingBundle(Stream inputStream)
			: this(new PgpObjectFactory(inputStream).AllPgpObjects())
		{
		}

		// Token: 0x06002D29 RID: 11561 RVA: 0x000EE68C File Offset: 0x000ED68C
		public PgpPublicKeyRingBundle(IEnumerable e)
		{
			this.pubRings = Platform.CreateHashtable();
			this.order = Platform.CreateArrayList();
			foreach (object obj in e)
			{
				PgpPublicKeyRing pgpPublicKeyRing = obj as PgpPublicKeyRing;
				if (pgpPublicKeyRing == null)
				{
					throw new PgpException(Platform.GetTypeName(obj) + " found where PgpPublicKeyRing expected");
				}
				long keyId = pgpPublicKeyRing.GetPublicKey().KeyId;
				this.pubRings.Add(keyId, pgpPublicKeyRing);
				this.order.Add(keyId);
			}
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x06002D2A RID: 11562 RVA: 0x000EE750 File Offset: 0x000ED750
		[Obsolete("Use 'Count' property instead")]
		public int Size
		{
			get
			{
				return this.order.Count;
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06002D2B RID: 11563 RVA: 0x000EE768 File Offset: 0x000ED768
		public int Count
		{
			get
			{
				return this.order.Count;
			}
		}

		// Token: 0x06002D2C RID: 11564 RVA: 0x000EE780 File Offset: 0x000ED780
		public IEnumerable GetKeyRings()
		{
			return new EnumerableProxy(this.pubRings.Values);
		}

		// Token: 0x06002D2D RID: 11565 RVA: 0x000EE7A0 File Offset: 0x000ED7A0
		public IEnumerable GetKeyRings(string userId)
		{
			return this.GetKeyRings(userId, false, false);
		}

		// Token: 0x06002D2E RID: 11566 RVA: 0x000EE7B8 File Offset: 0x000ED7B8
		public IEnumerable GetKeyRings(string userId, bool matchPartial)
		{
			return this.GetKeyRings(userId, matchPartial, false);
		}

		// Token: 0x06002D2F RID: 11567 RVA: 0x000EE7D0 File Offset: 0x000ED7D0
		public IEnumerable GetKeyRings(string userId, bool matchPartial, bool ignoreCase)
		{
			IList list = Platform.CreateArrayList();
			if (ignoreCase)
			{
				userId = Platform.ToUpperInvariant(userId);
			}
			foreach (object obj in this.GetKeyRings())
			{
				PgpPublicKeyRing pgpPublicKeyRing = (PgpPublicKeyRing)obj;
				foreach (object obj2 in pgpPublicKeyRing.GetPublicKey().GetUserIds())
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
							list.Add(pgpPublicKeyRing);
						}
					}
					else if (text2.Equals(userId))
					{
						list.Add(pgpPublicKeyRing);
					}
				}
			}
			return new EnumerableProxy(list);
		}

		// Token: 0x06002D30 RID: 11568 RVA: 0x000EE8E0 File Offset: 0x000ED8E0
		public PgpPublicKey GetPublicKey(long keyId)
		{
			foreach (object obj in this.GetKeyRings())
			{
				PgpPublicKeyRing pgpPublicKeyRing = (PgpPublicKeyRing)obj;
				PgpPublicKey publicKey = pgpPublicKeyRing.GetPublicKey(keyId);
				if (publicKey != null)
				{
					return publicKey;
				}
			}
			return null;
		}

		// Token: 0x06002D31 RID: 11569 RVA: 0x000EE954 File Offset: 0x000ED954
		public PgpPublicKeyRing GetPublicKeyRing(long keyId)
		{
			if (this.pubRings.Contains(keyId))
			{
				return (PgpPublicKeyRing)this.pubRings[keyId];
			}
			foreach (object obj in this.GetKeyRings())
			{
				PgpPublicKeyRing pgpPublicKeyRing = (PgpPublicKeyRing)obj;
				PgpPublicKey publicKey = pgpPublicKeyRing.GetPublicKey(keyId);
				if (publicKey != null)
				{
					return pgpPublicKeyRing;
				}
			}
			return null;
		}

		// Token: 0x06002D32 RID: 11570 RVA: 0x000EE9F4 File Offset: 0x000ED9F4
		public bool Contains(long keyID)
		{
			return this.GetPublicKey(keyID) != null;
		}

		// Token: 0x06002D33 RID: 11571 RVA: 0x000EEA10 File Offset: 0x000EDA10
		public byte[] GetEncoded()
		{
			MemoryStream memoryStream = new MemoryStream();
			this.Encode(memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x06002D34 RID: 11572 RVA: 0x000EEA30 File Offset: 0x000EDA30
		public void Encode(Stream outStr)
		{
			BcpgOutputStream bcpgOutputStream = BcpgOutputStream.Wrap(outStr);
			foreach (object obj in this.order)
			{
				long num = (long)obj;
				PgpPublicKeyRing pgpPublicKeyRing = (PgpPublicKeyRing)this.pubRings[num];
				pgpPublicKeyRing.Encode(bcpgOutputStream);
			}
		}

		// Token: 0x06002D35 RID: 11573 RVA: 0x000EEAB8 File Offset: 0x000EDAB8
		public static PgpPublicKeyRingBundle AddPublicKeyRing(PgpPublicKeyRingBundle bundle, PgpPublicKeyRing publicKeyRing)
		{
			long keyId = publicKeyRing.GetPublicKey().KeyId;
			if (bundle.pubRings.Contains(keyId))
			{
				throw new ArgumentException("Bundle already contains a key with a keyId for the passed in ring.");
			}
			IDictionary dictionary = Platform.CreateHashtable(bundle.pubRings);
			IList list = Platform.CreateArrayList(bundle.order);
			dictionary[keyId] = publicKeyRing;
			list.Add(keyId);
			return new PgpPublicKeyRingBundle(dictionary, list);
		}

		// Token: 0x06002D36 RID: 11574 RVA: 0x000EEB28 File Offset: 0x000EDB28
		public static PgpPublicKeyRingBundle RemovePublicKeyRing(PgpPublicKeyRingBundle bundle, PgpPublicKeyRing publicKeyRing)
		{
			long keyId = publicKeyRing.GetPublicKey().KeyId;
			if (!bundle.pubRings.Contains(keyId))
			{
				throw new ArgumentException("Bundle does not contain a key with a keyId for the passed in ring.");
			}
			IDictionary dictionary = Platform.CreateHashtable(bundle.pubRings);
			IList list = Platform.CreateArrayList(bundle.order);
			dictionary.Remove(keyId);
			list.Remove(keyId);
			return new PgpPublicKeyRingBundle(dictionary, list);
		}

		// Token: 0x040016A6 RID: 5798
		private readonly IDictionary pubRings;

		// Token: 0x040016A7 RID: 5799
		private readonly IList order;
	}
}
