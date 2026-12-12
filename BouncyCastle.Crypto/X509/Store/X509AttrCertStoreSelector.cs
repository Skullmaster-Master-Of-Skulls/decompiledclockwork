using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.Utilities.Date;
using Org.BouncyCastle.X509.Extension;

namespace Org.BouncyCastle.X509.Store
{
	// Token: 0x02000659 RID: 1625
	public class X509AttrCertStoreSelector : IX509Selector, ICloneable
	{
		// Token: 0x0600333B RID: 13115 RVA: 0x00118398 File Offset: 0x00117398
		public X509AttrCertStoreSelector()
		{
		}

		// Token: 0x0600333C RID: 13116 RVA: 0x001183C4 File Offset: 0x001173C4
		private X509AttrCertStoreSelector(X509AttrCertStoreSelector o)
		{
			this.attributeCert = o.attributeCert;
			this.attributeCertificateValid = o.attributeCertificateValid;
			this.holder = o.holder;
			this.issuer = o.issuer;
			this.serialNumber = o.serialNumber;
			this.targetGroups = new HashSet(o.targetGroups);
			this.targetNames = new HashSet(o.targetNames);
		}

		// Token: 0x0600333D RID: 13117 RVA: 0x0011844C File Offset: 0x0011744C
		public bool Match(object obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			IX509AttributeCertificate ix509AttributeCertificate = obj as IX509AttributeCertificate;
			if (ix509AttributeCertificate == null)
			{
				return false;
			}
			if (this.attributeCert != null && !this.attributeCert.Equals(ix509AttributeCertificate))
			{
				return false;
			}
			if (this.serialNumber != null && !ix509AttributeCertificate.SerialNumber.Equals(this.serialNumber))
			{
				return false;
			}
			if (this.holder != null && !ix509AttributeCertificate.Holder.Equals(this.holder))
			{
				return false;
			}
			if (this.issuer != null && !ix509AttributeCertificate.Issuer.Equals(this.issuer))
			{
				return false;
			}
			if (this.attributeCertificateValid != null && !ix509AttributeCertificate.IsValid(this.attributeCertificateValid.Value))
			{
				return false;
			}
			if (this.targetNames.Count > 0 || this.targetGroups.Count > 0)
			{
				Asn1OctetString extensionValue = ix509AttributeCertificate.GetExtensionValue(X509Extensions.TargetInformation);
				if (extensionValue != null)
				{
					TargetInformation instance;
					try
					{
						instance = TargetInformation.GetInstance(X509ExtensionUtilities.FromExtensionValue(extensionValue));
					}
					catch (Exception)
					{
						return false;
					}
					Targets[] targetsObjects = instance.GetTargetsObjects();
					if (this.targetNames.Count > 0)
					{
						bool flag = false;
						int num = 0;
						while (num < targetsObjects.Length && !flag)
						{
							Target[] targets = targetsObjects[num].GetTargets();
							for (int i = 0; i < targets.Length; i++)
							{
								GeneralName targetName = targets[i].TargetName;
								if (targetName != null && this.targetNames.Contains(targetName))
								{
									flag = true;
									break;
								}
							}
							num++;
						}
						if (!flag)
						{
							return false;
						}
					}
					if (this.targetGroups.Count <= 0)
					{
						return true;
					}
					bool flag2 = false;
					int num2 = 0;
					while (num2 < targetsObjects.Length && !flag2)
					{
						Target[] targets2 = targetsObjects[num2].GetTargets();
						for (int j = 0; j < targets2.Length; j++)
						{
							GeneralName targetGroup = targets2[j].TargetGroup;
							if (targetGroup != null && this.targetGroups.Contains(targetGroup))
							{
								flag2 = true;
								break;
							}
						}
						num2++;
					}
					if (!flag2)
					{
						return false;
					}
					return true;
				}
			}
			return true;
		}

