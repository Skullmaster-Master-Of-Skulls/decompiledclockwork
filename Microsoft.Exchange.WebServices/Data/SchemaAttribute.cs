using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// The Schema attribute decorates classes that contain EWS schema definitions.
	/// </summary>
	// Token: 0x02000005 RID: 5
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	internal sealed class SchemaAttribute : Attribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.SchemaAttribute" /> class.
		/// </summary>
		// Token: 0x06000006 RID: 6 RVA: 0x00002106 File Offset: 0x00001106
		internal SchemaAttribute()
		{
		}
	}
}
