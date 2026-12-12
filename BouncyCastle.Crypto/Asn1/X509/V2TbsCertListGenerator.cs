using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000183 RID: 387
	public class V2TbsCertListGenerator
	{
		// Token: 0x060009C2 RID: 2498 RVA: 0x00026FFC File Offset: 0x00025FFC
		public void SetSignature(AlgorithmIdentifier signature)
		{
			this.signature = signature;
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x00027010 File Offset: 0x00026010
		public void SetIssuer(X509Name issuer)
		{
			this.issuer = issuer;
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x00027024 File Offset: 0x00026024
		public void SetThisUpdate(DerUtcTime thisUpdate)
		{
			this.thisUpdate = new Time(thisUpdate);
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x00027040 File Offset: 0x00026040
		public void SetNextUpdate(DerUtcTime nextUpdate)
		{
			this.nextUpdate = ((nextUpdate != null) ? new Time(nextUpdate) : null);
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x00027060 File Offset: 0x00026060
		public void SetThisUpdate(Time thisUpdate)
		{
			this.thisUpdate = thisUpdate;
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x00027074 File Offset: 0x00026074
		public void SetNextUpdate(Time nextUpdate)
		{
			this.nextUpdate = nextUpdate;
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x00027088 File Offset: 0x00026088
		public void AddCrlEntry(Asn1Sequence crlEntry)
		{
			if (this.crlEntries == null)
			{
				this.crlEntries = Platform.CreateArrayList();
			}
			this.crlEntries.Add(crlEntry);
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x000270B8 File Offset: 0x000260B8
		public void AddCrlEntry(DerInteger userCertificate, DerUtcTime revocationDate, int reason)
		{
			this.AddCrlEntry(userCertificate, new Time(revocationDate), reason);
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x000270D4 File Offset: 0x000260D4
		public void AddCrlEntry(DerInteger userCertificate, Time revocationDate, int reason)
		{
			this.AddCrlEntry(userCertificate, revocationDate, reason, null);
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x000270EC File Offset: 0x000260EC
		public void AddCrlEntry(DerInteger userCertificate, Time revocationDate, int reason, DerGeneralizedTime invalidityDate)
		{
			IList list = Platform.CreateArrayList();
			IList list2 = Platform.CreateArrayList();
			if (reason != 0)
			{
				CrlReason crlReason = new CrlReason(reason);
				try
				{
					list.Add(X509Extensions.ReasonCode);
					list2.Add(new X509Extension(false, new DerOctetString(crlReason.GetEncoded())));
				}
				catch (IOException ex)
				{
					throw new ArgumentException("error encoding reason: " + ex);
				}
			}
			if (invalidityDate != null)
			{
				try
				{
					list.Add(X509Extensions.InvalidityDate);
					list2.Add(new X509Extension(false, new DerOctetString(invalidityDate.GetEncoded())));
				}
				catch (IOException ex2)
				{
					throw new ArgumentException("error encoding invalidityDate: " + ex2);
				}
			}
			if (list.Count != 0)
			{
				this.AddCrlEntry(userCertificate, revocationDate, new X509Extensions(list, list2));
				return;
			}
			this.AddCrlEntry(userCertificate, revocationDate, null);
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x000271DC File Offset: 0x000261DC
		public void AddCrlEntry(DerInteger userCertificate, Time revocationDate, X509Extensions extensions)
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { userCertificate, revocationDate });
			if (extensions != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { extensions });
			}
			this.AddCrlEntry(new DerSequence(asn1EncodableVector));
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x00027220 File Offset: 0x00026220
		public void SetExtensions(X509Extensions extensions)
		{
			this.extensions = extensions;
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x00027234 File Offset: 0x00026234
		public TbsCertificateList GenerateTbsCertList()
		{
			if (this.signature == null || this.issuer == null || this.thisUpdate == null)
			{
				throw new InvalidOperationException("Not all mandatory fields set in V2 TbsCertList generator.");
			}
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.version, this.signature, this.issuer, this.thisUpdate });
			if (this.nextUpdate != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.nextUpdate });
			}
			if (this.crlEntries != null)
			{
				Asn1Sequence[] array = new Asn1Sequence[this.crlEntries.Count];
				for (int i = 0; i < this.crlEntries.Count; i++)
				{
					array[i] = (Asn1Sequence)this.crlEntries[i];
				}
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerSequence(array)
				});
			}
			if (this.extensions != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(0, this.extensions)
				});
			}
			return new TbsCertificateList(new DerSequence(asn1EncodableVector));
		}

		// Token: 0x0400066D RID: 1645
		private DerInteger version = new DerInteger(1);

		// Token: 0x0400066E RID: 1646
		private AlgorithmIdentifier signature;

		// Token: 0x0400066F RID: 1647
		private X509Name issuer;

		// Token: 0x04000670 RID: 1648
		private Time thisUpdate;

		// Token: 0x04000671 RID: 1649
		private Time nextUpdate;

		// Token: 0x04000672 RID: 1650
		private X509Extensions extensions;

		// Token: 0x04000673 RID: 1651
		private IList crlEntries;
	}
}
