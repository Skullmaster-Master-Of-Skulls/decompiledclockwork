using System;

namespace System.ComponentModel
{
	/// <summary>Notifies clients that a property value has changed.</summary>
	// Token: 0x02000568 RID: 1384
	[global::__DynamicallyInvokable]
	public interface INotifyPropertyChanged
	{
		/// <summary>Occurs when a property value changes.</summary>
		// Token: 0x1400004E RID: 78
		// (add) Token: 0x0600339C RID: 13212
		// (remove) Token: 0x0600339D RID: 13213
		[global::__DynamicallyInvokable]
		event PropertyChangedEventHandler PropertyChanged;
	}
}
