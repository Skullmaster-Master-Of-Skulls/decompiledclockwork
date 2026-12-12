using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Pkix
{
	// Token: 0x020005D8 RID: 1496
	public class PkixCertPath
	{
		// Token: 0x06002F0D RID: 12045 RVA: 0x000F9008 File Offset: 0x000F8008
		static PkixCertPath()
		{
			IList list = Platform.CreateArrayList();
			list.Add("PkiPath");
			list.Add("PEM");
			list.Add("PKCS7");
			PkixCertPath.certPathEncodings = CollectionUtilities.ReadOnly(list);
		}

		// Token: 0x06002F0E RID: 12046 RVA: 0x000F904C File Offset: 0x000F804C
		private static IList SortCerts(IList certs)
		{
			if (certs.Count < 2)
			{
				return certs;
			}
			X509Name x509Name = ((X509Certificate)certs[0]).IssuerDN;
			bool flag = true;
			for (int num = 1; num != certs.Count; num++)
			{
				X509Certificate x509Certificate = (X509Certificate)certs[num];
				if (!x509Name.Equivalent(x509Certificate.SubjectDN, true))
				{
					flag = false;
					break;
				}
				x509Name = ((X509Certificate)certs[num]).IssuerDN;
			}
			if (flag)
			{
				return certs;
			}
			IList list = Platform.CreateArrayList(certs.Count);
			IList list2 = Platform.CreateArrayList(certs);
			for (int i = 0; i < certs.Count; i++)
			{
				X509Certificate x509Certificate2 = (X509Certificate)certs[i];
				bool flag2 = false;
				X509Name subjectDN = x509Certificate2.SubjectDN;
				foreach (object obj in certs)
				{
					X509Certificate x509Certificate3 = (X509Certificate)obj;
					if (x509Certificate3.IssuerDN.Equivalent(subjectDN, true))
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					list.Add(x509Certificate2);
					certs.RemoveAt(i);
				}
			}
			if (list.Count > 1)
			{
				return list2;
			}
			for (int num2 = 0; num2 != list.Count; num2++)
			{
				x509Name = ((X509Certificate)list[num2]).IssuerDN;
				for (int j = 0; j < certs.Count; j++)
				{
					X509Certificate x509Certificate4 = (X509Certificate)certs[j];
					if (x509Name.Equivalent(x509Certificate4.SubjectDN, true))
					{
						list.Add(x509Certificate4);
						certs.RemoveAt(j);
						break;
					}
				}
			}
			if (certs.Count > 0)
			{
				return list2;
			}
			return list;
		}

		// Token: 0x06002F0F RID: 12047 RVA: 0x000F921C File Offset: 0x000F821C
		public PkixCertPath(ICollection certificates)
		{
			this.certificates = PkixCertPath.SortCerts(Platform.CreateArrayList(certificates));
		}

		// Token: 0x06002F10 RID: 12048 RVA: 0x000F9240 File Offset: 0x000F8240
		public PkixCertPath(Stream inStream)
			: this(inStream, "PkiPath")
		{
		}

		// Token: 0x06002F11 RID: 12049 RVA: 0x000F925C File Offset: 0x000F825C
		public PkixCertPath(Stream inStream, string encoding)
		{
			string text = Platform.ToUpperInvariant(encoding);
			IList list;
			try
			{
				if (text.Equals(Platform.ToUpperInvariant("PkiPath")))
				{
					Asn1InputStream asn1InputStream = new Asn1InputStream(inStream);
					Asn1Object asn1Object = asn1InputStream.ReadObject();
					if (!(asn1Object is Asn1Sequence))
					{
						throw new CertificateException("input stream does not contain a ASN1 SEQUENCE while reading PkiPath encoded data to load CertPath");
					}
					list = Platform.CreateArrayList();
					using (IEnumerator enumerator = ((Asn1Sequence)asn1Object).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
							byte[] encoded = asn1Encodable.GetEncoded("DER");
							Stream stream = new MemoryStream(encoded, false);
							list.Insert(0, new X509CertificateParser().ReadCertificate(stream));
						}
						goto IL_00EF;
					}
				}
				if (!text.Equals("PKCS7") && !text.Equals("PEM"))
				{
					throw new CertificateException("unsupported encoding: " + encoding);
				}
				list = Platform.CreateArrayList(new X509CertificateParser().ReadCertificates(inStream));
				IL_00EF:;
			}
			catch (IOException ex)
			{
				throw new CertificateException("IOException throw while decoding CertPath:\n" + ex.ToString());
			}
			this.certificates = PkixCertPath.SortCerts(list);
		}

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x06002F12 RID: 12050 RVA: 0x000F93B4 File Offset: 0x000F83B4
		public virtual IEnumerable Encodings
		{
			get
			{
				return new EnumerableProxy(PkixCertPath.certPathEncodings);
			}
		}

		// Token: 0x06002F13 RID: 12051 RVA: 0x000F93CC File Offset: 0x000F83CC
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			PkixCertPath pkixCertPath = obj as PkixCertPath;
			if (pkixCertPath == null)
			{
				return false;
			}
			IList list = this.Certificates;
			IList list2 = pkixCertPath.Certificates;
			if (list.Count != list2.Count)
			{
				return false;
			}
			IEnumerator enumerator = list.GetEnumerator();
			IEnumerator enumerator2 = list.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator2.MoveNext();
				if (!object.Equals(enumerator.Current, enumerator2.Current))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002F14 RID: 12052 RVA: 0x000F9444 File Offset: 0x000F8444
		public override int GetHashCode()
		{
			return this.Certificates.GetHashCode();
		}

		// Token: 0x06002F15 RID: 12053 RVA: 0x000F945C File Offset: 0x000F845C
		public virtual byte[] GetEncoded()
		{
			foreach (object obj in this.Encodings)
			{
				if (obj is string)
				{
					return this.GetEncoded((string)obj);
				}
			}
			return null;
		}

		// Token: 0x06002F16 RID: 12054 RVA: 0x000F94D0 File Offset: 0x000F84D0
		public virtual byte[] GetEncoded(string encoding)
		{
			if (Platform.EqualsIgnoreCase(encoding, "PkiPath"))
			{
				Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
				for (int i = this.certificates.Count - 1; i >= 0; i--)
				{
					asn1EncodableVector.Add(new Asn1Encodable[] { this.ToAsn1Object((X509Certificate)this.certificates[i]) });
				}
				return this.ToDerEncoded(new DerSequence(asn1EncodableVector));
			}
			if (Platform.EqualsIgnoreCase(encoding, "PKCS7"))
			{
				ContentInfo contentInfo = new ContentInfo(PkcsObjectIdentifiers.Data, null);
				Asn1EncodableVector asn1EncodableVector2 = new Asn1EncodableVector(new Asn1Encodable[0]);
				for (int num = 0; num != this.certificates.Count; num++)
				{
					asn1EncodableVector2.Add(new Asn1Encodable[] { this.ToAsn1Object((X509Certificate)this.certificates[num]) });
				}
				SignedData signedData = new SignedData(new DerInteger(1), new DerSet(), contentInfo, new DerSet(asn1EncodableVector2), null, new DerSet());
				return this.ToDerEncoded(new ContentInfo(PkcsObjectIdentifiers.SignedData, signedData));
			}
			if (Platform.EqualsIgnoreCase(encoding, "PEM"))
			{
				MemoryStream memoryStream = new MemoryStream();
				PemWriter pemWriter = new PemWriter(new StreamWriter(memoryStream));
				try
				{
					for (int num2 = 0; num2 != this.certificates.Count; num2++)
					{
						pemWriter.WriteObject(this.certificates[num2]);
					}
					Platform.Dispose(pemWriter.Writer);
				}
				catch (Exception)
				{
					throw new CertificateEncodingException("can't encode certificate for PEM encoded path");
				}
				return memoryStream.ToArray();
			}
			throw new CertificateEncodingException("unsupported encoding: " + encoding);
		}

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06002F17 RID: 12055 RVA: 0x000F9684 File Offset: 0x000F8684
		public virtual IList Certificates
		{
			get
			{
				return CollectionUtilities.ReadOnly(this.certificates);
			}
		}

		// Token: 0x06002F18 RID: 12056 RVA: 0x000F969C File Offset: 0x000F869C
		private Asn1Object ToAsn1Object(X509Certificate cert)
		{
			Asn1Object asn1Object;
			try
			{
				asn1Object = Asn1Object.FromByteArray(cert.GetEncoded());
			}
			catch (Exception ex)
			{
				throw new CertificateEncodingException("Exception while encoding certificate", ex);
			}
			return asn1Object;
		}

		// Token: 0x06002F19 RID: 12057 RVA: 0x000F96E4 File Offset: 0x000F86E4
		private byte[] ToDerEncoded(Asn1Encodable obj)
		{
			byte[] encoded;
			try
			{
				encoded = obj.GetEncoded("DER");
			}
			catch (IOException ex)
			{
				throw new CertificateEncodingException("Exception thrown", ex);
			}
			return encoded;
		}

		// Token: 0x04001738 RID: 5944
		internal static readonly IList certPathEncodings;

		// Token: 0x04001739 RID: 5945
		private readonly IList certificates;
	}
}
