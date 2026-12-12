using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.X509.Extension
{
	// Token: 0x02000654 RID: 1620
	public class X509ExtensionUtilities
	{
		// Token: 0x0600332F RID: 13103 RVA: 0x0011811C File Offset: 0x0011711C
		public static Asn1Object FromExtensionValue(Asn1OctetString extensionValue)
		{
			return Asn1Object.FromByteArray(extensionValue.GetOctets());
		}

		// Token: 0x06003330 RID: 13104 RVA: 0x00118134 File Offset: 0x00117134
		public static ICollection GetIssuerAlternativeNames(X509Certificate cert)
		{
			Asn1OctetString extensionValue = cert.GetExtensionValue(X509Extensions.IssuerAlternativeName);
			return X509ExtensionUtilities.GetAlternativeName(extensionValue);
		}

		// Token: 0x06003331 RID: 13105 RVA: 0x00118154 File Offset: 0x00117154
		public static ICollection GetSubjectAlternativeNames(X509Certificate cert)
		{
			Asn1OctetString extensionValue = cert.GetExtensionValue(X509Extensions.SubjectAlternativeName);
			return X509ExtensionUtilities.GetAlternativeName(extensionValue);
		}

		// Token: 0x06003332 RID: 13106 RVA: 0x00118174 File Offset: 0x00117174
		private static ICollection GetAlternativeName(Asn1OctetString extVal)
		{
			IList list = Platform.CreateArrayList();
			if (extVal != null)
			{
				try
				{
					Asn1Sequence instance = Asn1Sequence.GetInstance(X509ExtensionUtilities.FromExtensionValue(extVal));
					foreach (object obj in instance)
					{
						GeneralName generalName = (GeneralName)obj;
						IList list2 = Platform.CreateArrayList();
						list2.Add(generalName.TagNo);
						switch (generalName.TagNo)
						{
						case 0:
						case 3:
						case 5:
							list2.Add(generalName.Name.ToAsn1Object());
							break;
						case 1:
						case 2:
						case 6:
							list2.Add(((IAsn1String)generalName.Name).GetString());
							break;
						case 4:
							list2.Add(X509Name.GetInstance(generalName.Name).ToString());
							break;
						case 7:
							list2.Add(Asn1OctetString.GetInstance(generalName.Name).GetOctets());
							break;
						case 8:
							list2.Add(DerObjectIdentifier.GetInstance(generalName.Name).Id);
							break;
						default:
							throw new IOException("Bad tag number: " + generalName.TagNo);
						}
						list.Add(list2);
					}
				}
				catch (Exception ex)
				{
					throw new CertificateParsingException(ex.Message);
				}
			}
			return list;
		}
	}
}
