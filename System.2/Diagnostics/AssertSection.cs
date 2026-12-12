using System;
using System.Configuration;

namespace System.Diagnostics
{
	// Token: 0x0200048E RID: 1166
	internal class AssertSection : ConfigurationElement
	{
		// Token: 0x06002B36 RID: 11062 RVA: 0x000C4770 File Offset: 0x000C2970
		static AssertSection()
		{
			AssertSection._properties.Add(AssertSection._propAssertUIEnabled);
			AssertSection._properties.Add(AssertSection._propLogFile);
		}

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x06002B37 RID: 11063 RVA: 0x000C47E4 File Offset: 0x000C29E4
		[ConfigurationProperty("assertuienabled", DefaultValue = true)]
		public bool AssertUIEnabled
		{
			get
			{
				return (bool)base[AssertSection._propAssertUIEnabled];
			}
		}

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x06002B38 RID: 11064 RVA: 0x000C47F6 File Offset: 0x000C29F6
		[ConfigurationProperty("logfilename", DefaultValue = "")]
		public string LogFileName
		{
			get
			{
				return (string)base[AssertSection._propLogFile];
			}
		}

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x06002B39 RID: 11065 RVA: 0x000C4808 File Offset: 0x000C2A08
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return AssertSection._properties;
			}
		}

		// Token: 0x04002662 RID: 9826
		private static readonly ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002663 RID: 9827
		private static readonly ConfigurationProperty _propAssertUIEnabled = new ConfigurationProperty("assertuienabled", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002664 RID: 9828
		private static readonly ConfigurationProperty _propLogFile = new ConfigurationProperty("logfilename", typeof(string), string.Empty, ConfigurationPropertyOptions.None);
	}
}
