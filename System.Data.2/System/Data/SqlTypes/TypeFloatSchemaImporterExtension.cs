using System;

namespace System.Data.SqlTypes
{
	/// <summary>The <see cref="T:System.Data.SqlTypes.TypeFloatSchemaImporterExtension" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</summary>
	// Token: 0x0200017A RID: 378
	public sealed class TypeFloatSchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.TypeFloatSchemaImporterExtension" /> class.</summary>
		// Token: 0x06001776 RID: 6006 RVA: 0x000A84DC File Offset: 0x000A78DC
		public TypeFloatSchemaImporterExtension()
			: base("float", "System.Data.SqlTypes.SqlDouble")
		{
		}
	}
}
