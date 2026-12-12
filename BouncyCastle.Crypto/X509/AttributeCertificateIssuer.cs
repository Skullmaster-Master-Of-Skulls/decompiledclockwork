using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.X509.Store;

namespace Org.BouncyCastle.X509
{
	// Token: 0x02000660 RID: 1632
	public class AttributeCertificateIssuer : IX509Selector, ICloneable
	{
		// Token: 0x06003396 RID: 13206 RVA: 0x0011977C File Offset: 0x0011877C
		public AttributeCertificateIssuer(AttCertIssuer issuer)
		{
			this.form = issuer.Issuer;
		}

		// Token: 0x06003397 RID: 13207 RVA: 0x0011979C File Offset: 0x0011879C
		public AttributeCertificateIssuer(X509Name principal)
		{
			this.form = new V2Form(new GeneralNames(new GeneralName(principal)));
		}

		// Token: 0x06003398 RID: 13208 RVA: 0x001197C8 File Offset: 0x001187C8
		private object[] GetNames()
		{
			GeneralNames generalNames;
			if (this.form is V2Form)
			{
				generalNames = ((V2Form)this.form).IssuerName;
			}
			else
			{
				generalNames = (GeneralNames)this.form;
			}
			GeneralName[] names = generalNames.GetNames();
			int num = 0;
			for (int num2 = 0; num2 != names.Length; num2++)
			{
				if (names[num2].TagNo == 4)
				{
					num++;
				}
			}
			object[] array = new object[num];
			int num3 = 0;
			for (int num4 = 0; num4 != names.Length; num4++)
			{
				if (names[num4].TagNo == 4)
				{
					array[num3++] = X509Name.GetInstance(names[num4].Name);
				}
			}
			return array;
		}

		// Token: 0x06003399 RID: 13209 RVA: 0x0011986C File Offset: 0x0011886C
		public X509Name[] GetPrincipals()
		{
			object[] names = this.GetNames();
			int num = 0;
			for (int num2 = 0; num2 != names.Length; num2++)
			{
				if (names[num2] is X509Name)
				{
					num++;
				}
			}
			X509Name[] array = new X509Name[num];
			int num3 = 0;
			for (int num4 = 0; num4 != names.Length; num4++)
			{
				if (names[num4] is X509Name)
				{
					array[num3++] = (X509Name)names[num4];
				}
			}
			return array;
		}

		// Token: 0x0600339A RID: 13210 RVA: 0x001198D8 File Offset: 0x001188D8
		private bool MatchesDN(X509Name subject, GeneralNames targets)
		{
			GeneralName[] names = targets.GetNames();
			for (int num = 0; num != names.Length; num++)
			{
				GeneralName generalName = names[num];
				if (generalName.TagNo == 4)
				{
					try
					{
						if (X509Name.GetInstance(generalName.Name).Equivalent(subject))
						{
							return true;
						}
					}
					catch (Exception)
					{
					}
				}
			}
			return false;
		}

		// Token: 0x0600339B RID: 13211 RVA: 0x00119944 File Offset: 0x00118944
		public object Clone()
		{
			return new AttributeCertificateIssuer(AttCertIssuer.GetInstance(this.form));
		}

		// Token: 0x0600339C RID: 13212 RVA: 0x00119964 File Offset: 0x00118964
		public bool Match(X509Certificate x509Cert)
		{
			if (!(this.form is V2Form))
			{
				return this.MatchesDN(x509Cert.SubjectDN, (GeneralNames)this.form);
			}
			V2Form v2Form = (V2Form)this.form;
			if (v2Form.BaseCertificateID != null)
			{
				return v2Form.BaseCertificateID.Serial.Value.Equals(x509Cert.SerialNumber) && this.MatchesDN(x509Cert.IssuerDN, v2Form.BaseCertificateID.Issuer);
			}
			return this.MatchesDN(x509Cert.SubjectDN, v2Form.IssuerName);
		}

		// Token: 0x0600339D RID: 13213 RVA: 0x001199F4 File Offset: 0x001189F4
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			if (!(obj is AttributeCertificateIssuer))
			{
				return false;
			}
			AttributeCertificateIssuer attributeCertificateIssuer = (AttributeCertificateIssuer)obj;
			return this.form.Equals(attributeCertificateIssuer.form);
		}

		// Token: 0x0600339E RID: 13214 RVA: 0x00119A2C File Offset: 0x00118A2C
		public override int GetHashCode()
		{
			return this.form.GetHashCode();
		}

		// Token: 0x0600339F RID: 13215 RVA: 0x00119A44 File Offset: 0x00118A44
		public bool Match(object obj)
		{
			return obj is X509Certificate && this.Match((X509Certificate)obj);
		}

		// Token: 0x040019E7 RID: 6631
		internal readonly Asn1Encodable form;
	}
}
