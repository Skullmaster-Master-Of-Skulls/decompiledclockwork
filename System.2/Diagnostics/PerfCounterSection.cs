using System;
using System.Configuration;

namespace System.Diagnostics
{
	// Token: 0x0200049D RID: 1181
	internal class PerfCounterSection : ConfigurationElement
	{
		// Token: 0x06002BCD RID: 11213 RVA: 0x000C6494 File Offset: 0x000C4694
		static PerfCounterSection()
		{
			PerfCounterSection._properties.Add(PerfCounterSection._propFileMappingSize);
		}

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x06002BCE RID: 11214 RVA: 0x000C64D3 File Offset: 0x000C46D3
		[ConfigurationProperty("filemappingsize", DefaultValue = 524288)]
		public int FileMappingSize
		{
			get
			{
				return (int)base[PerfCounterSection._propFileMappingSize];
			}
		}

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06002BCF RID: 11215 RVA: 0x000C64E5 File Offset: 0x000C46E5
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return PerfCounterSection._properties;
			}
		}

		// Token: 0x04002680 RID: 9856
		private static readonly ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002681 RID: 9857
		private static readonly ConfigurationProperty _propFileMappingSize = new ConfigurationProperty("filemappingsize", typeof(int), 524288, ConfigurationPropertyOptions.None);
	}
}
