using System;

namespace System.Security.Permissions
{
	/// <summary>Determines the permission flags that apply to a <see cref="T:System.ComponentModel.TypeDescriptor" />.</summary>
	// Token: 0x02000487 RID: 1159
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public sealed class TypeDescriptorPermissionAttribute : CodeAccessSecurityAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Permissions.TypeDescriptorPermissionAttribute" /> class with the specified <see cref="T:System.Security.Permissions.SecurityAction" />.</summary>
		/// <param name="action">One of the <see cref="T:System.Security.Permissions.SecurityAction" /> values.</param>
		// Token: 0x06002AF1 RID: 10993 RVA: 0x000C36AF File Offset: 0x000C18AF
		public TypeDescriptorPermissionAttribute(SecurityAction action)
			: base(action)
		{
		}

		/// <summary>Gets or sets the <see cref="T:System.Security.Permissions.TypeDescriptorPermissionFlags" /> for the <see cref="T:System.ComponentModel.TypeDescriptor" />.</summary>
		/// <returns>The <see cref="T:System.Security.Permissions.TypeDescriptorPermissionFlags" /> for the <see cref="T:System.ComponentModel.TypeDescriptor" />.</returns>
		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x06002AF2 RID: 10994 RVA: 0x000C36B8 File Offset: 0x000C18B8
		// (set) Token: 0x06002AF3 RID: 10995 RVA: 0x000C36C0 File Offset: 0x000C18C0
		public TypeDescriptorPermissionFlags Flags
		{
			get
			{
				return this.m_flags;
			}
			set
			{
				TypeDescriptorPermission.VerifyFlags(value);
				this.m_flags = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the type descriptor can be accessed from partial trust.</summary>
		/// <returns>
		///   <see langword="true" /> if the type descriptor can be accessed from partial trust; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x06002AF4 RID: 10996 RVA: 0x000C36CF File Offset: 0x000C18CF
		// (set) Token: 0x06002AF5 RID: 10997 RVA: 0x000C36DC File Offset: 0x000C18DC
		public bool RestrictedRegistrationAccess
		{
			get
			{
				return (this.m_flags & TypeDescriptorPermissionFlags.RestrictedRegistrationAccess) > TypeDescriptorPermissionFlags.NoFlags;
			}
			set
			{
				this.m_flags = (value ? (this.m_flags | TypeDescriptorPermissionFlags.RestrictedRegistrationAccess) : (this.m_flags & ~TypeDescriptorPermissionFlags.RestrictedRegistrationAccess));
			}
		}

		/// <summary>When overridden in a derived class, creates a permission object that can then be serialized into binary form and persistently stored along with the <see cref="T:System.Security.Permissions.SecurityAction" /> in an assembly's metadata.</summary>
		/// <returns>A serializable permission object.</returns>
		// Token: 0x06002AF6 RID: 10998 RVA: 0x000C36FA File Offset: 0x000C18FA
		public override IPermission CreatePermission()
		{
			if (base.Unrestricted)
			{
				return new TypeDescriptorPermission(PermissionState.Unrestricted);
			}
			return new TypeDescriptorPermission(this.m_flags);
		}

		// Token: 0x04002650 RID: 9808
		private TypeDescriptorPermissionFlags m_flags;
	}
}
