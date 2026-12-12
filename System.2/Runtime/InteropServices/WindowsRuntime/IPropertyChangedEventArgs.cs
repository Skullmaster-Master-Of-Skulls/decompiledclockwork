using System;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020003E8 RID: 1000
	[Guid("4f33a9a0-5cf4-47a4-b16f-d7faaf17457e")]
	[ComImport]
	internal interface IPropertyChangedEventArgs
	{
		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x0600260C RID: 9740
		string PropertyName { get; }
	}
}
