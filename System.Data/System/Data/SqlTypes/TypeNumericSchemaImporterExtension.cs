using System;

namespace System.Data.SqlTypes
{
	// Token: 0x02000363 RID: 867
	public sealed class TypeNumericSchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		// Token: 0x06002F1A RID: 12058 RVA: 0x002D3768 File Offset: 0x002D2B68
		public TypeNumericSchemaImporterExtension()
			: base("numeric", "System.Data.SqlTypes.SqlDecimal", false)
		{
		}
	}
}
