using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x02000078 RID: 120
	[Serializable]
	public class RowNotInTableException : DataException
	{
		// Token: 0x060005AD RID: 1453 RVA: 0x001ED9C8 File Offset: 0x001ECDC8
		protected RowNotInTableException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x001ED9E8 File Offset: 0x001ECDE8
		public RowNotInTableException()
			: base(Res.GetString("DataSet_DefaultRowNotInTableException"))
		{
			base.HResult = -2146232024;
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x001EDA18 File Offset: 0x001ECE18
		public RowNotInTableException(string s)
			: base(s)
		{
			base.HResult = -2146232024;
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x001EDA38 File Offset: 0x001ECE38
		public RowNotInTableException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2146232024;
		}
	}
}
