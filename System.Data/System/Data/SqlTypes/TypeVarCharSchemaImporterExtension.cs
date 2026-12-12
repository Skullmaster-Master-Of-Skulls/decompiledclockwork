using System;

namespace System.Data.SqlTypes
{
	// Token: 0x0200035B RID: 859
	public sealed class TypeVarCharSchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		// Token: 0x06002F12 RID: 12050 RVA: 0x002D3668 File Offset: 0x002D2A68
		public TypeVarCharSchemaImporterExtension()
			: base("varchar", "System.Data.SqlTypes.SqlString", false)
		{
		}
	}
}
