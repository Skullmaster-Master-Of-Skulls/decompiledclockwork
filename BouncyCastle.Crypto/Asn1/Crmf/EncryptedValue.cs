using System;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Asn1.Crmf
{
	// Token: 0x02000070 RID: 112
	public class EncryptedValue : Asn1Encodable
	{
		// Token: 0x06000310 RID: 784 RVA: 0x0000C420 File Offset: 0x0000B420
		private EncryptedValue(Asn1Sequence seq)
		{
			int num = 0;
			while (seq[num] is Asn1TaggedObject)
			{
				Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)seq[num];
				switch (asn1TaggedObject.TagNo)
				{
				case 0:
					this.intendedAlg = AlgorithmIdentifier.GetInstance(asn1TaggedObject, false);
					break;
				case 1:
					this.symmAlg = AlgorithmIdentifier.GetInstance(asn1TaggedObject, false);
					break;
				case 2:
					this.encSymmKey = DerBitString.GetInstance(asn1TaggedObject, false);
					break;
				case 3:
					this.keyAlg = AlgorithmIdentifier.GetInstance(asn1TaggedObject, false);
					break;
				case 4:
					this.valueHint = Asn1OctetString.GetInstance(asn1TaggedObject, false);
					break;
				}
				num++;
			}
			this.encValue = DerBitString.GetInstance(seq[num]);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0000C4D8 File Offset: 0x0000B4D8
		public static EncryptedValue GetInstance(object obj)
		{
			if (obj is EncryptedValue)
			{
				return (EncryptedValue)obj;
			}
			if (obj != null)
			{
				return new EncryptedValue(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0000C504 File Offset: 0x0000B504
		public EncryptedValue(AlgorithmIdentifier intendedAlg, AlgorithmIdentifier symmAlg, DerBitString encSymmKey, AlgorithmIdentifier keyAlg, Asn1OctetString valueHint, DerBitString encValue)
		{
			if (encValue == null)
			{
				throw new ArgumentNullException("encValue");
			}
			this.intendedAlg = intendedAlg;
			this.symmAlg = symmAlg;
			this.encSymmKey = encSymmKey;
			this.keyAlg = keyAlg;
			this.valueHint = valueHint;
			this.encValue = encValue;
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000313 RID: 787 RVA: 0x0000C554 File Offset: 0x0000B554
		public virtual AlgorithmIdentifier IntendedAlg
		{
			get
			{
				return this.intendedAlg;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000314 RID: 788 RVA: 0x0000C568 File Offset: 0x0000B568
		public virtual AlgorithmIdentifier SymmAlg
		{
			get
			{
				return this.symmAlg;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000315 RID: 789 RVA: 0x0000C57C File Offset: 0x0000B57C
		public virtual DerBitString EncSymmKey
		{
			get
			{
				return this.encSymmKey;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000316 RID: 790 RVA: 0x0000C590 File Offset: 0x0000B590
		public virtual AlgorithmIdentifier KeyAlg
		{
			get
			{
				return this.keyAlg;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000317 RID: 791 RVA: 0x0000C5A4 File Offset: 0x0000B5A4
		public virtual Asn1OctetString ValueHint
		{
			get
			{
				return this.valueHint;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000318 RID: 792 RVA: 0x0000C5B8 File Offset: 0x0000B5B8
		public virtual DerBitString EncValue
		{
			get
			{
				return this.encValue;
			}
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0000C5CC File Offset: 0x0000B5CC
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			this.AddOptional(asn1EncodableVector, 0, this.intendedAlg);
			this.AddOptional(asn1EncodableVector, 1, this.symmAlg);
			this.AddOptional(asn1EncodableVector, 2, this.encSymmKey);
			this.AddOptional(asn1EncodableVector, 3, this.keyAlg);
			this.AddOptional(asn1EncodableVector, 4, this.valueHint);
			asn1EncodableVector.Add(new Asn1Encodable[] { this.encValue });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0000C648 File Offset: 0x0000B648
		private void AddOptional(Asn1EncodableVector v, int tagNo, Asn1Encodable obj)
		{
			if (obj != null)
			{
				v.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, tagNo, obj)
				});
			}
		}

		// Token: 0x040001B5 RID: 437
		private readonly AlgorithmIdentifier intendedAlg;

		// Token: 0x040001B6 RID: 438
		private readonly AlgorithmIdentifier symmAlg;

		// Token: 0x040001B7 RID: 439
		private readonly DerBitString encSymmKey;

		// Token: 0x040001B8 RID: 440
		private readonly AlgorithmIdentifier keyAlg;

		// Token: 0x040001B9 RID: 441
		private readonly Asn1OctetString valueHint;

		// Token: 0x040001BA RID: 442
		private readonly DerBitString encValue;
	}
}
