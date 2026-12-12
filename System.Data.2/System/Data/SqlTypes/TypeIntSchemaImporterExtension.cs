using System;

namespace System.Data.SqlTypes
{
	/// <summary>The <see cref="T:System.Data.SqlTypes.TypeIntSchemaImporterExtension" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</summary>
	// Token: 0x02000176 RID: 374
	public sealed class TypeIntSchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.TypeIntSchemaImporterExtension" /> class.</summary>
		// Token: 0x06001772 RID: 6002 RVA: 0x000A845C File Offset: 0x000A785C
		public TypeIntSchemaImporterExtension()
			: base("int", "System.Data.SqlTypes.SqlInt32")
		{
		}
	}
}
