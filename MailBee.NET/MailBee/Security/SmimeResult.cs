using System;
using System.Security.Cryptography.Pkcs;
using MailBee.Mime;

namespace MailBee.Security
{
	/// <summary>
	/// Provides access to the decrypted message, signature verification status and other
	/// values returned by the methods of <see cref="T:MailBee.Security.Smime" /> class.
	/// <seealso cref="T:MailBee.Security.Smime" />
	/// </summary>
	/// <remarks>The following methods of <see cref="T:MailBee.Security.Smime" /> class return <see cref="T:MailBee.Security.SmimeResult" /> objects:
	/// <see cref="M:MailBee.Security.Smime.Decrypt(MailBee.Mime.MailMessage)" />, <see cref="M:MailBee.Security.Smime.Verify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags,MailBee.Security.CertificateStore)" />, <see cref="M:MailBee.Security.Smime.DecryptAndVerify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags)" />.</remarks>
	/// <example>The examples are available in <see cref="M:MailBee.Security.Smime.Decrypt(MailBee.Mime.MailMessage)" />, <see cref="M:MailBee.Security.Smime.Verify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags,MailBee.Security.CertificateStore)" />, <see cref="M:MailBee.Security.Smime.DecryptAndVerify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags)" /> topics.</example>
	// Token: 0x02000122 RID: 290
	public class SmimeResult
	{
		// Token: 0x06000947 RID: 2375 RVA: 0x0002B9EC File Offset: 0x0002A9EC
		internal SmimeResult()
		{
		}

		/// <summary>
		/// Gets a reference to the decrypted message.
		/// </summary>
		/// <value>A reference to the decrypted message (or to the source message if it was not encrypted),
		/// or a null reference (<b>Nothing</b> in Visual Basic) if the current <see cref="T:MailBee.Security.SmimeResult" /> object
		/// was returned by <see cref="M:MailBee.Security.Smime.Verify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags,MailBee.Security.CertificateStore)" /> method call.</value>
		/// <remarks>You should use <see cref="M:MailBee.Security.Smime.Decrypt(MailBee.Mime.MailMessage)" /> or <see cref="M:MailBee.Security.Smime.DecryptAndVerify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags)" /> methods
		/// to get <see cref="T:MailBee.Security.SmimeResult" /> object with <see cref="P:MailBee.Security.SmimeResult.DecryptedMessage" /> property set.</remarks>
		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000948 RID: 2376 RVA: 0x0002B9F4 File Offset: 0x0002A9F4
		public MailMessage DecryptedMessage
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets a reference to the certificate which was used to decrypt the message.
		/// </summary>
		/// <value>A reference to the certificate used to decrypt the message,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if the source message was not encrypted or
		/// if the current <see cref="T:MailBee.Security.SmimeResult" /> object was returned by <see cref="M:MailBee.Security.Smime.Verify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags,MailBee.Security.CertificateStore)" /> method call.</value>
		/// <remarks>You should use <see cref="M:MailBee.Security.Smime.Decrypt(MailBee.Mime.MailMessage)" /> or <see cref="M:MailBee.Security.Smime.DecryptAndVerify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags)" /> methods
		/// to get <see cref="T:MailBee.Security.SmimeResult" /> object with <see cref="P:MailBee.Security.SmimeResult.DecryptionCertificate" /> property set.</remarks>
		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x0002B9FC File Offset: 0x0002A9FC
		public Certificate DecryptionCertificate
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets a reference to the certificate extracted from the message signature.
		/// </summary>
		/// <value>A reference to the certificate extracted from the message signature,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if the source message was not signed or
		/// if the current <see cref="T:MailBee.Security.SmimeResult" /> object was returned by <see cref="M:MailBee.Security.Smime.Encrypt(MailBee.Mime.MailMessage,MailBee.Security.CertificateCollection)" /> method call.</value>
		/// <remarks>You should use <see cref="M:MailBee.Security.Smime.Verify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags,MailBee.Security.CertificateStore)" /> or <see cref="M:MailBee.Security.Smime.DecryptAndVerify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags)" /> methods
		/// to get <see cref="T:MailBee.Security.SmimeResult" /> object with <see cref="P:MailBee.Security.SmimeResult.SignatureCertificate" /> property set.</remarks>
		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x0600094A RID: 2378 RVA: 0x0002BA04 File Offset: 0x0002AA04
		public Certificate SignatureCertificate
		{
			get
			{
				return this.c;
			}
		}

