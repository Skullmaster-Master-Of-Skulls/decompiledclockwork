using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	/// <summary>Specifies the base attribute class for declarative security from which <see cref="T:System.Security.Permissions.CodeAccessSecurityAttribute" /> is derived.</summary>
	// Token: 0x020002C2 RID: 706
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public abstract class SecurityAttribute : Attribute
	{
		/// <summary>Initializes a new instance of <see cref="T:System.Security.Permissions.SecurityAttribute" /> with the specified <see cref="T:System.Security.Permissions.SecurityAction" />.</summary>
		/// <param name="action">One of the <see cref="T:System.Security.Permissions.SecurityAction" /> values.</param>
		// Token: 0x0600252F RID: 9519 RVA: 0x000878E4 File Offset: 0x00085AE4
		protected SecurityAttribute(SecurityAction action)
		{
			this.m_action = action;
		}

		/// <summary>Gets or sets a security action.</summary>
		/// <returns>One of the <see cref="T:System.Security.Permissions.SecurityAction" /> values.</returns>
		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06002530 RID: 9520 RVA: 0x000878F3 File Offset: 0x00085AF3
		// (set) Token: 0x06002531 RID: 9521 RVA: 0x000878FB File Offset: 0x00085AFB
		public SecurityAction Action
		{
			get
			{
				return this.m_action;
			}
			set
			{
				this.m_action = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether full (unrestricted) permission to the resource protected by the attribute is declared.</summary>
		/// <returns>
		///   <see langword="true" /> if full permission to the protected resource is declared; otherwise, <see langword="false" />.</returns>
		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06002532 RID: 9522 RVA: 0x00087904 File Offset: 0x00085B04
		// (set) Token: 0x06002533 RID: 9523 RVA: 0x0008790C File Offset: 0x00085B0C
		public bool Unrestricted
		{
			get
			{
				return this.m_unrestricted;
			}
			set
			{
				this.m_unrestricted = value;
			}
		}

		/// <summary>When overridden in a derived class, creates a permission object that can then be serialized into binary form and persistently stored along with the <see cref="T:System.Security.Permissions.SecurityAction" /> in an assembly's metadata.</summary>
		/// <returns>A serializable permission object.</returns>
		// Token: 0x06002534 RID: 9524
		public abstract IPermission CreatePermission();

		// Token: 0x06002535 RID: 9525 RVA: 0x00087918 File Offset: 0x00085B18
		[SecurityCritical]
		internal static IntPtr FindSecurityAttributeTypeHandle(string typeName)
		{
			PermissionSet.s_fullTrust.Assert();
			Type type = Type.GetType(typeName, false, false);
			if (type == null)
			{
				return IntPtr.Zero;
			}
			return type.TypeHandle.Value;
		}

		// Token: 0x04000E2B RID: 3627
		internal SecurityAction m_action;

		// Token: 0x04000E2C RID: 3628
		internal bool m_unrestricted;
	}
}
