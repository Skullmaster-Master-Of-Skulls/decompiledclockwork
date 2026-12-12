using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x0200003B RID: 59
	public class AuthEnvelopedData : Asn1Encodable
	{
		// Token: 0x0600017E RID: 382 RVA: 0x00007218 File Offset: 0x00006218
		public AuthEnvelopedData(OriginatorInfo originatorInfo, Asn1Set recipientInfos, EncryptedContentInfo authEncryptedContentInfo, Asn1Set authAttrs, Asn1OctetString mac, Asn1Set unauthAttrs)
		{
			this.version = new DerInteger(0);
			this.originatorInfo = originatorInfo;
			this.recipientInfos = recipientInfos;
			this.authEncryptedContentInfo = authEncryptedContentInfo;
			this.authAttrs = authAttrs;
			this.mac = mac;
			this.unauthAttrs = unauthAttrs;
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00007264 File Offset: 0x00006264
		private AuthEnvelopedData(Asn1Sequence seq)
		{
			int num = 0;
			Asn1Object asn1Object = seq[num++].ToAsn1Object();
			this.version = (DerInteger)asn1Object;
			asn1Object = seq[num++].ToAsn1Object();
			if (asn1Object is Asn1TaggedObject)
			{
				this.originatorInfo = OriginatorInfo.GetInstance((Asn1TaggedObject)asn1Object, false);
				asn1Object = seq[num++].ToAsn1Object();
			}
			this.recipientInfos = Asn1Set.GetInstance(asn1Object);
			asn1Object = seq[num++].ToAsn1Object();
			this.authEncryptedContentInfo = EncryptedContentInfo.GetInstance(asn1Object);
			asn1Object = seq[num++].ToAsn1Object();
			if (asn1Object is Asn1TaggedObject)
			{
				this.authAttrs = Asn1Set.GetInstance((Asn1TaggedObject)asn1Object, false);
				asn1Object = seq[num++].ToAsn1Object();
			}
			this.mac = Asn1OctetString.GetInstance(asn1Object);
			if (seq.Count > num)
			{
				asn1Object = seq[num++].ToAsn1Object();
				this.unauthAttrs = Asn1Set.GetInstance((Asn1TaggedObject)asn1Object, false);
			}
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00007370 File Offset: 0x00006370
		public static AuthEnvelopedData GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			return AuthEnvelopedData.GetInstance(Asn1Sequence.GetInstance(obj, isExplicit));
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000738C File Offset: 0x0000638C
		public static AuthEnvelopedData GetInstance(object obj)
		{
			if (obj == null || obj is AuthEnvelopedData)
			{
				return (AuthEnvelopedData)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new AuthEnvelopedData((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid AuthEnvelopedData: " + Platform.GetTypeName(obj));
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000182 RID: 386 RVA: 0x000073D4 File Offset: 0x000063D4
		public DerInteger Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000183 RID: 387 RVA: 0x000073E8 File Offset: 0x000063E8
		public OriginatorInfo OriginatorInfo
		{
			get
			{
				return this.originatorInfo;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000184 RID: 388 RVA: 0x000073FC File Offset: 0x000063FC
		public Asn1Set RecipientInfos
		{
			get
			{
				return this.recipientInfos;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000185 RID: 389 RVA: 0x00007410 File Offset: 0x00006410
		public EncryptedContentInfo AuthEncryptedContentInfo
		{
			get
			{
				return this.authEncryptedContentInfo;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000186 RID: 390 RVA: 0x00007424 File Offset: 0x00006424
		public Asn1Set AuthAttrs
		{
			get
			{
				return this.authAttrs;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000187 RID: 391 RVA: 0x00007438 File Offset: 0x00006438
		public Asn1OctetString Mac
		{
			get
			{
				return this.mac;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000188 RID: 392 RVA: 0x0000744C File Offset: 0x0000644C
		public Asn1Set UnauthAttrs
		{
			get
			{
				return this.unauthAttrs;
			}
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00007460 File Offset: 0x00006460
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.version });
			if (this.originatorInfo != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 0, this.originatorInfo)
				});
			}
			asn1EncodableVector.Add(new Asn1Encodable[] { this.recipientInfos, this.authEncryptedContentInfo });
			if (this.authAttrs != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 1, this.authAttrs)
				});
			}
			asn1EncodableVector.Add(new Asn1Encodable[] { this.mac });
			if (this.unauthAttrs != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 2, this.unauthAttrs)
				});
			}
			return new BerSequence(asn1EncodableVector);
		}

		// Token: 0x040000F6 RID: 246
		private DerInteger version;

		// Token: 0x040000F7 RID: 247
		private OriginatorInfo originatorInfo;

		// Token: 0x040000F8 RID: 248
		private Asn1Set recipientInfos;

		// Token: 0x040000F9 RID: 249
		private EncryptedContentInfo authEncryptedContentInfo;

		// Token: 0x040000FA RID: 250
		private Asn1Set authAttrs;

		// Token: 0x040000FB RID: 251
		private Asn1OctetString mac;

		// Token: 0x040000FC RID: 252
		private Asn1Set unauthAttrs;
	}
}
