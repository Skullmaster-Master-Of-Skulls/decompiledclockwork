using System;

namespace System.Data.SqlTypes
{
	// Token: 0x0200036F RID: 879
	public sealed class TypeUniqueIdentifierSchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		// Token: 0x06002F26 RID: 12070 RVA: 0x002D38E8 File Offset: 0x002D2CE8
		public TypeUniqueIdentifierSchemaImporterExtension()
			: base("uniqueidentifier", "System.Data.SqlTypes.SqlGuid")
		{
		}
	}
}
