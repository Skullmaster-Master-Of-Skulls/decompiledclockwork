using System;
using System.Configuration;

namespace System.Web.Services.Configuration
{
	/// <summary>Represents the &lt;diagnostics&gt; element in the Web.config configuration file.</summary>
	// Token: 0x02000016 RID: 22
	public sealed class DiagnosticsElement : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Configuration.DiagnosticsElement" /> class. </summary>
		// Token: 0x06000061 RID: 97 RVA: 0x00002CD8 File Offset: 0x00000ED8
		public DiagnosticsElement()
		{
			this.properties.Add(this.suppressReturningExceptions);
		}

		/// <summary>Gets or sets a value that indicates whether the service returns exceptions.</summary>
		/// <returns>
		///     <see langword="true" /> if the service returns exceptions; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00002D27 File Offset: 0x00000F27
		// (set) Token: 0x06000063 RID: 99 RVA: 0x00002D3A File Offset: 0x00000F3A
		[ConfigurationProperty("suppressReturningExceptions", DefaultValue = false)]
		public bool SuppressReturningExceptions
		{
			get
			{
				return (bool)base[this.suppressReturningExceptions];
			}
			set
			{
				base[this.suppressReturningExceptions] = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00002D4E File Offset: 0x00000F4E
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x04000200 RID: 512
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04000201 RID: 513
		private readonly ConfigurationProperty suppressReturningExceptions = new ConfigurationProperty("suppressReturningExceptions", typeof(bool), false);
	}
}
