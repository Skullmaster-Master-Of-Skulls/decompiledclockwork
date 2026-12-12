using System;

namespace System.ComponentModel.Design.Data
{
	/// <summary>Specifies the types of objects that can be retrieved from a data-store schema. This class cannot be inherited.</summary>
	// Token: 0x020001FF RID: 511
	public sealed class DesignerDataSchemaClass
	{
		// Token: 0x06001343 RID: 4931 RVA: 0x0000362F File Offset: 0x0000182F
		private DesignerDataSchemaClass()
		{
		}

		/// <summary>Indicates that stored procedures should be returned from the data-store schema.</summary>
		// Token: 0x04000A6B RID: 2667
		public static readonly DesignerDataSchemaClass StoredProcedures = new DesignerDataSchemaClass();

		/// <summary>Indicates that tables should be returned from the data-store schema.</summary>
		// Token: 0x04000A6C RID: 2668
		public static readonly DesignerDataSchemaClass Tables = new DesignerDataSchemaClass();

		/// <summary>Indicates that data views should be returned from the data-store schema.</summary>
		// Token: 0x04000A6D RID: 2669
		public static readonly DesignerDataSchemaClass Views = new DesignerDataSchemaClass();
	}
}
