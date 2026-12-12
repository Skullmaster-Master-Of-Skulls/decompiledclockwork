using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Esf
{
	// Token: 0x02000086 RID: 134
	public class CommitmentTypeIndication : Asn1Encodable
	{
		// Token: 0x0600039C RID: 924 RVA: 0x0000E67C File Offset: 0x0000D67C
		public static CommitmentTypeIndication GetInstance(object obj)
		{
			if (obj == null || obj is CommitmentTypeIndication)
			{
				return (CommitmentTypeIndication)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CommitmentTypeIndication((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in 'CommitmentTypeIndication' factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0000E6CC File Offset: 0x0000D6CC
		public CommitmentTypeIndication(Asn1Sequence seq)
		{
			if (seq == null)
			{
				throw new ArgumentNullException("seq");
			}
			if (seq.Count < 1 || seq.Count > 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.commitmentTypeId = (DerObjectIdentifier)seq[0].ToAsn1Object();
			if (seq.Count > 1)
			{
				this.commitmentTypeQualifier = (Asn1Sequence)seq[1].ToAsn1Object();
			}
		}

		// Token: 0x0600039E RID: 926 RVA: 0x0000E758 File Offset: 0x0000D758
		public CommitmentTypeIndication(DerObjectIdentifier commitmentTypeId)
			: this(commitmentTypeId, null)
		{
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0000E770 File Offset: 0x0000D770
		public CommitmentTypeIndication(DerObjectIdentifier commitmentTypeId, Asn1Sequence commitmentTypeQualifier)
		{
			if (commitmentTypeId == null)
			{
				throw new ArgumentNullException("commitmentTypeId");
			}
			this.commitmentTypeId = commitmentTypeId;
			if (commitmentTypeQualifier != null)
			{
				this.commitmentTypeQualifier = commitmentTypeQualifier;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x0000E7A4 File Offset: 0x0000D7A4
		public DerObjectIdentifier CommitmentTypeID
		{
			get
			{
				return this.commitmentTypeId;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x0000E7B8 File Offset: 0x0000D7B8
		public Asn1Sequence CommitmentTypeQualifier
		{
			get
			{
				return this.commitmentTypeQualifier;
			}
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x0000E7CC File Offset: 0x0000D7CC
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.commitmentTypeId });
			if (this.commitmentTypeQualifier != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.commitmentTypeQualifier });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000228 RID: 552
		private readonly DerObjectIdentifier commitmentTypeId;

		// Token: 0x04000229 RID: 553
		private readonly Asn1Sequence commitmentTypeQualifier;
	}
}
