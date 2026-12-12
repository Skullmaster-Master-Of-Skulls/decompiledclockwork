using System;
using System.Runtime.Serialization;

namespace System.Runtime.Remoting.MetadataServices
{
	// Token: 0x02000073 RID: 115
	[Serializable]
	public class SUDSGeneratorException : Exception
	{
		// Token: 0x0600038C RID: 908 RVA: 0x00010D1C File Offset: 0x0000FD1C
		internal SUDSGeneratorException(string msg)
			: base(msg)
		{
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00010D25 File Offset: 0x0000FD25
		protected SUDSGeneratorException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
