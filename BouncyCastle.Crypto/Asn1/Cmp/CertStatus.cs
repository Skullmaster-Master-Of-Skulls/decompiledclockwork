using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x02000010 RID: 16
	public class CertStatus : Asn1Encodable
	{
		// Token: 0x06000044 RID: 68 RVA: 0x00002EF0 File Offset: 0x00001EF0
		private CertStatus(Asn1Sequence seq)
		{
			this.certHash = Asn1OctetString.GetInstance(seq[0]);
			this.certReqId = DerInteger.GetInstance(seq[1]);
			if (seq.Count > 2)
			{
				this.statusInfo = PkiStatusInfo.GetInstance(seq[2]);
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002F44 File Offset: 0x00001F44
		public CertStatus(byte[] certHash, BigInteger certReqId)
		{
			this.certHash = new DerOctetString(certHash);
			this.certReqId = new DerInteger(certReqId);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002F70 File Offset: 0x00001F70
		public CertStatus(byte[] certHash, BigInteger certReqId, PkiStatusInfo statusInfo)
		{
			this.certHash = new DerOctetString(certHash);
			this.certReqId = new DerInteger(certReqId);
			this.statusInfo = statusInfo;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002FA4 File Offset: 0x00001FA4
		public static CertStatus GetInstance(object obj)
		{
			if (obj is CertStatus)
			{
				return (CertStatus)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CertStatus((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00002FF0 File Offset: 0x00001FF0
		public virtual Asn1OctetString CertHash
		{
			get
			{
				return this.certHash;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00003004 File Offset: 0x00002004
		public virtual DerInteger CertReqID
		{
			get
			{
				return this.certReqId;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00003018 File Offset: 0x00002018
		public virtual PkiStatusInfo StatusInfo
		{
			get
			{
				return this.statusInfo;
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x0000302C File Offset: 0x0000202C
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.certHash, this.certReqId });
			asn1EncodableVector.AddOptional(new Asn1Encodable[] { this.statusInfo });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000029 RID: 41
		private readonly Asn1OctetString certHash;

		// Token: 0x0400002A RID: 42
		private readonly DerInteger certReqId;

		// Token: 0x0400002B RID: 43
		private readonly PkiStatusInfo statusInfo;
	}
}
