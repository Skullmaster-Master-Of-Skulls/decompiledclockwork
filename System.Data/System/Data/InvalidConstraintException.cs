using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x02000074 RID: 116
	[Serializable]
	public class InvalidConstraintException : DataException
	{
		// Token: 0x0600059D RID: 1437 RVA: 0x001ED788 File Offset: 0x001ECB88
		protected InvalidConstraintException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x001ED7A8 File Offset: 0x001ECBA8
		public InvalidConstraintException()
			: base(Res.GetString("DataSet_DefaultInvalidConstraintException"))
		{
			base.HResult = -2146232028;
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x001ED7D8 File Offset: 0x001ECBD8
		public InvalidConstraintException(string s)
			: base(s)
		{
			base.HResult = -2146232028;
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x001ED7F8 File Offset: 0x001ECBF8
		public InvalidConstraintException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2146232028;
		}
	}
}
