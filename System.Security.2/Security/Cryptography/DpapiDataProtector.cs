using System;
using System.Security.Permissions;

namespace System.Security.Cryptography
{
	/// <summary>Provides simple data protection methods.</summary>
	// Token: 0x0200001E RID: 30
	public sealed class DpapiDataProtector : DataProtector
	{
		/// <summary>Gets or sets the scope of the data protection.</summary>
		/// <returns>One of the enumeration values that specifies the scope of the data protection (either the current user or the local machine). The default is <see cref="F:System.Security.Cryptography.DataProtectionScope.CurrentUser" />.</returns>
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000CD RID: 205 RVA: 0x0000518A File Offset: 0x0000338A
		// (set) Token: 0x060000CE RID: 206 RVA: 0x00005192 File Offset: 0x00003392
		public DataProtectionScope Scope { get; set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00004984 File Offset: 0x00002B84
		protected override bool PrependHashedPurposeToPlaintext
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000519B File Offset: 0x0000339B
		[SecuritySafeCritical]
		[DataProtectionPermission(SecurityAction.Assert, ProtectData = true)]
		protected override byte[] ProviderProtect(byte[] userData)
		{
			return ProtectedData.Protect(userData, this.GetHashedPurpose(), this.Scope);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000051AF File Offset: 0x000033AF
		[SecuritySafeCritical]
		[DataProtectionPermission(SecurityAction.Assert, UnprotectData = true)]
		protected override byte[] ProviderUnprotect(byte[] encryptedData)
		{
			return ProtectedData.Unprotect(encryptedData, this.GetHashedPurpose(), this.Scope);
		}

		/// <summary>Determines if the data must be re-encrypted.</summary>
		/// <param name="encryptedData">The encrypted data to be checked.</param>
		/// <returns>
		///   <see langword="true" /> if the data must be re-encrypted; otherwise, <see langword="false" />.</returns>
		// Token: 0x060000D2 RID: 210 RVA: 0x00004F9A File Offset: 0x0000319A
		public override bool IsReprotectRequired(byte[] encryptedData)
		{
			return true;
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Security.Cryptography.DpapiDataProtector" /> class by using the specified application name, primary purpose, and specific purposes.</summary>
		/// <param name="appName">The name of the application.</param>
		/// <param name="primaryPurpose">The primary purpose for the data protector.</param>
		/// <param name="specificPurpose">The specific purpose(s) for the data protector.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="appName" /> is an empty string or <see langword="null" />.  
		/// -or-  
		/// <paramref name="primaryPurpose" /> is an empty string or <see langword="null" />.  
		/// -or-  
		/// <paramref name="specificPurposes" /> contains an empty string or <see langword="null" />.</exception>
		// Token: 0x060000D3 RID: 211 RVA: 0x000051C3 File Offset: 0x000033C3
		[SecuritySafeCritical]
		[DataProtectionPermission(SecurityAction.Demand, Unrestricted = true)]
		public DpapiDataProtector(string appName, string primaryPurpose, params string[] specificPurpose)
			: base(appName, primaryPurpose, specificPurpose)
		{
		}
	}
}
