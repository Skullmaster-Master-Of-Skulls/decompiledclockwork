using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using a;
using a.i;
using a.j;

namespace MailBee.Security
{
	/// <summary>
	/// Provides methods and properties for accessing a digital certificate.
	/// <seealso cref="T:MailBee.Security.CertificateStore" />
	/// <seealso cref="T:MailBee.Security.ClientServerCertificates" />
	/// <seealso cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" />
	/// </summary>
	/// <remarks>
	/// <para><see cref="T:MailBee.Security.Certificate" /> class represents a digital certificate in MailBee.</para>
	/// <para>
	/// Digital certificate is a statement which uses a digital signature to bind together a public key of an entity
	/// with information about this entity. After the trusted organization (also called a certification authority, CA)
	/// has verified the entity, it issues the requested certificate to the entity.
	/// </para>
	/// <para>
	/// Certificates can contain different types of data, such as
	/// the serial number of the certificate, the algorithm used to sign the certificate, the name
	/// of the CA that issued the certificate, the name and public key of the entity requesting the certificate,
	/// and the CA's signature.
	/// </para>
	/// <para><see cref="P:MailBee.Security.Certificate.EmailAddress" /> and <see cref="P:MailBee.Security.Certificate.HasPrivateKey" /> are the most important properties of the certificate.</para>
	/// <note>To use this class, make sure MailBee.NET Security is licensed (MailBee.NET Objects full bundle does include the license).</note>
	/// <note>For Xamarin users: certificates currently work on Windows only. You'll get <see cref="T:System.PlatformNotSupportedException" /> on other platforms on an attempt to create an instance of
	/// <see cref="T:MailBee.Security.Certificate" /> class.</note>
	/// </remarks>
	/// <example>This sample loads the certificate from the specified file and displays its fields.
	/// <code lang="C#">
	/// // To use the code below, import MailBee namespace at the top of your code.
	/// using MailBee.Security;
	///
	/// // The actual code (put it into a method of your class).
	/// Certificate cert = new Certificate(@"C:\Temp\certificate.cer", CertFileType.Cer, null);
	///
	/// Console.WriteLine("Email address: " + cert.EmailAddress);
	/// Console.WriteLine("Private key available: " + cert.HasPrivateKey);
	/// Console.WriteLine("Issued by: " + cert.IssuedBy);
	/// Console.WriteLine("Issued to: " + cert.IssuedTo);
	/// Console.WriteLine("Issuer: " + cert.IssuedBy);
	/// Console.WriteLine("Key algorithm: " + cert.KeyAlgorithmString);
	/// Console.WriteLine("Name: " + cert.Name);
	/// Console.WriteLine("Public key: " + cert.PublicKeyString);
	/// Console.WriteLine("Serial number: " + cert.SerialNumberString);
	/// Console.WriteLine("Subject: " + cert.Subject);
	/// Console.WriteLine("Valid from " + cert.ValidFromDate + " till " + cert.ValidToDate);
	/// </code>
	/// <code lang="VB">
	/// ' To use the code below, import MailBee namespace at the top of your code.
	/// Imports MailBee.Security
	///
	/// ' The actual code (put it into a method of your class).
	/// Dim cert As Certificate = New Certificate("C:\Temp\certificate.cer", CertFileType.Cer, Nothing)
	///
	/// Console.WriteLine("Email address: " &amp; cert.EmailAddress)
	/// Console.WriteLine("Private key available: " &amp; cert.HasPrivateKey.ToString())
	/// Console.WriteLine("Issued by: " &amp; cert.IssuedBy)
	/// Console.WriteLine("Issued to: " &amp; cert.IssuedTo)
	/// Console.WriteLine("Issuer: " &amp; cert.IssuedBy)
	/// Console.WriteLine("Key algorithm: " &amp; cert.KeyAlgorithmString)
	/// Console.WriteLine("Name: " &amp; cert.Name)
	/// Console.WriteLine("Public key: " &amp; cert.PublicKeyString)
	/// Console.WriteLine("Serial number: " &amp; cert.SerialNumberString)
	/// Console.WriteLine("Subject: " &amp; cert.Subject)
	/// Console.WriteLine("Valid from " &amp; cert.ValidFromDate &amp; " till " &amp; cert.ValidToDate)
	/// </code>
	/// </example>
	// Token: 0x020000F9 RID: 249
	public class Certificate : IDisposable
	{
		// Token: 0x06000844 RID: 2116 RVA: 0x00026483 File Offset: 0x00025483
		private Certificate()
		{
			if (Powerup.License == null)
			{
				Powerup.a(null);
			}
			if (!Powerup.License.d())
			{
				throw new MailBeeLicenseException(Powerup.License, typeof(Powerup));
			}
		}

