using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000169 RID: 361
	public class ObjectDigestInfo : Asn1Encodable
	{
		// Token: 0x06000908 RID: 2312 RVA: 0x00024B10 File Offset: 0x00023B10
		public static ObjectDigestInfo GetInstance(object obj)
		{
			if (obj == null || obj is ObjectDigestInfo)
			{
				return (ObjectDigestInfo)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new ObjectDigestInfo((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x00024B60 File Offset: 0x00023B60
		public static ObjectDigestInfo GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			return ObjectDigestInfo.GetInstance(Asn1Sequence.GetInstance(obj, isExplicit));
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x00024B7C File Offset: 0x00023B7C
		public ObjectDigestInfo(int digestedObjectType, string otherObjectTypeID, AlgorithmIdentifier digestAlgorithm, byte[] objectDigest)
		{
			this.digestedObjectType = new DerEnumerated(digestedObjectType);
			if (digestedObjectType == 2)
			{
				this.otherObjectTypeID = new DerObjectIdentifier(otherObjectTypeID);
			}
			this.digestAlgorithm = digestAlgorithm;
			this.objectDigest = new DerBitString(objectDigest);
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x00024BC0 File Offset: 0x00023BC0
		private ObjectDigestInfo(Asn1Sequence seq)
		{
			if (seq.Count > 4 || seq.Count < 3)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			this.digestedObjectType = DerEnumerated.GetInstance(seq[0]);
			int num = 0;
			if (seq.Count == 4)
			{
				this.otherObjectTypeID = DerObjectIdentifier.GetInstance(seq[1]);
				num++;
			}
			this.digestAlgorithm = AlgorithmIdentifier.GetInstance(seq[1 + num]);
			this.objectDigest = DerBitString.GetInstance(seq[2 + num]);
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x0600090C RID: 2316 RVA: 0x00024C5C File Offset: 0x00023C5C
		public DerEnumerated DigestedObjectType
		{
			get
			{
				return this.digestedObjectType;
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x00024C70 File Offset: 0x00023C70
		public DerObjectIdentifier OtherObjectTypeID
		{
			get
			{
				return this.otherObjectTypeID;
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x00024C84 File Offset: 0x00023C84
		public AlgorithmIdentifier DigestAlgorithm
		{
			get
			{
				return this.digestAlgorithm;
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x00024C98 File Offset: 0x00023C98
		public DerBitString ObjectDigest
		{
			get
			{
				return this.objectDigest;
			}
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x00024CAC File Offset: 0x00023CAC
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.digestedObjectType });
			if (this.otherObjectTypeID != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.otherObjectTypeID });
			}
			asn1EncodableVector.Add(new Asn1Encodable[] { this.digestAlgorithm, this.objectDigest });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000612 RID: 1554
		public const int PublicKey = 0;

		// Token: 0x04000613 RID: 1555
		public const int PublicKeyCert = 1;

		// Token: 0x04000614 RID: 1556
		public const int OtherObjectDigest = 2;

		// Token: 0x04000615 RID: 1557
		internal readonly DerEnumerated digestedObjectType;

		// Token: 0x04000616 RID: 1558
		internal readonly DerObjectIdentifier otherObjectTypeID;

		// Token: 0x04000617 RID: 1559
		internal readonly AlgorithmIdentifier digestAlgorithm;

		// Token: 0x04000618 RID: 1560
		internal readonly DerBitString objectDigest;
	}
}
