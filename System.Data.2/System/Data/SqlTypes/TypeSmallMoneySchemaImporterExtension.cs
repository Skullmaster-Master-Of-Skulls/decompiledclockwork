using System;

namespace System.Data.SqlTypes
{
	/// <summary>The <see cref="T:System.Data.SqlTypes.TypeSmallMoneySchemaImporterExtension" /> class is not intended for use as a stand-alone component, but as a class from which other classes derive standard functionality.</summary>
	// Token: 0x0200017F RID: 383
	public sealed class TypeSmallMoneySchemaImporterExtension : SqlTypesSchemaImporterExtensionHelper
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.TypeSmallMoneySchemaImporterExtension" /> class.</summary>
		// Token: 0x0600177B RID: 6011 RVA: 0x000A857C File Offset: 0x000A797C
		public TypeSmallMoneySchemaImporterExtension()
			: base("smallmoney", "System.Data.SqlTypes.SqlMoney")
		{
		}
	}
}
