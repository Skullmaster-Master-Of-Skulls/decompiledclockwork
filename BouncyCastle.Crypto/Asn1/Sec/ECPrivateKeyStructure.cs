using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Sec
{
	// Token: 0x020000F8 RID: 248
	public class ECPrivateKeyStructure : Asn1Encodable
	{
		// Token: 0x06000683 RID: 1667 RVA: 0x0001A098 File Offset: 0x00019098
		public static ECPrivateKeyStructure GetInstance(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			if (obj is ECPrivateKeyStructure)
			{
				return (ECPrivateKeyStructure)obj;
			}
			return new ECPrivateKeyStructure(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x0001A0C4 File Offset: 0x000190C4
		[Obsolete("Use 'GetInstance' instead")]
		public ECPrivateKeyStructure(Asn1Sequence seq)
		{
			if (seq == null)
			{
				throw new ArgumentNullException("seq");
			}
			this.seq = seq;
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0001A0EC File Offset: 0x000190EC
		[Obsolete("Use constructor which takes 'orderBitLength' instead, to guarantee correct encoding")]
		public ECPrivateKeyStructure(BigInteger key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.seq = new DerSequence(new Asn1Encodable[]
			{
				new DerInteger(1),
				new DerOctetString(key.ToByteArrayUnsigned())
			});
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x0001A138 File Offset: 0x00019138
		public ECPrivateKeyStructure(int orderBitLength, BigInteger key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (orderBitLength < key.BitLength)
			{
				throw new ArgumentException("must be >= key bitlength", "orderBitLength");
			}
			byte[] array = BigIntegers.AsUnsignedByteArray((orderBitLength + 7) / 8, key);
			this.seq = new DerSequence(new Asn1Encodable[]
			{
				new DerInteger(1),
				new DerOctetString(array)
			});
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x0001A1A4 File Offset: 0x000191A4
		[Obsolete("Use constructor which takes 'orderBitLength' instead, to guarantee correct encoding")]
		public ECPrivateKeyStructure(BigInteger key, Asn1Encodable parameters)
			: this(key, null, parameters)
		{
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x0001A1BC File Offset: 0x000191BC
		[Obsolete("Use constructor which takes 'orderBitLength' instead, to guarantee correct encoding")]
		public ECPrivateKeyStructure(BigInteger key, DerBitString publicKey, Asn1Encodable parameters)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[]
			{
				new DerInteger(1),
				new DerOctetString(key.ToByteArrayUnsigned())
			});
			if (parameters != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 0, parameters)
				});
			}
			if (publicKey != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 1, publicKey)
				});
			}
			this.seq = new DerSequence(asn1EncodableVector);
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x0001A248 File Offset: 0x00019248
		public ECPrivateKeyStructure(int orderBitLength, BigInteger key, Asn1Encodable parameters)
			: this(orderBitLength, key, null, parameters)
		{
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x0001A260 File Offset: 0x00019260
		public ECPrivateKeyStructure(int orderBitLength, BigInteger key, DerBitString publicKey, Asn1Encodable parameters)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (orderBitLength < key.BitLength)
			{
				throw new ArgumentException("must be >= key bitlength", "orderBitLength");
			}
			byte[] array = BigIntegers.AsUnsignedByteArray((orderBitLength + 7) / 8, key);
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[]
			{
				new DerInteger(1),
				new DerOctetString(array)
			});
			if (parameters != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 0, parameters)
				});
			}
			if (publicKey != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 1, publicKey)
				});
			}
			this.seq = new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x0001A30C File Offset: 0x0001930C
		public virtual BigInteger GetKey()
		{
			Asn1OctetString asn1OctetString = (Asn1OctetString)this.seq[1];
			return new BigInteger(1, asn1OctetString.GetOctets());
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x0001A338 File Offset: 0x00019338
		public virtual DerBitString GetPublicKey()
		{
			return (DerBitString)this.GetObjectInTag(1);
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x0001A354 File Offset: 0x00019354
		public virtual Asn1Object GetParameters()
		{
			return this.GetObjectInTag(0);
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x0001A368 File Offset: 0x00019368
		private Asn1Object GetObjectInTag(int tagNo)
		{
			foreach (object obj in this.seq)
			{
				Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
				Asn1Object asn1Object = asn1Encodable.ToAsn1Object();
				if (asn1Object is Asn1TaggedObject)
				{
					Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)asn1Object;
					if (asn1TaggedObject.TagNo == tagNo)
					{
						return asn1TaggedObject.GetObject();
					}
				}
			}
			return null;
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x0001A3F8 File Offset: 0x000193F8
		public override Asn1Object ToAsn1Object()
		{
			return this.seq;
		}

		// Token: 0x04000483 RID: 1155
		private readonly Asn1Sequence seq;
	}
}
