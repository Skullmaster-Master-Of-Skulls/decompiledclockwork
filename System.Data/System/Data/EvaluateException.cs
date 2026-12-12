using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x020001AF RID: 431
	[Serializable]
	public class EvaluateException : InvalidExpressionException
	{
		// Token: 0x060018B8 RID: 6328 RVA: 0x00256138 File Offset: 0x00255538
		protected EvaluateException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x060018B9 RID: 6329 RVA: 0x00256158 File Offset: 0x00255558
		public EvaluateException()
		{
		}

		// Token: 0x060018BA RID: 6330 RVA: 0x00256178 File Offset: 0x00255578
		public EvaluateException(string s)
			: base(s)
		{
		}

		// Token: 0x060018BB RID: 6331 RVA: 0x00256198 File Offset: 0x00255598
		public EvaluateException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
