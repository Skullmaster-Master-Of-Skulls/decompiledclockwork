using System;

namespace System.Configuration
{
	// Token: 0x0200008D RID: 141
	internal class StreamInfo
	{
		// Token: 0x060005C8 RID: 1480 RVA: 0x0001C52F File Offset: 0x0001A72F
		internal StreamInfo(string sectionName, string configSource, string streamName)
		{
			this._sectionName = sectionName;
			this._configSource = configSource;
			this._streamName = streamName;
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x0001158A File Offset: 0x0000F78A
		private StreamInfo()
		{
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x0001C54C File Offset: 0x0001A74C
		internal StreamInfo Clone()
		{
			return new StreamInfo
			{
				_sectionName = this._sectionName,
				_configSource = this._configSource,
				_streamName = this._streamName,
				_isMonitored = this._isMonitored,
				_version = this._version
			};
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x0001C59C File Offset: 0x0001A79C
		internal string SectionName
		{
			get
			{
				return this._sectionName;
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x0001C5A4 File Offset: 0x0001A7A4
		internal string ConfigSource
		{
			get
			{
				return this._configSource;
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x0001C5AC File Offset: 0x0001A7AC
		internal string StreamName
		{
			get
			{
				return this._streamName;
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x0001C5B4 File Offset: 0x0001A7B4
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x0001C5BC File Offset: 0x0001A7BC
		internal bool IsMonitored
		{
			get
			{
				return this._isMonitored;
			}
			set
			{
				this._isMonitored = value;
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x0001C5C5 File Offset: 0x0001A7C5
		// (set) Token: 0x060005D1 RID: 1489 RVA: 0x0001C5CD File Offset: 0x0001A7CD
		internal object Version
		{
			get
			{
				return this._version;
			}
			set
			{
				this._version = value;
			}
		}

		// Token: 0x04000341 RID: 833
		private string _sectionName;

		// Token: 0x04000342 RID: 834
		private string _configSource;

		// Token: 0x04000343 RID: 835
		private string _streamName;

		// Token: 0x04000344 RID: 836
		private bool _isMonitored;

		// Token: 0x04000345 RID: 837
		private object _version;
	}
}
