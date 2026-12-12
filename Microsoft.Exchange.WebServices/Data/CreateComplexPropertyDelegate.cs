using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Delegate used to create instances of ComplexProperty
	/// </summary>
	/// <typeparam name="TComplexProperty">Type of complex property.</typeparam>
	// Token: 0x020002CC RID: 716
	// (Invoke) Token: 0x06001974 RID: 6516
	internal delegate TComplexProperty CreateComplexPropertyDelegate<TComplexProperty>() where TComplexProperty : ComplexProperty;
}