		/// <summary>
		/// Gets a set of flags which indicate reasons to treat the message signature as invalid.
		/// </summary>
		/// <value>A set of flags which indicate reasons to treat the message signature as invalid,
		/// or <see cref="F:MailBee.Security.MessageVerificationFlags.None" /> if the source message passed all the tests or was not signed or
		/// if the current <see cref="T:MailBee.Security.SmimeResult" /> object was returned by <see cref="M:MailBee.Security.Smime.Encrypt(MailBee.Mime.MailMessage,MailBee.Security.CertificateCollection)" />
		/// (rather than by <see cref="M:MailBee.Security.Smime.Verify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags,MailBee.Security.CertificateStore)" /> or <see cref="M:MailBee.Security.Smime.DecryptAndVerify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags)" />) method call.</value>
		/// <remarks>
		/// <para>You should use <see cref="M:MailBee.Security.Smime.Verify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags,MailBee.Security.CertificateStore)" /> or <see cref="M:MailBee.Security.Smime.DecryptAndVerify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags)" /> methods
		/// to get <see cref="T:MailBee.Security.SmimeResult" /> object with <see cref="P:MailBee.Security.SmimeResult.VerificationResult" /> property set.</para>
		/// <para>If you get <see cref="F:MailBee.Security.MessageVerificationFlags.None" /> status, you can distinguish between "not-signed" and "signature passed all the tests" statuses by checking
		/// <see cref="P:MailBee.Security.SmimeResult.SignatureCertificate" /> property. It's a null reference (<b>Nothing</b> in Visual Basic) if the message was not signed.</para>
		/// </remarks>
		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x0600094B RID: 2379 RVA: 0x0002BA0C File Offset: 0x0002AA0C
		public MessageVerificationFlags VerificationResult
		{
			get
			{
				return this.d;
			}
		}

		/// <summary>
		/// Gets <see cref="T:System.Security.Cryptography.Pkcs.SignedCms" /> reference produced by <see cref="M:MailBee.Security.Smime.Verify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags,MailBee.Security.CertificateStore)" /> or <see cref="M:MailBee.Security.Smime.DecryptAndVerify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags)" /> methods if <see cref="P:MailBee.Security.Smime.SetSignedCmsOnVerify" /> was <b>true</b>.
		/// <value>A reference to <see cref="T:System.Security.Cryptography.Pkcs.SignedCms" /> object if <see cref="P:MailBee.Security.Smime.SetSignedCmsOnVerify" /> was <b>true</b> and signature verification occurred, or a null reference (<b>Nothing</b> in Visual Basic) otherwise.</value>
		/// </summary>
		/// <remarks><see cref="T:System.Security.Cryptography.Pkcs.SignedCms" /> object lets you examine many properties of an S/MIME signature. For instance, <c>smimeResult.SignedCmsResult.SignerInfos[0].DigestAlgorithm</c> (C# syntax) gives you
		/// the algorithm the message was signed with.</remarks>
		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x0600094C RID: 2380 RVA: 0x0002BA14 File Offset: 0x0002AA14
		public SignedCms SignedCmsResult
		{
			get
			{
				return this.e;
			}
		}

		/// <summary>
		/// Gets <see cref="T:System.Security.Cryptography.Pkcs.EnvelopedCms" /> reference produced by <see cref="M:MailBee.Security.Smime.Decrypt(MailBee.Mime.MailMessage)" /> or <see cref="M:MailBee.Security.Smime.DecryptAndVerify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags)" /> methods if <see cref="P:MailBee.Security.Smime.SetEnvelopedCmsOnDecrypt" /> was <b>true</b>.
		/// <value>A reference to <see cref="T:System.Security.Cryptography.Pkcs.EnvelopedCms" /> object if <see cref="P:MailBee.Security.Smime.SetEnvelopedCmsOnDecrypt" /> was <b>true</b> and message decryption occurred, or a null reference (<b>Nothing</b> in Visual Basic) otherwise.</value>
		/// </summary>
		/// <remarks><see cref="T:System.Security.Cryptography.Pkcs.EnvelopedCms" /> object lets you examine many properties of an S/MIME encrypted message. For instance, <c>smimeResult.EnvelopedCmsResult.ContentEncryptionAlgorithm</c> (C# syntax) gives you
		/// the algorithm the message was encrypted with.</remarks>
		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x0600094D RID: 2381 RVA: 0x0002BA1C File Offset: 0x0002AA1C
		public EnvelopedCms EnvelopedCmsResult
		{
			get
			{
				return this.f;
			}
		}

		// Token: 0x04000752 RID: 1874
		internal MailMessage a;

		// Token: 0x04000753 RID: 1875
		internal Certificate b;

		// Token: 0x04000754 RID: 1876
		internal Certificate c;

		// Token: 0x04000755 RID: 1877
		internal MessageVerificationFlags d;

		// Token: 0x04000756 RID: 1878
		internal SignedCms e;

		// Token: 0x04000757 RID: 1879
		internal EnvelopedCms f;
	}
}
