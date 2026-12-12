using System;

namespace System.Data.SqlTypes
{
	/// <summary>The <see cref="T:System.Data.SqlTypes.TypeVarBinarySchemaImporterExtension" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</summary>
	// Token: 0x02000170 RID: 368
	public sealed class TypeVarBinarySchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.TypeVarBinarySchemaImporterExtension" /> class.</summary>
		// Token: 0x0600176C RID: 5996 RVA: 0x000A839C File Offset: 0x000A779C
		public TypeVarBinarySchemaImporterExtension()
			: base("varbinary", "System.Data.SqlTypes.SqlBinary", false)
		{
		}
	}
}
