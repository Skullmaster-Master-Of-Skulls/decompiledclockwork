using System;

namespace System.Reflection
{
	// Token: 0x020002B4 RID: 692
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true, Inherited = false)]
	internal sealed class AssemblyMetadataAttribute : Attribute
	{
		// Token: 0x060017AA RID: 6058 RVA: 0x00054F78 File Offset: 0x00053178
		public AssemblyMetadataAttribute(string key, string value)
		{
			this.Key = key;
			this.Value = value;
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x060017AB RID: 6059 RVA: 0x00054F8E File Offset: 0x0005318E
		// (set) Token: 0x060017AC RID: 6060 RVA: 0x00054F96 File Offset: 0x00053196
		public string Key { get; set; }

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x060017AD RID: 6061 RVA: 0x00054F9F File Offset: 0x0005319F
		// (set) Token: 0x060017AE RID: 6062 RVA: 0x00054FA7 File Offset: 0x000531A7
		public string Value { get; set; }
	}
}
