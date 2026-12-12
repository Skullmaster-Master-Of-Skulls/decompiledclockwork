using System;
using System.Configuration;

namespace System.Diagnostics
{
	// Token: 0x020004B4 RID: 1204
	internal class TraceSection : ConfigurationElement
	{
		// Token: 0x06002CEA RID: 11498 RVA: 0x000C9C48 File Offset: 0x000C7E48
		static TraceSection()
		{
			TraceSection._properties.Add(TraceSection._propListeners);
			TraceSection._properties.Add(TraceSection._propAutoFlush);
			TraceSection._properties.Add(TraceSection._propIndentSize);
			TraceSection._properties.Add(TraceSection._propUseGlobalLock);
		}

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x06002CEB RID: 11499 RVA: 0x000C9D1A File Offset: 0x000C7F1A
		[ConfigurationProperty("autoflush", DefaultValue = false)]
		public bool AutoFlush
		{
			get
			{
				return (bool)base[TraceSection._propAutoFlush];
			}
		}

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x06002CEC RID: 11500 RVA: 0x000C9D2C File Offset: 0x000C7F2C
		[ConfigurationProperty("indentsize", DefaultValue = 4)]
		public int IndentSize
		{
			get
			{
				return (int)base[TraceSection._propIndentSize];
			}
		}

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x06002CED RID: 11501 RVA: 0x000C9D3E File Offset: 0x000C7F3E
		[ConfigurationProperty("listeners")]
		public ListenerElementsCollection Listeners
		{
			get
			{
				return (ListenerElementsCollection)base[TraceSection._propListeners];
			}
		}

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x06002CEE RID: 11502 RVA: 0x000C9D50 File Offset: 0x000C7F50
		[ConfigurationProperty("useGlobalLock", DefaultValue = true)]
		public bool UseGlobalLock
		{
			get
			{
				return (bool)base[TraceSection._propUseGlobalLock];
			}
		}

		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x06002CEF RID: 11503 RVA: 0x000C9D62 File Offset: 0x000C7F62
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return TraceSection._properties;
			}
		}

		// Token: 0x040026E2 RID: 9954
		private static readonly ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x040026E3 RID: 9955
		private static readonly ConfigurationProperty _propListeners = new ConfigurationProperty("listeners", typeof(ListenerElementsCollection), new ListenerElementsCollection(), ConfigurationPropertyOptions.None);

		// Token: 0x040026E4 RID: 9956
		private static readonly ConfigurationProperty _propAutoFlush = new ConfigurationProperty("autoflush", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x040026E5 RID: 9957
		private static readonly ConfigurationProperty _propIndentSize = new ConfigurationProperty("indentsize", typeof(int), 4, ConfigurationPropertyOptions.None);

		// Token: 0x040026E6 RID: 9958
		private static readonly ConfigurationProperty _propUseGlobalLock = new ConfigurationProperty("useGlobalLock", typeof(bool), true, ConfigurationPropertyOptions.None);
	}
}
