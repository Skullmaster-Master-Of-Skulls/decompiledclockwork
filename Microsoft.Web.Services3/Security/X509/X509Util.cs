using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Xml;
using Microsoft.Web.Services3.Configuration;

namespace Microsoft.Web.Services3.Security.X509
{
	// Token: 0x0200026A RID: 618
	public static class X509Util
	{
		// Token: 0x060011C6 RID: 4550 RVA: 0x0004E34C File Offset: 0x0004D34C
		public static KeyInfo CreateIssuerSerialReference(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			XmlElement xmlElement = X509Util.doc.CreateElement("X509Data", "http://www.w3.org/2000/09/xmldsig#");
			XmlElement xmlElement2 = X509Util.doc.CreateElement("X509IssuerSerial", "http://www.w3.org/2000/09/xmldsig#");
			xmlElement.AppendChild(xmlElement2);
			XmlElement xmlElement3 = X509Util.doc.CreateElement("X509IssuerName", "http://www.w3.org/2000/09/xmldsig#");
			xmlElement3.InnerText = certificate.Issuer;
			xmlElement2.AppendChild(xmlElement3);
			XmlElement xmlElement4 = X509Util.doc.CreateElement("X509SerialNumber", "http://www.w3.org/2000/09/xmldsig#");
			xmlElement4.InnerText = X509Util.Asn1IntegerToDecimalString(certificate.GetSerialNumber());
			xmlElement2.AppendChild(xmlElement4);
			KeyInfo keyInfo = new KeyInfo();
			keyInfo.AddClause(new SecurityTokenReference
			{
				AnyElements = { xmlElement }
			});
			return keyInfo;
		}

