using System;
using System.Security.Permissions;

namespace System.ComponentModel.Design.Serialization
{
	/// <summary>Provides data for the <see cref="E:System.ComponentModel.Design.Serialization.IDesignerSerializationManager.ResolveName" /> event.</summary>
	// Token: 0x02000610 RID: 1552
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class ResolveNameEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.Serialization.ResolveNameEventArgs" /> class.</summary>
		/// <param name="name">The name to resolve.</param>
		// Token: 0x060038CA RID: 14538 RVA: 0x000F179E File Offset: 0x000EF99E
		public ResolveNameEventArgs(string name)
		{
			this.name = name;
			this.value = null;
		}

		/// <summary>Gets the name of the object to resolve.</summary>
		/// <returns>The name of the object to resolve.</returns>
		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x060038CB RID: 14539 RVA: 0x000F17B4 File Offset: 0x000EF9B4
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Gets or sets the object that matches the name.</summary>
		/// <returns>The object that the name is associated with.</returns>
		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x060038CC RID: 14540 RVA: 0x000F17BC File Offset: 0x000EF9BC
		// (set) Token: 0x060038CD RID: 14541 RVA: 0x000F17C4 File Offset: 0x000EF9C4
		public object Value
		{
			get
			{
				return this.value;
			}
			set
			{
				this.value = value;
			}
		}

		// Token: 0x04002B60 RID: 11104
		private string name;

		// Token: 0x04002B61 RID: 11105
		private object value;
	}
}
