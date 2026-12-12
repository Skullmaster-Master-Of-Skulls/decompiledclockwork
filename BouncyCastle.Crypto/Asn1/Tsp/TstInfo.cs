using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Tsp
{
	// Token: 0x02000137 RID: 311
	public class TstInfo : Asn1Encodable
	{
		// Token: 0x06000773 RID: 1907 RVA: 0x0001DED0 File Offset: 0x0001CED0
		public static TstInfo GetInstance(object o)
		{
			if (o == null || o is TstInfo)
			{
				return (TstInfo)o;
			}
			if (o is Asn1Sequence)
			{
				return new TstInfo((Asn1Sequence)o);
			}
			if (o is Asn1OctetString)
			{
				try
				{
					byte[] octets = ((Asn1OctetString)o).GetOctets();
					return TstInfo.GetInstance(Asn1Object.FromByteArray(octets));
				}
				catch (IOException)
				{
					throw new ArgumentException("Bad object format in 'TstInfo' factory.");
				}
			}
			throw new ArgumentException("Unknown object in 'TstInfo' factory: " + Platform.GetTypeName(o));
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x0001DF64 File Offset: 0x0001CF64
		private TstInfo(Asn1Sequence seq)
		{
			IEnumerator enumerator = seq.GetEnumerator();
			enumerator.MoveNext();
			this.version = DerInteger.GetInstance(enumerator.Current);
			enumerator.MoveNext();
			this.tsaPolicyId = DerObjectIdentifier.GetInstance(enumerator.Current);
			enumerator.MoveNext();
			this.messageImprint = MessageImprint.GetInstance(enumerator.Current);
			enumerator.MoveNext();
			this.serialNumber = DerInteger.GetInstance(enumerator.Current);
			enumerator.MoveNext();
			this.genTime = DerGeneralizedTime.GetInstance(enumerator.Current);
			this.ordering = DerBoolean.False;
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				Asn1Object asn1Object = (Asn1Object)obj;
				if (asn1Object is Asn1TaggedObject)
				{
					DerTaggedObject derTaggedObject = (DerTaggedObject)asn1Object;
					switch (derTaggedObject.TagNo)
					{
					case 0:
						this.tsa = GeneralName.GetInstance(derTaggedObject, true);
						break;
					case 1:
						this.extensions = X509Extensions.GetInstance(derTaggedObject, false);
						break;
					default:
						throw new ArgumentException("Unknown tag value " + derTaggedObject.TagNo);
					}
				}
				if (asn1Object is DerSequence)
				{
					this.accuracy = Accuracy.GetInstance(asn1Object);
				}
				if (asn1Object is DerBoolean)
				{
					this.ordering = DerBoolean.GetInstance(asn1Object);
				}
				if (asn1Object is DerInteger)
				{
					this.nonce = DerInteger.GetInstance(asn1Object);
				}
			}
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x0001E0B8 File Offset: 0x0001D0B8
		public TstInfo(DerObjectIdentifier tsaPolicyId, MessageImprint messageImprint, DerInteger serialNumber, DerGeneralizedTime genTime, Accuracy accuracy, DerBoolean ordering, DerInteger nonce, GeneralName tsa, X509Extensions extensions)
		{
			this.version = new DerInteger(1);
			this.tsaPolicyId = tsaPolicyId;
			this.messageImprint = messageImprint;
			this.serialNumber = serialNumber;
			this.genTime = genTime;
			this.accuracy = accuracy;
			this.ordering = ordering;
			this.nonce = nonce;
			this.tsa = tsa;
			this.extensions = extensions;
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000776 RID: 1910 RVA: 0x0001E11C File Offset: 0x0001D11C
		public DerInteger Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000777 RID: 1911 RVA: 0x0001E130 File Offset: 0x0001D130
		public MessageImprint MessageImprint
		{
			get
			{
				return this.messageImprint;
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000778 RID: 1912 RVA: 0x0001E144 File Offset: 0x0001D144
		public DerObjectIdentifier Policy
		{
			get
			{
				return this.tsaPolicyId;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000779 RID: 1913 RVA: 0x0001E158 File Offset: 0x0001D158
		public DerInteger SerialNumber
		{
			get
			{
				return this.serialNumber;
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x0600077A RID: 1914 RVA: 0x0001E16C File Offset: 0x0001D16C
		public Accuracy Accuracy
		{
			get
			{
				return this.accuracy;
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x0600077B RID: 1915 RVA: 0x0001E180 File Offset: 0x0001D180
		public DerGeneralizedTime GenTime
		{
			get
			{
				return this.genTime;
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600077C RID: 1916 RVA: 0x0001E194 File Offset: 0x0001D194
		public DerBoolean Ordering
		{
			get
			{
				return this.ordering;
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600077D RID: 1917 RVA: 0x0001E1A8 File Offset: 0x0001D1A8
		public DerInteger Nonce
		{
			get
			{
				return this.nonce;
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600077E RID: 1918 RVA: 0x0001E1BC File Offset: 0x0001D1BC
		public GeneralName Tsa
		{
			get
			{
				return this.tsa;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x0600077F RID: 1919 RVA: 0x0001E1D0 File Offset: 0x0001D1D0
		public X509Extensions Extensions
		{
			get
			{
				return this.extensions;
			}
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x0001E1E4 File Offset: 0x0001D1E4
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.version, this.tsaPolicyId, this.messageImprint, this.serialNumber, this.genTime });
			if (this.accuracy != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.accuracy });
			}
			if (this.ordering != null && this.ordering.IsTrue)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.ordering });
			}
			if (this.nonce != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.nonce });
			}
			if (this.tsa != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 0, this.tsa)
				});
			}
			if (this.extensions != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 1, this.extensions)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000557 RID: 1367
		private readonly DerInteger version;

		// Token: 0x04000558 RID: 1368
		private readonly DerObjectIdentifier tsaPolicyId;

		// Token: 0x04000559 RID: 1369
		private readonly MessageImprint messageImprint;

		// Token: 0x0400055A RID: 1370
		private readonly DerInteger serialNumber;

		// Token: 0x0400055B RID: 1371
		private readonly DerGeneralizedTime genTime;

		// Token: 0x0400055C RID: 1372
		private readonly Accuracy accuracy;

		// Token: 0x0400055D RID: 1373
		private readonly DerBoolean ordering;

		// Token: 0x0400055E RID: 1374
		private readonly DerInteger nonce;

		// Token: 0x0400055F RID: 1375
		private readonly GeneralName tsa;

		// Token: 0x04000560 RID: 1376
		private readonly X509Extensions extensions;
	}
}
