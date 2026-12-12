using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x02000075 RID: 117
	[Serializable]
	public class MissingPrimaryKeyException : DataException
	{
		// Token: 0x060005A1 RID: 1441 RVA: 0x001ED818 File Offset: 0x001ECC18
		protected MissingPrimaryKeyException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x001ED838 File Offset: 0x001ECC38
		public MissingPrimaryKeyException()
			: base(Res.GetString("DataSet_DefaultMissingPrimaryKeyException"))
		{
			base.HResult = -2146232027;
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x001ED868 File Offset: 0x001ECC68
		public MissingPrimaryKeyException(string s)
			: base(s)
		{
			base.HResult = -2146232027;
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x001ED888 File Offset: 0x001ECC88
		public MissingPrimaryKeyException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2146232027;
		}
	}
}
