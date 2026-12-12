using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Date;
using Org.BouncyCastle.X509.Extension;

namespace Org.BouncyCastle.X509.Store
{
	// Token: 0x0200065D RID: 1629
	public class X509CrlStoreSelector : IX509Selector, ICloneable
	{
		// Token: 0x06003364 RID: 13156 RVA: 0x00118B7C File Offset: 0x00117B7C
		public X509CrlStoreSelector()
		{
		}

		// Token: 0x06003365 RID: 13157 RVA: 0x00118B90 File Offset: 0x00117B90
		public X509CrlStoreSelector(X509CrlStoreSelector o)
		{
			this.certificateChecking = o.CertificateChecking;
			this.dateAndTime = o.DateAndTime;
			this.issuers = o.Issuers;
			this.maxCrlNumber = o.MaxCrlNumber;
			this.minCrlNumber = o.MinCrlNumber;
			this.deltaCrlIndicatorEnabled = o.DeltaCrlIndicatorEnabled;
			this.completeCrlEnabled = o.CompleteCrlEnabled;
			this.maxBaseCrlNumber = o.MaxBaseCrlNumber;
			this.attrCertChecking = o.AttrCertChecking;
			this.issuingDistributionPointEnabled = o.IssuingDistributionPointEnabled;
			this.issuingDistributionPoint = o.IssuingDistributionPoint;
		}

		// Token: 0x06003366 RID: 13158 RVA: 0x00118C28 File Offset: 0x00117C28
		public virtual object Clone()
		{
			return new X509CrlStoreSelector(this);
		}

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x06003367 RID: 13159 RVA: 0x00118C3C File Offset: 0x00117C3C
		// (set) Token: 0x06003368 RID: 13160 RVA: 0x00118C50 File Offset: 0x00117C50
		public X509Certificate CertificateChecking
		{
			get
			{
				return this.certificateChecking;
			}
			set
			{
				this.certificateChecking = value;
			}
		}

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x06003369 RID: 13161 RVA: 0x00118C64 File Offset: 0x00117C64
		// (set) Token: 0x0600336A RID: 13162 RVA: 0x00118C78 File Offset: 0x00117C78
		public DateTimeObject DateAndTime
		{
			get
			{
				return this.dateAndTime;
			}
			set
			{
				this.dateAndTime = value;
			}
		}

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x0600336B RID: 13163 RVA: 0x00118C8C File Offset: 0x00117C8C
		// (set) Token: 0x0600336C RID: 13164 RVA: 0x00118CA4 File Offset: 0x00117CA4
		public ICollection Issuers
		{
			get
			{
				return Platform.CreateArrayList(this.issuers);
			}
			set
			{
				this.issuers = Platform.CreateArrayList(value);
			}
		}

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x0600336D RID: 13165 RVA: 0x00118CC0 File Offset: 0x00117CC0
		// (set) Token: 0x0600336E RID: 13166 RVA: 0x00118CD4 File Offset: 0x00117CD4
		public BigInteger MaxCrlNumber
		{
			get
			{
				return this.maxCrlNumber;
			}
			set
			{
				this.maxCrlNumber = value;
			}
		}

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x0600336F RID: 13167 RVA: 0x00118CE8 File Offset: 0x00117CE8
		// (set) Token: 0x06003370 RID: 13168 RVA: 0x00118CFC File Offset: 0x00117CFC
		public BigInteger MinCrlNumber
		{
			get
			{
				return this.minCrlNumber;
			}
			set
			{
				this.minCrlNumber = value;
			}
		}

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x06003371 RID: 13169 RVA: 0x00118D10 File Offset: 0x00117D10
		// (set) Token: 0x06003372 RID: 13170 RVA: 0x00118D24 File Offset: 0x00117D24
		public IX509AttributeCertificate AttrCertChecking
		{
			get
			{
				return this.attrCertChecking;
			}
			set
			{
				this.attrCertChecking = value;
			}
		}

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06003373 RID: 13171 RVA: 0x00118D38 File Offset: 0x00117D38
		// (set) Token: 0x06003374 RID: 13172 RVA: 0x00118D4C File Offset: 0x00117D4C
		public bool CompleteCrlEnabled
		{
			get
			{
				return this.completeCrlEnabled;
			}
			set
			{
				this.completeCrlEnabled = value;
			}
		}

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x06003375 RID: 13173 RVA: 0x00118D60 File Offset: 0x00117D60
		// (set) Token: 0x06003376 RID: 13174 RVA: 0x00118D74 File Offset: 0x00117D74
		public bool DeltaCrlIndicatorEnabled
		{
			get
			{
				return this.deltaCrlIndicatorEnabled;
			}
			set
			{
				this.deltaCrlIndicatorEnabled = value;
			}
		}

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06003377 RID: 13175 RVA: 0x00118D88 File Offset: 0x00117D88
		// (set) Token: 0x06003378 RID: 13176 RVA: 0x00118DA0 File Offset: 0x00117DA0
		public byte[] IssuingDistributionPoint
		{
			get
			{
				return Arrays.Clone(this.issuingDistributionPoint);
			}
			set
			{
				this.issuingDistributionPoint = Arrays.Clone(value);
			}
		}

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x06003379 RID: 13177 RVA: 0x00118DBC File Offset: 0x00117DBC
		// (set) Token: 0x0600337A RID: 13178 RVA: 0x00118DD0 File Offset: 0x00117DD0
		public bool IssuingDistributionPointEnabled
		{
			get
			{
				return this.issuingDistributionPointEnabled;
			}
			set
			{
				this.issuingDistributionPointEnabled = value;
			}
		}

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x0600337B RID: 13179 RVA: 0x00118DE4 File Offset: 0x00117DE4
		// (set) Token: 0x0600337C RID: 13180 RVA: 0x00118DF8 File Offset: 0x00117DF8
		public BigInteger MaxBaseCrlNumber
		{
			get
			{
				return this.maxBaseCrlNumber;
			}
			set
			{
				this.maxBaseCrlNumber = value;
			}
		}

