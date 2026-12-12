using System;
using System.ComponentModel;

namespace System.Data
{
	// Token: 0x020000A5 RID: 165
	internal sealed class DataTableTypeConverter : ReferenceConverter
	{
		// Token: 0x06000B0A RID: 2826 RVA: 0x0020B868 File Offset: 0x0020AC68
		public DataTableTypeConverter()
			: base(typeof(DataTable))
		{
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x0020B888 File Offset: 0x0020AC88
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return false;
		}
	}
}
