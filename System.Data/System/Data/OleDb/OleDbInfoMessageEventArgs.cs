using System;

namespace System.Data.OleDb
{
	// Token: 0x0200022B RID: 555
	public sealed class OleDbInfoMessageEventArgs : EventArgs
	{
		// Token: 0x06001FA0 RID: 8096 RVA: 0x0027B958 File Offset: 0x0027AD58
		internal OleDbInfoMessageEventArgs(OleDbException exception)
		{
			this.exception = exception;
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06001FA1 RID: 8097 RVA: 0x0027B978 File Offset: 0x0027AD78
		public int ErrorCode
		{
			get
			{
				return this.exception.ErrorCode;
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06001FA2 RID: 8098 RVA: 0x0027B998 File Offset: 0x0027AD98
		public OleDbErrorCollection Errors
		{
			get
			{
				return this.exception.Errors;
			}
		}

		// Token: 0x06001FA3 RID: 8099 RVA: 0x0027B9B8 File Offset: 0x0027ADB8
		internal bool ShouldSerializeErrors()
		{
			return this.exception.ShouldSerializeErrors();
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06001FA4 RID: 8100 RVA: 0x0027B9D8 File Offset: 0x0027ADD8
		public string Message
		{
			get
			{
				return this.exception.Message;
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06001FA5 RID: 8101 RVA: 0x0027B9F8 File Offset: 0x0027ADF8
		public string Source
		{
			get
			{
				return this.exception.Source;
			}
		}

		// Token: 0x06001FA6 RID: 8102 RVA: 0x0027BA18 File Offset: 0x0027AE18
		public override string ToString()
		{
			return this.Message;
		}

		// Token: 0x04001411 RID: 5137
		private readonly OleDbException exception;
	}
}
