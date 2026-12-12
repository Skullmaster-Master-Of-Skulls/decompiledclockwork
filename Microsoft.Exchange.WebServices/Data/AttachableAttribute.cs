using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// The Attachable attribute decorates item classes that can be attached to other items.
	/// </summary>
	// Token: 0x02000002 RID: 2
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	internal sealed class AttachableAttribute : Attribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.AttachableAttribute" /> class.
		/// </summary>
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000010D0
		internal AttachableAttribute()
		{
		}
	}
}
