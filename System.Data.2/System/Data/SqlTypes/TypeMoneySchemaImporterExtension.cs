using System;

namespace System.Data.SqlTypes
{
	/// <summary>The <see cref="T:System.Data.SqlTypes.TypeMoneySchemaImporterExtension" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</summary>
	// Token: 0x0200017E RID: 382
	public sealed class TypeMoneySchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.TypeMoneySchemaImporterExtension" /> class.</summary>
		// Token: 0x0600177A RID: 6010 RVA: 0x000A855C File Offset: 0x000A795C
		public TypeMoneySchemaImporterExtension()
			: base("money", "System.Data.SqlTypes.SqlMoney")
		{
		}
	}
}