		// Token: 0x0600337D RID: 13181 RVA: 0x00118E0C File Offset: 0x00117E0C
		public virtual bool Match(object obj)
		{
			X509Crl x509Crl = obj as X509Crl;
			if (x509Crl == null)
			{
				return false;
			}
			if (this.dateAndTime != null)
			{
				DateTime value = this.dateAndTime.Value;
				DateTime thisUpdate = x509Crl.ThisUpdate;
				DateTimeObject nextUpdate = x509Crl.NextUpdate;
				if (value.CompareTo(thisUpdate) < 0 || nextUpdate == null || value.CompareTo(nextUpdate.Value) >= 0)
				{
					return false;
				}
			}
			if (this.issuers != null)
			{
				X509Name issuerDN = x509Crl.IssuerDN;
				bool flag = false;
				foreach (object obj2 in this.issuers)
				{
					X509Name x509Name = (X509Name)obj2;
					if (x509Name.Equivalent(issuerDN, true))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
			}
			if (this.maxCrlNumber != null || this.minCrlNumber != null)
			{
				Asn1OctetString extensionValue = x509Crl.GetExtensionValue(X509Extensions.CrlNumber);
				if (extensionValue == null)
				{
					return false;
				}
				BigInteger positiveValue = DerInteger.GetInstance(X509ExtensionUtilities.FromExtensionValue(extensionValue)).PositiveValue;
				if (this.maxCrlNumber != null && positiveValue.CompareTo(this.maxCrlNumber) > 0)
				{
					return false;
				}
				if (this.minCrlNumber != null && positiveValue.CompareTo(this.minCrlNumber) < 0)
				{
					return false;
				}
			}
			DerInteger derInteger = null;
			try
			{
				Asn1OctetString extensionValue2 = x509Crl.GetExtensionValue(X509Extensions.DeltaCrlIndicator);
				if (extensionValue2 != null)
				{
					derInteger = DerInteger.GetInstance(X509ExtensionUtilities.FromExtensionValue(extensionValue2));
				}
			}
			catch (Exception)
			{
				return false;
			}
			if (derInteger == null)
			{
				if (this.DeltaCrlIndicatorEnabled)
				{
					return false;
				}
			}
			else
			{
				if (this.CompleteCrlEnabled)
				{
					return false;
				}
				if (this.maxBaseCrlNumber != null && derInteger.PositiveValue.CompareTo(this.maxBaseCrlNumber) > 0)
				{
					return false;
				}
			}
			if (this.issuingDistributionPointEnabled)
			{
				Asn1OctetString extensionValue3 = x509Crl.GetExtensionValue(X509Extensions.IssuingDistributionPoint);
				if (this.issuingDistributionPoint == null)
				{
					if (extensionValue3 != null)
					{
						return false;
					}
				}
				else if (!Arrays.AreEqual(extensionValue3.GetOctets(), this.issuingDistributionPoint))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x040019DB RID: 6619
		private X509Certificate certificateChecking;

		// Token: 0x040019DC RID: 6620
		private DateTimeObject dateAndTime;

		// Token: 0x040019DD RID: 6621
		private ICollection issuers;

		// Token: 0x040019DE RID: 6622
		private BigInteger maxCrlNumber;

		// Token: 0x040019DF RID: 6623
		private BigInteger minCrlNumber;

		// Token: 0x040019E0 RID: 6624
		private IX509AttributeCertificate attrCertChecking;

		// Token: 0x040019E1 RID: 6625
		private bool completeCrlEnabled;

		// Token: 0x040019E2 RID: 6626
		private bool deltaCrlIndicatorEnabled;

		// Token: 0x040019E3 RID: 6627
		private byte[] issuingDistributionPoint;

		// Token: 0x040019E4 RID: 6628
		private bool issuingDistributionPointEnabled;

		// Token: 0x040019E5 RID: 6629
		private BigInteger maxBaseCrlNumber;
	}
}
