using System;
using System.Collections;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x020000CE RID: 206
	[Serializable]
	public class PropertyCollection : Hashtable
	{
		// Token: 0x06000CCA RID: 3274 RVA: 0x002122D8 File Offset: 0x002116D8
		public PropertyCollection()
		{
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x002122F8 File Offset: 0x002116F8
		protected PropertyCollection(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
