using System;

namespace System.Data.SqlTypes
{
	/// <summary>The <see cref="T:System.Data.SqlTypes.TypeTinyIntSchemaImporterExtension" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</summary>
	// Token: 0x02000178 RID: 376
	public sealed class TypeTinyIntSchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.TypeTinyIntSchemaImporterExtension" /> class.</summary>
		// Token: 0x06001774 RID: 6004 RVA: 0x000A849C File Offset: 0x000A789C
		public TypeTinyIntSchemaImporterExtension()
			: base("tinyint", "System.Data.SqlTypes.SqlByte")
		{
		}
	}
}
