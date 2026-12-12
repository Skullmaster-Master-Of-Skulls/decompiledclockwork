using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides data for the <see cref="E:System.ComponentModel.TypeDescriptor.Refreshed" /> event.</summary>
	// Token: 0x020005A3 RID: 1443
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class RefreshEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.RefreshEventArgs" /> class with the component that has changed.</summary>
		/// <param name="componentChanged">The component that changed.</param>
		// Token: 0x060035E7 RID: 13799 RVA: 0x000EBA61 File Offset: 0x000E9C61
		public RefreshEventArgs(object componentChanged)
		{
			this.componentChanged = componentChanged;
			this.typeChanged = componentChanged.GetType();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.RefreshEventArgs" /> class with the type of component that has changed.</summary>
		/// <param name="typeChanged">The <see cref="T:System.Type" /> that changed.</param>
		// Token: 0x060035E8 RID: 13800 RVA: 0x000EBA7C File Offset: 0x000E9C7C
		public RefreshEventArgs(Type typeChanged)
		{
			this.typeChanged = typeChanged;
		}

		/// <summary>Gets the component that changed its properties, events, or extenders.</summary>
		/// <returns>The component that changed its properties, events, or extenders, or <see langword="null" /> if all components of the same type have changed.</returns>
		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x060035E9 RID: 13801 RVA: 0x000EBA8B File Offset: 0x000E9C8B
		public object ComponentChanged
		{
			get
			{
				return this.componentChanged;
			}
		}

		/// <summary>Gets the <see cref="T:System.Type" /> that changed its properties or events.</summary>
		/// <returns>The <see cref="T:System.Type" /> that changed its properties or events.</returns>
		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x060035EA RID: 13802 RVA: 0x000EBA93 File Offset: 0x000E9C93
		public Type TypeChanged
		{
			get
			{
				return this.typeChanged;
			}
		}

		// Token: 0x04002A73 RID: 10867
		private object componentChanged;

		// Token: 0x04002A74 RID: 10868
		private Type typeChanged;
	}
}
