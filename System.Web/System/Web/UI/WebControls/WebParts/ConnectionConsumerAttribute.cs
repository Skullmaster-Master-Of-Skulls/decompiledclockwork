using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Identifies the callback method in a server control acting as the consumer in a Web Parts connection, and enables developers to specify details about the consumer's connection point.</summary>
	// Token: 0x0200052F RID: 1327
	[AttributeUsage(AttributeTargets.Method)]
	public class ConnectionConsumerAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionConsumerAttribute" /> class, specifying a display name for the consumer connection point.</summary>
		/// <param name="displayName">A string that contains a friendly name for the consumer connection point to display in the user interface (UI).</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="displayName" /> is <see langword="null" />. </exception>
		// Token: 0x0600435B RID: 17243 RVA: 0x000DDD09 File Offset: 0x000DBF09
		public ConnectionConsumerAttribute(string displayName)
		{
			if (string.IsNullOrEmpty(displayName))
			{
				throw new ArgumentNullException("displayName");
			}
			this._displayName = displayName;
			this._allowsMultipleConnections = false;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionConsumerAttribute" /> class, specifying a display name and an ID for the consumer connection point.</summary>
		/// <param name="displayName">A string that contains a friendly name for the consumer connection point to display in the user interface (UI).</param>
		/// <param name="id">The <see cref="P:System.Web.UI.WebControls.WebParts.ConnectionConsumerAttribute.ID" />, a unique string value assigned to the consumer connection point.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="displayName" /> or <paramref name="id" /> is <see langword="null" />. </exception>
		// Token: 0x0600435C RID: 17244 RVA: 0x000DDD32 File Offset: 0x000DBF32
		public ConnectionConsumerAttribute(string displayName, string id)
			: this(displayName)
		{
			if (string.IsNullOrEmpty(id))
			{
				throw new ArgumentNullException("id");
			}
			this._id = id;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionConsumerAttribute" /> class, specifying a display name and a specific type of connection point object to use for the consumer connection point.</summary>
		/// <param name="displayName">A string that contains a friendly name for the consumer connection point to display in the user interface (UI).</param>
		/// <param name="connectionPointType">A <see cref="T:System.Type" /> that derives from <see cref="T:System.Web.UI.WebControls.WebParts.ConsumerConnectionPoint" />, and that you want to specify as the type of connection point object to use with a specific callback method.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="displayName" /> or<paramref name=" connectionPointType" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="connectionPointType" /> is not valid.</exception>
		// Token: 0x0600435D RID: 17245 RVA: 0x000DDD55 File Offset: 0x000DBF55
		public ConnectionConsumerAttribute(string displayName, Type connectionPointType)
			: this(displayName)
		{
			if (connectionPointType == null)
			{
				throw new ArgumentNullException("connectionPointType");
			}
			this._connectionPointType = connectionPointType;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionConsumerAttribute" /> class, specifying a display name, an ID, and a specific type of connection point object to use for the consumer connection point.</summary>
		/// <param name="displayName">A string that contains a friendly name for the consumer connection point to display in the user interface (UI).</param>
		/// <param name="id">The <see cref="P:System.Web.UI.WebControls.WebParts.ConnectionConsumerAttribute.ID" />, a unique string value assigned to the consumer connection point.</param>
		/// <param name="connectionPointType">A <see cref="T:System.Type" /> that derives from <see cref="T:System.Web.UI.WebControls.WebParts.ConsumerConnectionPoint" />, and that you want to specify as the type of connection point object to use with a specific callback method.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="displayName" />, <paramref name="id" />, or<paramref name=" connectionPointType" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="connectionPointType" /> is not valid.</exception>
		// Token: 0x0600435E RID: 17246 RVA: 0x000DDD79 File Offset: 0x000DBF79
		public ConnectionConsumerAttribute(string displayName, string id, Type connectionPointType)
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
		///     <see langword="true" /> if the connection point accepts multiple connections; otherwise, <see langword="false" />.</returns>
		// Token: 0x170013BC RID: 5052
		// (get) Token: 0x0600435F RID: 17247 RVA: 0x000DDD9D File Offset: 0x000DBF9D
		// (set) Token: 0x06004360 RID: 17248 RVA: 0x000DDDA5 File Offset: 0x000DBFA5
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

		/// <summary>Gets a string that represents the unique identity of the consumer connection point.</summary>
		/// <returns>The unique ID assigned to the consumer connection point. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x170013BD RID: 5053
		// (get) Token: 0x06004361 RID: 17249 RVA: 0x000DDDAE File Offset: 0x000DBFAE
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

		/// <summary>Gets the friendly name of the consumer connection point.</summary>
		/// <returns>A string containing a friendly display name for the consumer connection point.</returns>
		// Token: 0x170013BE RID: 5054
		// (get) Token: 0x06004362 RID: 17250 RVA: 0x000DDDC4 File Offset: 0x000DBFC4
		public virtual string DisplayName
		{
			get
			{
				return this.DisplayNameValue;
			}
		}

		/// <summary>Gets or sets the string used as the value of the <see cref="P:System.Web.UI.WebControls.WebParts.ConnectionConsumerAttribute.DisplayName" /> property, for use in localization scenarios.</summary>
		/// <returns>A string that is used as the value of <see cref="P:System.Web.UI.WebControls.WebParts.ConnectionConsumerAttribute.DisplayName" />. </returns>
		// Token: 0x170013BF RID: 5055
		// (get) Token: 0x06004363 RID: 17251 RVA: 0x000DDDCC File Offset: 0x000DBFCC
		// (set) Token: 0x06004364 RID: 17252 RVA: 0x000DDDD4 File Offset: 0x000DBFD4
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

		/// <summary>Gets the connection point type of the consumer connection point.</summary>
		/// <returns>A <see cref="T:System.Type" /> that indicates the type of the connection point.</returns>
		/// <exception cref="T:System.InvalidOperationException">An invalid connection point type (one that does not derive from the <see cref="T:System.Web.UI.WebControls.WebParts.ConsumerConnectionPoint" /> class) was used.</exception>
		// Token: 0x170013C0 RID: 5056
		// (get) Token: 0x06004365 RID: 17253 RVA: 0x000DDDDD File Offset: 0x000DBFDD
		public Type ConnectionPointType
		{
			get
			{
				if (WebPartUtil.IsConnectionPointTypeValid(this._connectionPointType, true))
				{
					return this._connectionPointType;
				}
				throw new InvalidOperationException(SR.GetString("ConnectionConsumerAttribute_InvalidConnectionPointType", new object[] { this._connectionPointType.Name }));
			}
		}

		// Token: 0x040025D6 RID: 9686
		private string _displayName;

		// Token: 0x040025D7 RID: 9687
		private string _id;

		// Token: 0x040025D8 RID: 9688
		private Type _connectionPointType;

		// Token: 0x040025D9 RID: 9689
		private bool _allowsMultipleConnections;
	}
}
