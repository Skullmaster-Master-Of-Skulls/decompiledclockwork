using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.Utilities.Date;
using Org.BouncyCastle.X509.Extension;

namespace Org.BouncyCastle.X509.Store
{
	// Token: 0x02000290 RID: 656
	public class X509CertStoreSelector : IX509Selector, ICloneable
	{
		// Token: 0x06000FF3 RID: 4083 RVA: 0x0004073C File Offset: 0x0003F73C
		public X509CertStoreSelector()
		{
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x00040758 File Offset: 0x0003F758
		public X509CertStoreSelector(X509CertStoreSelector o)
		{
			this.authorityKeyIdentifier = o.AuthorityKeyIdentifier;
			this.basicConstraints = o.BasicConstraints;
			this.certificate = o.Certificate;
			this.certificateValid = o.CertificateValid;
			this.extendedKeyUsage = o.ExtendedKeyUsage;
			this.issuer = o.Issuer;
			this.keyUsage = o.KeyUsage;
			this.policy = o.Policy;
			this.privateKeyValid = o.PrivateKeyValid;
			this.serialNumber = o.SerialNumber;
			this.subject = o.Subject;
			this.subjectKeyIdentifier = o.SubjectKeyIdentifier;
			this.subjectPublicKey = o.SubjectPublicKey;
			this.subjectPublicKeyAlgID = o.SubjectPublicKeyAlgID;
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x0004081C File Offset: 0x0003F81C
		public virtual object Clone()
		{
			return new X509CertStoreSelector(this);
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000FF6 RID: 4086 RVA: 0x00040830 File Offset: 0x0003F830
		// (set) Token: 0x06000FF7 RID: 4087 RVA: 0x00040848 File Offset: 0x0003F848
		public byte[] AuthorityKeyIdentifier
		{
			get
			{
				return Arrays.Clone(this.authorityKeyIdentifier);
			}
			set
			{
				this.authorityKeyIdentifier = Arrays.Clone(value);
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000FF8 RID: 4088 RVA: 0x00040864 File Offset: 0x0003F864
		// (set) Token: 0x06000FF9 RID: 4089 RVA: 0x00040878 File Offset: 0x0003F878
		public int BasicConstraints
		{
			get
			{
				return this.basicConstraints;
			}
			set
			{
				if (value < -2)
				{
					throw new ArgumentException("value can't be less than -2", "value");
				}
				this.basicConstraints = value;
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000FFA RID: 4090 RVA: 0x000408A4 File Offset: 0x0003F8A4
		// (set) Token: 0x06000FFB RID: 4091 RVA: 0x000408B8 File Offset: 0x0003F8B8
		public X509Certificate Certificate
		{
			get
			{
				return this.certificate;
			}
			set
			{
				this.certificate = value;
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000FFC RID: 4092 RVA: 0x000408CC File Offset: 0x0003F8CC
		// (set) Token: 0x06000FFD RID: 4093 RVA: 0x000408E0 File Offset: 0x0003F8E0
		public DateTimeObject CertificateValid
		{
			get
			{
				return this.certificateValid;
			}
			set
			{
				this.certificateValid = value;
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000FFE RID: 4094 RVA: 0x000408F4 File Offset: 0x0003F8F4
		// (set) Token: 0x06000FFF RID: 4095 RVA: 0x0004090C File Offset: 0x0003F90C
		public ISet ExtendedKeyUsage
		{
			get
			{
				return X509CertStoreSelector.CopySet(this.extendedKeyUsage);
			}
			set
			{
				this.extendedKeyUsage = X509CertStoreSelector.CopySet(value);
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06001000 RID: 4096 RVA: 0x00040928 File Offset: 0x0003F928
		// (set) Token: 0x06001001 RID: 4097 RVA: 0x0004093C File Offset: 0x0003F93C
		public X509Name Issuer
		{
			get
			{
				return this.issuer;
			}
			set
			{
				this.issuer = value;
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06001002 RID: 4098 RVA: 0x00040950 File Offset: 0x0003F950
		[Obsolete("Avoid working with X509Name objects in string form")]
		public string IssuerAsString
		{
			get
			{
				if (this.issuer == null)
				{
					return null;
				}
				return this.issuer.ToString();
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06001003 RID: 4099 RVA: 0x00040974 File Offset: 0x0003F974
		// (set) Token: 0x06001004 RID: 4100 RVA: 0x0004098C File Offset: 0x0003F98C
		public bool[] KeyUsage
		{
			get
			{
				return X509CertStoreSelector.CopyBoolArray(this.keyUsage);
			}
			set
			{
				this.keyUsage = X509CertStoreSelector.CopyBoolArray(value);
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06001005 RID: 4101 RVA: 0x000409A8 File Offset: 0x0003F9A8
		// (set) Token: 0x06001006 RID: 4102 RVA: 0x000409C0 File Offset: 0x0003F9C0
		public ISet Policy
		{
			get
			{
				return X509CertStoreSelector.CopySet(this.policy);
			}
			set
			{
				this.policy = X509CertStoreSelector.CopySet(value);
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06001007 RID: 4103 RVA: 0x000409DC File Offset: 0x0003F9DC
		// (set) Token: 0x06001008 RID: 4104 RVA: 0x000409F0 File Offset: 0x0003F9F0
		public DateTimeObject PrivateKeyValid
		{
			get
			{
				return this.privateKeyValid;
			}
			set
			{
				this.privateKeyValid = value;
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06001009 RID: 4105 RVA: 0x00040A04 File Offset: 0x0003FA04
		// (set) Token: 0x0600100A RID: 4106 RVA: 0x00040A18 File Offset: 0x0003FA18
		public BigInteger SerialNumber
		{
			get
			{
				return this.serialNumber;
			}
			set
			{
				this.serialNumber = value;
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x0600100B RID: 4107 RVA: 0x00040A2C File Offset: 0x0003FA2C
		// (set) Token: 0x0600100C RID: 4108 RVA: 0x00040A40 File Offset: 0x0003FA40
		public X509Name Subject
		{
			get
			{
				return this.subject;
			}
			set
			{
				this.subject = value;
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x0600100D RID: 4109 RVA: 0x00040A54 File Offset: 0x0003FA54
		public string SubjectAsString
		{
			get
			{
				if (this.subject == null)
				{
					return null;
				}
				return this.subject.ToString();
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x0600100E RID: 4110 RVA: 0x00040A78 File Offset: 0x0003FA78
		// (set) Token: 0x0600100F RID: 4111 RVA: 0x00040A90 File Offset: 0x0003FA90
		public byte[] SubjectKeyIdentifier
		{
			get
			{
				return Arrays.Clone(this.subjectKeyIdentifier);
			}
			set
			{
				this.subjectKeyIdentifier = Arrays.Clone(value);
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06001010 RID: 4112 RVA: 0x00040AAC File Offset: 0x0003FAAC
		// (set) Token: 0x06001011 RID: 4113 RVA: 0x00040AC0 File Offset: 0x0003FAC0
		public SubjectPublicKeyInfo SubjectPublicKey
		{
			get
			{
				return this.subjectPublicKey;
			}
			set
			{
				this.subjectPublicKey = value;
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06001012 RID: 4114 RVA: 0x00040AD4 File Offset: 0x0003FAD4
		// (set) Token: 0x06001013 RID: 4115 RVA: 0x00040AE8 File Offset: 0x0003FAE8
		public DerObjectIdentifier SubjectPublicKeyAlgID
		{
			get
			{
				return this.subjectPublicKeyAlgID;
			}
			set
			{
				this.subjectPublicKeyAlgID = value;
			}
		}

		// Token: 0x06001014 RID: 4116 RVA: 0x00040AFC File Offset: 0x0003FAFC
		public virtual bool Match(object obj)
		{
			X509Certificate x509Certificate = obj as X509Certificate;
			if (x509Certificate == null)
			{
				return false;
			}
			if (!X509CertStoreSelector.MatchExtension(this.authorityKeyIdentifier, x509Certificate, X509Extensions.AuthorityKeyIdentifier))
			{
				return false;
			}
			if (this.basicConstraints != -1)
			{
				int num = x509Certificate.GetBasicConstraints();
				if (this.basicConstraints == -2)
				{
					if (num != -1)
					{
						return false;
					}
				}
				else if (num < this.basicConstraints)
				{
					return false;
				}
			}
			if (this.certificate != null && !this.certificate.Equals(x509Certificate))
			{
				return false;
			}
			if (this.certificateValid != null && !x509Certificate.IsValid(this.certificateValid.Value))
			{
				return false;
			}
			if (this.extendedKeyUsage != null)
			{
				IList list = x509Certificate.GetExtendedKeyUsage();
				if (list != null)
				{
					foreach (object obj2 in this.extendedKeyUsage)
					{
						DerObjectIdentifier derObjectIdentifier = (DerObjectIdentifier)obj2;
						if (!list.Contains(derObjectIdentifier.Id))
						{
							return false;
						}
					}
				}
			}
			if (this.issuer != null && !this.issuer.Equivalent(x509Certificate.IssuerDN, true))
			{
				return false;
			}
			if (this.keyUsage != null)
			{
				bool[] array = x509Certificate.GetKeyUsage();
				if (array != null)
				{
					for (int i = 0; i < 9; i++)
					{
						if (this.keyUsage[i] && !array[i])
						{
							return false;
						}
					}
				}
			}
			if (this.policy != null)
			{
				Asn1OctetString extensionValue = x509Certificate.GetExtensionValue(X509Extensions.CertificatePolicies);
				if (extensionValue == null)
				{
					return false;
				}
				Asn1Sequence instance = Asn1Sequence.GetInstance(X509ExtensionUtilities.FromExtensionValue(extensionValue));
				if (this.policy.Count < 1 && instance.Count < 1)
				{
					return false;
				}
				bool flag = false;
				foreach (object obj3 in instance)
				{
					PolicyInformation policyInformation = (PolicyInformation)obj3;
					if (this.policy.Contains(policyInformation.PolicyIdentifier))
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
			if (this.privateKeyValid != null)
			{
				Asn1OctetString extensionValue2 = x509Certificate.GetExtensionValue(X509Extensions.PrivateKeyUsagePeriod);
				if (extensionValue2 == null)
				{
					return false;
				}
				PrivateKeyUsagePeriod instance2 = PrivateKeyUsagePeriod.GetInstance(X509ExtensionUtilities.FromExtensionValue(extensionValue2));
				DateTime value = this.privateKeyValid.Value;
				DateTime dateTime = instance2.NotAfter.ToDateTime();
				DateTime dateTime2 = instance2.NotBefore.ToDateTime();
				if (value.CompareTo(dateTime) > 0 || value.CompareTo(dateTime2) < 0)
				{
					return false;
				}
			}
			return (this.serialNumber == null || this.serialNumber.Equals(x509Certificate.SerialNumber)) && (this.subject == null || this.subject.Equivalent(x509Certificate.SubjectDN, true)) && X509CertStoreSelector.MatchExtension(this.subjectKeyIdentifier, x509Certificate, X509Extensions.SubjectKeyIdentifier) && (this.subjectPublicKey == null || this.subjectPublicKey.Equals(X509CertStoreSelector.GetSubjectPublicKey(x509Certificate))) && (this.subjectPublicKeyAlgID == null || this.subjectPublicKeyAlgID.Equals(X509CertStoreSelector.GetSubjectPublicKey(x509Certificate).AlgorithmID));
		}

		// Token: 0x06001015 RID: 4117 RVA: 0x00040E24 File Offset: 0x0003FE24
		internal static bool IssuersMatch(X509Name a, X509Name b)
		{
			if (a != null)
			{
				return a.Equivalent(b, true);
			}
			return b == null;
		}

		// Token: 0x06001016 RID: 4118 RVA: 0x00040E44 File Offset: 0x0003FE44
		private static bool[] CopyBoolArray(bool[] b)
		{
			if (b != null)
			{
				return (bool[])b.Clone();
			}
			return null;
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x00040E64 File Offset: 0x0003FE64
		private static ISet CopySet(ISet s)
		{
			if (s != null)
			{
				return new HashSet(s);
			}
			return null;
		}

		// Token: 0x06001018 RID: 4120 RVA: 0x00040E7C File Offset: 0x0003FE7C
		private static SubjectPublicKeyInfo GetSubjectPublicKey(X509Certificate c)
		{
			return SubjectPublicKeyInfoFactory.CreateSubjectPublicKeyInfo(c.GetPublicKey());
		}

		// Token: 0x06001019 RID: 4121 RVA: 0x00040E94 File Offset: 0x0003FE94
		private static bool MatchExtension(byte[] b, X509Certificate c, DerObjectIdentifier oid)
		{
			if (b == null)
			{
				return true;
			}
			Asn1OctetString extensionValue = c.GetExtensionValue(oid);
			return extensionValue != null && Arrays.AreEqual(b, extensionValue.GetOctets());
		}

		// Token: 0x040009DF RID: 2527
		private byte[] authorityKeyIdentifier;

		// Token: 0x040009E0 RID: 2528
		private int basicConstraints = -1;

		// Token: 0x040009E1 RID: 2529
		private X509Certificate certificate;

		// Token: 0x040009E2 RID: 2530
		private DateTimeObject certificateValid;

		// Token: 0x040009E3 RID: 2531
		private ISet extendedKeyUsage;

		// Token: 0x040009E4 RID: 2532
		private X509Name issuer;

		// Token: 0x040009E5 RID: 2533
		private bool[] keyUsage;

		// Token: 0x040009E6 RID: 2534
		private ISet policy;

		// Token: 0x040009E7 RID: 2535
		private DateTimeObject privateKeyValid;

		// Token: 0x040009E8 RID: 2536
		private BigInteger serialNumber;

		// Token: 0x040009E9 RID: 2537
		private X509Name subject;

		// Token: 0x040009EA RID: 2538
		private byte[] subjectKeyIdentifier;

		// Token: 0x040009EB RID: 2539
		private SubjectPublicKeyInfo subjectPublicKey;

		// Token: 0x040009EC RID: 2540
		private DerObjectIdentifier subjectPublicKeyAlgID;
	}
}
