using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	/// <summary>Provides data for the <see cref="E:System.ComponentModel.Design.IComponentChangeService.ComponentChanged" /> event. This class cannot be inherited.</summary>
	// Token: 0x020005CA RID: 1482
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class ComponentChangedEventArgs : EventArgs
	{
		/// <summary>Gets the component that was modified.</summary>
		/// <returns>An <see cref="T:System.Object" /> that represents the component that was modified.</returns>
		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x06003749 RID: 14153 RVA: 0x000EFA56 File Offset: 0x000EDC56
		public object Component
		{
			get
			{
				return this.component;
			}
		}

		/// <summary>Gets the member that has been changed.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.MemberDescriptor" /> that indicates the member that has been changed.</returns>
		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x0600374A RID: 14154 RVA: 0x000EFA5E File Offset: 0x000EDC5E
		public MemberDescriptor Member
		{
			get
			{
				return this.member;
			}
		}

		/// <summary>Gets the new value of the changed member.</summary>
		/// <returns>The new value of the changed member. This property can be <see langword="null" />.</returns>
		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x0600374B RID: 14155 RVA: 0x000EFA66 File Offset: 0x000EDC66
		public object NewValue
		{
			get
			{
				return this.newValue;
			}
		}

		/// <summary>Gets the old value of the changed member.</summary>
		/// <returns>The old value of the changed member. This property can be <see langword="null" />.</returns>
		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x0600374C RID: 14156 RVA: 0x000EFA6E File Offset: 0x000EDC6E
		public object OldValue
		{
			get
			{
				return this.oldValue;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.ComponentChangedEventArgs" /> class.</summary>
		/// <param name="component">The component that was changed.</param>
		/// <param name="member">A <see cref="T:System.ComponentModel.MemberDescriptor" /> that represents the member that was changed.</param>
		/// <param name="oldValue">The old value of the changed member.</param>
		/// <param name="newValue">The new value of the changed member.</param>
		// Token: 0x0600374D RID: 14157 RVA: 0x000EFA76 File Offset: 0x000EDC76
		public ComponentChangedEventArgs(object component, MemberDescriptor member, object oldValue, object newValue)
		{
			this.component = component;
			this.member = member;
			this.oldValue = oldValue;
			this.newValue = newValue;
		}

		// Token: 0x04002ACF RID: 10959
		private object component;

		// Token: 0x04002AD0 RID: 10960
		private MemberDescriptor member;

		// Token: 0x04002AD1 RID: 10961
		private object oldValue;

		// Token: 0x04002AD2 RID: 10962
		private object newValue;
	}
}
