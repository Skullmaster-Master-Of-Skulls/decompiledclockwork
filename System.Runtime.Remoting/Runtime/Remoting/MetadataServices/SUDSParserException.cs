using System;
using System.Runtime.Serialization;

namespace System.Runtime.Remoting.MetadataServices
{
	// Token: 0x02000070 RID: 112
	[Serializable]
	public class SUDSParserException : Exception
	{
		// Token: 0x06000388 RID: 904 RVA: 0x00010CE0 File Offset: 0x0000FCE0
		internal SUDSParserException(string message)
			: base(message)
		{
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00010CE9 File Offset: 0x0000FCE9
		protected SUDSParserException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
