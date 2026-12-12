using System;

namespace System.ComponentModel.Design.Data
{
	/// <summary>Represents a connection to a data store in a design tool. This class cannot be inherited.</summary>
	// Token: 0x020001FC RID: 508
	public sealed class DesignerDataConnection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.Data.DesignerDataConnection" /> class with the specified name, data provider, and connection string.</summary>
		/// <param name="name">The name associated with this connection.</param>
		/// <param name="providerName">The name of the provider object used to access the underlying data store</param>
		/// <param name="connectionString">The string that specifies how to connect to the data store.</param>
		// Token: 0x06001334 RID: 4916 RVA: 0x0006F27C File Offset: 0x0006D47C
		public DesignerDataConnection(string name, string providerName, string connectionString)
			: this(name, providerName, connectionString, false)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.Data.DesignerDataConnection" /> class with the specified name, data provider, and connection string, and indicates whether the connection was loaded from a configuration file.</summary>
		/// <param name="name">The name associated with this connection.</param>
		/// <param name="providerName">The name of the provider object used to access the underlying data store.</param>
		/// <param name="connectionString">The string that specifies how to connect to the data store.</param>
		/// <param name="isConfigured">
		///   <see langword="true" /> to indicate the connection was created from information stored in the application's configuration file; otherwise, <see langword="false" />.</param>
		// Token: 0x06001335 RID: 4917 RVA: 0x0006F288 File Offset: 0x0006D488
		public DesignerDataConnection(string name, string providerName, string connectionString, bool isConfigured)
		{
			this._name = name;
			this._providerName = providerName;
			this._connectionString = connectionString;
			this._isConfigured = isConfigured;
		}

		/// <summary>Gets the application connection string defined for the connection.</summary>
		/// <returns>The application connection string defined for the connection.</returns>
		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06001336 RID: 4918 RVA: 0x0006F2AD File Offset: 0x0006D4AD
		public string ConnectionString
		{
			get
			{
				return this._connectionString;
			}
		}

		/// <summary>Gets a value indicating whether the connection information is in the application's configuration file.</summary>
		/// <returns>
		///   <see langword="true" /> if the connection is defined in the application's configuration file; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06001337 RID: 4919 RVA: 0x0006F2B5 File Offset: 0x0006D4B5
		public bool IsConfigured
		{
			get
			{
				return this._isConfigured;
			}
		}

		/// <summary>Gets the name of the data connection.</summary>
		/// <returns>The name of the data connection.</returns>
		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06001338 RID: 4920 RVA: 0x0006F2BD File Offset: 0x0006D4BD
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		/// <summary>Gets the name of the provider used to access the underlying data store.</summary>
		/// <returns>The name of the provider used to access the underlying data store.</returns>
		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06001339 RID: 4921 RVA: 0x0006F2C5 File Offset: 0x0006D4C5
		public string ProviderName
		{
			get
			{
				return this._providerName;
			}
		}

		// Token: 0x04000A60 RID: 2656
		private string _connectionString;

		// Token: 0x04000A61 RID: 2657
		private bool _isConfigured;

		// Token: 0x04000A62 RID: 2658
		private string _name;

		// Token: 0x04000A63 RID: 2659
		private string _providerName;
	}
}
