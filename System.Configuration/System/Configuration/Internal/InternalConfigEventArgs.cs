using System;

namespace System.Configuration.Internal
{
	/// <summary>Defines a class that allows the .NET Framework infrastructure to specify event arguments for configuration events.</summary>
	// Token: 0x020000BA RID: 186
	public sealed class InternalConfigEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.Internal.InternalConfigEventArgs" /> class.</summary>
		/// <param name="configPath">A configuration path.</param>
		// Token: 0x06000748 RID: 1864 RVA: 0x0001F99C File Offset: 0x0001DB9C
		public InternalConfigEventArgs(string configPath)
		{
			this._configPath = configPath;
		}

		/// <summary>Gets or sets the configuration path related to the <see cref="T:System.Configuration.Internal.InternalConfigEventArgs" /> object.</summary>
		/// <returns>A string value specifying the configuration path.</returns>
		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000749 RID: 1865 RVA: 0x0001F9AB File Offset: 0x0001DBAB
		// (set) Token: 0x0600074A RID: 1866 RVA: 0x0001F9B3 File Offset: 0x0001DBB3
		public string ConfigPath
		{
			get
			{
				return this._configPath;
			}
			set
			{
				this._configPath = value;
			}
		}

		// Token: 0x04000451 RID: 1105
		private string _configPath;
	}
}
