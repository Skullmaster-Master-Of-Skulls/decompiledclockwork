using System;

namespace System.Data.SqlTypes
{
	/// <summary>The TypeSmallDateTimeSchemaImporterExtension class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</summary>
	// Token: 0x0200017D RID: 381
	public sealed class TypeSmallDateTimeSchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		/// <summary>Initializes a new instance of the TypeSmallDateTimeSchemaImporterExtension class.</summary>
		// Token: 0x06001779 RID: 6009 RVA: 0x000A853C File Offset: 0x000A793C
		public TypeSmallDateTimeSchemaImporterExtension()
			: base("smalldatetime", "System.Data.SqlTypes.SqlDateTime")
		{
		}
	}
}