		// Token: 0x060011C7 RID: 4551 RVA: 0x0004E418 File Offset: 0x0004D418
		internal static bool IsIssuerSerialReference(KeyInfo keyInfo)
		{
			if (keyInfo == null)
			{
				throw new ArgumentNullException("keyInfo");
			}
			bool flag = false;
			if (keyInfo.Count == 1)
			{
				SecurityTokenReference securityTokenReference = null;
				using (IEnumerator enumerator = keyInfo.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						KeyInfoClause keyInfoClause = (KeyInfoClause)enumerator.Current;
						securityTokenReference = keyInfoClause as SecurityTokenReference;
					}
				}
				if (securityTokenReference != null && securityTokenReference.AnyElements.Count == 1)
				{
					XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(securityTokenReference.AnyElements[0].OwnerDocument.NameTable);
					xmlNamespaceManager.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
					XmlNodeList xmlNodeList = securityTokenReference.AnyElements[0].SelectNodes("/X509Data/X509IssuerSerial/X509SerialNumber", xmlNamespaceManager);
					if (xmlNodeList.Count == 1 && xmlNodeList[0] is XmlElement)
					{
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x060011C8 RID: 4552 RVA: 0x0004E508 File Offset: 0x0004D508
		public static byte[] GetKeyIdentifier(X509Certificate2 certificate)
		{
			return X509Util.GetKeyIdentifier(certificate, WebServicesConfiguration.SecurityConfiguration.SkiMode).Value;
		}

		// Token: 0x060011C9 RID: 4553 RVA: 0x0004E520 File Offset: 0x0004D520
		public static KeyIdentifier GetKeyIdentifier(X509Certificate2 certificate, X509CertificateSkiMode skiMode)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			byte[] keyIdentifierFromExtension = X509Util.GetKeyIdentifierFromExtension(certificate);
			KeyIdentifier keyIdentifier;
			if (keyIdentifierFromExtension != null)
			{
				keyIdentifier = new KeyIdentifier(keyIdentifierFromExtension, "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-x509-token-profile-1.0#X509SubjectKeyIdentifier");
			}
			else
			{
				switch (skiMode)
				{
				case X509CertificateSkiMode.RFC3280:
					keyIdentifier = new KeyIdentifier(X509Util.GetKeyIdentifierFromPublicKey(certificate), "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-x509-token-profile-1.0#X509SubjectKeyIdentifier");
					break;
				case X509CertificateSkiMode.CAPI:
					keyIdentifier = new KeyIdentifier(X509Util.GetKeyIdentifierFromCAPI(certificate), "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-x509-token-profile-1.0#X509SubjectKeyIdentifier");
					break;
				case X509CertificateSkiMode.ThumbprintSHA1:
					keyIdentifier = new KeyIdentifier(X509Util.GetKeyIdentifierFromRawData(certificate), "http://docs.oasis-open.org/wss/oasis-wss-soap-message-security-1.1#ThumbprintSHA1");
					break;
				default:
					throw new ArgumentOutOfRangeException("skiMode");
				}
			}
			return keyIdentifier;
		}

		// Token: 0x060011CA RID: 4554 RVA: 0x0004E5AC File Offset: 0x0004D5AC
		public static byte[] GetKeyIdentifierFromExtension(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			X509SubjectKeyIdentifierExtension x509SubjectKeyIdentifierExtension = certificate.Extensions[X509Util.SubjectKeyIdentifierOID] as X509SubjectKeyIdentifierExtension;
			byte[] array = null;
			if (x509SubjectKeyIdentifierExtension != null)
			{
				array = X509Util.ASNDecode(x509SubjectKeyIdentifierExtension.RawData);
			}
			return array;
		}

		// Token: 0x060011CB RID: 4555 RVA: 0x0004E5F0 File Offset: 0x0004D5F0
		public static byte[] GetKeyIdentifierFromCAPI(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			X509SubjectKeyIdentifierExtension x509SubjectKeyIdentifierExtension = new X509SubjectKeyIdentifierExtension(certificate.PublicKey, X509SubjectKeyIdentifierHashAlgorithm.CapiSha1, false);
			return X509Util.ASNDecode(x509SubjectKeyIdentifierExtension.RawData);
		}

		// Token: 0x060011CC RID: 4556 RVA: 0x0004E624 File Offset: 0x0004D624
		public static byte[] GetKeyIdentifierFromPublicKey(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			X509SubjectKeyIdentifierExtension x509SubjectKeyIdentifierExtension = new X509SubjectKeyIdentifierExtension(certificate.PublicKey, X509SubjectKeyIdentifierHashAlgorithm.ShortSha1, false);
			return X509Util.ASNDecode(x509SubjectKeyIdentifierExtension.RawData);
		}

		// Token: 0x060011CD RID: 4557 RVA: 0x0004E658 File Offset: 0x0004D658
		public static byte[] GetKeyIdentifierFromRawData(X509Certificate certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			return certificate.GetCertHash();
		}

		// Token: 0x060011CE RID: 4558 RVA: 0x0004E670 File Offset: 0x0004D670
		public static RSA GetKey(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			RSA rsa = X509Util.AcquirePrivateKey(certificate);
			if (rsa == null)
			{
				rsa = (RSA)certificate.PublicKey.Key;
			}
			return rsa;
		}

		// Token: 0x060011CF RID: 4559 RVA: 0x0004E6A9 File Offset: 0x0004D6A9
		public static X509KeyUsageExtension GetKeyUsageExtension(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			return certificate.Extensions[X509Util.KeyUsageOID] as X509KeyUsageExtension;
		}

		// Token: 0x060011D0 RID: 4560 RVA: 0x0004E6D0 File Offset: 0x0004D6D0
		public static bool IsCurrent(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			DateTime now = DateTime.Now;
			return now.CompareTo(certificate.NotBefore) > 0 && now.CompareTo(certificate.NotAfter) < 0;
		}

		// Token: 0x060011D1 RID: 4561 RVA: 0x0004E714 File Offset: 0x0004D714
		public static X509Certificate2Collection FindCertificateByKeyIdentifier(byte[] keyIdentifier, StoreLocation storeLocation, string storeName)
		{
			if (keyIdentifier == null)
			{
				throw new ArgumentNullException("keyIdentifier");
			}
			if (storeName == null)
			{
				throw new ArgumentNullException("storeName");
			}
			X509Certificate2Collection x509Certificate2Collection = new X509Certificate2Collection();
			X509Store x509Store = new X509Store(storeName, storeLocation);
			try
			{
				x509Store.Open(OpenFlags.OpenExistingOnly);
				foreach (X509Certificate2 x509Certificate in x509Store.Certificates)
				{
					if (Utility.CompareArray(keyIdentifier, X509Util.GetKeyIdentifierFromCAPI(x509Certificate)) || Utility.CompareArray(keyIdentifier, X509Util.GetKeyIdentifierFromExtension(x509Certificate)) || Utility.CompareArray(keyIdentifier, X509Util.GetKeyIdentifierFromPublicKey(x509Certificate)) || Utility.CompareArray(keyIdentifier, X509Util.GetKeyIdentifierFromRawData(x509Certificate)))
					{
						x509Certificate2Collection.Add(x509Certificate);
					}
					else
					{
						x509Certificate.Reset();
					}
				}
			}
			catch (Exception)
			{
				return x509Certificate2Collection;
			}
			finally
			{
				x509Store.Close();
			}
			return x509Certificate2Collection;
		}

		// Token: 0x060011D2 RID: 4562 RVA: 0x0004E7EC File Offset: 0x0004D7EC
		public static X509Certificate2Collection FindCertificateBySubjectName(string subjectName, StoreLocation storeLocation, string storeName)
		{
			if (subjectName == null)
			{
				throw new ArgumentNullException("subjectName");
			}
			if (storeName == null)
			{
				throw new ArgumentNullException("storeName");
			}
			X509Certificate2Collection x509Certificate2Collection = null;
			X509Certificate2Collection x509Certificate2Collection2 = null;
			X509Store x509Store = new X509Store(storeName, storeLocation);
			try
			{
				x509Store.Open(OpenFlags.OpenExistingOnly);
				x509Certificate2Collection2 = x509Store.Certificates;
				x509Certificate2Collection = x509Certificate2Collection2.Find(X509FindType.FindBySubjectDistinguishedName, subjectName, false);
			}
			catch (Exception)
			{
				return x509Certificate2Collection;
			}
			finally
			{
				if (x509Certificate2Collection2 != null)
				{
					foreach (X509Certificate2 x509Certificate in x509Certificate2Collection2)
					{
						if (x509Certificate2Collection == null || !x509Certificate2Collection.Contains(x509Certificate))
						{
							x509Certificate.Reset();
						}
					}
				}
				x509Store.Close();
			}
			return x509Certificate2Collection;
		}

		// Token: 0x060011D3 RID: 4563 RVA: 0x0004E89C File Offset: 0x0004D89C
		public static bool SupportsDigitalSignature(X509Certificate2 certificate)
		{
			X509KeyUsageExtension keyUsageExtension = X509Util.GetKeyUsageExtension(certificate);
			return keyUsageExtension == null || (keyUsageExtension.KeyUsages & X509KeyUsageFlags.DigitalSignature) != X509KeyUsageFlags.None;
		}

		// Token: 0x060011D4 RID: 4564 RVA: 0x0004E8C8 File Offset: 0x0004D8C8
		public static bool SupportsDataEncryption(X509Certificate2 certificate)
		{
			X509KeyUsageExtension keyUsageExtension = X509Util.GetKeyUsageExtension(certificate);
			return keyUsageExtension == null || (keyUsageExtension.KeyUsages & X509KeyUsageFlags.DataEncipherment) != X509KeyUsageFlags.None;
		}

		// Token: 0x060011D5 RID: 4565 RVA: 0x0004E8F0 File Offset: 0x0004D8F0
		public static bool SupportsKeyEncipherment(X509Certificate2 certificate)
		{
			X509KeyUsageExtension keyUsageExtension = X509Util.GetKeyUsageExtension(certificate);
			return keyUsageExtension == null || (keyUsageExtension.KeyUsages & X509KeyUsageFlags.KeyEncipherment) != X509KeyUsageFlags.None;
		}

		// Token: 0x060011D6 RID: 4566 RVA: 0x0004E918 File Offset: 0x0004D918
		private static RSA AcquirePrivateKey(X509Certificate2 certificate)
		{
			RSA rsa = (RSA)certificate.PrivateKey;
			if (rsa == null)
			{
				X509Store x509Store = new X509Store(StoreName.My, WebServicesConfiguration.SecurityConfiguration.StoreLocation);
				try
				{
					x509Store.Open(OpenFlags.OpenExistingOnly);
					bool flag = false;
					foreach (X509Certificate2 x509Certificate in x509Store.Certificates)
					{
						if (!flag && Utility.CompareArray(x509Certificate.GetCertHash(), certificate.GetCertHash()))
						{
							certificate.PrivateKey = x509Certificate.PrivateKey;
							rsa = (RSA)x509Certificate.PrivateKey;
							flag = true;
						}
						else
						{
							x509Certificate.Reset();
						}
					}
				}
				catch (Exception)
				{
					return null;
				}
				finally
				{
					x509Store.Close();
				}
				return rsa;
			}
			return rsa;
		}

		// Token: 0x060011D7 RID: 4567 RVA: 0x0004E9DC File Offset: 0x0004D9DC
		private static byte[] ASNDecode(byte[] id)
		{
			byte[] array = new byte[id.Length - 2];
			Buffer.BlockCopy(id, 2, array, 0, array.Length);
			return array;
		}

		// Token: 0x060011D8 RID: 4568 RVA: 0x0004EA04 File Offset: 0x0004DA04
		internal static string DecimalSignedIntegerToHexUnsignedInteger(string decimalInt)
		{
			if (string.IsNullOrEmpty(decimalInt))
			{
				throw new ArgumentNullException("decimalInt");
			}
			bool flag = false;
			List<byte> list = new List<byte>(decimalInt.Length);
			for (int i = decimalInt.Length - 1; i >= 0; i--)
			{
				if (i == 0 && decimalInt[0] == '-')
				{
					flag = true;
				}
				else
				{
					if (!char.IsDigit(decimalInt[i]))
					{
						throw new FormatException("The specified value is not an integer.");
					}
					list.Add((byte)(decimalInt[i] - '0'));
				}
			}
			if (list.Count == 0)
			{
				throw new FormatException("The specified value is not an integer.");
			}
			while (list.Count > 0 && list[list.Count - 1] == 0)
			{
				list.RemoveAt(list.Count - 1);
			}
			string text;
			if (list.Count > 0)
			{
				List<byte> list2 = new List<byte>(list.Count * 4);
				byte b;
				while (X509Util.ModuloTwo(list, out b))
				{
					list2.Add(b);
				}
				b = (byte)(list2.Count % 8);
				if (b != 0)
				{
					for (;;)
					{
						byte b2 = b;
						b = b2 + 1;
						if (b2 >= 8)
						{
							break;
						}
						list2.Add(0);
					}
				}
				if (flag)
				{
					bool flag2 = false;
					for (int j = 0; j < list2.Count; j++)
					{
						if (!flag2 && list2[j] == 1)
						{
							flag2 = true;
						}
						else
						{
							list2[j] = ((list2[j] == 0) ? 1 : 0);
						}
					}
				}
				if (list2[list2.Count - 1] == 1)
				{
					for (int k = 0; k < 8; k++)
					{
						list2.Add(0);
					}
				}
				else if (list2.Count > 8 && list2[list2.Count - 9] == 0)
				{
					bool flag3;
					do
					{
						flag3 = true;
						int num = 1;
						while (num < 9 && flag3)
						{
							if (list2[list2.Count - num] == 1)
							{
								flag3 = false;
								break;
							}
							num++;
						}
						if (flag3)
						{
							list2.RemoveRange(list2.Count - 8, 8);
						}
					}
					while (flag3 && list2.Count > 8 && list2[list2.Count - 9] == 0);
				}
				StringBuilder stringBuilder = new StringBuilder();
				for (int l = list2.Count - 4; l >= 0; l -= 4)
				{
					byte b3 = 0;
					for (int m = 0; m < 4; m++)
					{
						b3 += (byte)(list2[l + m] << m);
					}
					stringBuilder.Append(X509Util.digitMap[(int)b3]);
				}
				text = stringBuilder.ToString();
			}
			else
			{
				text = "00";
			}
			return text;
		}

		// Token: 0x060011D9 RID: 4569 RVA: 0x0004EC7C File Offset: 0x0004DC7C
		private static bool ModuloTwo(List<byte> decimalDigits, out byte modulo)
		{
			bool flag;
			if (decimalDigits.Count == 0)
			{
				flag = false;
				modulo = 0;
			}
			else
			{
				flag = true;
				modulo = decimalDigits[0] % 2;
				byte b = 0;
				for (int i = decimalDigits.Count - 1; i >= 0; i--)
				{
					int num;
					decimalDigits[num = i] = decimalDigits[num] + b;
					b = decimalDigits[i] % 2 * 10;
					int num2;
					decimalDigits[num2 = i] = (byte)(decimalDigits[num2] >> 1);
				}
				if (decimalDigits[decimalDigits.Count - 1] == 0)
				{
					decimalDigits.RemoveAt(decimalDigits.Count - 1);
				}
			}
			return flag;
		}

		// Token: 0x060011DA RID: 4570 RVA: 0x0004ED18 File Offset: 0x0004DD18
		internal static string Asn1IntegerToDecimalString(byte[] asn1)
		{
			if (asn1 == null)
			{
				throw new ArgumentNullException("asn1");
			}
			if (asn1.Length == 0)
			{
				throw new ArgumentOutOfRangeException("asn1");
			}
			List<byte> list = new List<byte>(asn1.Length * 8 / 3);
			int num = 0;
			byte b;
			for (int i = 0; i < asn1.Length - 1; i++)
			{
				b = asn1[i];
				for (int j = 0; j < 8; j++)
				{
					if ((b & 1) == 1)
					{
						X509Util.AddSecondDecimalToFirst(list, X509Util.TwoToThePowerOf(num));
					}
					num++;
					b = (byte)(b >> 1);
				}
			}
			b = asn1[asn1.Length - 1];
			for (int k = 0; k < 7; k++)
			{
				if ((b & 1) == 1)
				{
					X509Util.AddSecondDecimalToFirst(list, X509Util.TwoToThePowerOf(num));
				}
				num++;
				b = (byte)(b >> 1);
			}
			StringBuilder stringBuilder = new StringBuilder(list.Count + 1);
			List<byte> list2;
			if (b == 0)
			{
				list2 = list;
			}
			else
			{
				List<byte> list3 = new List<byte>(X509Util.TwoToThePowerOf(num));
				X509Util.SubtractSecondDecimalFromFirst(list3, list);
				list2 = list3;
				stringBuilder.Append('-');
			}
			if (list2.Count != 0)
			{
				for (int l = list2.Count - 1; l >= 0; l--)
				{
					if (list2[l] != 0)
					{
						IL_0135:
						while (l >= 0)
						{
							stringBuilder.Append(X509Util.digitMap[(int)list2[l--]]);
						}
						goto IL_013A;
					}
				}
				goto IL_0135;
			}
			stringBuilder.Append("0");
			IL_013A:
			return stringBuilder.ToString();
		}

		// Token: 0x060011DB RID: 4571 RVA: 0x0004EE68 File Offset: 0x0004DE68
		private static byte[] TwoToThePowerOf(int n)
		{
			byte[] array;
			lock (X509Util.powersOfTwo)
			{
				if (n >= X509Util.powersOfTwo.Count)
				{
					for (int i = X509Util.powersOfTwo.Count; i <= n; i++)
					{
						List<byte> list2 = new List<byte>(X509Util.powersOfTwo[i - 1]);
						byte b = 0;
						for (int j = 0; j < list2.Count; j++)
						{
							byte b2 = (byte)(((int)list2[j] << 1) + (int)b);
							list2[j] = b2 % 10;
							b = b2 / 10;
						}
						if (b > 0)
						{
							list2.Add(b);
						}
						X509Util.powersOfTwo.Add(list2.ToArray());
					}
				}
				array = X509Util.powersOfTwo[n];
			}
			return array;
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x0004EF34 File Offset: 0x0004DF34
		private static void AddSecondDecimalToFirst(List<byte> first, byte[] second)
		{
			byte b = 0;
			int num = 0;
			while (num < second.Length || num < first.Count)
			{
				if (num >= first.Count)
				{
					first.Add(0);
				}
				byte b2;
				if (num < second.Length)
				{
					b2 = first[num] + second[num] + b;
				}
				else
				{
					b2 = first[num] + b;
				}
				first[num] = b2 % 10;
				b = b2 / 10;
				num++;
			}
			if (b > 0)
			{
				first.Add(b);
			}
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x0004EFAC File Offset: 0x0004DFAC
		private static void SubtractSecondDecimalFromFirst(List<byte> first, List<byte> second)
		{
			byte b = 0;
			for (int i = 0; i < second.Count; i++)
			{
				int num = (int)(first[i] - second[i] - b);
				if (num < 0)
				{
					b = 1;
					first[i] = (byte)(num + 10);
				}
				else
				{
					b = 0;
					first[i] = (byte)num;
				}
			}
			if (b > 0)
			{
				for (int j = second.Count; j < first.Count; j++)
				{
					int num2 = (int)(first[j] - b);
					if (num2 >= 0)
					{
						first[j] = (byte)num2;
						return;
					}
					b = 1;
					first[j] = (byte)(num2 + 10);
				}
			}
		}

		// Token: 0x04000ABF RID: 2751
		public static readonly string SubjectKeyIdentifierOID = "2.5.29.14";

		// Token: 0x04000AC0 RID: 2752
		public static readonly string KeyUsageOID = "2.5.29.15";

		// Token: 0x04000AC1 RID: 2753
		private static XmlDocument doc = new XmlDocument();

		// Token: 0x04000AC2 RID: 2754
		private static List<byte[]> powersOfTwo = new List<byte[]>(new byte[][] { new byte[] { 1 } });

		// Token: 0x04000AC3 RID: 2755
		private static readonly char[] digitMap = new char[]
		{
			'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
			'A', 'B', 'C', 'D', 'E', 'F'
		};
	}
}
