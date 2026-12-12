using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	/// <summary>The <see cref="T:System.Security.Cryptography.Pkcs.AlgorithmIdentifier" /> class defines the algorithm used for a cryptographic operation.</summary>
	// Token: 0x02000082 RID: 130
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class AlgorithmIdentifier
	{
		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.AlgorithmIdentifier.#ctor" /> constructor creates an instance of the <see cref="T:System.Security.Cryptography.Pkcs.AlgorithmIdentifier" /> class by using a set of default parameters.</summary>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">A cryptographic operation could not be completed.</exception>
		// Token: 0x060004B5 RID: 1205 RVA: 0x00017A1D File Offset: 0x00015C1D
		public AlgorithmIdentifier()
		{
			this.Reset(Oid.FromOidValue("1.2.840.113549.3.7", OidGroup.EncryptionAlgorithm), 0, new byte[0]);
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.AlgorithmIdentifier.#ctor(System.Security.Cryptography.Oid)" /> constructor creates an instance of the <see cref="T:System.Security.Cryptography.Pkcs.AlgorithmIdentifier" /> class with the specified algorithm identifier.</summary>
		/// <param name="oid">An object identifier for the algorithm.</param>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">A cryptographic operation could not be completed.</exception>
		// Token: 0x060004B6 RID: 1206 RVA: 0x00017A3D File Offset: 0x00015C3D
		public AlgorithmIdentifier(Oid oid)
		{
			this.Reset(oid, 0, new byte[0]);
		}

		/// <summary>The <see cref="M:System.Security.Cryptography.Pkcs.AlgorithmIdentifier.#ctor(System.Security.Cryptography.Oid,System.Int32)" /> constructor creates an instance of the <see cref="T:System.Security.Cryptography.Pkcs.AlgorithmIdentifier" /> class with the specified algorithm identifier and key length.</summary>
		/// <param name="oid">An object identifier for the algorithm.</param>
		/// <param name="keyLength">The length, in bits, of the key.</param>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">A cryptographic operation could not be completed.</exception>
		// Token: 0x060004B7 RID: 1207 RVA: 0x00017A53 File Offset: 0x00015C53
		public AlgorithmIdentifier(Oid oid, int keyLength)
		{
			this.Reset(oid, keyLength, new byte[0]);
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00017A6C File Offset: 0x00015C6C
		[SecurityCritical]
		internal AlgorithmIdentifier(CAPI.CERT_PUBLIC_KEY_INFO keyInfo)
		{
			SafeLocalAllocHandle safeLocalAllocHandle = CAPI.LocalAlloc(64U, new IntPtr(Marshal.SizeOf(typeof(CAPI.CERT_PUBLIC_KEY_INFO))));
			Marshal.StructureToPtr(keyInfo, safeLocalAllocHandle.DangerousGetHandle(), false);
			int num = (int)CAPI.CAPISafe.CertGetPublicKeyLength(65537U, safeLocalAllocHandle.DangerousGetHandle());
			byte[] array = new byte[keyInfo.Algorithm.Parameters.cbData];
			if (array.Length != 0)
			{
				Marshal.Copy(keyInfo.Algorithm.Parameters.pbData, array, 0, array.Length);
			}
			Marshal.DestroyStructure(safeLocalAllocHandle.DangerousGetHandle(), typeof(CAPI.CERT_PUBLIC_KEY_INFO));
			safeLocalAllocHandle.Dispose();
			this.Reset(Oid.FromOidValue(keyInfo.Algorithm.pszObjId, OidGroup.PublicKeyAlgorithm), num, array);
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x00017B28 File Offset: 0x00015D28
		[SecurityCritical]
		internal AlgorithmIdentifier(CAPI.CRYPT_ALGORITHM_IDENTIFIER algorithmIdentifier)
		{
			int num = 0;
			uint num2 = 0U;
			SafeLocalAllocHandle invalidHandle = SafeLocalAllocHandle.InvalidHandle;
			byte[] array = new byte[0];
			uint num3 = X509Utils.OidToAlgId(algorithmIdentifier.pszObjId);
			if (num3 == 26114U)
			{
				if (algorithmIdentifier.Parameters.cbData > 0U)
				{
					if (!CAPI.DecodeObject(new IntPtr(41L), algorithmIdentifier.Parameters.pbData, algorithmIdentifier.Parameters.cbData, out invalidHandle, out num2))
					{
						throw new CryptographicException(Marshal.GetLastWin32Error());
					}
					CAPI.CRYPT_RC2_CBC_PARAMETERS crypt_RC2_CBC_PARAMETERS = (CAPI.CRYPT_RC2_CBC_PARAMETERS)Marshal.PtrToStructure(invalidHandle.DangerousGetHandle(), typeof(CAPI.CRYPT_RC2_CBC_PARAMETERS));
					uint dwVersion = crypt_RC2_CBC_PARAMETERS.dwVersion;
					if (dwVersion != 52U)
					{
						if (dwVersion != 58U)
						{
							if (dwVersion == 160U)
							{
								num = 40;
							}
						}
						else
						{
							num = 128;
						}
					}
					else
					{
						num = 56;
					}
					if (crypt_RC2_CBC_PARAMETERS.fIV)
					{
						array = (byte[])crypt_RC2_CBC_PARAMETERS.rgbIV.Clone();
					}
				}
			}
			else if (num3 == 26625U || num3 == 26113U || num3 == 26115U)
			{
				if (algorithmIdentifier.Parameters.cbData > 0U)
				{
					if (!CAPI.DecodeObject(new IntPtr(25L), algorithmIdentifier.Parameters.pbData, algorithmIdentifier.Parameters.cbData, out invalidHandle, out num2))
					{
						throw new CryptographicException(Marshal.GetLastWin32Error());
					}
					if ((ulong)num2 > (ulong)((long)Marshal.SizeOf(typeof(CAPI.CRYPTOAPI_BLOB))))
					{
						CAPI.CRYPTOAPI_BLOB cryptoapi_BLOB = (CAPI.CRYPTOAPI_BLOB)Marshal.PtrToStructure(invalidHandle.DangerousGetHandle(), typeof(CAPI.CRYPTOAPI_BLOB));
						if (num3 == 26625U)
						{
							if (cryptoapi_BLOB.cbData > 0U)
							{
								array = new byte[cryptoapi_BLOB.cbData];
								Marshal.Copy(cryptoapi_BLOB.pbData, array, 0, array.Length);
							}
						}
						else
						{
							array = new byte[num2];
							Marshal.Copy(invalidHandle.DangerousGetHandle(), array, 0, array.Length);
							Array.Clear(array, 4, (int)((long)array.Length - (long)((ulong)cryptoapi_BLOB.cbData) - 4L));
						}
					}
				}
				if (num3 == 26625U)
				{
					num = 128 - array.Length * 8;
				}
				else if (num3 == 26113U)
				{
					num = 64;
				}
				else
				{
					num = 192;
				}
			}
			else if (algorithmIdentifier.Parameters.cbData > 0U)
			{
				array = new byte[algorithmIdentifier.Parameters.cbData];
				Marshal.Copy(algorithmIdentifier.Parameters.pbData, array, 0, array.Length);
			}
			this.Reset(Oid.FromOidValue(algorithmIdentifier.pszObjId, OidGroup.All), num, array);
			invalidHandle.Dispose();
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.AlgorithmIdentifier.Oid" /> property sets or retrieves the <see cref="T:System.Security.Cryptography.Oid" /> object that specifies the object identifier for the algorithm.</summary>
		/// <returns>An <see cref="T:System.Security.Cryptography.Oid" /> object that represents the algorithm.</returns>
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060004BA RID: 1210 RVA: 0x00017D87 File Offset: 0x00015F87
		// (set) Token: 0x060004BB RID: 1211 RVA: 0x00017D8F File Offset: 0x00015F8F
		public Oid Oid
		{
			get
			{
				return this.m_oid;
			}
			set
			{
				this.m_oid = value;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.AlgorithmIdentifier.KeyLength" /> property sets or retrieves the key length, in bits. This property is not used for algorithms that use a fixed key length.</summary>
		/// <returns>An int value that represents the key length, in bits.</returns>
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x00017D98 File Offset: 0x00015F98
		// (set) Token: 0x060004BD RID: 1213 RVA: 0x00017DA0 File Offset: 0x00015FA0
		public int KeyLength
		{
			get
			{
				return this.m_keyLength;
			}
			set
			{
				this.m_keyLength = value;
			}
		}

		/// <summary>The <see cref="P:System.Security.Cryptography.Pkcs.AlgorithmIdentifier.Parameters" /> property sets or retrieves any parameters required by the algorithm.</summary>
		/// <returns>An array of byte values that specifies any parameters required by the algorithm.</returns>
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x00017DA9 File Offset: 0x00015FA9
		// (set) Token: 0x060004BF RID: 1215 RVA: 0x00017DB1 File Offset: 0x00015FB1
		public byte[] Parameters
		{
			get
			{
				return this.m_parameters;
			}
			set
			{
				this.m_parameters = value;
			}
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00017DBA File Offset: 0x00015FBA
		private void Reset(Oid oid, int keyLength, byte[] parameters)
		{
			this.m_oid = oid;
			this.m_keyLength = keyLength;
			this.m_parameters = parameters;
		}

		// Token: 0x040004FD RID: 1277
		private Oid m_oid;

		// Token: 0x040004FE RID: 1278
		private int m_keyLength;

		// Token: 0x040004FF RID: 1279
		private byte[] m_parameters;
	}
}
