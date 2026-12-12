using System;

namespace System.Web.DataAccess
{
	// Token: 0x020001AD RID: 429
	internal sealed class SqlExpressConnectionErrorFormatter : DataConnectionErrorFormatter
	{
		// Token: 0x06001654 RID: 5716 RVA: 0x000469E9 File Offset: 0x00044BE9
		internal SqlExpressConnectionErrorFormatter(DataConnectionErrorEnum error)
		{
			this._UserName = (HttpRuntime.HasUnmanagedPermission() ? DataConnectionHelper.GetCurrentName() : string.Empty);
			this._Error = error;
		}

		// Token: 0x06001655 RID: 5717 RVA: 0x00046A11 File Offset: 0x00044C11
		internal SqlExpressConnectionErrorFormatter(string userName, DataConnectionErrorEnum error)
		{
			this._UserName = userName;
			this._Error = error;
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06001656 RID: 5718 RVA: 0x00046A28 File Offset: 0x00044C28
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

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06001657 RID: 5719 RVA: 0x00046A70 File Offset: 0x00044C70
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
