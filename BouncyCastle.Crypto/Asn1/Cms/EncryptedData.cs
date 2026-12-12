using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000045 RID: 69
	public class EncryptedData : Asn1Encodable
	{
		// Token: 0x060001B7 RID: 439 RVA: 0x00007E60 File Offset: 0x00006E60
		public static EncryptedData GetInstance(object obj)
		{
			if (obj is EncryptedData)
			{
				return (EncryptedData)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new EncryptedData((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid EncryptedData: " + Platform.GetTypeName(obj));
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00007EA8 File Offset: 0x00006EA8
		public EncryptedData(EncryptedContentInfo encInfo)
			: this(encInfo, null)
		{
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00007EC0 File Offset: 0x00006EC0
		public EncryptedData(EncryptedContentInfo encInfo, Asn1Set unprotectedAttrs)
		{
			if (encInfo == null)
			{
				throw new ArgumentNullException("encInfo");
			}
			this.version = new DerInteger((unprotectedAttrs == null) ? 0 : 2);
			this.encryptedContentInfo = encInfo;
			this.unprotectedAttrs = unprotectedAttrs;
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00007F04 File Offset: 0x00006F04
		private EncryptedData(Asn1Sequence seq)
		{
			if (seq == null)
			{
				throw new ArgumentNullException("seq");
			}
			if (seq.Count < 2 || seq.Count > 3)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.version = DerInteger.GetInstance(seq[0]);
			this.encryptedContentInfo = EncryptedContentInfo.GetInstance(seq[1]);
			if (seq.Count > 2)
			{
				this.unprotectedAttrs = Asn1Set.GetInstance((Asn1TaggedObject)seq[2], false);
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001BB RID: 443 RVA: 0x00007F9C File Offset: 0x00006F9C
		public virtual DerInteger Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001BC RID: 444 RVA: 0x00007FB0 File Offset: 0x00006FB0
		public virtual EncryptedContentInfo EncryptedContentInfo
		{
			get
			{
				return this.encryptedContentInfo;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001BD RID: 445 RVA: 0x00007FC4 File Offset: 0x00006FC4
		public virtual Asn1Set UnprotectedAttrs
		{
			get
			{
				return this.unprotectedAttrs;
			}
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00007FD8 File Offset: 0x00006FD8
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.version, this.encryptedContentInfo });
			if (this.unprotectedAttrs != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new BerTaggedObject(false, 1, this.unprotectedAttrs)
				});
			}
			return new BerSequence(asn1EncodableVector);
		}

		// Token: 0x04000123 RID: 291
		private readonly DerInteger version;

		// Token: 0x04000124 RID: 292
		private readonly EncryptedContentInfo encryptedContentInfo;

		// Token: 0x04000125 RID: 293
		private readonly Asn1Set unprotectedAttrs;
	}
}
