using System;
using System.Runtime.Serialization;

namespace NCrontab
{
	// Token: 0x02000129 RID: 297
	[Serializable]
	internal class CrontabException : Exception
	{
		// Token: 0x06000797 RID: 1943 RVA: 0x00018AC4 File Offset: 0x00016CC4
		public CrontabException()
			: base("Crontab error.")
		{
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x00018AD4 File Offset: 0x00016CD4
		public CrontabException(string message)
			: base(message)
		{
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x00018AE0 File Offset: 0x00016CE0
		public CrontabException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x00018AEC File Offset: 0x00016CEC
		protected CrontabException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
