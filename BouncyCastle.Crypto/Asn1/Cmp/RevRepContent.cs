using System;
using Org.BouncyCastle.Asn1.Crmf;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x02000032 RID: 50
	public class RevRepContent : Asn1Encodable
	{
		// Token: 0x06000132 RID: 306 RVA: 0x00005E34 File Offset: 0x00004E34
		private RevRepContent(Asn1Sequence seq)
		{
			this.status = Asn1Sequence.GetInstance(seq[0]);
			for (int i = 1; i < seq.Count; i++)
			{
				Asn1TaggedObject instance = Asn1TaggedObject.GetInstance(seq[i]);
				if (instance.TagNo == 0)
				{
					this.revCerts = Asn1Sequence.GetInstance(instance, true);
				}
				else
				{
					this.crls = Asn1Sequence.GetInstance(instance, true);
				}
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00005E9C File Offset: 0x00004E9C
		public static RevRepContent GetInstance(object obj)
		{
			if (obj is RevRepContent)
			{
				return (RevRepContent)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new RevRepContent((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00005EE8 File Offset: 0x00004EE8
		public virtual PkiStatusInfo[] GetStatus()
		{
			PkiStatusInfo[] array = new PkiStatusInfo[this.status.Count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = PkiStatusInfo.GetInstance(this.status[num]);
			}
			return array;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00005F2C File Offset: 0x00004F2C
		public virtual CertId[] GetRevCerts()
		{
			if (this.revCerts == null)
			{
				return null;
			}
			CertId[] array = new CertId[this.revCerts.Count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = CertId.GetInstance(this.revCerts[num]);
			}
			return array;
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00005F78 File Offset: 0x00004F78
		public virtual CertificateList[] GetCrls()
		{
			if (this.crls == null)
			{
				return null;
			}
			CertificateList[] array = new CertificateList[this.crls.Count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = CertificateList.GetInstance(this.crls[num]);
			}
			return array;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00005FC4 File Offset: 0x00004FC4
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.status });
			this.AddOptional(asn1EncodableVector, 0, this.revCerts);
			this.AddOptional(asn1EncodableVector, 1, this.crls);
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0000600C File Offset: 0x0000500C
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

		// Token: 0x040000DC RID: 220
		private readonly Asn1Sequence status;

		// Token: 0x040000DD RID: 221
		private readonly Asn1Sequence revCerts;

		// Token: 0x040000DE RID: 222
		private readonly Asn1Sequence crls;
	}
}
