using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x02000019 RID: 25
	public class KeyRecRepContent : Asn1Encodable
	{
		// Token: 0x06000076 RID: 118 RVA: 0x000039B4 File Offset: 0x000029B4
		private KeyRecRepContent(Asn1Sequence seq)
		{
			this.status = PkiStatusInfo.GetInstance(seq[0]);
			for (int i = 1; i < seq.Count; i++)
			{
				Asn1TaggedObject instance = Asn1TaggedObject.GetInstance(seq[i]);
				switch (instance.TagNo)
				{
				case 0:
					this.newSigCert = CmpCertificate.GetInstance(instance.GetObject());
					break;
				case 1:
					this.caCerts = Asn1Sequence.GetInstance(instance.GetObject());
					break;
				case 2:
					this.keyPairHist = Asn1Sequence.GetInstance(instance.GetObject());
					break;
				default:
					throw new ArgumentException("unknown tag number: " + instance.TagNo, "seq");
				}
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003A74 File Offset: 0x00002A74
		public static KeyRecRepContent GetInstance(object obj)
		{
			if (obj is KeyRecRepContent)
			{
				return (KeyRecRepContent)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new KeyRecRepContent((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00003AC0 File Offset: 0x00002AC0
		public virtual PkiStatusInfo Status
		{
			get
			{
				return this.status;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00003AD4 File Offset: 0x00002AD4
		public virtual CmpCertificate NewSigCert
		{
			get
			{
				return this.newSigCert;
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003AE8 File Offset: 0x00002AE8
		public virtual CmpCertificate[] GetCACerts()
		{
			if (this.caCerts == null)
			{
				return null;
			}
			CmpCertificate[] array = new CmpCertificate[this.caCerts.Count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = CmpCertificate.GetInstance(this.caCerts[num]);
			}
			return array;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00003B34 File Offset: 0x00002B34
		public virtual CertifiedKeyPair[] GetKeyPairHist()
		{
			if (this.keyPairHist == null)
			{
				return null;
			}
			CertifiedKeyPair[] array = new CertifiedKeyPair[this.keyPairHist.Count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = CertifiedKeyPair.GetInstance(this.keyPairHist[num]);
			}
			return array;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00003B80 File Offset: 0x00002B80
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.status });
			this.AddOptional(asn1EncodableVector, 0, this.newSigCert);
			this.AddOptional(asn1EncodableVector, 1, this.caCerts);
			this.AddOptional(asn1EncodableVector, 2, this.keyPairHist);
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00003BD4 File Offset: 0x00002BD4
		private void AddOptional(Asn1EncodableVector v, int tagNo, Asn1Encodable obj)
		{
			if (obj != null)
			{
				v.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, tagNo, obj)
				});
			}
		}

		// Token: 0x04000053 RID: 83
		private readonly PkiStatusInfo status;

		// Token: 0x04000054 RID: 84
		private readonly CmpCertificate newSigCert;

		// Token: 0x04000055 RID: 85
		private readonly Asn1Sequence caCerts;

		// Token: 0x04000056 RID: 86
		private readonly Asn1Sequence keyPairHist;
	}
}
