using System;
using Org.BouncyCastle.Asn1.Crmf;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x02000030 RID: 48
	public class RevAnnContent : Asn1Encodable
	{
		// Token: 0x06000123 RID: 291 RVA: 0x00005B78 File Offset: 0x00004B78
		private RevAnnContent(Asn1Sequence seq)
		{
			this.status = PkiStatusEncodable.GetInstance(seq[0]);
			this.certId = CertId.GetInstance(seq[1]);
			this.willBeRevokedAt = DerGeneralizedTime.GetInstance(seq[2]);
			this.badSinceDate = DerGeneralizedTime.GetInstance(seq[3]);
			if (seq.Count > 4)
			{
				this.crlDetails = X509Extensions.GetInstance(seq[4]);
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00005BF0 File Offset: 0x00004BF0
		public static RevAnnContent GetInstance(object obj)
		{
			if (obj is RevAnnContent)
			{
				return (RevAnnContent)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new RevAnnContent((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00005C3C File Offset: 0x00004C3C
		public virtual PkiStatusEncodable Status
		{
			get
			{
				return this.status;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00005C50 File Offset: 0x00004C50
		public virtual CertId CertID
		{
			get
			{
				return this.certId;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00005C64 File Offset: 0x00004C64
		public virtual DerGeneralizedTime WillBeRevokedAt
		{
			get
			{
				return this.willBeRevokedAt;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00005C78 File Offset: 0x00004C78
		public virtual DerGeneralizedTime BadSinceDate
		{
			get
			{
				return this.badSinceDate;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000129 RID: 297 RVA: 0x00005C8C File Offset: 0x00004C8C
		public virtual X509Extensions CrlDetails
		{
			get
			{
				return this.crlDetails;
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00005CA0 File Offset: 0x00004CA0
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.status, this.certId, this.willBeRevokedAt, this.badSinceDate });
			asn1EncodableVector.AddOptional(new Asn1Encodable[] { this.crlDetails });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040000D5 RID: 213
		private readonly PkiStatusEncodable status;

		// Token: 0x040000D6 RID: 214
		private readonly CertId certId;

		// Token: 0x040000D7 RID: 215
		private readonly DerGeneralizedTime willBeRevokedAt;

		// Token: 0x040000D8 RID: 216
		private readonly DerGeneralizedTime badSinceDate;

		// Token: 0x040000D9 RID: 217
		private readonly X509Extensions crlDetails;
	}
}
