using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.X509.Store;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000293 RID: 659
	public class OriginatorInformation
	{
		// Token: 0x06001021 RID: 4129 RVA: 0x00041028 File Offset: 0x00040028
		internal OriginatorInformation(OriginatorInfo originatorInfo)
		{
			this.originatorInfo = originatorInfo;
		}

		// Token: 0x06001022 RID: 4130 RVA: 0x00041044 File Offset: 0x00040044
		public virtual IX509Store GetCertificates()
		{
			Asn1Set certificates = this.originatorInfo.Certificates;
			if (certificates != null)
			{
				IList list = Platform.CreateArrayList(certificates.Count);
				foreach (object obj in certificates)
				{
					Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
					Asn1Object asn1Object = asn1Encodable.ToAsn1Object();
					if (asn1Object is Asn1Sequence)
					{
						list.Add(new X509Certificate(X509CertificateStructure.GetInstance(asn1Object)));
					}
				}
				return X509StoreFactory.Create("Certificate/Collection", new X509CollectionStoreParameters(list));
			}
			return X509StoreFactory.Create("Certificate/Collection", new X509CollectionStoreParameters(Platform.CreateArrayList()));
		}

		// Token: 0x06001023 RID: 4131 RVA: 0x00041108 File Offset: 0x00040108
		public virtual IX509Store GetCrls()
		{
			Asn1Set certificates = this.originatorInfo.Certificates;
			if (certificates != null)
			{
				IList list = Platform.CreateArrayList(certificates.Count);
				foreach (object obj in certificates)
				{
					Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
					Asn1Object asn1Object = asn1Encodable.ToAsn1Object();
					if (asn1Object is Asn1Sequence)
					{
						list.Add(new X509Crl(CertificateList.GetInstance(asn1Object)));
					}
				}
				return X509StoreFactory.Create("CRL/Collection", new X509CollectionStoreParameters(list));
			}
			return X509StoreFactory.Create("CRL/Collection", new X509CollectionStoreParameters(Platform.CreateArrayList()));
		}

		// Token: 0x06001024 RID: 4132 RVA: 0x000411CC File Offset: 0x000401CC
		public virtual OriginatorInfo ToAsn1Structure()
		{
			return this.originatorInfo;
		}

		// Token: 0x040009EF RID: 2543
		private readonly OriginatorInfo originatorInfo;
	}
}