		// Token: 0x0600333E RID: 13118 RVA: 0x0011864C File Offset: 0x0011764C
		public object Clone()
		{
			return new X509AttrCertStoreSelector(this);
		}

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x0600333F RID: 13119 RVA: 0x00118660 File Offset: 0x00117660
		// (set) Token: 0x06003340 RID: 13120 RVA: 0x00118674 File Offset: 0x00117674
		public IX509AttributeCertificate AttributeCert
		{
			get
			{
				return this.attributeCert;
			}
			set
			{
				this.attributeCert = value;
			}
		}

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x06003341 RID: 13121 RVA: 0x00118688 File Offset: 0x00117688
		// (set) Token: 0x06003342 RID: 13122 RVA: 0x0011869C File Offset: 0x0011769C
		[Obsolete("Use AttributeCertificateValid instead")]
		public DateTimeObject AttribueCertificateValid
		{
			get
			{
				return this.attributeCertificateValid;
			}
			set
			{
				this.attributeCertificateValid = value;
			}
		}

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x06003343 RID: 13123 RVA: 0x001186B0 File Offset: 0x001176B0
		// (set) Token: 0x06003344 RID: 13124 RVA: 0x001186C4 File Offset: 0x001176C4
		public DateTimeObject AttributeCertificateValid
		{
			get
			{
				return this.attributeCertificateValid;
			}
			set
			{
				this.attributeCertificateValid = value;
			}
		}

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x06003345 RID: 13125 RVA: 0x001186D8 File Offset: 0x001176D8
		// (set) Token: 0x06003346 RID: 13126 RVA: 0x001186EC File Offset: 0x001176EC
		public AttributeCertificateHolder Holder
		{
			get
			{
				return this.holder;
			}
			set
			{
				this.holder = value;
			}
		}

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06003347 RID: 13127 RVA: 0x00118700 File Offset: 0x00117700
		// (set) Token: 0x06003348 RID: 13128 RVA: 0x00118714 File Offset: 0x00117714
		public AttributeCertificateIssuer Issuer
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

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06003349 RID: 13129 RVA: 0x00118728 File Offset: 0x00117728
		// (set) Token: 0x0600334A RID: 13130 RVA: 0x0011873C File Offset: 0x0011773C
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

		// Token: 0x0600334B RID: 13131 RVA: 0x00118750 File Offset: 0x00117750
		public void AddTargetName(GeneralName name)
		{
			this.targetNames.Add(name);
		}

		// Token: 0x0600334C RID: 13132 RVA: 0x0011876C File Offset: 0x0011776C
		public void AddTargetName(byte[] name)
		{
			this.AddTargetName(GeneralName.GetInstance(Asn1Object.FromByteArray(name)));
		}

		// Token: 0x0600334D RID: 13133 RVA: 0x0011878C File Offset: 0x0011778C
		public void SetTargetNames(IEnumerable names)
		{
			this.targetNames = this.ExtractGeneralNames(names);
		}

		// Token: 0x0600334E RID: 13134 RVA: 0x001187A8 File Offset: 0x001177A8
		public IEnumerable GetTargetNames()
		{
			return new EnumerableProxy(this.targetNames);
		}

		// Token: 0x0600334F RID: 13135 RVA: 0x001187C0 File Offset: 0x001177C0
		public void AddTargetGroup(GeneralName group)
		{
			this.targetGroups.Add(group);
		}

		// Token: 0x06003350 RID: 13136 RVA: 0x001187DC File Offset: 0x001177DC
		public void AddTargetGroup(byte[] name)
		{
			this.AddTargetGroup(GeneralName.GetInstance(Asn1Object.FromByteArray(name)));
		}

		// Token: 0x06003351 RID: 13137 RVA: 0x001187FC File Offset: 0x001177FC
		public void SetTargetGroups(IEnumerable names)
		{
			this.targetGroups = this.ExtractGeneralNames(names);
		}

		// Token: 0x06003352 RID: 13138 RVA: 0x00118818 File Offset: 0x00117818
		public IEnumerable GetTargetGroups()
		{
			return new EnumerableProxy(this.targetGroups);
		}

		// Token: 0x06003353 RID: 13139 RVA: 0x00118830 File Offset: 0x00117830
		private ISet ExtractGeneralNames(IEnumerable names)
		{
			ISet set = new HashSet();
			if (names != null)
			{
				foreach (object obj in names)
				{
					if (obj is GeneralName)
					{
						set.Add(obj);
					}
					else
					{
						set.Add(GeneralName.GetInstance(Asn1Object.FromByteArray((byte[])obj)));
					}
				}
			}
			return set;
		}

		// Token: 0x040019CF RID: 6607
		private IX509AttributeCertificate attributeCert;

		// Token: 0x040019D0 RID: 6608
		private DateTimeObject attributeCertificateValid;

		// Token: 0x040019D1 RID: 6609
		private AttributeCertificateHolder holder;

		// Token: 0x040019D2 RID: 6610
		private AttributeCertificateIssuer issuer;

		// Token: 0x040019D3 RID: 6611
		private BigInteger serialNumber;

		// Token: 0x040019D4 RID: 6612
		private ISet targetNames = new HashSet();

		// Token: 0x040019D5 RID: 6613
		private ISet targetGroups = new HashSet();
	}
}
