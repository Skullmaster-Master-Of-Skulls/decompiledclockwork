using System;

namespace System.Data.SqlTypes
{
	/// <summary>The <see cref="T:System.Data.SqlTypes.TypeDecimalSchemaImporterExtension" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</summary>
	// Token: 0x02000173 RID: 371
	public sealed class TypeDecimalSchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.TypeDecimalSchemaImporterExtension" /> class.</summary>
		// Token: 0x0600176F RID: 5999 RVA: 0x000A83FC File Offset: 0x000A77FC
		public TypeDecimalSchemaImporterExtension()
			: base("decimal", "System.Data.SqlTypes.SqlDecimal", false)
		{
		}
	}
}
