using System;
using System.Data;
using System.Data.Common;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.SqlServer.Server
{
	/// <summary>Thrown when SQL Server or the ADO.NET <see cref="N:System.Data.SqlClient" /> provider detects an invalid user-defined type (UDT).</summary>
	// Token: 0x02000056 RID: 86
	[Serializable]
	public sealed class InvalidUdtException : SystemException
	{
		// Token: 0x06000468 RID: 1128 RVA: 0x000438DC File Offset: 0x00042CDC
		internal InvalidUdtException()
		{
			base.HResult = -2146232009;
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x000438FC File Offset: 0x00042CFC
		internal InvalidUdtException(string message)
			: base(message)
		{
			base.HResult = -2146232009;
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0004391C File Offset: 0x00042D1C
		internal InvalidUdtException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2146232009;
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0004393C File Offset: 0x00042D3C
		private InvalidUdtException(SerializationInfo si, StreamingContext sc)
			: base(si, sc)
		{
		}

		/// <summary>Streams all the <see cref="T:Microsoft.SqlServer.Server.InvalidUdtException" /> properties into the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> class for the given <see cref="T:System.Runtime.Serialization.StreamingContext" />.</summary>
		/// <param name="si">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> object.</param>
		// Token: 0x0600046C RID: 1132 RVA: 0x00043954 File Offset: 0x00042D54
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public override void GetObjectData(SerializationInfo si, StreamingContext context)
		{
			base.GetObjectData(si, context);
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x0004396C File Offset: 0x00042D6C
		internal static InvalidUdtException Create(Type udtType, string resourceReason)
		{
			string @string = Res.GetString(resourceReason);
			string string2 = Res.GetString("SqlUdt_InvalidUdtMessage", new object[] { udtType.FullName, @string });
			InvalidUdtException ex = new InvalidUdtException(string2);
			ADP.TraceExceptionAsReturnValue(ex);
			return ex;
		}
	}
}