		/// <summary>
		/// Initializes certificate from <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2" /> object.
		/// </summary>
		/// <param name="x509Cert2"><see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2" /> object to initialize certificate from.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="x509Cert2" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x06000845 RID: 2117 RVA: 0x000264C0 File Offset: 0x000254C0
		public Certificate(X509Certificate2 x509Cert2)
			: this()
		{
			if (x509Cert2 == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			this.a = x509Cert2;
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x000264DC File Offset: 0x000254DC
		[SecuritySafeCritical]
		internal Certificate(IntPtr A_0)
			: this()
		{
			try
			{
				this.a = new X509Certificate2(A_0);
			}
			catch (CryptographicException ex)
			{
				throw new MailBeeCertificateParsingException(ex);
			}
			this.c = this.a();
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x00026520 File Offset: 0x00025520
		internal Certificate(string A_0, CertFileType A_1)
			: this(A_0, A_1, null)
		{
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x0002652B File Offset: 0x0002552B
		internal Certificate(byte[] A_0, CertFileType A_1)
			: this(A_0, A_1, null)
		{
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x00026538 File Offset: 0x00025538
		private void b(byte[] A_0, CertFileType A_1, string A_2)
		{
			if (global::a.w.b(A_0, 0, A_0.Length, Encoding.ASCII.GetBytes("-----BEGIN CERTIFICATE-----")) == 0)
			{
				A_0 = global::a.w.b(A_0, 0, A_0.Length, Encoding.ASCII.GetBytes("-----BEGIN CERTIFICATE-----"), new byte[0]);
				A_0 = global::a.w.b(A_0, 0, A_0.Length, Encoding.ASCII.GetBytes("-----END CERTIFICATE-----"), new byte[0]);
				A_0 = global::a.i.h.b(A_0);
			}
			this.a(A_0, A_1, A_2);
		}

		/// <summary>
		/// Loads the certificate from a file and returns it as <see cref="T:MailBee.Security.Certificate" /> object.
		/// </summary>
		/// <param name="filename">The path to the certificate file.</param>
		/// <param name="fileType">The certificate file type.</param>
		/// <param name="pfxFilePassword">The .PFX (.P12, PKCS #12) file password, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if <paramref name="fileType" /> is not <see cref="T:MailBee.Security.CertFileType">Pfx</see>.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">The specified file can not be opened or read.</exception>
		/// <exception cref="T:MailBee.Security.MailBeeCertificateParsingException"><paramref name="filename" /> does not designate the certificate of the specified type.</exception>
		/// <exception cref="T:MailBee.Security.MailBeeCertificateWin32Exception">Win32 returned an error during processing the certificate data.</exception>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET Security Powerup not licensed.</exception>
		// Token: 0x0600084A RID: 2122 RVA: 0x000265B4 File Offset: 0x000255B4
		public Certificate(string filename, CertFileType fileType, string pfxFilePassword)
			: this()
		{
			if (filename == null || filename == string.Empty)
			{
				throw new MailBeeInvalidArgumentException(22);
			}
			byte[] array = global::a.ap.e(filename);
			this.b(array, fileType, pfxFilePassword);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Security.Certificate.#ctor(System.String,MailBee.Security.CertFileType,System.String)" />.
		/// </summary>
		/// <param name="filename">The path to the certificate file.</param>
		/// <param name="fileType">The certificate file type.</param>
		/// <param name="pfxFilePassword">The .PFX (.P12, PKCS #12) file password, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if <paramref name="fileType" /> is not <see cref="T:MailBee.Security.CertFileType">Pfx</see>.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is the <see cref="T:MailBee.Security.Certificate" /> object.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">The specified file can not be opened or read.</exception>
		/// <exception cref="T:MailBee.Security.MailBeeCertificateParsingException"><paramref name="filename" /> does not designate the certificate of the specified type.</exception>
		/// <exception cref="T:MailBee.Security.MailBeeCertificateWin32Exception">Win32 returned an error during processing the certificate data.</exception>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET Security Powerup not licensed.</exception>
		// Token: 0x0600084B RID: 2123 RVA: 0x000265F0 File Offset: 0x000255F0
		public static Task<Certificate> LoadFromFileAsync(string filename, CertFileType fileType, string pfxFilePassword)
		{
			Certificate.c c;
			c.c = filename;
			c.d = fileType;
			c.e = pfxFilePassword;
			c.b = AsyncTaskMethodBuilder<Certificate>.Create();
			c.a = -1;
			AsyncTaskMethodBuilder<Certificate> asyncTaskMethodBuilder = c.b;
			asyncTaskMethodBuilder.Start<Certificate.c>(ref c);
			return c.b.Task;
		}

		/// <summary>
		/// Loads the certificate from binary data and returns it as <see cref="T:MailBee.Security.Certificate" /> object.
		/// </summary>
		/// <param name="bytes">Binary content of the certificate data.</param>
		/// <param name="fileType">The format of the certificate data.</param>
		/// <param name="pfxFilePassword">The .PFX (PKCS #12) file password, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if <paramref name="fileType" /> is not <see cref="T:MailBee.Security.CertFileType">Pfx</see>.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="bytes" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.Security.MailBeeCertificateParsingException"><paramref name="bytes" /> is not a certificate data of the specified format.</exception>
		/// <exception cref="T:MailBee.Security.MailBeeCertificateWin32Exception">Win32 returned an error during during processing the certificate data.</exception>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET Security Powerup not licensed.</exception>
		// Token: 0x0600084C RID: 2124 RVA: 0x00026645 File Offset: 0x00025645
		public Certificate(byte[] bytes, CertFileType fileType, string pfxFilePassword)
			: this()
		{
			if (bytes == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			this.a(bytes, fileType, pfxFilePassword);
		}

		// Token: 0x17000298 RID: 664
		// (set) Token: 0x0600084D RID: 2125 RVA: 0x00026661 File Offset: 0x00025661
		internal bool NameMismatch
		{
			set
			{
				this.f = value;
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x0600084E RID: 2126 RVA: 0x0002666A File Offset: 0x0002566A
		internal IntPtr Handle
		{
			[SecuritySafeCritical]
			get
			{
				return this.a.Handle;
			}
		}

		/// <summary>
		/// Gets the serial number of the X.509-formatted certificate as a byte array.
		/// <seealso cref="P:MailBee.Security.Certificate.SerialNumberString" />
		/// <seealso cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" />
		/// </summary>
		/// <value>A byte array representation of the certificate serial number.</value>
		// Token: 0x1700029A RID: 666
		// (get) Token: 0x0600084F RID: 2127 RVA: 0x00026677 File Offset: 0x00025677
		public byte[] SerialNumber
		{
			get
			{
				return this.a.GetSerialNumber();
			}
		}

		/// <summary>
		/// Gets the serial number of the X.509-formatted certificate as a string.
		/// <seealso cref="P:MailBee.Security.Certificate.SerialNumber" />
		/// <seealso cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" />
		/// </summary>
		/// <value>A string containing hexadecimal serial number of a digital certificate.</value>
		/// <example>The example is available in <see cref="T:MailBee.Security.Certificate" /> topic.</example>
		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000850 RID: 2128 RVA: 0x00026684 File Offset: 0x00025684
		public string SerialNumberString
		{
			get
			{
				return this.a.GetSerialNumberString();
			}
		}

		/// <summary>
		/// Gets the information about cryptographic algorithm used to sign the certificate.
		/// <seealso cref="T:MailBee.Security.Algorithm" />
		/// <seealso cref="P:MailBee.Security.Certificate.KeyAlgorithmString" />
		/// </summary>
		/// <value>Object of <see cref="T:MailBee.Security.Algorithm" /> class representing information about the signature algorithm.</value>
		/// <example>This sample loads a certificate from the specified file and displays information about it.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespace at the top of your code
		/// using MailBee.Security;
		///
		/// // The actual code (put it into a method of your class)
		/// Certificate cert = new Certificate(@"C:\Temp\certificate.cer", CertFileType.Cer, null);
		///
		/// Console.WriteLine("Key algorithm name: " + cert.SignatureAlgorithm.Name);
		/// Console.WriteLine("Key algorithm OID: " + cert.SignatureAlgorithm.Oid);
		/// Console.WriteLine("Key algorithm ID: " + cert.SignatureAlgorithm.ID);
		/// Console.WriteLine("Key algorithm bit length: " + cert.SignatureAlgorithm.BitLength);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespace at the top of your code
		/// Imports MailBee.Security
		///
		/// ' The actual code (put it into a method of your class)
		/// Dim cert As Certificate = New Certificate("C:\Temp\certificate.cer", CertFileType.Cer, Nothing)
		///
		/// Console.WriteLine("Key algorithm name: " &amp; cert.SignatureAlgorithm.Name)
		/// Console.WriteLine("Key algorithm OID: " &amp; cert.SignatureAlgorithm.Oid)
		/// Console.WriteLine("Key algorithm ID: " &amp; cert.SignatureAlgorithm.ID.ToString())
		/// Console.WriteLine("Key algorithm bit length: " &amp; cert.SignatureAlgorithm.BitLength.ToString())
		/// </code>
		/// </example>
		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000851 RID: 2129 RVA: 0x00026691 File Offset: 0x00025691
		public Algorithm SignatureAlgorithm
		{
			get
			{
				return this.c;
			}
		}

		/// <summary>
		/// Gets a string containing OID of algorithm used to generate a public key of X.509 certificate.
		/// <seealso cref="P:MailBee.Security.Algorithm.Oid" />
		/// <seealso cref="P:MailBee.Security.Certificate.SignatureAlgorithm" />
		/// <seealso cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" />
		/// </summary>
		/// <value>An <see cref="T:MailBee.Security.Algorithm" /> object containing the information about the cryptographic key.</value>
		/// <remarks>To know more about OID, refer to <see cref="P:MailBee.Security.Algorithm.Oid">Algorithm.Oid</see> property.</remarks>
		/// <example>The example is available in <see cref="T:MailBee.Security.Certificate" /> topic.</example>
		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000852 RID: 2130 RVA: 0x00026699 File Offset: 0x00025699
		public string KeyAlgorithmString
		{
			get
			{
				return this.a.GetKeyAlgorithm();
			}
		}

		/// <summary>
		/// Gets the name of the certification authority which issued this X.509 certificate.
		/// <seealso cref="P:MailBee.Security.Certificate.IssuedTo" />
		/// <seealso cref="P:MailBee.Security.Certificate.IssuedBy" />
		/// <seealso cref="M:MailBee.Security.CertificateStore.FindCertificates(System.String,MailBee.Security.CertificateFields)" />
		/// <seealso cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" />
		/// </summary>
		/// <value>A string containing the name of certification authority which issued the certificate.</value>
		/// <remarks>
		/// The developer can perform search over this property value during searching for certificates in a certificate store using
		/// <see cref="M:MailBee.Security.CertificateStore.FindCertificates(System.String,MailBee.Security.CertificateFields)" /> method.
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Security.Certificate" /> topic.</example>
		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000853 RID: 2131 RVA: 0x000266A6 File Offset: 0x000256A6
		public string IssuerDetails
		{
			get
			{
				return this.a.Issuer;
			}
		}

		/// <summary>
		/// Gets the name of the entity this certificate was issued to.
		/// <seealso cref="P:MailBee.Security.Certificate.IssuerDetails" />
		/// <seealso cref="P:MailBee.Security.Certificate.IssuedBy" />
		/// <seealso cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" />
		/// </summary>
		/// <value>A string containing the name of a person/organization whom the certificate was issued to.</value>
		/// <remarks>
		/// To get the information about X.509 certificate issuer, the developer can use the <see cref="P:MailBee.Security.Certificate.IssuerDetails" />
		/// or <see cref="P:MailBee.Security.Certificate.IssuedBy" /> property.
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Security.Certificate" /> topic.</example>
		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000854 RID: 2132 RVA: 0x000266B4 File Offset: 0x000256B4
		public string IssuedTo
		{
			get
			{
				string[] array = this.a.Subject.Split(new char[] { ',' });
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split(new char[] { '=' });
					if (array2[0].Trim().ToUpper() == "CN" && array2.Length > 1)
					{
						return array2[1].Trim();
					}
				}
				return string.Empty;
			}
		}

		/// <summary>
		/// Gets the name of the certification authority that issued the X.509 certificate.
		/// <seealso cref="P:MailBee.Security.Certificate.IssuedTo" />
		/// <seealso cref="P:MailBee.Security.Certificate.IssuerDetails" />
		/// <seealso cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" />
		/// </summary>
		/// <remarks>
		/// <para>
		/// To get more detailed information about X.509 certificate issuer, the developer can use the <see cref="P:MailBee.Security.Certificate.IssuerDetails" />
		/// property.
		/// </para>
		/// <para>
		/// Also, the <see cref="P:MailBee.Security.Certificate.IssuedBy" /> property can be used to determine whom this X.509 certificate was issued by.
		/// </para>
		/// </remarks>
		/// <value>A string containing the name of certificate authority that issued the certificate.</value>
		/// <example>The example is available in <see cref="T:MailBee.Security.Certificate" /> class documentation.</example>
		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000855 RID: 2133 RVA: 0x0002672C File Offset: 0x0002572C
		public string IssuedBy
		{
			get
			{
				string[] array = this.a.Issuer.Split(new char[] { ',' });
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split(new char[] { '=' });
					if (array2[0].Trim().ToUpper() == "CN" && array2.Length > 1)
					{
						return array2[1].Trim();
					}
				}
				return string.Empty;
			}
		}

		/// <summary>
		/// Gets the details about the principal to which the certificate was issued.
		/// <seealso cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" />
		/// </summary>
		/// <value>A string containing the name of the principal the certificate was issued to.</value>
		/// <example>The example is available in <see cref="T:MailBee.Security.Certificate" /> topic.</example>
		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000856 RID: 2134 RVA: 0x000267A4 File Offset: 0x000257A4
		public string Name
		{
			get
			{
				return this.a.Subject;
			}
		}

		/// <summary>
		/// Gets the date the certificate is valid from.
		/// <seealso cref="P:MailBee.Security.Certificate.ValidToDate" />
		/// </summary>
		/// <value>A <see cref="T:System.DateTime" /> value representing the date from which the certificate gets no longer valid, or <see cref="F:System.DateTime.MinValue" /> if the date could not be parsed.</value>
		/// <exception cref="T:MailBee.MailBeeDateParsingException">A date parsing error occurred and <see cref="P:MailBee.Security.Certificate.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <example>The example is available in <see cref="T:MailBee.Security.Certificate" /> topic.</example>
		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000857 RID: 2135 RVA: 0x000267B1 File Offset: 0x000257B1
		public DateTime ValidFromDate
		{
			get
			{
				return this.a.NotBefore;
			}
		}

		/// <summary>
		/// Gets the date the certificate certificate is no longer valid from.
		/// <seealso cref="P:MailBee.Security.Certificate.ValidFromDate" />
		/// </summary>
		/// <value>A <see cref="T:System.DateTime" /> value representing the date when the certificate expires and becomes no longer valid, or <see cref="F:System.DateTime.MinValue" /> if the date could not be parsed.</value>
		/// <exception cref="T:MailBee.MailBeeDateParsingException">A date parsing error occurred and <see cref="P:MailBee.Security.Certificate.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <example>The example is available in <see cref="T:MailBee.Security.Certificate" /> topic.</example>
		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000858 RID: 2136 RVA: 0x000267BE File Offset: 0x000257BE
		public DateTime ValidToDate
		{
			get
			{
				return this.a.NotAfter;
			}
		}

		/// <summary>
		/// Gets the subject of X.509 certificate.
		/// </summary>
		/// <value>A string containing the certificate subject.</value>
		/// <example>The example is available in <see cref="T:MailBee.Security.Certificate" /> topic.</example>
		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000859 RID: 2137 RVA: 0x000267CC File Offset: 0x000257CC
		public string Subject
		{
			get
			{
				string[] array = this.a.SubjectName.Decode(X500DistinguishedNameFlags.None).Split(new char[] { ',' });
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].IndexOf('=') != -1)
					{
						array[i] = array[i].Split(new char[] { '=' })[1].Trim();
					}
				}
				return string.Join(", ", array);
			}
		}

		/// <summary>
		/// Gets the subject's alternative name of X.509 certificate.
		/// </summary>
		/// <value>A string containing the certificate subject's alternative name.</value>
		/// <remarks>This property returns a null reference (<b>Nothing</b> in Visual Basic) in .NET 1.1 version as
		/// it's only supported from .NET 2.0 and above.</remarks>
		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x0600085A RID: 2138 RVA: 0x00026840 File Offset: 0x00025840
		public string SubjectAlternativeName
		{
			get
			{
				if (this.a.Extensions != null)
				{
					foreach (X509Extension x509Extension in this.a.Extensions)
					{
						if (x509Extension.Oid != null && x509Extension.Oid.Value == "2.5.29.17")
						{
							return x509Extension.Format(true);
						}
					}
				}
				return null;
			}
		}

		/// <summary>
		/// Gets a public key for X.509 certificate as a byte array.
		/// <seealso cref="P:MailBee.Security.Certificate.PublicKeyString" />
		/// <seealso cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" />
		/// </summary>
		/// <value>A public key as an array of bytes.</value>
		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x0600085B RID: 2139 RVA: 0x000268A4 File Offset: 0x000258A4
		public byte[] PublicKey
		{
			get
			{
				return this.a.GetPublicKey();
			}
		}

		/// <summary>
		/// Gets a string containing a public key for X.509 certificate.
		/// <seealso cref="P:MailBee.Security.Certificate.PublicKey" />
		/// <seealso cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" />
		/// </summary>
		/// <value>A string containing the hexadecimal public key.</value>
		/// <example>The example is available in <see cref="T:MailBee.Security.Certificate" /> topic.</example>
		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x0600085C RID: 2140 RVA: 0x000268B1 File Offset: 0x000258B1
		public string PublicKeyString
		{
			get
			{
				return this.a.GetPublicKeyString();
			}
		}

		/// <summary>
		/// Gets the certificate as <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> object.
		/// </summary>
		/// <value>An <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" /> object which represents the certificate.</value>
		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x0600085D RID: 2141 RVA: 0x000268BE File Offset: 0x000258BE
		public X509Certificate2 AsX509Certificate
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets the raw X.509 certificate data as a byte array.
		/// <seealso cref="T:System.Security.Cryptography.X509Certificates.X509Certificate" />
		/// </summary>
		/// <value>The certificate as an array of bytes.</value>
		/// <example>
		/// <para>
		/// This sample selects the first certificate from the system store called "MY"
		/// ("Personal" tab of Certificates dialog in Internet Explorer) and saves the certificate
		/// raw data into the specified file to disk.
		/// </para>
		/// <note> To save the certificate to disk, this sample uses standard binary writer for demonstration purposes only.
		/// The developer can call the <see cref="M:MailBee.Security.Certificate.SaveToFile(System.String,MailBee.Security.CertFileType,System.String)" /> method to save the certificate to disk.</note>
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespace at the top of your code.
		/// using System.IO;
		/// using MailBee.Security;
		///
		/// // The actual code (put it into a method of your class).
		/// CertificateStore store = new CertificateStore(CertificateStore.Personal, CertStoreType.System, null);
		/// CertificateCollection collection = store.GetAllCertificates();
		/// if (collection.Count &gt; 0)
		/// {
		/// 	Certificate cert = collection[0];
		/// 	using (BinaryWriter bw = new BinaryWriter(File.Open(@"C:\Temp\newcert.cer", FileMode.Create)))
		/// 	{
		/// 		bw.Write(cert.RawData);
		/// 		bw.Flush();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespace at the top of your code.
		/// Imports System.IO
		/// Imports MailBee.Security
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim store As CertificateStore = New CertificateStore(CertificateStore.Personal, CertStoreType.System, Nothing)
		/// Dim collection As CertificateCollection = store.GetAllCertificates()
		///
		/// If collection.Count &gt; 0 Then
		/// 	Dim cert As Certificate = collection(0)
		/// 	Dim bw As New BinaryWriter(File.Open("C:\Temp\newcert.cer", FileMode.Create))
		///
		/// 	bw.Write(cert.RawData)
		/// 	bw.Flush()
		/// End If
		/// </code>
		/// </example>
		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x0600085E RID: 2142 RVA: 0x000268C6 File Offset: 0x000258C6
		public byte[] RawData
		{
			get
			{
				return this.a.GetRawCertData();
			}
		}

		/// <summary>
		/// Gets the e-mail address of the certificate principal.
		/// <seealso cref="P:MailBee.Security.Certificate.Name" />
		/// <seealso cref="P:MailBee.Security.Certificate.Subject" />
		/// </summary>
		/// <value>A string containing the e-mail address of the certificate principal.</value>
		/// <remarks>With regard to using certificates in e-mail area, <see cref="P:MailBee.Security.Certificate.EmailAddress" />
		/// is the most important field of the certificate.</remarks>
		/// <example>The example is available in <see cref="T:MailBee.Security.Certificate" /> topic.</example>
		// Token: 0x170002AA RID: 682
		// (get) Token: 0x0600085F RID: 2143 RVA: 0x000268D4 File Offset: 0x000258D4
		public string EmailAddress
		{
			get
			{
				string[] array = this.a.Subject.Split(new char[] { ',' });
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split(new char[] { '=' });
					if (array2[0].Trim().ToUpper() == "E" && array2.Length > 1)
					{
						return array2[1].Trim();
					}
				}
				if (this.SubjectAlternativeName != null)
				{
					array = this.SubjectAlternativeName.Split(new char[] { '\n' });
					for (int j = 0; j < array.Length; j++)
					{
						string[] array3 = array[j].Split(new char[] { '=' });
						if (array3[0].Trim().ToUpper() == "RFC822 NAME" && array3.Length > 1)
						{
							return array3[1].Trim();
						}
					}
				}
				return string.Empty;
			}
		}

		/// <summary>
		/// Gets whether the certificate has a private key.
		/// <seealso cref="P:MailBee.Security.Certificate.PublicKey" />
		/// </summary>
		/// <value><b>true</b> if certificate includes the private key; otherwise, <b>false</b>.</value>
		/// <remarks>Certificates with private key can be using for all S/MIME operations (signing, encryption,
		/// checking a signature, decryption). Public
		/// certificates (without private key) can only be used for encryption and checking a signature.</remarks>
		/// <example>The example is available in <see cref="T:MailBee.Security.Certificate" /> topic.</example>
		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000860 RID: 2144 RVA: 0x000269B9 File Offset: 0x000259B9
		public bool HasPrivateKey
		{
			get
			{
				return this.a.HasPrivateKey;
			}
		}

		/// <summary>
		/// Gets the thumbprint of a certificate.
		/// </summary>
		/// <value>A string containing the thumbprint of the certificate.</value>
		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x000269C6 File Offset: 0x000259C6
		public string Thumbprint
		{
			get
			{
				return this.a.Thumbprint;
			}
		}

		/// <summary>
		/// Gets or sets whether the object will throw exceptions on errors. 
		/// </summary>
		/// <value>A bool value indicating whether the object will throw exceptions
		/// on errors. The default value is <b>true</b>.</value>
		/// <remarks>When exceptions are disabled and an error occurs, the object methods return <b>false</b>
		/// (or a null reference (<b>Nothing</b> in Visual Basic) if the method normally returns
		/// an object). You can use <see cref="P:MailBee.Security.Certificate.LastResult" /> members to get more information about the error.
		/// <note>
		/// Even if this property is set to <b>false</b>, the exceptions which occur
		/// due to errors in MailBee.NET usage will still be thrown.
		/// <para>
		/// Typical example of such errors is passing invalid arguments to methods. Such exceptions
		/// indicate programming errors in the application being developed, and thus cannot be supressed.
		/// </para>
		/// </note>
		/// </remarks>
		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000862 RID: 2146 RVA: 0x000269D3 File Offset: 0x000259D3
		// (set) Token: 0x06000863 RID: 2147 RVA: 0x000269DB File Offset: 0x000259DB
		public bool ThrowExceptions
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		/// <summary>
		/// Gets a numeric code of the last error.
		/// <seealso cref="P:MailBee.Security.Certificate.ThrowExceptions" />
		/// </summary>
		/// <value>An integer value containing a numeric code of the last error. The default value is 0.</value>
		/// <remarks>The error code is one of constants defined in <see cref="T:MailBee.ErrorCodes" /> class.</remarks>
		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000864 RID: 2148 RVA: 0x000269E4 File Offset: 0x000259E4
		public int LastResult
		{
			get
			{
				return this.e;
			}
		}

		/// <summary>
		/// Saves the certificate into a file on disk.
		/// <seealso cref="M:MailBee.Security.Certificate.#ctor(System.String,MailBee.Security.CertFileType,System.String)" />
		/// <seealso cref="M:MailBee.Security.Certificate.#ctor(System.Byte[],MailBee.Security.CertFileType,System.String)" />
		/// </summary>
		/// <param name="filename">The path to the file.</param>
		/// <param name="fileType">The format of the file to save.</param>
		/// <param name="pfxPassword">PFX password if <paramref name="fileType" /> is <see cref="F:MailBee.Security.CertFileType.Pfx" />,
		/// or a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns><b>true</b> if the certificate was successfully saved to disk; otherwise, false.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">The specified file can not be written to.</exception>
		/// <exception cref="T:MailBee.Security.MailBeeCertificateWin32Exception">Win32 returned an error during during processing the certificate data.</exception>
		// Token: 0x06000865 RID: 2149 RVA: 0x000269EC File Offset: 0x000259EC
		public bool SaveToFile(string filename, CertFileType fileType, string pfxPassword)
		{
			if (filename == null || filename == string.Empty)
			{
				this.e = 22;
				throw new MailBeeInvalidArgumentException(this.e);
			}
			this.e = 0;
			if (fileType == CertFileType.P7b)
			{
				return this.a(filename);
			}
			if (fileType != CertFileType.Pfx)
			{
				return this.b(filename);
			}
			return this.a(filename, pfxPassword);
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x00026A48 File Offset: 0x00025A48
		private Task<bool> d(string A_0)
		{
			Certificate.a a;
			a.c = this;
			a.d = A_0;
			a.b = AsyncTaskMethodBuilder<bool>.Create();
			a.a = -1;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = a.b;
			asyncTaskMethodBuilder.Start<Certificate.a>(ref a);
			return a.b.Task;
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x00026A98 File Offset: 0x00025A98
		private Task<bool> c(string A_0)
		{
			Certificate.d d;
			d.c = this;
			d.d = A_0;
			d.b = AsyncTaskMethodBuilder<bool>.Create();
			d.a = -1;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = d.b;
			asyncTaskMethodBuilder.Start<Certificate.d>(ref d);
			return d.b.Task;
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x00026AE8 File Offset: 0x00025AE8
		private Task<bool> b(string A_0, string A_1)
		{
			Certificate.b b;
			b.c = this;
			b.e = A_0;
			b.d = A_1;
			b.b = AsyncTaskMethodBuilder<bool>.Create();
			b.a = -1;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = b.b;
			asyncTaskMethodBuilder.Start<Certificate.b>(ref b);
			return b.b.Task;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Security.Certificate.SaveToFile(System.String,MailBee.Security.CertFileType,System.String)" />.
		/// </summary>
		/// <param name="filename">The path to the file.</param>
		/// <param name="fileType">The format of the file to save.</param>
		/// <param name="pfxPassword">PFX password if <paramref name="fileType" /> is <see cref="F:MailBee.Security.CertFileType.Pfx" />,
		/// or a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the certificate was successfully saved to disk; otherwise, false.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">The specified file can not be written to.</exception>
		/// <exception cref="T:MailBee.Security.MailBeeCertificateWin32Exception">Win32 returned an error during during processing the certificate data.</exception>
		// Token: 0x06000869 RID: 2153 RVA: 0x00026B40 File Offset: 0x00025B40
		public Task<bool> SaveToFileAsync(string filename, CertFileType fileType, string pfxPassword)
		{
			if (filename == null || filename == string.Empty)
			{
				this.e = 22;
				throw new MailBeeInvalidArgumentException(this.e);
			}
			this.e = 0;
			if (fileType == CertFileType.P7b)
			{
				return this.c(filename);
			}
			if (fileType != CertFileType.Pfx)
			{
				return this.d(filename);
			}
			return this.b(filename, pfxPassword);
		}

		/// <summary>
		/// Checks if the certificate is valid.
		/// <seealso cref="T:MailBee.Security.CertificateValidationFlags" />
		/// </summary>
		/// <returns>A bitwise combination of <see cref="T:MailBee.Security.CertificateValidationFlags" /> indicating criteria the validation failed for,
		/// or <see cref="F:MailBee.Security.CertificateValidationFlags.None" /> if the certificate is valid.</returns>
		/// <exception cref="T:MailBee.Security.MailBeeCertificateWin32Exception">Win32 returned an error during during processing the certificate data.</exception>
		/// <remarks>You may get <see cref="F:MailBee.Security.CertificateValidationFlags.IsUntrustedRoot" /> value returned by this method
		/// even if you know the certificate is trusted. This may happen if the certification authority (CA) which issued the given
		/// certificate is not present in the system CA store. This often happens with ASP.NET applications
		/// because ASP.NET user by default has only a few CA's in its system store. You can either add more CA's there
		/// or export your CA (one or more) into a file and use it as an extra store. See <see cref="M:MailBee.Security.Certificate.Validate(MailBee.Security.CertificateStore)" /> overload or
		/// ASP.NET S/MIME demo projects shipped with the product for more details.
		/// </remarks>
		/// <example>This sample loads the certificate store from disk and validates all the certificates contained in this store.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespace at the top of your code.
		/// using System;
		/// using MailBee.Security;
		///
		/// // The actual code (put it into a method of your class).
		/// CertificateStore store = new CertificateStore(@"C:\Temp\certificate.p7b", CertStoreType.PublicFile, null);
		/// CertificateCollection coll = store.GetAllCertificates();
		///
		/// foreach (Certificate cert in coll)
		/// {
		/// 	Console.WriteLine(cert.Name);
		/// 	CertificateValidationFlags status = cert.Validate();
		/// 	if (status != CertificateValidationFlags.None)
		/// 	{
		/// 		Console.WriteLine("Untrusted");
		/// 		if ((status &amp; CertificateValidationFlags.IsNotTimeValid) &gt; 0)
		/// 		{
		/// 			Console.WriteLine("Certificate expired!");
		/// 		}
		/// 	}
		/// 	else
		/// 	{
		/// 		Console.WriteLine("Trusted");
		/// 	}
		/// 	Console.WriteLine("--------------------------------");
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespace at the top of your code.
		/// Imports MailBee.Security
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim store As CertificateStore = New CertificateStore("C:\Temp\certificate.p7b", CertStoreType.PublicFile, Nothing)
		/// Dim coll As CertificateCollection = store.GetAllCertificates()
		///
		/// For Each cert As Certificate In coll
		/// 	Console.WriteLine(cert.Name)
		/// 	Dim status As CertificateValidationFlags = cert.Validate()
		///
		/// 	If status &lt;&gt; CertificateValidationFlags.None Then
		/// 		Console.WriteLine("Untrusted")
		/// 		If ((status And CertificateValidationFlags.IsNotTimeValid) &gt; 0) Then
		/// 			Console.WriteLine("Certificate expired!")
		/// 		End If
		/// 	Else
		/// 		Console.WriteLine("Trusted")
		/// 	End If
		/// 	Console.WriteLine("--------------------------------")
		/// Next
		/// </code>
		/// </example>
		// Token: 0x0600086A RID: 2154 RVA: 0x00026B9A File Offset: 0x00025B9A
		public CertificateValidationFlags Validate()
		{
			return this.Validate(null);
		}

		/// <summary>
		/// Checks if the certificate is valid.
		/// <seealso cref="T:MailBee.Security.CertificateValidationFlags" />
		/// </summary>
		/// <param name="extraStore">A reference to the additional store of certification authorities,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if only the system store should be used.</param>
		/// <returns>A bitwise combination of <see cref="T:MailBee.Security.CertificateValidationFlags" /> indicating criteria the validation failed for,
		/// or <see cref="F:MailBee.Security.CertificateValidationFlags.None" /> if the certificate is valid.</returns>
		/// <exception cref="T:MailBee.Security.MailBeeCertificateWin32Exception">Win32 returned an error during during processing the certificate data.</exception>
		/// <remarks>You may get <see cref="F:MailBee.Security.CertificateValidationFlags.IsUntrustedRoot" /> value returned by this method
		/// even if you know the certificate is trusted. This may happen if the certification authority (CA) which issued the given
		/// certificate is not present in the system CA store. This often happens with ASP.NET applications
		/// because ASP.NET user by default has only a few CA's in its system store. You can either add more CA's there
		/// or export your CA (one or more) into a file and use it as <paramref name="extraStore" />.
		/// See ASP.NET S/MIME demo projects shipped with the product for more details.</remarks>
		// Token: 0x0600086B RID: 2155 RVA: 0x00026BA4 File Offset: 0x00025BA4
		[SecuritySafeCritical]
		public CertificateValidationFlags Validate(CertificateStore extraStore)
		{
			CertificateValidationFlags certificateValidationFlags = (this.f ? CertificateValidationFlags.NameMismatch : CertificateValidationFlags.None);
			if (extraStore == null)
			{
				X509Chain x509Chain = new X509Chain();
				try
				{
					x509Chain.Build(this.AsX509Certificate);
				}
				catch (CryptographicException ex)
				{
					throw new MailBeeCertificateException(35, ex);
				}
				foreach (X509ChainStatus x509ChainStatus in x509Chain.ChainStatus)
				{
					if ((x509ChainStatus.Status & X509ChainStatusFlags.NotTimeValid) == X509ChainStatusFlags.NotTimeValid)
					{
						certificateValidationFlags |= CertificateValidationFlags.IsNotTimeValid;
					}
					else if ((x509ChainStatus.Status & X509ChainStatusFlags.NotTimeNested) == X509ChainStatusFlags.NotTimeNested)
					{
						certificateValidationFlags |= CertificateValidationFlags.IsNotTimeNested;
					}
					else if ((x509ChainStatus.Status & X509ChainStatusFlags.Revoked) == X509ChainStatusFlags.Revoked)
					{
						certificateValidationFlags |= CertificateValidationFlags.IsRevoked;
					}
					else if ((x509ChainStatus.Status & X509ChainStatusFlags.NotSignatureValid) == X509ChainStatusFlags.NotSignatureValid)
					{
						certificateValidationFlags |= CertificateValidationFlags.IsNotSignatureValid;
					}
					else if ((x509ChainStatus.Status & X509ChainStatusFlags.NotValidForUsage) == X509ChainStatusFlags.NotValidForUsage)
					{
						certificateValidationFlags |= CertificateValidationFlags.IsNotValidForUsage;
					}
					else if ((x509ChainStatus.Status & X509ChainStatusFlags.UntrustedRoot) == X509ChainStatusFlags.UntrustedRoot)
					{
						certificateValidationFlags |= CertificateValidationFlags.IsUntrustedRoot;
					}
					else if ((x509ChainStatus.Status & X509ChainStatusFlags.RevocationStatusUnknown) == X509ChainStatusFlags.RevocationStatusUnknown)
					{
						certificateValidationFlags |= CertificateValidationFlags.RevocationStatusUnknown;
					}
					else if ((x509ChainStatus.Status & X509ChainStatusFlags.Cyclic) == X509ChainStatusFlags.Cyclic)
					{
						certificateValidationFlags |= CertificateValidationFlags.IsCyclic;
					}
					else if ((x509ChainStatus.Status & X509ChainStatusFlags.PartialChain) == X509ChainStatusFlags.PartialChain)
					{
						certificateValidationFlags |= CertificateValidationFlags.IsPartialChain;
					}
					else if ((x509ChainStatus.Status & X509ChainStatusFlags.CtlNotTimeValid) == X509ChainStatusFlags.CtlNotTimeValid)
					{
						certificateValidationFlags |= CertificateValidationFlags.IsNotTimeValidCtl;
					}
					else if ((x509ChainStatus.Status & X509ChainStatusFlags.CtlNotSignatureValid) == X509ChainStatusFlags.CtlNotSignatureValid)
					{
						certificateValidationFlags |= CertificateValidationFlags.IsNotSignatureValidCtl;
					}
					else if ((x509ChainStatus.Status & X509ChainStatusFlags.CtlNotValidForUsage) == X509ChainStatusFlags.CtlNotValidForUsage)
					{
						certificateValidationFlags |= CertificateValidationFlags.IsNotValidForUsageCtl;
					}
				}
				return certificateValidationFlags;
			}
			IntPtr zero = IntPtr.Zero;
			IntPtr intPtr = IntPtr.Zero;
			global::a.j.x x = default(global::a.j.x);
			global::a.j.au au = default(global::a.j.au);
			global::a.j.o o = default(global::a.j.o);
			uint num = 0U;
			x.a = 0U;
			x.b = IntPtr.Zero;
			au.a = 0U;
			au.b = x;
			o.a = (uint)Marshal.SizeOf(o);
			o.b = au;
			try
			{
				intPtr = Marshal.AllocHGlobal((int)o.a);
				Marshal.StructureToPtr(o, intPtr, true);
				if (global::a.j.ab.c.CertGetCertificateChain(IntPtr.Zero, this.Handle, IntPtr.Zero, (extraStore == null) ? IntPtr.Zero : extraStore.Handle, intPtr, num, IntPtr.Zero, ref zero) == 0)
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					this.e = 1102;
					if (this.d)
					{
						throw new MailBeeCertificateWin32Exception(lastWin32Error);
					}
				}
				global::a.j.ah ah = (global::a.j.ah)Marshal.PtrToStructure(zero, typeof(global::a.j.ah));
				if ((ah.b.a & 1U) > 0U)
				{
					certificateValidationFlags |= CertificateValidationFlags.IsNotTimeValid;
				}
				if ((ah.b.a & 2U) > 0U)
				{
					certificateValidationFlags |= CertificateValidationFlags.IsNotTimeNested;
				}
				if ((ah.b.a & 4U) > 0U)
				{
					certificateValidationFlags |= CertificateValidationFlags.IsRevoked;
				}
				if ((ah.b.a & 8U) > 0U)
				{
					certificateValidationFlags |= CertificateValidationFlags.IsNotSignatureValid;
				}
				if ((ah.b.a & 16U) > 0U)
				{
					certificateValidationFlags |= CertificateValidationFlags.IsNotValidForUsage;
				}
				if ((ah.b.a & 32U) > 0U)
				{
					certificateValidationFlags |= CertificateValidationFlags.IsUntrustedRoot;
				}
				if ((ah.b.a & 64U) > 0U)
				{
					certificateValidationFlags |= CertificateValidationFlags.RevocationStatusUnknown;
				}
				if ((ah.b.a & 128U) > 0U)
				{
					certificateValidationFlags |= CertificateValidationFlags.IsCyclic;
				}
				if ((ah.b.a & 65536U) > 0U)
				{
					certificateValidationFlags |= CertificateValidationFlags.IsPartialChain;
				}
				if ((ah.b.a & 131072U) > 0U)
				{
					certificateValidationFlags |= CertificateValidationFlags.IsNotTimeValidCtl;
				}
				if ((ah.b.a & 262144U) > 0U)
				{
					certificateValidationFlags |= CertificateValidationFlags.IsNotSignatureValidCtl;
				}
				if ((ah.b.a & 524288U) > 0U)
				{
					certificateValidationFlags |= CertificateValidationFlags.IsNotValidForUsageCtl;
				}
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
				if (zero != IntPtr.Zero)
				{
					global::a.j.ab.c.CertFreeCertificateChain(zero);
				}
			}
			return certificateValidationFlags;
		}

		/// <summary>
		/// Releases the resources associated with the <see cref="T:MailBee.Security.Certificate" /> object.
		/// </summary>
		/// <remarks>This method exists for backward compatibility. MailBee.NET Objects library now uses managed certificates which do not require disposing.</remarks>
		// Token: 0x0600086C RID: 2156 RVA: 0x00026FB0 File Offset: 0x00025FB0
		public void Dispose()
		{
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x00026FB8 File Offset: 0x00025FB8
		private void a(byte[] A_0, CertFileType A_1, string A_2)
		{
			this.a = null;
			this.b = null;
			switch (A_1)
			{
			case CertFileType.Cer:
				try
				{
					this.a = new X509Certificate2(A_0);
					goto IL_00BF;
				}
				catch (CryptographicException ex)
				{
					throw new MailBeeCertificateParsingException(ex);
				}
				break;
			case CertFileType.P7b:
				break;
			case CertFileType.Pfx:
				try
				{
					this.a = new X509Certificate2(A_0, A_2);
				}
				catch (CryptographicException ex2)
				{
					try
					{
						this.a = new X509Certificate2(A_0, A_2, X509KeyStorageFlags.MachineKeySet);
					}
					catch (CryptographicException)
					{
						throw new MailBeeCertificateParsingException(ex2);
					}
				}
				goto IL_00BF;
			default:
				goto IL_00BF;
			}
			this.b = new SignedCms();
			try
			{
				this.b.Decode(A_0);
				if (this.b.Certificates.Count > 0)
				{
					this.a = this.b.Certificates[0];
				}
			}
			catch (CryptographicException ex3)
			{
				throw new MailBeeCertificateParsingException(ex3);
			}
			if (this.a == null)
			{
				throw new MailBeeCertificateParsingException();
			}
			IL_00BF:
			this.c = this.a();
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x000270C4 File Offset: 0x000260C4
		private bool b(string A_0)
		{
			byte[] array = this.a.Export(X509ContentType.Cert);
			try
			{
				global::a.ap.b(A_0, array, null);
			}
			catch (MailBeeException ex)
			{
				this.e = ex.ErrorCode;
				if (this.d)
				{
					throw;
				}
				return false;
			}
			return true;
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x00027118 File Offset: 0x00026118
		private bool a(string A_0)
		{
			byte[] array;
			if (this.b != null)
			{
				array = this.b.Encode();
			}
			else
			{
				array = new X509Certificate2Collection { this.a }.Export(X509ContentType.Pkcs7);
			}
			try
			{
				global::a.ap.b(A_0, array, null);
			}
			catch (MailBeeException ex)
			{
				this.e = ex.ErrorCode;
				if (this.d)
				{
					throw;
				}
				return false;
			}
			return true;
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x00027190 File Offset: 0x00026190
		private bool a(string A_0, string A_1)
		{
			byte[] array = this.a.Export(X509ContentType.Pfx, A_1);
			try
			{
				global::a.ap.b(A_0, array, null);
			}
			catch (MailBeeException ex)
			{
				this.e = ex.ErrorCode;
				if (this.d)
				{
					throw;
				}
				return false;
			}
			return true;
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x000271E4 File Offset: 0x000261E4
		private Algorithm a()
		{
			uint num = Algorithm.a(this.a.SignatureAlgorithm.Value);
			return new Algorithm(num, 0, Algorithm.c(num), this.a.SignatureAlgorithm.FriendlyName, Algorithm.b(num));
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x0002722C File Offset: 0x0002622C
		[SecuritySafeCritical]
		internal static bool a(Certificate A_0)
		{
			X509Chain x509Chain = new X509Chain();
			x509Chain.Build(A_0.AsX509Certificate);
			x509Chain.ChainPolicy.RevocationMode = X509RevocationMode.Offline;
			foreach (X509ChainStatus x509ChainStatus in x509Chain.ChainStatus)
			{
				if (x509ChainStatus.Status == X509ChainStatusFlags.Revoked)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x00027280 File Offset: 0x00026280
		[SecuritySafeCritical]
		internal static IntPtr a(IntPtr A_0)
		{
			return global::a.j.ab.c.CertDuplicateCertificateContext(A_0);
		}

		// Token: 0x040006AD RID: 1709
		private X509Certificate2 a;

		// Token: 0x040006AE RID: 1710
		private SignedCms b;

		// Token: 0x040006AF RID: 1711
		private Algorithm c;

		// Token: 0x040006B0 RID: 1712
		private bool d = true;

		// Token: 0x040006B1 RID: 1713
		private int e;

		// Token: 0x040006B2 RID: 1714
		private bool f;
	}
}
