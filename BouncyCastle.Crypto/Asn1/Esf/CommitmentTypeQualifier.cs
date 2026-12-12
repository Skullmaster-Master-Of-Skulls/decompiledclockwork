using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Esf
{
	// Token: 0x02000087 RID: 135
	public class CommitmentTypeQualifier : Asn1Encodable
	{
		// Token: 0x060003A3 RID: 931 RVA: 0x0000E818 File Offset: 0x0000D818
		public CommitmentTypeQualifier(DerObjectIdentifier commitmentTypeIdentifier)
			: this(commitmentTypeIdentifier, null)
		{
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0000E830 File Offset: 0x0000D830
		public CommitmentTypeQualifier(DerObjectIdentifier commitmentTypeIdentifier, Asn1Encodable qualifier)
		{
			if (commitmentTypeIdentifier == null)
			{
				throw new ArgumentNullException("commitmentTypeIdentifier");
			}
			this.commitmentTypeIdentifier = commitmentTypeIdentifier;
			if (qualifier != null)
			{
				this.qualifier = qualifier.ToAsn1Object();
			}
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0000E868 File Offset: 0x0000D868
		public CommitmentTypeQualifier(Asn1Sequence seq)
		{
			if (seq == null)
			{
				throw new ArgumentNullException("seq");
			}
			if (seq.Count < 1 || seq.Count > 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.commitmentTypeIdentifier = (DerObjectIdentifier)seq[0].ToAsn1Object();
			if (seq.Count > 1)
			{
				this.qualifier = seq[1].ToAsn1Object();
			}
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0000E8F0 File Offset: 0x0000D8F0
		public static CommitmentTypeQualifier GetInstance(object obj)
		{
			if (obj == null || obj is CommitmentTypeQualifier)
			{
				return (CommitmentTypeQualifier)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CommitmentTypeQualifier((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in 'CommitmentTypeQualifier' factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x0000E940 File Offset: 0x0000D940
		public DerObjectIdentifier CommitmentTypeIdentifier
		{
			get
			{
				return this.commitmentTypeIdentifier;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x0000E954 File Offset: 0x0000D954
		public Asn1Object Qualifier
		{
			get
			{
				return this.qualifier;
			}
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0000E968 File Offset: 0x0000D968
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.commitmentTypeIdentifier });
			if (this.qualifier != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.qualifier });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400022A RID: 554
		private readonly DerObjectIdentifier commitmentTypeIdentifier;

		// Token: 0x0400022B RID: 555
		private readonly Asn1Object qualifier;
	}
}
