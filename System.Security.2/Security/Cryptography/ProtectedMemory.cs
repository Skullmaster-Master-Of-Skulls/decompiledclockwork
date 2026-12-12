using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.Security.Cryptography
{
	/// <summary>Provides methods for protecting and unprotecting memory. This class cannot be inherited.</summary>
	// Token: 0x0200001C RID: 28
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public static class ProtectedMemory
	{
		/// <summary>Protects the specified data.</summary>
		/// <param name="userData">The byte array containing data in memory to protect. The array must be a multiple of 16 bytes.</param>
		/// <param name="scope">One of the enumeration values that specifies the scope of memory protection.</param>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">
		///   <paramref name="userData" /> must be 16 bytes in length or in multiples of 16 bytes.</exception>
		/// <exception cref="T:System.NotSupportedException">The operating system does not support this method. This method can be used only with the Windows 2000 or later operating systems.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="userData" /> is <see langword="null" />.</exception>
		// Token: 0x060000BE RID: 190 RVA: 0x00004D7C File Offset: 0x00002F7C
		[SecuritySafeCritical]
		public static void Protect(byte[] userData, MemoryProtectionScope scope)
		{
			if (userData == null)
			{
				throw new ArgumentNullException("userData");
			}
			if (Environment.OSVersion.Platform == PlatformID.Win32Windows)
			{
				throw new NotSupportedException(SecurityResources.GetResourceString("NotSupported_PlatformRequiresNT"));
			}
			ProtectedMemory.VerifyScope(scope);
			if (userData.Length == 0 || (long)userData.Length % 16L != 0L)
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_DpApi_InvalidMemoryLength"));
			}
			try
			{
				int num = CAPI.SystemFunction040(userData, (uint)userData.Length, (uint)scope);
				if (num < 0)
				{
					throw new CryptographicException(CAPI.CAPISafe.LsaNtStatusToWinError(num));
				}
			}
			catch (EntryPointNotFoundException)
			{
				throw new NotSupportedException(SecurityResources.GetResourceString("NotSupported_PlatformRequiresNT"));
			}
		}

		/// <summary>Unprotects data in memory that was protected using the <see cref="M:System.Security.Cryptography.ProtectedMemory.Protect(System.Byte[],System.Security.Cryptography.MemoryProtectionScope)" /> method.</summary>
		/// <param name="encryptedData">The byte array in memory to unencrypt.</param>
		/// <param name="scope">One of the enumeration values that specifies the scope of memory protection.</param>
		/// <exception cref="T:System.NotSupportedException">The operating system does not support this method. This method can be used only with the Windows 2000 or later operating systems.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="encryptedData" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">
		///   <paramref name="encryptedData" /> is empty.  
		/// -or-  
		/// This call was not implemented.  
		/// -or-  
		/// NTSTATUS contains an error.</exception>
		// Token: 0x060000BF RID: 191 RVA: 0x00004E18 File Offset: 0x00003018
		[SecuritySafeCritical]
		public static void Unprotect(byte[] encryptedData, MemoryProtectionScope scope)
		{
			if (encryptedData == null)
			{
				throw new ArgumentNullException("encryptedData");
			}
			if (Environment.OSVersion.Platform == PlatformID.Win32Windows)
			{
				throw new NotSupportedException(SecurityResources.GetResourceString("NotSupported_PlatformRequiresNT"));
			}
			ProtectedMemory.VerifyScope(scope);
			if (encryptedData.Length == 0 || (long)encryptedData.Length % 16L != 0L)
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_DpApi_InvalidMemoryLength"));
			}
			try
			{
				int num = CAPI.SystemFunction041(encryptedData, (uint)encryptedData.Length, (uint)scope);
				if (num < 0)
				{
					throw new CryptographicException(CAPI.CAPISafe.LsaNtStatusToWinError(num));
				}
			}
			catch (EntryPointNotFoundException)
			{
				throw new NotSupportedException(SecurityResources.GetResourceString("NotSupported_PlatformRequiresNT"));
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00004EB4 File Offset: 0x000030B4
		private static void VerifyScope(MemoryProtectionScope scope)
		{
			if (scope != MemoryProtectionScope.SameProcess && scope != MemoryProtectionScope.CrossProcess && scope != MemoryProtectionScope.SameLogon)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SecurityResources.GetResourceString("Arg_EnumIllegalVal"), new object[] { (int)scope }));
			}
		}
	}
}
