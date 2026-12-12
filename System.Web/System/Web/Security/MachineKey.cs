using System;
using System.Linq;
using System.Web.Configuration;
using System.Web.Security.Cryptography;
using System.Web.Util;

namespace System.Web.Security
{
	/// <summary>Provides a way to encrypt or hash data (or both) by using the same algorithms and key values that are used for ASP.NET forms authentication and view state.</summary>
	/// <exception cref="T:System.ArgumentNullException">The data to encrypt, hash, decrypt, or validate does not exist</exception>
	// Token: 0x020005E6 RID: 1510
	public static class MachineKey
	{
		/// <summary>Encrypts data and/or appends a hash-based message authentication code (HMAC).</summary>
		/// <param name="data">The data to encrypt. </param>
		/// <param name="protectionOption">Indicates whether the <paramref name="data" /> parameter should be encrypted and/or hashed.</param>
		/// <returns>The encrypted value, the input value with an HMAC appended, or the result of encrypting the input value with an HMAC appended. </returns>
		// Token: 0x06004C1E RID: 19486 RVA: 0x00103DFC File Offset: 0x00101FFC
		[Obsolete("This method is obsolete and is only provided for compatibility with existing code. It is recommended that new code use the Protect and Unprotect methods instead.")]
		public static string Encode(byte[] data, MachineKeyProtection protectionOption)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			if (protectionOption == MachineKeyProtection.All || protectionOption == MachineKeyProtection.Validation)
			{
				byte[] array = MachineKeySection.HashData(data, null, 0, data.Length);
				byte[] array2 = new byte[array.Length + data.Length];
				Buffer.BlockCopy(data, 0, array2, 0, data.Length);
				Buffer.BlockCopy(array, 0, array2, data.Length, array.Length);
				data = array2;
			}
			if (protectionOption == MachineKeyProtection.All || protectionOption == MachineKeyProtection.Encryption)
			{
				data = MachineKeySection.EncryptOrDecryptData(true, data, null, 0, data.Length, false, false, IVType.Random, !AppSettings.UseLegacyMachineKeyEncryption);
			}
			return CryptoUtil.BinaryToHex(data);
		}

		/// <summary>Decodes and/or validates data that has been encrypted or provided with a hash-based message authentication code (HMAC). </summary>
		/// <param name="encodedData">The encrypted data to decrypt and/or validate.</param>
		/// <param name="protectionOption">Indicates whether the <paramref name="encodedData" /> parameter should be encrypted and/or hashed. </param>
		/// <returns>A <see cref="T:System.Byte" /> array that represents the decrypted data.</returns>
		// Token: 0x06004C1F RID: 19487 RVA: 0x00103E7C File Offset: 0x0010207C
		[Obsolete("This method is obsolete and is only provided for compatibility with existing code. It is recommended that new code use the Protect and Unprotect methods instead.")]
		public static byte[] Decode(string encodedData, MachineKeyProtection protectionOption)
		{
			if (encodedData == null)
			{
				throw new ArgumentNullException("encodedData");
			}
			if (encodedData.Length % 2 != 0)
			{
				throw new ArgumentException(null, "encodedData");
			}
			byte[] array = null;
			try
			{
				array = CryptoUtil.HexToBinary(encodedData);
			}
			catch
			{
				throw new ArgumentException(null, "encodedData");
			}
			if (array == null || array.Length < 1)
			{
				throw new ArgumentException(null, "encodedData");
			}
			if (protectionOption == MachineKeyProtection.All || protectionOption == MachineKeyProtection.Encryption)
			{
				array = MachineKeySection.EncryptOrDecryptData(false, array, null, 0, array.Length, false, false, IVType.Random, !AppSettings.UseLegacyMachineKeyEncryption);
				if (array == null)
				{
					return null;
				}
			}
			if (protectionOption == MachineKeyProtection.All || protectionOption == MachineKeyProtection.Validation)
			{
				if (array.Length < MachineKeySection.HashSize)
				{
					return null;
				}
				byte[] array2 = array;
				array = new byte[array2.Length - MachineKeySection.HashSize];
				Buffer.BlockCopy(array2, 0, array, 0, array.Length);
				byte[] array3 = MachineKeySection.HashData(array, null, 0, array.Length);
				if (array3 == null || array3.Length != MachineKeySection.HashSize)
				{
					return null;
				}
				for (int i = 0; i < array3.Length; i++)
				{
					if (array3[i] != array2[array.Length + i])
					{
						return null;
					}
				}
			}
			return array;
		}

