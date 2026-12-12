using System;

namespace System.Web.DataAccess
{
	// Token: 0x02000278 RID: 632
	internal sealed class SqlExpressConnectionErrorFormatter : DataConnectionErrorFormatter
	{
		// Token: 0x060020CF RID: 8399 RVA: 0x0008EA31 File Offset: 0x0008DA31
		internal SqlExpressConnectionErrorFormatter(DataConnectionErrorEnum error)
		{
			this._UserName = (HttpRuntime.HasUnmanagedPermission() ? DataConnectionHelper.GetCurrentName() : string.Empty);
			this._Error = error;
		}

		// Token: 0x060020D0 RID: 8400 RVA: 0x0008EA59 File Offset: 0x0008DA59
		internal SqlExpressConnectionErrorFormatter(string userName, DataConnectionErrorEnum error)
		{
			this._UserName = userName;
			this._Error = error;
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x060020D1 RID: 8401 RVA: 0x0008EA70 File Offset: 0x0008DA70
		protected override string ErrorTitle
		{
			get
			{
				string text = null;
				switch (this._Error)
				{
				case DataConnectionErrorEnum.CanNotCreateDataDir:
					text = "DataAccessError_CanNotCreateDataDir_Title";
					break;
				case DataConnectionErrorEnum.CanNotWriteToDataDir:
					text = "SqlExpressError_CanNotWriteToDataDir_Title";
					break;
				case DataConnectionErrorEnum.CanNotWriteToDBFile:
					text = "SqlExpressError_CanNotWriteToDbfFile_Title";
					break;
				}
				return SR.GetString(text);
			}
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x060020D2 RID: 8402 RVA: 0x0008EAB8 File Offset: 0x0008DAB8
		protected override string Description
		{
			get
			{
				string text = null;
				string text2 = null;
				switch (this._Error)
				{
				case DataConnectionErrorEnum.CanNotCreateDataDir:
					text = "DataAccessError_CanNotCreateDataDir_Description";
					text2 = "DataAccessError_CanNotCreateDataDir_Description_2";
					break;
				case DataConnectionErrorEnum.CanNotWriteToDataDir:
					text = "SqlExpressError_CanNotWriteToDataDir_Description";
					text2 = "SqlExpressError_CanNotWriteToDataDir_Description_2";
					break;
				case DataConnectionErrorEnum.CanNotWriteToDBFile:
					text = "SqlExpressError_CanNotWriteToDbfFile_Description";
					text2 = "SqlExpressError_CanNotWriteToDbfFile_Description_2";
					break;
				}
				string text3;
				if (!string.IsNullOrEmpty(this._UserName))
				{
					text3 = SR.GetString(text, new object[] { this._UserName });
				}
				else
				{
					text3 = SR.GetString(text2);
				}
				return text3 + " " + SR.GetString("SqlExpressError_Description_1");
			}
		}
	}
}
