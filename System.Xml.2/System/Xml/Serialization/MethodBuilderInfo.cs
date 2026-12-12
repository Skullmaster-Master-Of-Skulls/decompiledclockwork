using System;
using System.Reflection;
using System.Reflection.Emit;

namespace System.Xml.Serialization
{
	// Token: 0x02000136 RID: 310
	internal class MethodBuilderInfo
	{
		// Token: 0x060016A7 RID: 5799 RVA: 0x00063F54 File Offset: 0x00062154
		public MethodBuilderInfo(MethodBuilder methodBuilder, Type[] parameterTypes)
		{
			this.MethodBuilder = methodBuilder;
			this.ParameterTypes = parameterTypes;
		}

		// Token: 0x060016A8 RID: 5800 RVA: 0x00063F6A File Offset: 0x0006216A
		public void Validate(Type returnType, Type[] parameterTypes, MethodAttributes attributes)
		{
		}

		// Token: 0x04000A92 RID: 2706
		public readonly MethodBuilder MethodBuilder;

		// Token: 0x04000A93 RID: 2707
		public readonly Type[] ParameterTypes;
	}
}
