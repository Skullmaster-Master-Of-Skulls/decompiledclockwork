using System;

namespace System.Data.SqlTypes
{
	/// <summary>The <see cref="T:System.Data.SqlTypes.TypeNCharSchemaImporterExtension" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</summary>
	// Token: 0x0200016B RID: 363
	public sealed class TypeNCharSchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.TypeNCharSchemaImporterExtension" /> class.</summary>
		// Token: 0x06001767 RID: 5991 RVA: 0x000A82FC File Offset: 0x000A76FC
		public TypeNCharSchemaImporterExtension()
			: base("nchar", "System.Data.SqlTypes.SqlString", false)
		{
		}
	}
}
