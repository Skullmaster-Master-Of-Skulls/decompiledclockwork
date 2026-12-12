using System;

namespace System.Security.Permissions
{
	/// <summary>Allows security actions for <see cref="T:System.Security.Permissions.StorePermission" /> to be applied to code using declarative security. This class cannot be inherited.</summary>
	// Token: 0x02000483 RID: 1155
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public sealed class StorePermissionAttribute : CodeAccessSecurityAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Permissions.StorePermissionAttribute" /> class with the specified security action.</summary>
		/// <param name="action">One of the <see cref="T:System.Security.Permissions.SecurityAction" /> values.</param>
		// Token: 0x06002AD0 RID: 10960 RVA: 0x000C3172 File Offset: 0x000C1372
		public StorePermissionAttribute(SecurityAction action)
			: base(action)
		{
		}

		/// <summary>Gets or sets the store permissions.</summary>
		/// <returns>A bitwise combination of the <see cref="T:System.Security.Permissions.StorePermissionFlags" /> values. The default is <see cref="F:System.Security.Permissions.StorePermissionFlags.NoFlags" />.</returns>
		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x06002AD1 RID: 10961 RVA: 0x000C317B File Offset: 0x000C137B
		// (set) Token: 0x06002AD2 RID: 10962 RVA: 0x000C3183 File Offset: 0x000C1383
		public StorePermissionFlags Flags
		{
			get
			{
				return this.m_flags;
			}
			set
			{
				StorePermission.VerifyFlags(value);
				this.m_flags = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the code is permitted to create a store.</summary>
		/// <returns>
		///   <see langword="true" /> if the ability to create a store is allowed; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x06002AD3 RID: 10963 RVA: 0x000C3192 File Offset: 0x000C1392
		// (set) Token: 0x06002AD4 RID: 10964 RVA: 0x000C319F File Offset: 0x000C139F
		public bool CreateStore
		{
			get
			{
				return (this.m_flags & StorePermissionFlags.CreateStore) > StorePermissionFlags.NoFlags;
			}
			set
			{
				this.m_flags = (value ? (this.m_flags | StorePermissionFlags.CreateStore) : (this.m_flags & ~StorePermissionFlags.CreateStore));
			}
		}

		/// <summary>Gets or sets a value indicating whether the code is permitted to delete a store.</summary>
		/// <returns>
		///   <see langword="true" /> if the ability to delete a store is allowed; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x06002AD5 RID: 10965 RVA: 0x000C31BD File Offset: 0x000C13BD
		// (set) Token: 0x06002AD6 RID: 10966 RVA: 0x000C31CA File Offset: 0x000C13CA
		public bool DeleteStore
		{
			get
			{
				return (this.m_flags & StorePermissionFlags.DeleteStore) > StorePermissionFlags.NoFlags;
			}
			set
			{
				this.m_flags = (value ? (this.m_flags | StorePermissionFlags.DeleteStore) : (this.m_flags & ~StorePermissionFlags.DeleteStore));
			}
		}

		/// <summary>Gets or sets a value indicating whether the code is permitted to enumerate stores.</summary>
		/// <returns>
		///   <see langword="true" /> if the ability to enumerate stores is allowed; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x06002AD7 RID: 10967 RVA: 0x000C31E8 File Offset: 0x000C13E8
		// (set) Token: 0x06002AD8 RID: 10968 RVA: 0x000C31F5 File Offset: 0x000C13F5
		public bool EnumerateStores
		{
			get
			{
				return (this.m_flags & StorePermissionFlags.EnumerateStores) > StorePermissionFlags.NoFlags;
			}
			set
			{
				this.m_flags = (value ? (this.m_flags | StorePermissionFlags.EnumerateStores) : (this.m_flags & ~StorePermissionFlags.EnumerateStores));
			}
		}

		/// <summary>Gets or sets a value indicating whether the code is permitted to open a store.</summary>
		/// <returns>
		///   <see langword="true" /> if the ability to open a store is allowed; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x06002AD9 RID: 10969 RVA: 0x000C3213 File Offset: 0x000C1413
		// (set) Token: 0x06002ADA RID: 10970 RVA: 0x000C3221 File Offset: 0x000C1421
		public bool OpenStore
		{
			get
			{
				return (this.m_flags & StorePermissionFlags.OpenStore) > StorePermissionFlags.NoFlags;
			}
			set
			{
				this.m_flags = (value ? (this.m_flags | StorePermissionFlags.OpenStore) : (this.m_flags & ~StorePermissionFlags.OpenStore));
			}
		}

		/// <summary>Gets or sets a value indicating whether the code is permitted to add to a store.</summary>
		/// <returns>
		///   <see langword="true" /> if the ability to add to a store is allowed; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x06002ADB RID: 10971 RVA: 0x000C3240 File Offset: 0x000C1440
		// (set) Token: 0x06002ADC RID: 10972 RVA: 0x000C324E File Offset: 0x000C144E
		public bool AddToStore
		{
			get
			{
				return (this.m_flags & StorePermissionFlags.AddToStore) > StorePermissionFlags.NoFlags;
			}
			set
			{
				this.m_flags = (value ? (this.m_flags | StorePermissionFlags.AddToStore) : (this.m_flags & ~StorePermissionFlags.AddToStore));
			}
		}

		/// <summary>Gets or sets a value indicating whether the code is permitted to remove a certificate from a store.</summary>
		/// <returns>
		///   <see langword="true" /> if the ability to remove a certificate from a store is allowed; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x06002ADD RID: 10973 RVA: 0x000C326D File Offset: 0x000C146D
		// (set) Token: 0x06002ADE RID: 10974 RVA: 0x000C327B File Offset: 0x000C147B
		public bool RemoveFromStore
		{
			get
			{
				return (this.m_flags & StorePermissionFlags.RemoveFromStore) > StorePermissionFlags.NoFlags;
			}
			set
			{
				this.m_flags = (value ? (this.m_flags | StorePermissionFlags.RemoveFromStore) : (this.m_flags & ~StorePermissionFlags.RemoveFromStore));
			}
		}

		/// <summary>Gets or sets a value indicating whether the code is permitted to enumerate the certificates in a store.</summary>
		/// <returns>
		///   <see langword="true" /> if the ability to enumerate certificates is allowed; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x06002ADF RID: 10975 RVA: 0x000C329A File Offset: 0x000C149A
		// (set) Token: 0x06002AE0 RID: 10976 RVA: 0x000C32AB File Offset: 0x000C14AB
		public bool EnumerateCertificates
		{
			get
			{
				return (this.m_flags & StorePermissionFlags.EnumerateCertificates) > StorePermissionFlags.NoFlags;
			}
			set
			{
				this.m_flags = (value ? (this.m_flags | StorePermissionFlags.EnumerateCertificates) : (this.m_flags & ~StorePermissionFlags.EnumerateCertificates));
			}
		}

		/// <summary>Creates and returns a new <see cref="T:System.Security.Permissions.StorePermission" />.</summary>
		/// <returns>A <see cref="T:System.Security.Permissions.StorePermission" /> that corresponds to the attribute.</returns>
		// Token: 0x06002AE1 RID: 10977 RVA: 0x000C32D0 File Offset: 0x000C14D0
		public override IPermission CreatePermission()
		{
			if (base.Unrestricted)
			{
				return new StorePermission(PermissionState.Unrestricted);
			}
			return new StorePermission(this.m_flags);
		}

		// Token: 0x04002641 RID: 9793
		private StorePermissionFlags m_flags;
	}
}
