using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Ocsp
{
	// Token: 0x020000D7 RID: 215
	public class Signature : Asn1Encodable
	{
		// Token: 0x06000592 RID: 1426 RVA: 0x000166F4 File Offset: 0x000156F4
		public static Signature GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return Signature.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x00016710 File Offset: 0x00015710
		public static Signature GetInstance(object obj)
		{
			if (obj == null || obj is Signature)
			{
				return (Signature)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new Signature((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x00016760 File Offset: 0x00015760
		public Signature(AlgorithmIdentifier signatureAlgorithm, DerBitString signatureValue)
			: this(signatureAlgorithm, signatureValue, null)
		{
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00016778 File Offset: 0x00015778
		public Signature(AlgorithmIdentifier signatureAlgorithm, DerBitString signatureValue, Asn1Sequence certs)
		{
			if (signatureAlgorithm == null)
			{
				throw new ArgumentException("signatureAlgorithm");
			}
			if (signatureValue == null)
			{
				throw new ArgumentException("signatureValue");
			}
			this.signatureAlgorithm = signatureAlgorithm;
			this.signatureValue = signatureValue;
			this.certs = certs;
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x000167BC File Offset: 0x000157BC
		private Signature(Asn1Sequence seq)
		{
			this.signatureAlgorithm = AlgorithmIdentifier.GetInstance(seq[0]);
			this.signatureValue = (DerBitString)seq[1];
			if (seq.Count == 3)
			{
				this.certs = Asn1Sequence.GetInstance((Asn1TaggedObject)seq[2], true);
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x00016814 File Offset: 0x00015814
		public AlgorithmIdentifier SignatureAlgorithm
		{
			get
			{
				return this.signatureAlgorithm;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x00016828 File Offset: 0x00015828
		public DerBitString SignatureValue
		{
			get
			{
				return this.signatureValue;
			}
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0001683C File Offset: 0x0001583C
		public byte[] GetSignatureOctets()
		{
			return this.signatureValue.GetOctets();
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x00016854 File Offset: 0x00015854
		public Asn1Sequence Certs
		{
			get
			{
				return this.certs;
			}
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x00016868 File Offset: 0x00015868
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.signatureAlgorithm, this.signatureValue });
			if (this.certs != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 0, this.certs)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400038D RID: 909
		internal AlgorithmIdentifier signatureAlgorithm;

		// Token: 0x0400038E RID: 910
		internal DerBitString signatureValue;

		// Token: 0x0400038F RID: 911
		internal Asn1Sequence certs;
	}
}
