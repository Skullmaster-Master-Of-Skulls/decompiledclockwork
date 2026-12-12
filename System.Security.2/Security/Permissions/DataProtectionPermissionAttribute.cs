using System;

namespace System.Security.Permissions
{
	/// <summary>Allows security actions for <see cref="T:System.Security.Permissions.DataProtectionPermission" /> to be applied to code using declarative security. This class cannot be inherited.</summary>
	// Token: 0x0200000A RID: 10
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[Serializable]
	public sealed class DataProtectionPermissionAttribute : CodeAccessSecurityAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Permissions.DataProtectionPermissionAttribute" /> class with the specified <see cref="T:System.Security.Permissions.SecurityAction" />.</summary>
		/// <param name="action">One of the <see cref="T:System.Security.Permissions.SecurityAction" /> values.</param>
		// Token: 0x06000020 RID: 32 RVA: 0x0000281C File Offset: 0x00000A1C
		public DataProtectionPermissionAttribute(SecurityAction action)
			: base(action)
		{
		}

		/// <summary>Gets or sets the data protection permissions.</summary>
		/// <returns>A bitwise combination of the <see cref="T:System.Security.Permissions.DataProtectionPermissionFlags" /> values. The default is <see cref="F:System.Security.Permissions.DataProtectionPermissionFlags.NoFlags" />.</returns>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002825 File Offset: 0x00000A25
		// (set) Token: 0x06000022 RID: 34 RVA: 0x0000282D File Offset: 0x00000A2D
		public DataProtectionPermissionFlags Flags
		{
			get
			{
				return this.m_flags;
			}
			set
			{
				DataProtectionPermission.VerifyFlags(value);
				this.m_flags = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether data can be encrypted using the <see cref="T:System.Security.Cryptography.ProtectedData" /> class.</summary>
		/// <returns>
		///   <see langword="true" /> if data can be encrypted; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000023 RID: 35 RVA: 0x0000283C File Offset: 0x00000A3C
		// (set) Token: 0x06000024 RID: 36 RVA: 0x00002849 File Offset: 0x00000A49
		public bool ProtectData
		{
			get
			{
				return (this.m_flags & DataProtectionPermissionFlags.ProtectData) > DataProtectionPermissionFlags.NoFlags;
			}
			set
			{
				this.m_flags = (value ? (this.m_flags | DataProtectionPermissionFlags.ProtectData) : (this.m_flags & ~DataProtectionPermissionFlags.ProtectData));
			}
		}

		/// <summary>Gets or sets a value indicating whether data can be unencrypted using the <see cref="T:System.Security.Cryptography.ProtectedData" /> class.</summary>
		/// <returns>
		///   <see langword="true" /> if data can be unencrypted; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002867 File Offset: 0x00000A67
		// (set) Token: 0x06000026 RID: 38 RVA: 0x00002874 File Offset: 0x00000A74
		public bool UnprotectData
		{
			get
			{
				return (this.m_flags & DataProtectionPermissionFlags.UnprotectData) > DataProtectionPermissionFlags.NoFlags;
			}
			set
			{
				this.m_flags = (value ? (this.m_flags | DataProtectionPermissionFlags.UnprotectData) : (this.m_flags & ~DataProtectionPermissionFlags.UnprotectData));
			}
		}

		/// <summary>Gets or sets a value indicating whether memory can be encrypted using the <see cref="T:System.Security.Cryptography.ProtectedMemory" /> class.</summary>
		/// <returns>
		///   <see langword="true" /> if memory can be encrypted; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002892 File Offset: 0x00000A92
		// (set) Token: 0x06000028 RID: 40 RVA: 0x0000289F File Offset: 0x00000A9F
		public bool ProtectMemory
		{
			get
			{
				return (this.m_flags & DataProtectionPermissionFlags.ProtectMemory) > DataProtectionPermissionFlags.NoFlags;
			}
			set
			{
				this.m_flags = (value ? (this.m_flags | DataProtectionPermissionFlags.ProtectMemory) : (this.m_flags & ~DataProtectionPermissionFlags.ProtectMemory));
			}
		}

		/// <summary>Gets or sets a value indicating whether memory can be unencrypted using the <see cref="T:System.Security.Cryptography.ProtectedMemory" /> class.</summary>
		/// <returns>
		///   <see langword="true" /> if memory can be unencrypted; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000029 RID: 41 RVA: 0x000028BD File Offset: 0x00000ABD
		// (set) Token: 0x0600002A RID: 42 RVA: 0x000028CA File Offset: 0x00000ACA
		public bool UnprotectMemory
		{
			get
			{
				return (this.m_flags & DataProtectionPermissionFlags.UnprotectMemory) > DataProtectionPermissionFlags.NoFlags;
			}
			set
			{
				this.m_flags = (value ? (this.m_flags | DataProtectionPermissionFlags.UnprotectMemory) : (this.m_flags & ~DataProtectionPermissionFlags.UnprotectMemory));
			}
		}

		/// <summary>Creates and returns a new <see cref="T:System.Security.Permissions.DataProtectionPermission" />.</summary>
		/// <returns>A <see cref="T:System.Security.Permissions.DataProtectionPermission" /> that corresponds to the attribute.</returns>
		// Token: 0x0600002B RID: 43 RVA: 0x000028E8 File Offset: 0x00000AE8
		public override IPermission CreatePermission()
		{
			if (base.Unrestricted)
			{
				return new DataProtectionPermission(PermissionState.Unrestricted);
			}
			return new DataProtectionPermission(this.m_flags);
		}

		// Token: 0x0400005F RID: 95
		private DataProtectionPermissionFlags m_flags;
	}
}
