using System;
using System.Configuration.Internal;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x02000079 RID: 121
	internal class PropertySourceInfo
	{
		// Token: 0x060004B0 RID: 1200 RVA: 0x000193AB File Offset: 0x000175AB
		internal PropertySourceInfo(XmlReader reader)
		{
			this._fileName = this.GetFilename(reader);
			this._lineNumber = this.GetLineNumber(reader);
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x000193D0 File Offset: 0x000175D0
		internal string FileName
		{
			get
			{
				string text = this._fileName;
				try
				{
					new FileIOPermission(FileIOPermissionAccess.PathDiscovery, text).Demand();
				}
				catch (SecurityException)
				{
					text = Path.GetFileName(this._fileName);
					if (text == null)
					{
						text = string.Empty;
					}
				}
				return text;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x0001941C File Offset: 0x0001761C
		internal int LineNumber
		{
			get
			{
				return this._lineNumber;
			}
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00019424 File Offset: 0x00017624
		private string GetFilename(XmlReader reader)
		{
			IConfigErrorInfo configErrorInfo = reader as IConfigErrorInfo;
			if (configErrorInfo != null)
			{
				return configErrorInfo.Filename;
			}
			return "";
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00019448 File Offset: 0x00017648
		private int GetLineNumber(XmlReader reader)
		{
			IConfigErrorInfo configErrorInfo = reader as IConfigErrorInfo;
			if (configErrorInfo != null)
			{
				return configErrorInfo.LineNumber;
			}
			return 0;
		}

		// Token: 0x040002C5 RID: 709
		private string _fileName;

		// Token: 0x040002C6 RID: 710
		private int _lineNumber;
	}
}
