using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	/// <summary>Provides data for the <see cref="E:System.ComponentModel.Design.IComponentChangeService.ComponentAdded" />, <see cref="E:System.ComponentModel.Design.IComponentChangeService.ComponentAdding" />, <see cref="E:System.ComponentModel.Design.IComponentChangeService.ComponentRemoved" />, and <see cref="E:System.ComponentModel.Design.IComponentChangeService.ComponentRemoving" /> events.</summary>
	// Token: 0x020005CE RID: 1486
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class ComponentEventArgs : EventArgs
	{
		/// <summary>Gets the component associated with the event.</summary>
		/// <returns>The component associated with the event.</returns>
		// Token: 0x17000D50 RID: 3408
		// (get) Token: 0x06003759 RID: 14169 RVA: 0x000EFAC1 File Offset: 0x000EDCC1
		public virtual IComponent Component
		{
			get
			{
				return this.component;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.ComponentEventArgs" /> class.</summary>
		/// <param name="component">The component that is the source of the event.</param>
		// Token: 0x0600375A RID: 14170 RVA: 0x000EFAC9 File Offset: 0x000EDCC9
		public ComponentEventArgs(IComponent component)
		{
			this.component = component;
		}

		// Token: 0x04002AD5 RID: 10965
		private IComponent component;
	}
}