		/// <summary>Protects the specified data by encrypting or signing it.</summary>
		/// <param name="userData">The data to protect. This data is passed as plaintext.</param>
		/// <param name="purposes">A list of purposes for the data. If this value is specified, the same list must be passed to the <see cref="M:System.Web.Security.MachineKey.Unprotect(System.Byte[],System.String[])" /> method in order to decipher the returned ciphertext.</param>
		/// <returns>The ciphertext data.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="userData" /> parameter is null.</exception>
		/// <exception cref="T:System.ArgumentException">The purposes array contains one or more whitespace-only entries.</exception>
		// Token: 0x06004C20 RID: 19488 RVA: 0x00103F78 File Offset: 0x00102178
		public static byte[] Protect(byte[] userData, params string[] purposes)
		{
			if (userData == null)
			{
				throw new ArgumentNullException("userData");
			}
			if (purposes != null && purposes.Any<string>(new Func<string, bool>(string.IsNullOrWhiteSpace)))
			{
				throw new ArgumentException(SR.GetString("MachineKey_InvalidPurpose"), "purposes");
			}
			return MachineKey.Protect(AspNetCryptoServiceProvider.Instance, userData, purposes);
		}

		// Token: 0x06004C21 RID: 19489 RVA: 0x00103FCC File Offset: 0x001021CC
		internal static byte[] Protect(ICryptoServiceProvider cryptoServiceProvider, byte[] userData, string[] purposes)
		{
			Purpose purpose = Purpose.User_MachineKey_Protect.AppendSpecificPurposes(purposes);
			ICryptoService cryptoService = cryptoServiceProvider.GetCryptoService(purpose, CryptoServiceOptions.None);
			return cryptoService.Protect(userData);
		}

		/// <summary>Unprotects the specified data, which was protected by the <see cref="M:System.Web.Security.MachineKey.Protect(System.Byte[],System.String[])" /> method.</summary>
		/// <param name="protectedData">The ciphertext data to unprotect.</param>
		/// <param name="purposes">A list of purposes that describe what the data is meant for. This must be the same value that was passed to the <see cref="M:System.Web.Security.MachineKey.Protect(System.Byte[],System.String[])" /> method when the data was protected. </param>
		/// <returns>The plaintext data.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="protectedData" /> parameter is null.</exception>
		/// <exception cref="T:System.ArgumentException">The purposes array contains one or more whitespace-only entries.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">Possible causes include the following: The protected data was tampered with.The value of the <paramref name="purposes" /> parameter is not the same as the value that was specified when the data was protected.The application is deployed to more than one server and is using auto-generated encryption keys.</exception>
		// Token: 0x06004C22 RID: 19490 RVA: 0x00103FF8 File Offset: 0x001021F8
		public static byte[] Unprotect(byte[] protectedData, params string[] purposes)
		{
			if (protectedData == null)
			{
				throw new ArgumentNullException("protectedData");
			}
			if (purposes != null && purposes.Any<string>(new Func<string, bool>(string.IsNullOrWhiteSpace)))
			{
				throw new ArgumentException(SR.GetString("MachineKey_InvalidPurpose"), "purposes");
			}
			return MachineKey.Unprotect(AspNetCryptoServiceProvider.Instance, protectedData, purposes);
		}

		// Token: 0x06004C23 RID: 19491 RVA: 0x0010404C File Offset: 0x0010224C
		internal static byte[] Unprotect(ICryptoServiceProvider cryptoServiceProvider, byte[] protectedData, string[] purposes)
		{
			Purpose purpose = Purpose.User_MachineKey_Protect.AppendSpecificPurposes(purposes);
			ICryptoService cryptoService = cryptoServiceProvider.GetCryptoService(purpose, CryptoServiceOptions.None);
			return cryptoService.Unprotect(protectedData);
		}
	}
}
