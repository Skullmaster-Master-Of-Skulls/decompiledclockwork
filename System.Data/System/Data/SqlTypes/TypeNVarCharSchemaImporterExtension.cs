using System;

namespace System.Data.SqlTypes
{
	// Token: 0x0200035C RID: 860
	public sealed class TypeNVarCharSchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		// Token: 0x06002F13 RID: 12051 RVA: 0x002D3688 File Offset: 0x002D2A88
		public TypeNVarCharSchemaImporterExtension()
			: base("nvarchar", "System.Data.SqlTypes.SqlString", false)
		{
		}
	}
}
