using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Data.Common
{
	// Token: 0x0200013A RID: 314
	[Serializable]
	public abstract class DbException : ExternalException
	{
		// Token: 0x0600148D RID: 5261 RVA: 0x00241068 File Offset: 0x00240468
		protected DbException()
		{
		}

		// Token: 0x0600148E RID: 5262 RVA: 0x00241088 File Offset: 0x00240488
		protected DbException(string message)
			: base(message)
		{
		}

		// Token: 0x0600148F RID: 5263 RVA: 0x002410A8 File Offset: 0x002404A8
		protected DbException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06001490 RID: 5264 RVA: 0x002410C8 File Offset: 0x002404C8
		protected DbException(string message, int errorCode)
			: base(message, errorCode)
		{
		}

		// Token: 0x06001491 RID: 5265 RVA: 0x002410E8 File Offset: 0x002404E8
		protected DbException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
