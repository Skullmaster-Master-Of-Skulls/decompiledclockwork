using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	/// <summary>The <see cref="T:System.Security.Cryptography.Pkcs.SignerInfo" /> class represents a signer associated with a <see cref="T:System.Security.Cryptography.Pkcs.SignedCms" /> object that represents a CMS/PKCS #7 message.</summary>
	// Token: 0x02000086 RID: 134
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class SignerInfo
	{
		// Token: 0x0600050A RID: 1290 RVA: 0x000044A9 File Offset: 0x000026A9
		private SignerInfo()
		{
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0001A2B4 File Offset: 0x000184B4
		[SecurityCritical]
		internal SignerInfo(SignedCms signedCms, SafeLocalAllocHandle pbCmsgSignerInfo)
		{
			this.m_signedCms = signedCms;
			this.m_parentSignerInfo = null;
			this.m_encodedSignerInfo = null;
			this.m_pbCmsgSignerInfo = pbCmsgSignerInfo;
			this.m_cmsgSignerInfo = (CAPI.CMSG_SIGNER_INFO)Marshal.PtrToStructure(pbCmsgSignerInfo.DangerousGetHandle(), typeof(CAPI.CMSG_SIGNER_INFO));
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x0001A304 File Offset: 0x00018504
		[SecuritySafeCritical]
		internal unsafe SignerInfo(SignedCms signedCms, SignerInfo parentSignerInfo, byte[] encodedSignerInfo)
		{
			uint num = 0U;
			SafeLocalAllocHandle invalidHandle = SafeLocalAllocHandle.InvalidHandle;
			fixed (byte* ptr = &encodedSignerInfo[0])
			{
				byte* ptr2 = ptr;
				if (!CAPI.DecodeObject(new IntPtr(500L), new IntPtr((void*)ptr2), (uint)encodedSignerInfo.Length, out invalidHandle, out num))
				{
					throw new CryptographicException(Marshal.GetLastWin32Error());
				}
			}
			this.m_signedCms = signedCms;
			this.m_parentSignerInfo = parentSignerInfo;
			this.m_encodedSignerInfo = (byte[])encodedSignerInfo.Clone();
			this.m_pbCmsgSignerInfo = invalidHandle;
			this.m_cmsgSignerInfo = (CAPI.CMSG_SIGNER_INFO)Marshal.PtrToStructure(invalidHandle.DangerousGetHandle(), typeof(CAPI.CMSG_SIGNER_INFO));
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.SignerInfo.Version" /> property retrieves the signer information version.</summary>
		/// <returns>An int value that specifies the signer information version.</returns>
		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x0001A39D File Offset: 0x0001859D
		public int Version
		{
			get
			{
				return (int)this.m_cmsgSignerInfo.dwVersion;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.SignerInfo.Certificate" /> property retrieves the signing certificate associated with the signer information.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2" /> object that represents the signing certificate.</returns>
		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x0001A3AA File Offset: 0x000185AA
		public X509Certificate2 Certificate
		{
			get
			{
				if (this.m_certificate == null)
				{
					this.m_certificate = PkcsUtils.FindCertificate(this.SignerIdentifier, this.m_signedCms.Certificates);
				}
				return this.m_certificate;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.SignerInfo.SignerIdentifier" /> property retrieves the certificate identifier of the signer associated with the signer information.</summary>
		/// <returns>A <see cref="T:System.Security.Cryptography.Pkcs.SubjectIdentifier" /> object that uniquely identifies the certificate associated with the signer information.</returns>
		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x0001A3D6 File Offset: 0x000185D6
		public SubjectIdentifier SignerIdentifier
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_signerIdentifier == null)
				{
					this.m_signerIdentifier = new SubjectIdentifier(this.m_cmsgSignerInfo);
				}
				return this.m_signerIdentifier;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.SignerInfo.DigestAlgorithm" /> property retrieves the <see cref="T:System.Security.Cryptography.Oid" /> object that represents the hash algorithm used in the computation of the signatures.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.Oid" /> object that represents the hash algorithm used with the signature.</returns>
		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000510 RID: 1296 RVA: 0x0001A3F7 File Offset: 0x000185F7
		public Oid DigestAlgorithm
		{
			get
			{
				return new Oid(this.m_cmsgSignerInfo.HashAlgorithm.pszObjId);
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.SignerInfo.SignedAttributes" /> property retrieves the <see cref="T:System.Security.Cryptography.CryptographicAttributeObjectCollection" /> collection of signed attributes that is associated with the signer information. Signed attributes are signed along with the rest of the message content.</summary>
		/// <returns>A <see cref="T:System.Security.Cryptography.CryptographicAttributeObjectCollection" /> collection that represents the signed attributes. If there are no signed attributes, the property is an empty collection.</returns>
		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x0001A40E File Offset: 0x0001860E
		public CryptographicAttributeObjectCollection SignedAttributes
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_signedAttributes == null)
				{
					this.m_signedAttributes = new CryptographicAttributeObjectCollection(this.m_cmsgSignerInfo.AuthAttrs);
				}
				return this.m_signedAttributes;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.SignerInfo.UnsignedAttributes" /> property retrieves the <see cref="T:System.Security.Cryptography.CryptographicAttributeObjectCollection" /> collection of unsigned attributes that is associated with the <see cref="T:System.Security.Cryptography.Pkcs.SignerInfo" /> content. Unsigned attributes can be modified without invalidating the signature.</summary>
		/// <returns>A <see cref="T:System.Security.Cryptography.CryptographicAttributeObjectCollection" /> collection that represents the unsigned attributes. If there are no unsigned attributes, the property is an empty collection.</returns>
		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x0001A434 File Offset: 0x00018634
		public CryptographicAttributeObjectCollection UnsignedAttributes
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_unsignedAttributes == null)
				{
					this.m_unsignedAttributes = new CryptographicAttributeObjectCollection(this.m_cmsgSignerInfo.UnauthAttrs);
				}
				return this.m_unsignedAttributes;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.SignerInfo.CounterSignerInfos" /> property retrieves the set of counter signers associated with the signer information.</summary>
		/// <returns>A <see cref="T:System.Security.Cryptography.Pkcs.SignerInfoCollection" /> collection that represents the counter signers for the signer information. If there are no counter signers, the property is an empty collection.</returns>
		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x0001A45A File Offset: 0x0001865A
		public SignerInfoCollection CounterSignerInfos
		{
			get
			{
				if (this.m_parentSignerInfo != null)
				{
					return new SignerInfoCollection();
				}
				return new SignerInfoCollection(this.m_signedCms, this);
			}
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.SignerInfo.ComputeCounterSignature" /> method prompts the user to select a signing certificate, creates a countersignature, and adds the signature to the CMS/PKCS #7 message. Countersignatures are restricted to one level.</summary>
		/// <exception cref="T:System.ArgumentNullException">A null reference was passed to a method that does not accept it as a valid argument.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">A cryptographic operation could not be completed.</exception>
		// Token: 0x06000514 RID: 1300 RVA: 0x0001A476 File Offset: 0x00018676
		public void ComputeCounterSignature()
		{
			this.ComputeCounterSignature(new CmsSigner((this.m_signedCms.Version == 2) ? SubjectIdentifierType.SubjectKeyIdentifier : SubjectIdentifierType.IssuerAndSerialNumber));
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.SignerInfo.ComputeCounterSignature(System.Security.Cryptography.Pkcs.CmsSigner)" /> method creates a countersignature by using the specified signer and adds the signature to the CMS/PKCS #7 message. Countersignatures are restricted to one level.</summary>
		/// <param name="signer">A <see cref="T:System.Security.Cryptography.Pkcs.CmsSigner" /> object that represents the counter signer.</param>
		/// <exception cref="T:System.ArgumentNullException">A null reference was passed to a method that does not accept it as a valid argument.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">A cryptographic operation could not be completed.</exception>
		// Token: 0x06000515 RID: 1301 RVA: 0x0001A498 File Offset: 0x00018698
		public void ComputeCounterSignature(CmsSigner signer)
		{
			if (this.m_parentSignerInfo != null)
			{
				throw new CryptographicException(-2147483647);
			}
			if (signer == null)
			{
				throw new ArgumentNullException("signer");
			}
			if (signer.Certificate == null)
			{
				signer.Certificate = PkcsUtils.SelectSignerCertificate();
			}
			if (!signer.Certificate.HasPrivateKey)
			{
				throw new CryptographicException(-2146893811);
			}
			this.CounterSign(signer);
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.SignerInfo.RemoveCounterSignature(System.Int32)" /> method removes the countersignature at the specified index of the <see cref="P:System.Security.Cryptography.Pkcs.SignerInfo.CounterSignerInfos" /> collection.</summary>
		/// <param name="index">The zero-based index of the countersignature to remove.</param>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">A cryptographic operation could not be completed.</exception>
		// Token: 0x06000516 RID: 1302 RVA: 0x0001A4F8 File Offset: 0x000186F8
		[SecuritySafeCritical]
		public void RemoveCounterSignature(int index)
		{
			if (this.m_parentSignerInfo != null)
			{
				throw new CryptographicException(-2147483647);
			}
			this.RemoveCounterSignature(PkcsUtils.GetSignerIndex(this.m_signedCms.GetCryptMsgHandle(), this, 0), index);
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.SignerInfo.RemoveCounterSignature(System.Security.Cryptography.Pkcs.SignerInfo)" /> method removes the countersignature for the specified <see cref="T:System.Security.Cryptography.Pkcs.SignerInfo" /> object.</summary>
		/// <param name="counterSignerInfo">A <see cref="T:System.Security.Cryptography.Pkcs.SignerInfo" /> object that represents the countersignature being removed.</param>
		/// <exception cref="T:System.ArgumentNullException">A null reference was passed to a method that does not accept it as a valid argument.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value of an argument was outside the allowable range of values as defined by the called method.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">A cryptographic operation could not be completed.</exception>
		// Token: 0x06000517 RID: 1303 RVA: 0x0001A528 File Offset: 0x00018728
		[SecuritySafeCritical]
		public void RemoveCounterSignature(SignerInfo counterSignerInfo)
		{
			if (this.m_parentSignerInfo != null)
			{
				throw new CryptographicException(-2147483647);
			}
			if (counterSignerInfo == null)
			{
				throw new ArgumentNullException("counterSignerInfo");
			}
			foreach (CryptographicAttributeObject cryptographicAttributeObject in this.UnsignedAttributes)
			{
				if (string.Compare(cryptographicAttributeObject.Oid.Value, "1.2.840.113549.1.9.6", StringComparison.OrdinalIgnoreCase) == 0)
				{
					for (int i = 0; i < cryptographicAttributeObject.Values.Count; i++)
					{
						AsnEncodedData asnEncodedData = cryptographicAttributeObject.Values[i];
						SignerInfo signerInfo = new SignerInfo(this.m_signedCms, this.m_parentSignerInfo, asnEncodedData.RawData);
						if (counterSignerInfo.SignerIdentifier.Type == SubjectIdentifierType.IssuerAndSerialNumber && signerInfo.SignerIdentifier.Type == SubjectIdentifierType.IssuerAndSerialNumber)
						{
							X509IssuerSerial x509IssuerSerial = (X509IssuerSerial)counterSignerInfo.SignerIdentifier.Value;
							X509IssuerSerial x509IssuerSerial2 = (X509IssuerSerial)signerInfo.SignerIdentifier.Value;
							if (string.Compare(x509IssuerSerial.IssuerName, x509IssuerSerial2.IssuerName, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(x509IssuerSerial.SerialNumber, x509IssuerSerial2.SerialNumber, StringComparison.OrdinalIgnoreCase) == 0)
							{
								this.RemoveCounterSignature(PkcsUtils.GetSignerIndex(this.m_signedCms.GetCryptMsgHandle(), this, 0), i);
								return;
							}
						}
						else if (counterSignerInfo.SignerIdentifier.Type == SubjectIdentifierType.SubjectKeyIdentifier && signerInfo.SignerIdentifier.Type == SubjectIdentifierType.SubjectKeyIdentifier)
						{
							string text = counterSignerInfo.SignerIdentifier.Value as string;
							string text2 = signerInfo.SignerIdentifier.Value as string;
							if (string.Compare(text, text2, StringComparison.OrdinalIgnoreCase) == 0)
							{
								this.RemoveCounterSignature(PkcsUtils.GetSignerIndex(this.m_signedCms.GetCryptMsgHandle(), this, 0), i);
								return;
							}
						}
					}
				}
			}
			throw new CryptographicException(-2146889714);
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.SignerInfo.CheckSignature(System.Boolean)" /> method verifies the digital signature of the message and, optionally, validates the certificate.</summary>
		/// <param name="verifySignatureOnly">A bool value that specifies whether only the digital signature is verified. If <paramref name="verifySignatureOnly" /> is <see langword="true" />, only the signature is verified. If <paramref name="verifySignatureOnly" /> is <see langword="false" />, the digital signature is verified, the certificate chain is validated, and the purposes of the certificates are validated. The purposes of the certificate are considered valid if the certificate has no key usage or if the key usage supports digital signature or nonrepudiation.</param>
		/// <exception cref="T:System.ArgumentNullException">A null reference was passed to a method that does not accept it as a valid argument.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">A cryptographic operation could not be completed.</exception>
		/// <exception cref="T:System.InvalidOperationException">A method call was invalid for the object's current state.</exception>
		// Token: 0x06000518 RID: 1304 RVA: 0x0001A6D9 File Offset: 0x000188D9
		public void CheckSignature(bool verifySignatureOnly)
		{
			this.CheckSignature(new X509Certificate2Collection(), verifySignatureOnly);
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.SignerInfo.CheckSignature(System.Security.Cryptography.X509Certificates.X509Certificate2Collection,System.Boolean)" /> method verifies the digital signature of the message by using the specified collection of certificates and, optionally, validates the certificate.</summary>
		/// <param name="extraStore">An <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2Collection" /> object that can be used to validate the chain. If no additional certificates are to be used to validate the chain, use <see cref="M:System.Security.Cryptography.Pkcs.SignerInfo.CheckSignature(System.Boolean)" /> instead of <see cref="M:System.Security.Cryptography.Pkcs.SignerInfo.CheckSignature(System.Security.Cryptography.X509Certificates.X509Certificate2Collection,System.Boolean)" />.</param>
		/// <param name="verifySignatureOnly">A bool value that specifies whether only the digital signature is verified. If <paramref name="verifySignatureOnly" /> is <see langword="true" />, only the signature is verified. If <paramref name="verifySignatureOnly" /> is <see langword="false" />, the digital signature is verified, the certificate chain is validated, and the purposes of the certificates are validated. The purposes of the certificate are considered valid if the certificate has no key usage or if the key usage supports digital signature or nonrepudiation.</param>
		/// <exception cref="T:System.ArgumentNullException">A null reference was passed to a method that does not accept it as a valid argument.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">A cryptographic operation could not be completed.</exception>
		/// <exception cref="T:System.InvalidOperationException">A method call was invalid for the object's current state.</exception>
		// Token: 0x06000519 RID: 1305 RVA: 0x0001A6E8 File Offset: 0x000188E8
		public void CheckSignature(X509Certificate2Collection extraStore, bool verifySignatureOnly)
		{
			if (extraStore == null)
			{
				throw new ArgumentNullException("extraStore");
			}
			X509Certificate2 x509Certificate = this.Certificate;
			if (x509Certificate == null)
			{
				x509Certificate = PkcsUtils.FindCertificate(this.SignerIdentifier, extraStore);
				if (x509Certificate == null)
				{
					throw new CryptographicException(-2146889714);
				}
			}
			this.Verify(extraStore, x509Certificate, verifySignatureOnly);
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.SignerInfo.CheckHash" /> method verifies the data integrity of the CMS/PKCS #7 message signer information. <see cref="M:System.Security.Cryptography.Pkcs.SignerInfo.CheckHash" /> is a specialized method used in specific security infrastructure applications in which the subject uses the HashOnly member of the <see cref="T:System.Security.Cryptography.Pkcs.SubjectIdentifierType" /> enumeration when setting up a <see cref="T:System.Security.Cryptography.Pkcs.CmsSigner" /> object. <see cref="M:System.Security.Cryptography.Pkcs.SignerInfo.CheckHash" /> does not authenticate the signer information because this method does not involve verifying a digital signature. For general-purpose checking of the integrity and authenticity of CMS/PKCS #7 message signer information and countersignatures, use the <see cref="M:System.Security.Cryptography.Pkcs.SignerInfo.CheckSignature(System.Boolean)" /> or <see cref="M:System.Security.Cryptography.Pkcs.SignerInfo.CheckSignature(System.Security.Cryptography.X509Certificates.X509Certificate2Collection,System.Boolean)" /> methods.</summary>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">A cryptographic operation could not be completed.</exception>
		// Token: 0x0600051A RID: 1306 RVA: 0x0001A734 File Offset: 0x00018934
		[SecuritySafeCritical]
		public unsafe void CheckHash()
		{
			int num = Marshal.SizeOf(typeof(CAPI.CMSG_CTRL_VERIFY_SIGNATURE_EX_PARA));
			CAPI.CMSG_CTRL_VERIFY_SIGNATURE_EX_PARA cmsg_CTRL_VERIFY_SIGNATURE_EX_PARA = new CAPI.CMSG_CTRL_VERIFY_SIGNATURE_EX_PARA(num);
			cmsg_CTRL_VERIFY_SIGNATURE_EX_PARA.dwSignerType = 4U;
			cmsg_CTRL_VERIFY_SIGNATURE_EX_PARA.dwSignerIndex = (uint)PkcsUtils.GetSignerIndex(this.m_signedCms.GetCryptMsgHandle(), this, 0);
			if (!CAPI.CryptMsgControl(this.m_signedCms.GetCryptMsgHandle(), 0U, 19U, new IntPtr((void*)(&cmsg_CTRL_VERIFY_SIGNATURE_EX_PARA))))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
		}

		/// <summary>Retrieves the signature for the current <see cref="T:System.Security.Cryptography.Pkcs.SignerInfo" /> object.</summary>
		/// <returns>The signature for the current <see cref="T:System.Security.Cryptography.Pkcs.SignerInfo" /> object.</returns>
		// Token: 0x0600051B RID: 1307 RVA: 0x0001A7A4 File Offset: 0x000189A4
		[SecuritySafeCritical]
		public byte[] GetSignature()
		{
			byte[] array = new byte[this.m_cmsgSignerInfo.EncryptedHash.cbData];
			Marshal.Copy(this.m_cmsgSignerInfo.EncryptedHash.pbData, array, 0, array.Length);
			return array;
		}

		/// <summary>Gets the identifier for the signature algorithm used by the current <see cref="T:System.Security.Cryptography.Pkcs.SignerInfo" /> object.</summary>
		/// <returns>The identifier for the signature algorithm used by the current <see cref="T:System.Security.Cryptography.Pkcs.SignerInfo" /> object.</returns>
		// Token: 0x17000115 RID: 277
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x0001A7E2 File Offset: 0x000189E2
		public Oid SignatureAlgorithm
		{
			get
			{
				return new Oid(this.m_cmsgSignerInfo.HashEncryptionAlgorithm.pszObjId);
			}
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0001A7F9 File Offset: 0x000189F9
		internal CAPI.CMSG_SIGNER_INFO GetCmsgSignerInfo()
		{
			return this.m_cmsgSignerInfo;
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x0001A804 File Offset: 0x00018A04
		[SecuritySafeCritical]
		private void CounterSign(CmsSigner signer)
		{
			CspParameters cspParameters = new CspParameters();
			if (!X509Utils.GetPrivateKeyInfo(X509Utils.GetCertContext(signer.Certificate), ref cspParameters))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			KeyContainerPermission keyContainerPermission = new KeyContainerPermission(KeyContainerPermissionFlags.NoFlags);
			KeyContainerPermissionAccessEntry keyContainerPermissionAccessEntry = new KeyContainerPermissionAccessEntry(cspParameters, KeyContainerPermissionFlags.Open | KeyContainerPermissionFlags.Sign);
			keyContainerPermission.AccessEntries.Add(keyContainerPermissionAccessEntry);
			keyContainerPermission.Demand();
			uint signerIndex = (uint)PkcsUtils.GetSignerIndex(this.m_signedCms.GetCryptMsgHandle(), this, 0);
			SafeLocalAllocHandle safeLocalAllocHandle = CAPI.LocalAlloc(64U, new IntPtr(Marshal.SizeOf(typeof(CAPI.CMSG_SIGNER_ENCODE_INFO))));
			SafeCryptProvHandle safeCryptProvHandle;
			CAPI.CMSG_SIGNER_ENCODE_INFO cmsg_SIGNER_ENCODE_INFO = PkcsUtils.CreateSignerEncodeInfo(signer, out safeCryptProvHandle);
			try
			{
				Marshal.StructureToPtr(cmsg_SIGNER_ENCODE_INFO, safeLocalAllocHandle.DangerousGetHandle(), false);
				if (!CAPI.CryptMsgCountersign(this.m_signedCms.GetCryptMsgHandle(), signerIndex, 1U, safeLocalAllocHandle.DangerousGetHandle()))
				{
					throw new CryptographicException(Marshal.GetLastWin32Error());
				}
				this.m_signedCms.ReopenToDecode();
			}
			finally
			{
				Marshal.DestroyStructure(safeLocalAllocHandle.DangerousGetHandle(), typeof(CAPI.CMSG_SIGNER_ENCODE_INFO));
				safeLocalAllocHandle.Dispose();
				cmsg_SIGNER_ENCODE_INFO.Dispose();
				safeCryptProvHandle.Dispose();
			}
			PkcsUtils.AddCertsToMessage(this.m_signedCms.GetCryptMsgHandle(), this.m_signedCms.Certificates, PkcsUtils.CreateBagOfCertificates(signer));
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0001A93C File Offset: 0x00018B3C
		[SecuritySafeCritical]
		private unsafe void Verify(X509Certificate2Collection extraStore, X509Certificate2 certificate, bool verifySignatureOnly)
		{
			SafeLocalAllocHandle safeLocalAllocHandle = SafeLocalAllocHandle.InvalidHandle;
			CAPI.CERT_CONTEXT cert_CONTEXT = (CAPI.CERT_CONTEXT)Marshal.PtrToStructure(X509Utils.GetCertContext(certificate).DangerousGetHandle(), typeof(CAPI.CERT_CONTEXT));
			checked
			{
				IntPtr intPtr = new IntPtr((long)cert_CONTEXT.pCertInfo + (long)Marshal.OffsetOf(typeof(CAPI.CERT_INFO), "SubjectPublicKeyInfo"));
				IntPtr intPtr2 = new IntPtr((long)intPtr + (long)Marshal.OffsetOf(typeof(CAPI.CERT_PUBLIC_KEY_INFO), "Algorithm"));
				IntPtr intPtr3 = new IntPtr((long)intPtr2 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPT_ALGORITHM_IDENTIFIER), "Parameters"));
				IntPtr intPtr4 = Marshal.ReadIntPtr(intPtr2);
				CAPI.CRYPT_OID_INFO crypt_OID_INFO = CAPI.CryptFindOIDInfo(1U, intPtr4, 3U);
				if (crypt_OID_INFO.Algid == 8704U)
				{
					bool flag = false;
					IntPtr intPtr5 = new IntPtr((long)intPtr3 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPTOAPI_BLOB), "cbData"));
					IntPtr intPtr6 = new IntPtr((long)intPtr3 + (long)Marshal.OffsetOf(typeof(CAPI.CRYPTOAPI_BLOB), "pbData"));
					if (Marshal.ReadInt32(intPtr5) == 0)
					{
						flag = true;
					}
					else if (Marshal.ReadIntPtr(intPtr6) == IntPtr.Zero)
					{
						flag = true;
					}
					else
					{
						IntPtr intPtr7 = Marshal.ReadIntPtr(intPtr6);
						if ((uint)Marshal.ReadInt32(intPtr7) == 5U)
						{
							flag = true;
						}
					}
					if (flag)
					{
						SafeCertChainHandle invalidHandle = SafeCertChainHandle.InvalidHandle;
						X509Utils.BuildChain(new IntPtr(0L), X509Utils.GetCertContext(certificate), null, null, null, X509RevocationMode.NoCheck, X509RevocationFlag.ExcludeRoot, DateTime.Now, new TimeSpan(0, 0, 0), ref invalidHandle);
						invalidHandle.Dispose();
						uint num = 0U;
						if (!CAPI.CAPISafe.CertGetCertificateContextProperty(X509Utils.GetCertContext(certificate), 22U, safeLocalAllocHandle, ref num))
						{
							throw new CryptographicException(Marshal.GetLastWin32Error());
						}
						if (num > 0U)
						{
							safeLocalAllocHandle = CAPI.LocalAlloc(64U, new IntPtr((long)(unchecked((ulong)num))));
							if (!CAPI.CAPISafe.CertGetCertificateContextProperty(X509Utils.GetCertContext(certificate), 22U, safeLocalAllocHandle, ref num))
							{
								throw new CryptographicException(Marshal.GetLastWin32Error());
							}
							Marshal.WriteInt32(intPtr5, (int)num);
							Marshal.WriteIntPtr(intPtr6, safeLocalAllocHandle.DangerousGetHandle());
						}
					}
				}
				if (this.m_parentSignerInfo == null)
				{
					if (!CAPI.CryptMsgControl(this.m_signedCms.GetCryptMsgHandle(), 0U, 1U, cert_CONTEXT.pCertInfo))
					{
						throw new CryptographicException(Marshal.GetLastWin32Error());
					}
				}
				else
				{
					int num2 = -1;
					int num3 = 0;
					SafeLocalAllocHandle invalidHandle2;
					for (;;)
					{
						try
						{
							num2 = PkcsUtils.GetSignerIndex(this.m_signedCms.GetCryptMsgHandle(), this.m_parentSignerInfo, num2 + 1);
						}
						catch (CryptographicException)
						{
							if (num3 == 0)
							{
								throw;
							}
							throw new CryptographicException(num3);
						}
						uint num4 = 0U;
						invalidHandle2 = SafeLocalAllocHandle.InvalidHandle;
						PkcsUtils.GetParam(this.m_signedCms.GetCryptMsgHandle(), 28U, (uint)num2, out invalidHandle2, out num4);
						if (num4 != 0U)
						{
							try
							{
								byte[] array;
								byte* ptr;
								if ((array = this.m_encodedSignerInfo) == null || array.Length == 0)
								{
									ptr = null;
								}
								else
								{
									ptr = &array[0];
								}
								if (!CAPI.CAPISafe.CryptMsgVerifyCountersignatureEncoded(IntPtr.Zero, 65537U, invalidHandle2.DangerousGetHandle(), num4, new IntPtr((void*)ptr), (uint)this.m_encodedSignerInfo.Length, cert_CONTEXT.pCertInfo))
								{
									num3 = Marshal.GetLastWin32Error();
									continue;
								}
							}
							finally
							{
								byte[] array = null;
							}
							break;
						}
						num3 = -2146885618;
					}
					invalidHandle2.Dispose();
				}
				if (!verifySignatureOnly)
				{
					int num5 = SignerInfo.VerifyCertificate(certificate, extraStore);
					if (num5 != 0)
					{
						throw new CryptographicException(num5);
					}
				}
				safeLocalAllocHandle.Dispose();
			}
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x0001AC7C File Offset: 0x00018E7C
		[SecuritySafeCritical]
		private unsafe void RemoveCounterSignature(int parentIndex, int childIndex)
		{
			if (parentIndex < 0)
			{
				throw new ArgumentOutOfRangeException("parentIndex");
			}
			if (childIndex < 0)
			{
				throw new ArgumentOutOfRangeException("childIndex");
			}
			uint num = 0U;
			SafeLocalAllocHandle invalidHandle = SafeLocalAllocHandle.InvalidHandle;
			uint num2 = 0U;
			SafeLocalAllocHandle invalidHandle2 = SafeLocalAllocHandle.InvalidHandle;
			IntPtr zero = IntPtr.Zero;
			SafeCryptMsgHandle cryptMsgHandle = this.m_signedCms.GetCryptMsgHandle();
			uint num3;
			if (PkcsUtils.CmsSupported())
			{
				PkcsUtils.GetParam(cryptMsgHandle, 39U, (uint)parentIndex, out invalidHandle, out num);
				CAPI.CMSG_CMS_SIGNER_INFO cmsg_CMS_SIGNER_INFO = (CAPI.CMSG_CMS_SIGNER_INFO)Marshal.PtrToStructure(invalidHandle.DangerousGetHandle(), typeof(CAPI.CMSG_CMS_SIGNER_INFO));
				num3 = cmsg_CMS_SIGNER_INFO.UnauthAttrs.cAttr;
				zero = new IntPtr((long)cmsg_CMS_SIGNER_INFO.UnauthAttrs.rgAttr);
			}
			else
			{
				PkcsUtils.GetParam(cryptMsgHandle, 6U, (uint)parentIndex, out invalidHandle2, out num2);
				CAPI.CMSG_SIGNER_INFO cmsg_SIGNER_INFO = (CAPI.CMSG_SIGNER_INFO)Marshal.PtrToStructure(invalidHandle2.DangerousGetHandle(), typeof(CAPI.CMSG_SIGNER_INFO));
				num3 = cmsg_SIGNER_INFO.UnauthAttrs.cAttr;
				zero = new IntPtr((long)cmsg_SIGNER_INFO.UnauthAttrs.rgAttr);
			}
			for (uint num4 = 0U; num4 < num3; num4 += 1U)
			{
				CAPI.CRYPT_ATTRIBUTE crypt_ATTRIBUTE = (CAPI.CRYPT_ATTRIBUTE)Marshal.PtrToStructure(zero, typeof(CAPI.CRYPT_ATTRIBUTE));
				checked
				{
					if (string.Compare(crypt_ATTRIBUTE.pszObjId, "1.2.840.113549.1.9.6", StringComparison.OrdinalIgnoreCase) == 0 && crypt_ATTRIBUTE.cValue > 0U)
					{
						if (childIndex < (int)crypt_ATTRIBUTE.cValue)
						{
							CAPI.CMSG_CTRL_DEL_SIGNER_UNAUTH_ATTR_PARA cmsg_CTRL_DEL_SIGNER_UNAUTH_ATTR_PARA = new CAPI.CMSG_CTRL_DEL_SIGNER_UNAUTH_ATTR_PARA(Marshal.SizeOf(typeof(CAPI.CMSG_CTRL_DEL_SIGNER_UNAUTH_ATTR_PARA)));
							cmsg_CTRL_DEL_SIGNER_UNAUTH_ATTR_PARA.dwSignerIndex = (uint)parentIndex;
							cmsg_CTRL_DEL_SIGNER_UNAUTH_ATTR_PARA.dwUnauthAttrIndex = num4;
							if (!CAPI.CryptMsgControl(cryptMsgHandle, 0U, 9U, new IntPtr(unchecked((void*)(&cmsg_CTRL_DEL_SIGNER_UNAUTH_ATTR_PARA)))))
							{
								throw new CryptographicException(Marshal.GetLastWin32Error());
							}
							if (crypt_ATTRIBUTE.cValue > 1U)
							{
								try
								{
									uint num5 = (uint)(unchecked((ulong)(checked(crypt_ATTRIBUTE.cValue - 1U))) * (ulong)(unchecked((long)Marshal.SizeOf(typeof(CAPI.CRYPTOAPI_BLOB)))));
									SafeLocalAllocHandle safeLocalAllocHandle = CAPI.LocalAlloc(64U, new IntPtr((long)(unchecked((ulong)num5))));
									CAPI.CRYPTOAPI_BLOB* ptr = (CAPI.CRYPTOAPI_BLOB*)(void*)crypt_ATTRIBUTE.rgValue;
									CAPI.CRYPTOAPI_BLOB* ptr2 = (CAPI.CRYPTOAPI_BLOB*)(void*)safeLocalAllocHandle.DangerousGetHandle();
									int i = 0;
									while (i < (int)crypt_ATTRIBUTE.cValue)
									{
										if (i != childIndex)
										{
											*ptr2 = *ptr;
										}
										i++;
										ptr++;
										ptr2++;
									}
									CAPI.CRYPT_ATTRIBUTE crypt_ATTRIBUTE2 = default(CAPI.CRYPT_ATTRIBUTE);
									crypt_ATTRIBUTE2.pszObjId = crypt_ATTRIBUTE.pszObjId;
									crypt_ATTRIBUTE2.cValue = crypt_ATTRIBUTE.cValue - 1U;
									crypt_ATTRIBUTE2.rgValue = safeLocalAllocHandle.DangerousGetHandle();
									SafeLocalAllocHandle safeLocalAllocHandle2 = CAPI.LocalAlloc(64U, new IntPtr(Marshal.SizeOf(typeof(CAPI.CRYPT_ATTRIBUTE))));
									Marshal.StructureToPtr(crypt_ATTRIBUTE2, safeLocalAllocHandle2.DangerousGetHandle(), false);
									byte[] array;
									try
									{
										if (!CAPI.EncodeObject(new IntPtr(22L), safeLocalAllocHandle2.DangerousGetHandle(), out array))
										{
											throw new CryptographicException(Marshal.GetLastWin32Error());
										}
									}
									finally
									{
										Marshal.DestroyStructure(safeLocalAllocHandle2.DangerousGetHandle(), typeof(CAPI.CRYPT_ATTRIBUTE));
										safeLocalAllocHandle2.Dispose();
									}
									try
									{
										fixed (byte* ptr3 = &array[0])
										{
											byte* ptr4 = ptr3;
											CAPI.CMSG_CTRL_ADD_SIGNER_UNAUTH_ATTR_PARA cmsg_CTRL_ADD_SIGNER_UNAUTH_ATTR_PARA = new CAPI.CMSG_CTRL_ADD_SIGNER_UNAUTH_ATTR_PARA(Marshal.SizeOf(typeof(CAPI.CMSG_CTRL_ADD_SIGNER_UNAUTH_ATTR_PARA)));
											cmsg_CTRL_ADD_SIGNER_UNAUTH_ATTR_PARA.dwSignerIndex = (uint)parentIndex;
											cmsg_CTRL_ADD_SIGNER_UNAUTH_ATTR_PARA.blob.cbData = (uint)array.Length;
											cmsg_CTRL_ADD_SIGNER_UNAUTH_ATTR_PARA.blob.pbData = new IntPtr((void*)ptr4);
											if (!CAPI.CryptMsgControl(cryptMsgHandle, 0U, 8U, new IntPtr(unchecked((void*)(&cmsg_CTRL_ADD_SIGNER_UNAUTH_ATTR_PARA)))))
											{
												throw new CryptographicException(Marshal.GetLastWin32Error());
											}
										}
									}
									finally
									{
										byte* ptr3 = null;
									}
									safeLocalAllocHandle.Dispose();
								}
								catch (CryptographicException)
								{
									byte[] array2;
									if (CAPI.EncodeObject(new IntPtr(22L), zero, out array2))
									{
										fixed (byte* ptr5 = &array2[0])
										{
											byte* ptr6 = ptr5;
											CAPI.CMSG_CTRL_ADD_SIGNER_UNAUTH_ATTR_PARA cmsg_CTRL_ADD_SIGNER_UNAUTH_ATTR_PARA2 = new CAPI.CMSG_CTRL_ADD_SIGNER_UNAUTH_ATTR_PARA(Marshal.SizeOf(typeof(CAPI.CMSG_CTRL_ADD_SIGNER_UNAUTH_ATTR_PARA)));
											cmsg_CTRL_ADD_SIGNER_UNAUTH_ATTR_PARA2.dwSignerIndex = (uint)parentIndex;
											cmsg_CTRL_ADD_SIGNER_UNAUTH_ATTR_PARA2.blob.cbData = (uint)array2.Length;
											cmsg_CTRL_ADD_SIGNER_UNAUTH_ATTR_PARA2.blob.pbData = new IntPtr((void*)ptr6);
											CAPI.CryptMsgControl(cryptMsgHandle, 0U, 8U, new IntPtr(unchecked((void*)(&cmsg_CTRL_ADD_SIGNER_UNAUTH_ATTR_PARA2))));
										}
									}
									throw;
								}
							}
							return;
						}
						else
						{
							childIndex -= (int)crypt_ATTRIBUTE.cValue;
						}
					}
					zero = new IntPtr((long)zero + unchecked((long)Marshal.SizeOf(typeof(CAPI.CRYPT_ATTRIBUTE))));
				}
			}
			if (invalidHandle != null && !invalidHandle.IsInvalid)
			{
				invalidHandle.Dispose();
			}
			if (invalidHandle2 != null && !invalidHandle2.IsInvalid)
			{
				invalidHandle2.Dispose();
			}
			throw new CryptographicException(-2146885618);
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x0001B104 File Offset: 0x00019304
		[SecuritySafeCritical]
		private unsafe static int VerifyCertificate(X509Certificate2 certificate, X509Certificate2Collection extraStore)
		{
			int num2;
			int num = X509Utils.VerifyCertificate(X509Utils.GetCertContext(certificate), null, null, X509RevocationMode.Online, X509RevocationFlag.ExcludeRoot, DateTime.Now, new TimeSpan(0, 0, 0), extraStore, new IntPtr(1L), new IntPtr((void*)(&num2)));
			if (num != 0)
			{
				return num2;
			}
			foreach (X509Extension x509Extension in certificate.Extensions)
			{
				if (string.Compare(x509Extension.Oid.Value, "2.5.29.15", StringComparison.OrdinalIgnoreCase) == 0)
				{
					X509KeyUsageExtension x509KeyUsageExtension = new X509KeyUsageExtension();
					x509KeyUsageExtension.CopyFrom(x509Extension);
					if ((x509KeyUsageExtension.KeyUsages & X509KeyUsageFlags.DigitalSignature) == X509KeyUsageFlags.None && (x509KeyUsageExtension.KeyUsages & X509KeyUsageFlags.NonRepudiation) == X509KeyUsageFlags.None)
					{
						num = -2146762480;
						break;
					}
				}
			}
			return num;
		}

		// Token: 0x0400050A RID: 1290
		private X509Certificate2 m_certificate;

		// Token: 0x0400050B RID: 1291
		private SubjectIdentifier m_signerIdentifier;

		// Token: 0x0400050C RID: 1292
		private CryptographicAttributeObjectCollection m_signedAttributes;

		// Token: 0x0400050D RID: 1293
		private CryptographicAttributeObjectCollection m_unsignedAttributes;

		// Token: 0x0400050E RID: 1294
		private SignedCms m_signedCms;

		// Token: 0x0400050F RID: 1295
		private SignerInfo m_parentSignerInfo;

		// Token: 0x04000510 RID: 1296
		private byte[] m_encodedSignerInfo;

		// Token: 0x04000511 RID: 1297
		[SecurityCritical]
		private SafeLocalAllocHandle m_pbCmsgSignerInfo;

		// Token: 0x04000512 RID: 1298
		private CAPI.CMSG_SIGNER_INFO m_cmsgSignerInfo;
	}
}
