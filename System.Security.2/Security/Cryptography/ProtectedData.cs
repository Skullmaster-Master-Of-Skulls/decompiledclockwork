using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Cryptography
{
	/// <summary>Provides methods for encrypting and decrypting data. This class cannot be inherited.</summary>
	// Token: 0x0200001B RID: 27
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public static class ProtectedData
	{
		/// <summary>Encrypts the data in a specified byte array and returns a byte array that contains the encrypted data.</summary>
		/// <param name="userData">A byte array that contains data to encrypt.</param>
		/// <param name="optionalEntropy">An optional additional byte array used to increase the complexity of the encryption, or <see langword="null" /> for no additional complexity.</param>
		/// <param name="scope">One of the enumeration values that specifies the scope of encryption.</param>
		/// <returns>A byte array representing the encrypted data.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="userData" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The encryption failed.</exception>
		/// <exception cref="T:System.NotSupportedException">The operating system does not support this method.</exception>
		/// <exception cref="T:System.OutOfMemoryException">The system ran out of memory while encrypting the data.</exception>
		// Token: 0x060000BC RID: 188 RVA: 0x000049EC File Offset: 0x00002BEC
		[SecuritySafeCritical]
		public unsafe static byte[] Protect(byte[] userData, byte[] optionalEntropy, DataProtectionScope scope)
		{
			if (userData == null)
			{
				throw new ArgumentNullException("userData");
			}
			if (Environment.OSVersion.Platform == PlatformID.Win32Windows)
			{
				throw new NotSupportedException(SecurityResources.GetResourceString("NotSupported_PlatformRequiresNT"));
			}
			GCHandle gchandle = default(GCHandle);
			GCHandle gchandle2 = default(GCHandle);
			CAPI.CRYPTOAPI_BLOB cryptoapi_BLOB = default(CAPI.CRYPTOAPI_BLOB);
			RuntimeHelpers.PrepareConstrainedRegions();
			byte[] array2;
			try
			{
				gchandle = GCHandle.Alloc(userData, GCHandleType.Pinned);
				CAPI.CRYPTOAPI_BLOB cryptoapi_BLOB2 = default(CAPI.CRYPTOAPI_BLOB);
				cryptoapi_BLOB2.cbData = (uint)userData.Length;
				cryptoapi_BLOB2.pbData = gchandle.AddrOfPinnedObject();
				CAPI.CRYPTOAPI_BLOB cryptoapi_BLOB3 = default(CAPI.CRYPTOAPI_BLOB);
				if (optionalEntropy != null)
				{
					gchandle2 = GCHandle.Alloc(optionalEntropy, GCHandleType.Pinned);
					cryptoapi_BLOB3.cbData = (uint)optionalEntropy.Length;
					cryptoapi_BLOB3.pbData = gchandle2.AddrOfPinnedObject();
				}
				uint num = 1U;
				if (scope == DataProtectionScope.LocalMachine)
				{
					num |= 4U;
				}
				if (!CAPI.CryptProtectData(new IntPtr((void*)(&cryptoapi_BLOB2)), string.Empty, new IntPtr((void*)(&cryptoapi_BLOB3)), IntPtr.Zero, IntPtr.Zero, num, new IntPtr((void*)(&cryptoapi_BLOB))))
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					if (CAPI.ErrorMayBeCausedByUnloadedProfile(lastWin32Error))
					{
						throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_DpApi_ProfileMayNotBeLoaded"));
					}
					throw new CryptographicException(lastWin32Error);
				}
				else
				{
					if (cryptoapi_BLOB.pbData == IntPtr.Zero)
					{
						throw new OutOfMemoryException();
					}
					byte[] array = new byte[cryptoapi_BLOB.cbData];
					Marshal.Copy(cryptoapi_BLOB.pbData, array, 0, array.Length);
					array2 = array;
				}
			}
			catch (EntryPointNotFoundException)
			{
				throw new NotSupportedException(SecurityResources.GetResourceString("NotSupported_PlatformRequiresNT"));
			}
			finally
			{
				if (gchandle.IsAllocated)
				{
					gchandle.Free();
				}
				if (gchandle2.IsAllocated)
				{
					gchandle2.Free();
				}
				if (cryptoapi_BLOB.pbData != IntPtr.Zero)
				{
					CAPI.CAPISafe.ZeroMemory(cryptoapi_BLOB.pbData, cryptoapi_BLOB.cbData);
					CAPI.CAPISafe.LocalFree(cryptoapi_BLOB.pbData);
				}
			}
			return array2;
		}

		/// <summary>Decrypts the data in a specified byte array and returns a byte array that contains the decrypted data.</summary>
		/// <param name="encryptedData">A byte array containing data encrypted using the <see cref="M:System.Security.Cryptography.ProtectedData.Protect(System.Byte[],System.Byte[],System.Security.Cryptography.DataProtectionScope)" /> method.</param>
		/// <param name="optionalEntropy">An optional additional byte array that was used to encrypt the data, or <see langword="null" /> if the additional byte array was not used.</param>
		/// <param name="scope">One of the enumeration values that specifies the scope of data protection that was used to encrypt the data.</param>
		/// <returns>A byte array representing the decrypted data.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="encryptedData" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The decryption failed.</exception>
		/// <exception cref="T:System.NotSupportedException">The operating system does not support this method.</exception>
		/// <exception cref="T:System.OutOfMemoryException">Out of memory.</exception>
		// Token: 0x060000BD RID: 189 RVA: 0x00004BD0 File Offset: 0x00002DD0
		[SecuritySafeCritical]
		public unsafe static byte[] Unprotect(byte[] encryptedData, byte[] optionalEntropy, DataProtectionScope scope)
		{
			if (encryptedData == null)
			{
				throw new ArgumentNullException("encryptedData");
			}
			if (Environment.OSVersion.Platform == PlatformID.Win32Windows)
			{
				throw new NotSupportedException(SecurityResources.GetResourceString("NotSupported_PlatformRequiresNT"));
			}
			GCHandle gchandle = default(GCHandle);
			GCHandle gchandle2 = default(GCHandle);
			CAPI.CRYPTOAPI_BLOB cryptoapi_BLOB = default(CAPI.CRYPTOAPI_BLOB);
			RuntimeHelpers.PrepareConstrainedRegions();
			byte[] array2;
			try
			{
				gchandle = GCHandle.Alloc(encryptedData, GCHandleType.Pinned);
				CAPI.CRYPTOAPI_BLOB cryptoapi_BLOB2 = default(CAPI.CRYPTOAPI_BLOB);
				cryptoapi_BLOB2.cbData = (uint)encryptedData.Length;
				cryptoapi_BLOB2.pbData = gchandle.AddrOfPinnedObject();
				CAPI.CRYPTOAPI_BLOB cryptoapi_BLOB3 = default(CAPI.CRYPTOAPI_BLOB);
				if (optionalEntropy != null)
				{
					gchandle2 = GCHandle.Alloc(optionalEntropy, GCHandleType.Pinned);
					cryptoapi_BLOB3.cbData = (uint)optionalEntropy.Length;
					cryptoapi_BLOB3.pbData = gchandle2.AddrOfPinnedObject();
				}
				uint num = 1U;
				if (scope == DataProtectionScope.LocalMachine)
				{
					num |= 4U;
				}
				if (!CAPI.CryptUnprotectData(new IntPtr((void*)(&cryptoapi_BLOB2)), IntPtr.Zero, new IntPtr((void*)(&cryptoapi_BLOB3)), IntPtr.Zero, IntPtr.Zero, num, new IntPtr((void*)(&cryptoapi_BLOB))))
				{
					throw new CryptographicException(Marshal.GetLastWin32Error());
				}
				if (cryptoapi_BLOB.pbData == IntPtr.Zero)
				{
					throw new OutOfMemoryException();
				}
				byte[] array = new byte[cryptoapi_BLOB.cbData];
				Marshal.Copy(cryptoapi_BLOB.pbData, array, 0, array.Length);
				array2 = array;
			}
			catch (EntryPointNotFoundException)
			{
				throw new NotSupportedException(SecurityResources.GetResourceString("NotSupported_PlatformRequiresNT"));
			}
			finally
			{
				if (gchandle.IsAllocated)
				{
					gchandle.Free();
				}
				if (gchandle2.IsAllocated)
				{
					gchandle2.Free();
				}
				if (cryptoapi_BLOB.pbData != IntPtr.Zero)
				{
					CAPI.CAPISafe.ZeroMemory(cryptoapi_BLOB.pbData, cryptoapi_BLOB.cbData);
					CAPI.CAPISafe.LocalFree(cryptoapi_BLOB.pbData);
				}
			}
			return array2;
		}
	}
}
