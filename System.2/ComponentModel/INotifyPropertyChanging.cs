using System;

namespace System.ComponentModel
{
	/// <summary>Notifies clients that a property value is changing.</summary>
	// Token: 0x02000569 RID: 1385
	[global::__DynamicallyInvokable]
	public interface INotifyPropertyChanging
	{
		/// <summary>Occurs when a property value is changing.</summary>
		// Token: 0x1400004F RID: 79
		// (add) Token: 0x0600339E RID: 13214
		// (remove) Token: 0x0600339F RID: 13215
		[global::__DynamicallyInvokable]
		event PropertyChangingEventHandler PropertyChanging;
	}
}
