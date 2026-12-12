using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x020001AE RID: 430
	[Serializable]
	public class InvalidExpressionException : DataException
	{
		// Token: 0x060018B4 RID: 6324 RVA: 0x002560B8 File Offset: 0x002554B8
		protected InvalidExpressionException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x060018B5 RID: 6325 RVA: 0x002560D8 File Offset: 0x002554D8
		public InvalidExpressionException()
		{
		}

		// Token: 0x060018B6 RID: 6326 RVA: 0x002560F8 File Offset: 0x002554F8
		public InvalidExpressionException(string s)
			: base(s)
		{
		}

		// Token: 0x060018B7 RID: 6327 RVA: 0x00256118 File Offset: 0x00255518
		public InvalidExpressionException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
