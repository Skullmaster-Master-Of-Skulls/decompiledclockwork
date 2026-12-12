using System;
using System.Xml;
using Microsoft.Exchange.WebServices.Data;

namespace Microsoft.Exchange.WebServices.Autodiscover
{
	/// <summary>
	/// Represents an error from a GetUserSettings request.
	/// </summary>
	// Token: 0x0200001F RID: 31
	public sealed class UserSettingError
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Autodiscover.UserSettingError" /> class.
		/// </summary>
		// Token: 0x06000151 RID: 337 RVA: 0x00006F98 File Offset: 0x00005F98
		internal UserSettingError()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Autodiscover.UserSettingError" /> class.
		/// </summary>
		/// <param name="errorCode">The error code.</param>
		/// <param name="errorMessage">The error message.</param>
		/// <param name="settingName">Name of the setting.</param>
		// Token: 0x06000152 RID: 338 RVA: 0x00006FA0 File Offset: 0x00005FA0
		internal UserSettingError(AutodiscoverErrorCode errorCode, string errorMessage, string settingName)
		{
			this.ErrorCode = errorCode;
			this.ErrorMessage = errorMessage;
			this.SettingName = settingName;
		}

		/// <summary>
		/// Loads from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		// Token: 0x06000153 RID: 339 RVA: 0x00006FC0 File Offset: 0x00005FC0
		internal void LoadFromXml(EwsXmlReader reader)
		{
			do
			{
				reader.Read();
				string localName;
				if (reader.NodeType == XmlNodeType.Element && (localName = reader.LocalName) != null)
				{
					if (!(localName == "ErrorCode"))
					{
						if (!(localName == "ErrorMessage"))
						{
							if (localName == "SettingName")
							{
								this.SettingName = reader.ReadElementValue();
							}
						}
						else
						{
							this.ErrorMessage = reader.ReadElementValue();
						}
					}
					else
					{
						this.ErrorCode = reader.ReadElementValue<AutodiscoverErrorCode>();
					}
				}
			}
			while (!reader.IsEndElement(XmlNamespace.Autodiscover, "UserSettingError"));
		}

		/// <summary>
		/// Gets the error code.
		/// </summary>
		/// <value>The error code.</value>
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00007046 File Offset: 0x00006046
		// (set) Token: 0x06000155 RID: 341 RVA: 0x0000704E File Offset: 0x0000604E
		public AutodiscoverErrorCode ErrorCode { get; internal set; }

		/// <summary>
		/// Gets the error message.
		/// </summary>
		/// <value>The error message.</value>
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000156 RID: 342 RVA: 0x00007057 File Offset: 0x00006057
		// (set) Token: 0x06000157 RID: 343 RVA: 0x0000705F File Offset: 0x0000605F
		public string ErrorMessage { get; internal set; }

		/// <summary>
		/// Gets the name of the setting.
		/// </summary>
		/// <value>The name of the setting.</value>
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000158 RID: 344 RVA: 0x00007068 File Offset: 0x00006068
		// (set) Token: 0x06000159 RID: 345 RVA: 0x00007070 File Offset: 0x00006070
		public string SettingName { get; internal set; }
	}
}
