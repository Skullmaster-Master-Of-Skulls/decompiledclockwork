using System;
using System.Reflection;

namespace System.Xml.Serialization
{
	// Token: 0x02000162 RID: 354
	internal class ConstantModel
	{
		// Token: 0x06001815 RID: 6165 RVA: 0x000692E7 File Offset: 0x000674E7
		internal ConstantModel(FieldInfo fieldInfo, long value)
		{
			this.fieldInfo = fieldInfo;
			this.value = value;
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06001816 RID: 6166 RVA: 0x000692FD File Offset: 0x000674FD
		internal string Name
		{
			get
			{
				return this.fieldInfo.Name;
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06001817 RID: 6167 RVA: 0x0006930A File Offset: 0x0006750A
		internal long Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06001818 RID: 6168 RVA: 0x00069312 File Offset: 0x00067512
		internal FieldInfo FieldInfo
		{
			get
			{
				return this.fieldInfo;
			}
		}

		// Token: 0x04000B2A RID: 2858
		private FieldInfo fieldInfo;

		// Token: 0x04000B2B RID: 2859
		private long value;
	}
}
