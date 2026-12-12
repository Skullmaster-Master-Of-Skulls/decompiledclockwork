using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Diagnostics.Configuration
{
	// Token: 0x0200007A RID: 122
	public class TraceConfiguration : ConfigurationElement
	{
		// Token: 0x06000418 RID: 1048 RVA: 0x0001095C File Offset: 0x0000F95C
		public TraceConfiguration()
		{
			this._properties.Add(this._enabled);
			this._properties.Add(this._inputFileName);
			this._properties.Add(this._outputFileName);
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x00010A0E File Offset: 0x0000FA0E
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x00010A16 File Offset: 0x0000FA16
		public bool Enabled
		{
			get
			{
				return (bool)base[this._enabled];
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x00010A29 File Offset: 0x0000FA29
		public string InputFileName
		{
			get
			{
				return (string)base[this._inputFileName];
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x00010A3C File Offset: 0x0000FA3C
		public string OutputFileName
		{
			get
			{
				return (string)base[this._outputFileName];
			}
		}

		// Token: 0x04000426 RID: 1062
		private static string _receiveFileName = "inputTrace.webinfo";

		// Token: 0x04000427 RID: 1063
		private static string _sendFileName = "outputTrace.webinfo";

		// Token: 0x04000428 RID: 1064
		private ConfigurationProperty _enabled = new ConfigurationProperty("enabled", typeof(bool), false, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x04000429 RID: 1065
		private ConfigurationProperty _inputFileName = new ConfigurationProperty("input", typeof(string), TraceConfiguration._receiveFileName, ConfigurationPropertyOptions.None);

		// Token: 0x0400042A RID: 1066
		private ConfigurationProperty _outputFileName = new ConfigurationProperty("output", typeof(string), TraceConfiguration._sendFileName, ConfigurationPropertyOptions.None);

		// Token: 0x0400042B RID: 1067
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
