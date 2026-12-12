using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x02000077 RID: 119
	[Serializable]
	public class ReadOnlyException : DataException
	{
		// Token: 0x060005A9 RID: 1449 RVA: 0x001ED938 File Offset: 0x001ECD38
		protected ReadOnlyException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x001ED958 File Offset: 0x001ECD58
		public ReadOnlyException()
			: base(Res.GetString("DataSet_DefaultReadOnlyException"))
		{
			base.HResult = -2146232025;
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x001ED988 File Offset: 0x001ECD88
		public ReadOnlyException(string s)
			: base(s)
		{
			base.HResult = -2146232025;
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x001ED9A8 File Offset: 0x001ECDA8
		public ReadOnlyException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2146232025;
		}
	}
}
