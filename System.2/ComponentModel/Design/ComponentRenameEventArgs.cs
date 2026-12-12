using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	/// <summary>Provides data for the <see cref="E:System.ComponentModel.Design.IComponentChangeService.ComponentRename" /> event.</summary>
	// Token: 0x020005D0 RID: 1488
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class ComponentRenameEventArgs : EventArgs
	{
		/// <summary>Gets the component that is being renamed.</summary>
		/// <returns>The component that is being renamed.</returns>
		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x0600375F RID: 14175 RVA: 0x000EFAD8 File Offset: 0x000EDCD8
		public object Component
		{
			get
			{
				return this.component;
			}
		}

		/// <summary>Gets the name of the component before the rename event.</summary>
		/// <returns>The previous name of the component.</returns>
		// Token: 0x17000D52 RID: 3410
		// (get) Token: 0x06003760 RID: 14176 RVA: 0x000EFAE0 File Offset: 0x000EDCE0
		public virtual string OldName
		{
			get
			{
				return this.oldName;
			}
		}

		/// <summary>Gets the name of the component after the rename event.</summary>
		/// <returns>The name of the component after the rename event.</returns>
		// Token: 0x17000D53 RID: 3411
		// (get) Token: 0x06003761 RID: 14177 RVA: 0x000EFAE8 File Offset: 0x000EDCE8
		public virtual string NewName
		{
			get
			{
				return this.newName;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.ComponentRenameEventArgs" /> class.</summary>
		/// <param name="component">The component to be renamed.</param>
		/// <param name="oldName">The old name of the component.</param>
		/// <param name="newName">The new name of the component.</param>
		// Token: 0x06003762 RID: 14178 RVA: 0x000EFAF0 File Offset: 0x000EDCF0
		public ComponentRenameEventArgs(object component, string oldName, string newName)
		{
			this.oldName = oldName;
			this.newName = newName;
			this.component = component;
		}

		// Token: 0x04002AD6 RID: 10966
		private object component;

		// Token: 0x04002AD7 RID: 10967
		private string oldName;

		// Token: 0x04002AD8 RID: 10968
		private string newName;
	}
}
