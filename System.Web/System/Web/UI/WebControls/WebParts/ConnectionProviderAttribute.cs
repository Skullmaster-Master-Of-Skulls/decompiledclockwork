using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Identifies the callback method in a server control acting as the provider in a Web Parts connection, and enables developers to specify details about the provider's connection point.</summary>
	// Token: 0x02000532 RID: 1330
	[AttributeUsage(AttributeTargets.Method)]
	public class ConnectionProviderAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionProviderAttribute" /> class, specifying a display name for the provider connection point.</summary>
		/// <param name="displayName">A string that contains a friendly name for the provider connection point to display in the user interface (UI).</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="displayName" /> is <see langword="null" />. </exception>
		// Token: 0x06004378 RID: 17272 RVA: 0x000DE04A File Offset: 0x000DC24A
		public ConnectionProviderAttribute(string displayName)
		{
			if (string.IsNullOrEmpty(displayName))
			{
				throw new ArgumentNullException("displayName");
			}
			this._displayName = displayName;
			this._allowsMultipleConnections = true;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionProviderAttribute" /> class, specifying a display name and an ID for the provider connection point.</summary>
		/// <param name="displayName">A string that contains a friendly name for the provider connection point to display in the user interface (UI).</param>
		/// <param name="id">The <see cref="P:System.Web.UI.WebControls.WebParts.ConnectionProviderAttribute.ID" />, a unique string value assigned to the provider connection point.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="displayName" /> or <paramref name="id" /> is <see langword="null" />.</exception>
		// Token: 0x06004379 RID: 17273 RVA: 0x000DE073 File Offset: 0x000DC273
		public ConnectionProviderAttribute(string displayName, string id)
			: this(displayName)
		{
			if (string.IsNullOrEmpty(id))
			{
				throw new ArgumentNullException("id");
			}
			this._id = id;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionProviderAttribute" /> class, specifying a display name and a specific type of connection point object to use for the provider connection point.</summary>
		/// <param name="displayName">A string that contains a friendly name for the provider connection point to display in the user interface (UI).</param>
		/// <param name="connectionPointType">A <see cref="T:System.Type" /> that derives from <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionPoint" />, and that you want to specify as the type of connection point object to use with a specific callback method.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="displayName" /> or<paramref name=" connectionPointType" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="connectionPointType" /> is not valid.</exception>
		// Token: 0x0600437A RID: 17274 RVA: 0x000DE096 File Offset: 0x000DC296
		public ConnectionProviderAttribute(string displayName, Type connectionPointType)
			: this(displayName)
		{
			if (connectionPointType == null)
			{
				throw new ArgumentNullException("connectionPointType");
			}
			this._connectionPointType = connectionPointType;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionProviderAttribute" /> class, specifying a display name, an ID, and a specific type of connection point object to use for the provider connection point.</summary>
		/// <param name="displayName">A string that contains a friendly name for the provider connection point to display in the user interface (UI).</param>
		/// <param name="id">The <see cref="P:System.Web.UI.WebControls.WebParts.ConnectionProviderAttribute.ID" />, a unique string value assigned to the provider connection point.</param>
		/// <param name="connectionPointType">A <see cref="T:System.Type" /> that derives from <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPoint" />, and that you want to specify as the type of connection point object to use with a specific callback method.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="displayName" />, <paramref name="id, " />or<paramref name=" connectionPointType" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="connectionPointType" /> is not valid.</exception>
		// Token: 0x0600437B RID: 17275 RVA: 0x000DE0BA File Offset: 0x000DC2BA
		public ConnectionProviderAttribute(string displayName, string id, Type connectionPointType)
			: this(displayName, connectionPointType)
		{
			if (string.IsNullOrEmpty(id))
			{
				throw new ArgumentNullException("id");
			}
			this._id = id;
		}

		/// <summary>Gets or sets a value that indicates whether the connection point allows multiple connections.</summary>
		/// <returns>
		///     <see langword="true" /> if the connection point accepts multiple connections; otherwise, <see langword="false" />. </returns>
		// Token: 0x170013C8 RID: 5064
		// (get) Token: 0x0600437C RID: 17276 RVA: 0x000DE0DE File Offset: 0x000DC2DE
		// (set) Token: 0x0600437D RID: 17277 RVA: 0x000DE0E6 File Offset: 0x000DC2E6
		public bool AllowsMultipleConnections
		{
			get
			{
				return this._allowsMultipleConnections;
			}
			set
			{
				this._allowsMultipleConnections = value;
			}
		}

		/// <summary>Gets a string that represents the unique identity of the provider connection point object.</summary>
		/// <returns>The unique ID assigned to the provider connection point. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x170013C9 RID: 5065
		// (get) Token: 0x0600437E RID: 17278 RVA: 0x000DE0EF File Offset: 0x000DC2EF
		public string ID
		{
			get
			{
				if (this._id == null)
				{
					return string.Empty;
				}
				return this._id;
			}
		}

		/// <summary>Gets the friendly name of the provider connection point.</summary>
		/// <returns>A string containing a friendly display name for the provider connection point. </returns>
		// Token: 0x170013CA RID: 5066
		// (get) Token: 0x0600437F RID: 17279 RVA: 0x000DE105 File Offset: 0x000DC305
		public virtual string DisplayName
		{
			get
			{
				return this.DisplayNameValue;
			}
		}

		/// <summary>Gets or sets the string used as the value of the <see cref="P:System.Web.UI.WebControls.WebParts.ConnectionProviderAttribute.DisplayName" /> property, for use in localization scenarios.</summary>
		/// <returns>A string that is used as the value of <see cref="P:System.Web.UI.WebControls.WebParts.ConnectionProviderAttribute.DisplayName" />.</returns>
		// Token: 0x170013CB RID: 5067
		// (get) Token: 0x06004380 RID: 17280 RVA: 0x000DE10D File Offset: 0x000DC30D
		// (set) Token: 0x06004381 RID: 17281 RVA: 0x000DE115 File Offset: 0x000DC315
		protected string DisplayNameValue
		{
			get
			{
				return this._displayName;
			}
			set
			{
				this._displayName = value;
			}
		}

		/// <summary>Gets the type of the connection point associated with a provider control.</summary>
		/// <returns>A <see cref="T:System.Type" /> that indicates the type of the connection point.</returns>
		/// <exception cref="T:System.InvalidOperationException">An invalid connection point type (one that does not derive from the <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPoint" /> class) was used.</exception>
		// Token: 0x170013CC RID: 5068
		// (get) Token: 0x06004382 RID: 17282 RVA: 0x000DE11E File Offset: 0x000DC31E
		public Type ConnectionPointType
		{
			get
			{
				if (WebPartUtil.IsConnectionPointTypeValid(this._connectionPointType, false))
				{
					return this._connectionPointType;
				}
				throw new InvalidOperationException(SR.GetString("ConnectionProviderAttribute_InvalidConnectionPointType", new object[] { this._connectionPointType.Name }));
			}
		}

		// Token: 0x040025E3 RID: 9699
		private string _displayName;

		// Token: 0x040025E4 RID: 9700
		private string _id;

		// Token: 0x040025E5 RID: 9701
		private Type _connectionPointType;

		// Token: 0x040025E6 RID: 9702
		private bool _allowsMultipleConnections;
	}
}
