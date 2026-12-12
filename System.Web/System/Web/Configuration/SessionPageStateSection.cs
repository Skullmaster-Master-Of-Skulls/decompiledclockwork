using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Configures the <see langword="sessionPageState" /> section. This class cannot be inherited. </summary>
	// Token: 0x02000751 RID: 1873
	public sealed class SessionPageStateSection : ConfigurationSection
	{
		// Token: 0x06005A39 RID: 23097 RVA: 0x0013A5B4 File Offset: 0x001387B4
		static SessionPageStateSection()
		{
			SessionPageStateSection._properties.Add(SessionPageStateSection._propHistorySize);
		}

		// Token: 0x17001A39 RID: 6713
		// (get) Token: 0x06005A3A RID: 23098 RVA: 0x0013A601 File Offset: 0x00138801
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return SessionPageStateSection._properties;
			}
		}

		/// <summary>Gets or sets the size of the page history.</summary>
		/// <returns>The size of the page history.</returns>
		// Token: 0x17001A3A RID: 6714
		// (get) Token: 0x06005A3B RID: 23099 RVA: 0x0013A608 File Offset: 0x00138808
		// (set) Token: 0x06005A3C RID: 23100 RVA: 0x0013A61A File Offset: 0x0013881A
		[ConfigurationProperty("historySize", DefaultValue = 9)]
		[IntegerValidator(MinValue = 1)]
		public int HistorySize
		{
			get
			{
				return (int)base[SessionPageStateSection._propHistorySize];
			}
			set
			{
				base[SessionPageStateSection._propHistorySize] = value;
			}
		}

		// Token: 0x04002FCE RID: 12238
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		/// <summary>Defines the size of the page history.</summary>
		// Token: 0x04002FCF RID: 12239
		public const int DefaultHistorySize = 9;

		// Token: 0x04002FD0 RID: 12240
		private static readonly ConfigurationProperty _propHistorySize = new ConfigurationProperty("historySize", typeof(int), 9, null, StdValidatorsAndConverters.NonZeroPositiveIntegerValidator, ConfigurationPropertyOptions.None);
	}
}
