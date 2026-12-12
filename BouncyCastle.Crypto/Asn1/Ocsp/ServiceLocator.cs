using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Ocsp
{
	// Token: 0x020000D6 RID: 214
	public class ServiceLocator : Asn1Encodable
	{
		// Token: 0x0600058A RID: 1418 RVA: 0x0001658C File Offset: 0x0001558C
		public static ServiceLocator GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return ServiceLocator.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x000165A8 File Offset: 0x000155A8
		public static ServiceLocator GetInstance(object obj)
		{
			if (obj == null || obj is ServiceLocator)
			{
				return (ServiceLocator)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new ServiceLocator((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x000165F8 File Offset: 0x000155F8
		public ServiceLocator(X509Name issuer)
			: this(issuer, null)
		{
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x00016610 File Offset: 0x00015610
		public ServiceLocator(X509Name issuer, Asn1Object locator)
		{
			if (issuer == null)
			{
				throw new ArgumentNullException("issuer");
			}
			this.issuer = issuer;
			this.locator = locator;
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x00016640 File Offset: 0x00015640
		private ServiceLocator(Asn1Sequence seq)
		{
			this.issuer = X509Name.GetInstance(seq[0]);
			if (seq.Count > 1)
			{
				this.locator = seq[1].ToAsn1Object();
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x00016680 File Offset: 0x00015680
		public X509Name Issuer
		{
			get
			{
				return this.issuer;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x00016694 File Offset: 0x00015694
		public Asn1Object Locator
		{
			get
			{
				return this.locator;
			}
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x000166A8 File Offset: 0x000156A8
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.issuer });
			if (this.locator != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.locator });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400038B RID: 907
		private readonly X509Name issuer;

		// Token: 0x0400038C RID: 908
		private readonly Asn1Object locator;
	}
}
