using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Pkix
{
	/// An immutable sequence of certificates (a certification path).<br />
	/// <br />
	/// This is an abstract class that defines the methods common to all CertPaths.
	/// Subclasses can handle different kinds of certificates (X.509, PGP, etc.).<br />
	/// <br />
	/// All CertPath objects have a type, a list of Certificates, and one or more
	/// supported encodings. Because the CertPath class is immutable, a CertPath
	/// cannot change in any externally visible way after being constructed. This
	/// stipulation applies to all public fields and methods of this class and any
	/// added or overridden by subclasses.<br />
	/// <br />
	/// The type is a string that identifies the type of Certificates in the
	/// certification path. For each certificate cert in a certification path
	/// certPath, cert.getType().equals(certPath.getType()) must be true.<br />
	/// <br />
	/// The list of Certificates is an ordered List of zero or more Certificates.
	/// This List and all of the Certificates contained in it must be immutable.<br />
	/// <br />
	/// Each CertPath object must support one or more encodings so that the object
	/// can be translated into a byte array for storage or transmission to other
	/// parties. Preferably, these encodings should be well-documented standards
	/// (such as PKCS#7). One of the encodings supported by a CertPath is considered
	/// the default encoding. This encoding is used if no encoding is explicitly
	/// requested (for the {@link #getEncoded()} method, for instance).<br />
	/// <br />
	/// All CertPath objects are also Serializable. CertPath objects are resolved
	/// into an alternate {@link CertPathRep} object during serialization. This
	/// allows a CertPath object to be serialized into an equivalent representation
	/// regardless of its underlying implementation.<br />
	/// <br />
	/// CertPath objects can be created with a CertificateFactory or they can be
	/// returned by other classes, such as a CertPathBuilder.<br />
	/// <br />
	/// By convention, X.509 CertPaths (consisting of X509Certificates), are ordered
	/// starting with the target certificate and ending with a certificate issued by
	/// the trust anchor. That is, the issuer of one certificate is the subject of
	/// the following one. The certificate representing the
	/// {@link TrustAnchor TrustAnchor} should not be included in the certification
	/// path. Unvalidated X.509 CertPaths may not follow these conventions. PKIX
	/// CertPathValidators will detect any departure from these conventions that
	/// cause the certification path to be invalid and throw a
	/// CertPathValidatorException.<br />
	/// <br />
	/// <strong>Concurrent Access</strong><br />
	/// <br />
	/// All CertPath objects must be thread-safe. That is, multiple threads may
	/// concurrently invoke the methods defined in this class on a single CertPath
	/// object (or more than one) with no ill effects. This is also true for the List
	/// returned by CertPath.getCertificates.<br />
	/// <br />
	/// Requiring CertPath objects to be immutable and thread-safe allows them to be
	/// passed around to various pieces of code without worrying about coordinating
	/// access. Providing this thread-safety is generally not difficult, since the
	/// CertPath and List objects in question are immutable.
	///
	/// @see CertificateFactory
	/// @see CertPathBuilder
	/// <summary>
	/// CertPath implementation for X.509 certificates.
	/// </summary>
	// Token: 0x020001DE RID: 478
	public class PkixCertPath
	{
		/// @param certs
		// Token: 0x060012D2 RID: 4818 RVA: 0x0006B81C File Offset: 0x0006A81C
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
			IList list = new ArrayList(certs.Count);
			IList list2 = new ArrayList(certs);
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

		/// Creates a CertPath of the specified type.
		/// This constructor is protected because most users should use
		/// a CertificateFactory to create CertPaths.
		/// @param type the standard name of the type of Certificatesin this path
		// Token: 0x060012D3 RID: 4819 RVA: 0x0006B9E0 File Offset: 0x0006A9E0
		public PkixCertPath(ICollection certificates)
		{
			this.certificates = PkixCertPath.SortCerts(new ArrayList(certificates));
		}

		// Token: 0x060012D4 RID: 4820 RVA: 0x0006BA04 File Offset: 0x0006AA04
		public PkixCertPath(Stream inStream)
			: this(inStream, "PkiPath")
		{
		}

		/// Creates a CertPath of the specified type.
		/// This constructor is protected because most users should use
		/// a CertificateFactory to create CertPaths.
		///
		/// @param type the standard name of the type of Certificatesin this path
		// Token: 0x060012D5 RID: 4821 RVA: 0x0006BA14 File Offset: 0x0006AA14
		public PkixCertPath(Stream inStream, string encoding)
		{
			try
			{
				if (encoding.ToUpper().Equals("PkiPath".ToUpper()))
				{
					Asn1InputStream asn1InputStream = new Asn1InputStream(inStream);
					Asn1Object asn1Object = asn1InputStream.ReadObject();
					if (!(asn1Object is Asn1Sequence))
					{
						throw new CertificateException("input stream does not contain a ASN1 SEQUENCE while reading PkiPath encoded data to load CertPath");
					}
					IEnumerator enumerator = ((Asn1Sequence)asn1Object).GetEnumerator();
					this.certificates = new ArrayList();
					while (enumerator.MoveNext())
					{
						MemoryStream memoryStream = new MemoryStream();
						DerOutputStream derOutputStream = new DerOutputStream(memoryStream);
						derOutputStream.WriteObject((Asn1Encodable)enumerator.Current);
						derOutputStream.Close();
						Stream stream = new MemoryStream(memoryStream.ToArray(), false);
						this.certificates.Insert(0, new X509CertificateParser().ReadCertificate(stream));
					}
				}
				else
				{
					if (!encoding.ToUpper().Equals("PKCS7") && !encoding.ToUpper().Equals("PEM"))
					{
						throw new CertificateException("unsupported encoding: " + encoding);
					}
					this.certificates = new ArrayList();
					X509CertificateParser x509CertificateParser = new X509CertificateParser();
					X509Certificate x509Certificate;
					while ((x509Certificate = x509CertificateParser.ReadCertificate(inStream)) != null)
					{
						this.certificates.Add(x509Certificate);
					}
				}
			}
			catch (IOException ex)
			{
				throw new CertificateException("IOException throw while decoding CertPath:\n" + ex.ToString());
			}
			this.certificates = PkixCertPath.SortCerts(this.certificates);
		}

		/// Returns an iteration of the encodings supported by this
		/// certification path, with the default encoding
		/// first. Attempts to modify the returned Iterator via its
		/// remove method result in an UnsupportedOperationException.
		///
		/// @return an Iterator over the names of the supported encodings (as Strings)
		// Token: 0x1700037B RID: 891
		// (get) Token: 0x060012D6 RID: 4822 RVA: 0x0006BB90 File Offset: 0x0006AB90
		public virtual IEnumerable Encodings
		{
			get
			{
				return new EnumerableProxy(PkixCertPath.certPathEncodings);
			}
		}

		/// Compares this certification path for equality with the specified object.
		/// Two CertPaths are equal if and only if their types are equal and their
		/// certificate Lists (and by implication the Certificates in those Lists)
		/// are equal. A CertPath is never equal to an object that is not a CertPath.<br />
		/// <br />
		/// This algorithm is implemented by this method. If it is overridden, the
		/// behavior specified here must be maintained.
		///
		/// @param other
		///            the object to test for equality with this certification path
		///
		/// @return true if the specified object is equal to this certification path,
		///         false otherwise
		///
		/// @see Object#hashCode() Object.hashCode()
		// Token: 0x060012D7 RID: 4823 RVA: 0x0006BB9C File Offset: 0x0006AB9C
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

		// Token: 0x060012D8 RID: 4824 RVA: 0x0006BC11 File Offset: 0x0006AC11
		public override int GetHashCode()
		{
			return this.Certificates.GetHashCode();
		}

		/// Returns the encoded form of this certification path, using
		/// the default encoding.
		///
		/// @return the encoded bytes
		/// @exception CertificateEncodingException if an encoding error occurs
		// Token: 0x060012D9 RID: 4825 RVA: 0x0006BC20 File Offset: 0x0006AC20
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

		/// Returns the encoded form of this certification path, using
		/// the specified encoding.
		///
		/// @param encoding the name of the encoding to use
		/// @return the encoded bytes
		/// @exception CertificateEncodingException if an encoding error
		/// occurs or the encoding requested is not supported
		// Token: 0x060012DA RID: 4826 RVA: 0x0006BC88 File Offset: 0x0006AC88
		public virtual byte[] GetEncoded(string encoding)
		{
			if (string.Compare(encoding, "PkiPath", true) == 0)
			{
				Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
				for (int i = this.certificates.Count - 1; i >= 0; i--)
				{
					asn1EncodableVector.Add(new Asn1Encodable[] { this.ToAsn1Object((X509Certificate)this.certificates[i]) });
				}
				return this.ToDerEncoded(new DerSequence(asn1EncodableVector));
			}
			if (string.Compare(encoding, "PKCS7", true) == 0)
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
			if (string.Compare(encoding, "PEM", true) == 0)
			{
				MemoryStream memoryStream = new MemoryStream();
				PemWriter pemWriter = new PemWriter(new StreamWriter(memoryStream));
				try
				{
					for (int num2 = 0; num2 != this.certificates.Count; num2++)
					{
						pemWriter.WriteObject(this.certificates[num2]);
					}
					pemWriter.Writer.Close();
				}
				catch (Exception)
				{
					throw new CertificateEncodingException("can't encode certificate for PEM encoded path");
				}
				return memoryStream.ToArray();
			}
			throw new CertificateEncodingException("unsupported encoding: " + encoding);
		}

		/// <summary>
		/// Returns the list of certificates in this certification
		/// path.
		/// </summary>
		// Token: 0x1700037C RID: 892
		// (get) Token: 0x060012DB RID: 4827 RVA: 0x0006BE34 File Offset: 0x0006AE34
		public virtual IList Certificates
		{
			get
			{
				return new ArrayList(this.certificates);
			}
		}

		/// Return a DERObject containing the encoded certificate.
		///
		/// @param cert the X509Certificate object to be encoded
		///
		/// @return the DERObject
		// Token: 0x060012DC RID: 4828 RVA: 0x0006BE44 File Offset: 0x0006AE44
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

		// Token: 0x060012DD RID: 4829 RVA: 0x0006BE80 File Offset: 0x0006AE80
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

		// Token: 0x04000D4D RID: 3405
		internal static readonly IList certPathEncodings = new ArrayList { "PkiPath", "PEM", "PKCS7" };

		// Token: 0x04000D4E RID: 3406
		private IList certificates = new ArrayList();
	}
}
