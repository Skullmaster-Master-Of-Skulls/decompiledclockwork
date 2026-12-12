using System;
using System.Data;
using System.Data.Common;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.SqlServer.Server
{
	// Token: 0x0200027F RID: 639
	[Serializable]
	public sealed class InvalidUdtException : SystemException
	{
		// Token: 0x0600218A RID: 8586 RVA: 0x002873C8 File Offset: 0x002867C8
		internal InvalidUdtException()
		{
			base.HResult = -2146232009;
		}

		// Token: 0x0600218B RID: 8587 RVA: 0x002873E8 File Offset: 0x002867E8
		internal InvalidUdtException(string message)
			: base(message)
		{
			base.HResult = -2146232009;
		}

		// Token: 0x0600218C RID: 8588 RVA: 0x00287408 File Offset: 0x00286808
		internal InvalidUdtException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2146232009;
		}

		// Token: 0x0600218D RID: 8589 RVA: 0x00287428 File Offset: 0x00286828
		private InvalidUdtException(SerializationInfo si, StreamingContext sc)
			: base(si, sc)
		{
		}

		// Token: 0x0600218E RID: 8590 RVA: 0x00287448 File Offset: 0x00286848
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public override void GetObjectData(SerializationInfo si, StreamingContext context)
		{
			base.GetObjectData(si, context);
		}

		// Token: 0x0600218F RID: 8591 RVA: 0x00287468 File Offset: 0x00286868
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
