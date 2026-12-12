using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x020000E5 RID: 229
	public class AlgorithmIdentifier : Asn1Encodable
	{
		// Token: 0x060005F0 RID: 1520 RVA: 0x00017A30 File Offset: 0x00016A30
		public static AlgorithmIdentifier GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return AlgorithmIdentifier.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x00017A4C File Offset: 0x00016A4C
		public static AlgorithmIdentifier GetInstance(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			if (obj is AlgorithmIdentifier)
			{
				return (AlgorithmIdentifier)obj;
			}
			return new AlgorithmIdentifier(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00017A78 File Offset: 0x00016A78
		public AlgorithmIdentifier(DerObjectIdentifier algorithm)
		{
			this.algorithm = algorithm;
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00017A94 File Offset: 0x00016A94
		[Obsolete("Use version taking a DerObjectIdentifier")]
		public AlgorithmIdentifier(string algorithm)
		{
			this.algorithm = new DerObjectIdentifier(algorithm);
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x00017AB4 File Offset: 0x00016AB4
		public AlgorithmIdentifier(DerObjectIdentifier algorithm, Asn1Encodable parameters)
		{
			this.algorithm = algorithm;
			this.parameters = parameters;
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x00017AD8 File Offset: 0x00016AD8
		internal AlgorithmIdentifier(Asn1Sequence seq)
		{
			if (seq.Count < 1 || seq.Count > 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			this.algorithm = DerObjectIdentifier.GetInstance(seq[0]);
			this.parameters = ((seq.Count < 2) ? null : seq[1]);
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x00017B44 File Offset: 0x00016B44
		public virtual DerObjectIdentifier Algorithm
		{
			get
			{
				return this.algorithm;
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060005F7 RID: 1527 RVA: 0x00017B58 File Offset: 0x00016B58
		[Obsolete("Use 'Algorithm' property instead")]
		public virtual DerObjectIdentifier ObjectID
		{
			get
			{
				return this.algorithm;
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x00017B6C File Offset: 0x00016B6C
		public virtual Asn1Encodable Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x00017B80 File Offset: 0x00016B80
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.algorithm });
			asn1EncodableVector.AddOptional(new Asn1Encodable[] { this.parameters });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040003BD RID: 957
		private readonly DerObjectIdentifier algorithm;

		// Token: 0x040003BE RID: 958
		private readonly Asn1Encodable parameters;
	}
}
