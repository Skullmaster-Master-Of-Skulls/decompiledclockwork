using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000039 RID: 57
	public class AuthenticatedData : Asn1Encodable
	{
		// Token: 0x06000165 RID: 357 RVA: 0x00006A74 File Offset: 0x00005A74
		public AuthenticatedData(OriginatorInfo originatorInfo, Asn1Set recipientInfos, AlgorithmIdentifier macAlgorithm, AlgorithmIdentifier digestAlgorithm, ContentInfo encapsulatedContent, Asn1Set authAttrs, Asn1OctetString mac, Asn1Set unauthAttrs)
		{
			if ((digestAlgorithm != null || authAttrs != null) && (digestAlgorithm == null || authAttrs == null))
			{
				throw new ArgumentException("digestAlgorithm and authAttrs must be set together");
			}
			this.version = new DerInteger(AuthenticatedData.CalculateVersion(originatorInfo));
			this.originatorInfo = originatorInfo;
			this.macAlgorithm = macAlgorithm;
			this.digestAlgorithm = digestAlgorithm;
			this.recipientInfos = recipientInfos;
			this.encapsulatedContentInfo = encapsulatedContent;
			this.authAttrs = authAttrs;
			this.mac = mac;
			this.unauthAttrs = unauthAttrs;
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00006AF0 File Offset: 0x00005AF0
		private AuthenticatedData(Asn1Sequence seq)
		{
			int num = 0;
			this.version = (DerInteger)seq[num++];
			Asn1Encodable asn1Encodable = seq[num++];
			if (asn1Encodable is Asn1TaggedObject)
			{
				this.originatorInfo = OriginatorInfo.GetInstance((Asn1TaggedObject)asn1Encodable, false);
				asn1Encodable = seq[num++];
			}
			this.recipientInfos = Asn1Set.GetInstance(asn1Encodable);
			this.macAlgorithm = AlgorithmIdentifier.GetInstance(seq[num++]);
			asn1Encodable = seq[num++];
			if (asn1Encodable is Asn1TaggedObject)
			{
				this.digestAlgorithm = AlgorithmIdentifier.GetInstance((Asn1TaggedObject)asn1Encodable, false);
				asn1Encodable = seq[num++];
			}
			this.encapsulatedContentInfo = ContentInfo.GetInstance(asn1Encodable);
			asn1Encodable = seq[num++];
			if (asn1Encodable is Asn1TaggedObject)
			{
				this.authAttrs = Asn1Set.GetInstance((Asn1TaggedObject)asn1Encodable, false);
				asn1Encodable = seq[num++];
			}
			this.mac = Asn1OctetString.GetInstance(asn1Encodable);
			if (seq.Count > num)
			{
				this.unauthAttrs = Asn1Set.GetInstance((Asn1TaggedObject)seq[num], false);
			}
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00006C0C File Offset: 0x00005C0C
		public static AuthenticatedData GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			return AuthenticatedData.GetInstance(Asn1Sequence.GetInstance(obj, isExplicit));
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00006C28 File Offset: 0x00005C28
		public static AuthenticatedData GetInstance(object obj)
		{
			if (obj == null || obj is AuthenticatedData)
			{
				return (AuthenticatedData)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new AuthenticatedData((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid AuthenticatedData: " + Platform.GetTypeName(obj));
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000169 RID: 361 RVA: 0x00006C70 File Offset: 0x00005C70
		public DerInteger Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600016A RID: 362 RVA: 0x00006C84 File Offset: 0x00005C84
		public OriginatorInfo OriginatorInfo
		{
			get
			{
				return this.originatorInfo;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00006C98 File Offset: 0x00005C98
		public Asn1Set RecipientInfos
		{
			get
			{
				return this.recipientInfos;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00006CAC File Offset: 0x00005CAC
		public AlgorithmIdentifier MacAlgorithm
		{
			get
			{
				return this.macAlgorithm;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00006CC0 File Offset: 0x00005CC0
		public AlgorithmIdentifier DigestAlgorithm
		{
			get
			{
				return this.digestAlgorithm;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00006CD4 File Offset: 0x00005CD4
		public ContentInfo EncapsulatedContentInfo
		{
			get
			{
				return this.encapsulatedContentInfo;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600016F RID: 367 RVA: 0x00006CE8 File Offset: 0x00005CE8
		public Asn1Set AuthAttrs
		{
			get
			{
				return this.authAttrs;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00006CFC File Offset: 0x00005CFC
		public Asn1OctetString Mac
		{
			get
			{
				return this.mac;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00006D10 File Offset: 0x00005D10
		public Asn1Set UnauthAttrs
		{
			get
			{
				return this.unauthAttrs;
			}
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00006D24 File Offset: 0x00005D24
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
			asn1EncodableVector.Add(new Asn1Encodable[] { this.recipientInfos, this.macAlgorithm });
			if (this.digestAlgorithm != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 1, this.digestAlgorithm)
				});
			}
			asn1EncodableVector.Add(new Asn1Encodable[] { this.encapsulatedContentInfo });
			if (this.authAttrs != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 2, this.authAttrs)
				});
			}
			asn1EncodableVector.Add(new Asn1Encodable[] { this.mac });
			if (this.unauthAttrs != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 3, this.unauthAttrs)
				});
			}
			return new BerSequence(asn1EncodableVector);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00006E34 File Offset: 0x00005E34
		public static int CalculateVersion(OriginatorInfo origInfo)
		{
			if (origInfo == null)
			{
				return 0;
			}
			int num = 0;
			foreach (object obj in origInfo.Certificates)
			{
				if (obj is Asn1TaggedObject)
				{
					Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)obj;
					if (asn1TaggedObject.TagNo == 2)
					{
						num = 1;
					}
					else if (asn1TaggedObject.TagNo == 3)
					{
						num = 3;
						break;
					}
				}
			}
			foreach (object obj2 in origInfo.Crls)
			{
				if (obj2 is Asn1TaggedObject)
				{
					Asn1TaggedObject asn1TaggedObject2 = (Asn1TaggedObject)obj2;
					if (asn1TaggedObject2.TagNo == 1)
					{
						num = 3;
						break;
					}
				}
			}
			return num;
		}

		// Token: 0x040000E9 RID: 233
		private DerInteger version;

		// Token: 0x040000EA RID: 234
		private OriginatorInfo originatorInfo;

		// Token: 0x040000EB RID: 235
		private Asn1Set recipientInfos;

		// Token: 0x040000EC RID: 236
		private AlgorithmIdentifier macAlgorithm;

		// Token: 0x040000ED RID: 237
		private AlgorithmIdentifier digestAlgorithm;

		// Token: 0x040000EE RID: 238
		private ContentInfo encapsulatedContentInfo;

		// Token: 0x040000EF RID: 239
		private Asn1Set authAttrs;

		// Token: 0x040000F0 RID: 240
		private Asn1OctetString mac;

		// Token: 0x040000F1 RID: 241
		private Asn1Set unauthAttrs;
	}
}
