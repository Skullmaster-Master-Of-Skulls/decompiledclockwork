using System;
using System.Runtime.Serialization;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000096 RID: 150
	internal class SerializationBinderAdapter : ISerializationBinder
	{
		// Token: 0x060007F6 RID: 2038 RVA: 0x0002322C File Offset: 0x0002142C
		public SerializationBinderAdapter(SerializationBinder serializationBinder)
		{
			this.SerializationBinder = serializationBinder;
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x0002323B File Offset: 0x0002143B
		public Type BindToType(string assemblyName, string typeName)
		{
			return this.SerializationBinder.BindToType(assemblyName, typeName);
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x0002324A File Offset: 0x0002144A
		public void BindToName(Type serializedType, out string assemblyName, out string typeName)
		{
			this.SerializationBinder.BindToName(serializedType, out assemblyName, out typeName);
		}

		// Token: 0x040002B9 RID: 697
		public readonly SerializationBinder SerializationBinder;
	}
}
