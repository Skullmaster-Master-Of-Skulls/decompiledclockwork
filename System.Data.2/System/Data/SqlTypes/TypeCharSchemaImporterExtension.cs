using System;

namespace System.Data.SqlTypes
{
	/// <summary>The <see cref="T:System.Data.SqlTypes.TypeCharSchemaImporterExtension" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</summary>
	// Token: 0x0200016A RID: 362
	public sealed class TypeCharSchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.TypeCharSchemaImporterExtension" /> class.</summary>
		// Token: 0x06001766 RID: 5990 RVA: 0x000A82DC File Offset: 0x000A76DC
		public TypeCharSchemaImporterExtension()
			: base("char", "System.Data.SqlTypes.SqlString", false)
		{
		}
	}
}
