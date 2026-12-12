using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509.Qualified
{
	// Token: 0x02000140 RID: 320
	public class QCStatement : Asn1Encodable
	{
		// Token: 0x060007BA RID: 1978 RVA: 0x0001F8F0 File Offset: 0x0001E8F0
		public static QCStatement GetInstance(object obj)
		{
			if (obj == null || obj is QCStatement)
			{
				return (QCStatement)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new QCStatement(Asn1Sequence.GetInstance(obj));
			}
			throw new ArgumentException("unknown object in GetInstance: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x0001F940 File Offset: 0x0001E940
		private QCStatement(Asn1Sequence seq)
		{
			this.qcStatementId = DerObjectIdentifier.GetInstance(seq[0]);
			if (seq.Count > 1)
			{
				this.qcStatementInfo = seq[1];
			}
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x0001F97C File Offset: 0x0001E97C
		public QCStatement(DerObjectIdentifier qcStatementId)
		{
			this.qcStatementId = qcStatementId;
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x0001F998 File Offset: 0x0001E998
		public QCStatement(DerObjectIdentifier qcStatementId, Asn1Encodable qcStatementInfo)
		{
			this.qcStatementId = qcStatementId;
			this.qcStatementInfo = qcStatementInfo;
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060007BE RID: 1982 RVA: 0x0001F9BC File Offset: 0x0001E9BC
		public DerObjectIdentifier StatementId
		{
			get
			{
				return this.qcStatementId;
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060007BF RID: 1983 RVA: 0x0001F9D0 File Offset: 0x0001E9D0
		public Asn1Encodable StatementInfo
		{
			get
			{
				return this.qcStatementInfo;
			}
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x0001F9E4 File Offset: 0x0001E9E4
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.qcStatementId });
			if (this.qcStatementInfo != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.qcStatementInfo });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000576 RID: 1398
		private readonly DerObjectIdentifier qcStatementId;

		// Token: 0x04000577 RID: 1399
		private readonly Asn1Encodable qcStatementInfo;
	}
}
