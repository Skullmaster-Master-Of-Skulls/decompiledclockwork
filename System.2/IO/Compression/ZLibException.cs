using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.IO.Compression
{
	// Token: 0x02000424 RID: 1060
	[Serializable]
	internal class ZLibException : IOException, ISerializable
	{
		// Token: 0x06002798 RID: 10136 RVA: 0x000B6481 File Offset: 0x000B4681
		public ZLibException(string message, string zlibErrorContext, int zlibErrorCode, string zlibErrorMessage)
			: base(message)
		{
			this.Init(zlibErrorContext, (ZLibNative.ErrorCode)zlibErrorCode, zlibErrorMessage);
		}

		// Token: 0x06002799 RID: 10137 RVA: 0x000B6494 File Offset: 0x000B4694
		public ZLibException()
		{
			this.Init();
		}

		// Token: 0x0600279A RID: 10138 RVA: 0x000B64A2 File Offset: 0x000B46A2
		public ZLibException(string message)
			: base(message)
		{
			this.Init();
		}

		// Token: 0x0600279B RID: 10139 RVA: 0x000B64B1 File Offset: 0x000B46B1
		public ZLibException(string message, Exception inner)
			: base(message, inner)
		{
			this.Init();
		}

		// Token: 0x0600279C RID: 10140 RVA: 0x000B64C4 File Offset: 0x000B46C4
		[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
		protected ZLibException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			string @string = info.GetString("zlibErrorContext");
			ZLibNative.ErrorCode @int = (ZLibNative.ErrorCode)info.GetInt32("zlibErrorCode");
			string string2 = info.GetString("zlibErrorMessage");
			this.Init(@string, @int, string2);
		}

		// Token: 0x0600279D RID: 10141 RVA: 0x000B6506 File Offset: 0x000B4706
		[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
		void ISerializable.GetObjectData(SerializationInfo si, StreamingContext context)
		{
			base.GetObjectData(si, context);
			si.AddValue("zlibErrorContext", this.zlibErrorContext);
			si.AddValue("zlibErrorCode", (int)this.zlibErrorCode);
			si.AddValue("zlibErrorMessage", this.zlibErrorMessage);
		}

		// Token: 0x0600279E RID: 10142 RVA: 0x000B6543 File Offset: 0x000B4743
		private void Init()
		{
			this.Init("", ZLibNative.ErrorCode.Ok, "");
		}

		// Token: 0x0600279F RID: 10143 RVA: 0x000B6556 File Offset: 0x000B4756
		private void Init(string zlibErrorContext, ZLibNative.ErrorCode zlibErrorCode, string zlibErrorMessage)
		{
			this.zlibErrorContext = zlibErrorContext;
			this.zlibErrorCode = zlibErrorCode;
			this.zlibErrorMessage = zlibErrorMessage;
		}

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x060027A0 RID: 10144 RVA: 0x000B656D File Offset: 0x000B476D
		public string ZLibContext
		{
			[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
			get
			{
				return this.zlibErrorContext;
			}
		}

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x060027A1 RID: 10145 RVA: 0x000B6575 File Offset: 0x000B4775
		public int ZLibErrorCode
		{
			[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
			get
			{
				return (int)this.zlibErrorCode;
			}
		}

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x060027A2 RID: 10146 RVA: 0x000B657D File Offset: 0x000B477D
		public string ZLibErrorMessage
		{
			[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
			get
			{
				return this.zlibErrorMessage;
			}
		}

		// Token: 0x04002174 RID: 8564
		private string zlibErrorContext;

		// Token: 0x04002175 RID: 8565
		private string zlibErrorMessage;

		// Token: 0x04002176 RID: 8566
		private ZLibNative.ErrorCode zlibErrorCode;
	}
}
