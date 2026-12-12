using System;

namespace System.Xml.Serialization
{
	// Token: 0x0200015C RID: 348
	internal class ArrayModel : TypeModel
	{
		// Token: 0x060017FD RID: 6141 RVA: 0x00068D60 File Offset: 0x00066F60
		internal ArrayModel(Type type, TypeDesc typeDesc, ModelScope scope)
			: base(type, typeDesc, scope)
		{
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x060017FE RID: 6142 RVA: 0x00068D6B File Offset: 0x00066F6B
		internal TypeModel Element
		{
			get
			{
				return base.ModelScope.GetTypeModel(TypeScope.GetArrayElementType(base.Type, null));
			}
		}
	}
}
