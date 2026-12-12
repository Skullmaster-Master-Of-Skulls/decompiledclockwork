using System;

namespace System.Data.SqlTypes
{
	/// <summary>The <see cref="T:System.Data.SqlTypes.TypeBigIntSchemaImporterExtension" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</summary>
	// Token: 0x02000175 RID: 373
	public sealed class TypeBigIntSchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.TypeBigIntSchemaImporterExtension" /> class.</summary>
		// Token: 0x06001771 RID: 6001 RVA: 0x000A843C File Offset: 0x000A783C
		public TypeBigIntSchemaImporterExtension()
			: base("bigint", "System.Data.SqlTypes.SqlInt64")
		{
		}
	}
}
