using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides data for the <see cref="E:System.ComponentModel.INotifyPropertyChanging.PropertyChanging" /> event.</summary>
	// Token: 0x02000598 RID: 1432
	[global::__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class PropertyChangingEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.PropertyChangingEventArgs" /> class.</summary>
		/// <param name="propertyName">The name of the property whose value is changing.</param>
		// Token: 0x06003515 RID: 13589 RVA: 0x000E72A1 File Offset: 0x000E54A1
		[global::__DynamicallyInvokable]
		public PropertyChangingEventArgs(string propertyName)
		{
			this.propertyName = propertyName;
		}

		/// <summary>Gets the name of the property whose value is changing.</summary>
		/// <returns>The name of the property whose value is changing.</returns>
		// Token: 0x17000CF7 RID: 3319
		// (get) Token: 0x06003516 RID: 13590 RVA: 0x000E72B0 File Offset: 0x000E54B0
		[global::__DynamicallyInvokable]
		public virtual string PropertyName
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.propertyName;
			}
		}

		// Token: 0x04002A23 RID: 10787
		private readonly string propertyName;
	}
}
