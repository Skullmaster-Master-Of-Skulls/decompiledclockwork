using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Provides an object that enables two <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls to form a connection. This class cannot be inherited.</summary>
	// Token: 0x02000583 RID: 1411
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[ParseChildren(true, "Transformers")]
	public sealed class WebPartConnection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> class. </summary>
		// Token: 0x0600477B RID: 18299 RVA: 0x000EBA3C File Offset: 0x000E9C3C
		public WebPartConnection()
		{
			this._isStatic = true;
			this._isShared = true;
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> object that is acting as the consumer control in a connection.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> that represents the Web Parts control acting as the consumer in a connection.</returns>
		/// <exception cref="T:System.InvalidOperationException">The length of the <see cref="P:System.Web.UI.WebControls.WebParts.WebPartConnection.ConsumerID" /> property is zero.</exception>
		// Token: 0x17001512 RID: 5394
		// (get) Token: 0x0600477C RID: 18300 RVA: 0x000EBA54 File Offset: 0x000E9C54
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public WebPart Consumer
		{
			get
			{
				string consumerID = this.ConsumerID;
				if (consumerID.Length == 0)
				{
					throw new InvalidOperationException(SR.GetString("WebPartConnection_ConsumerIDNotSet"));
				}
				if (this._webPartManager != null)
				{
					return this._webPartManager.WebParts[consumerID];
				}
				return null;
			}
		}

		/// <summary>Gets the object that serves as a connection point for a control that is acting as a consumer in a connection.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.ConsumerConnectionPoint" /> associated with the consumer control in a connection. </returns>
		// Token: 0x17001513 RID: 5395
		// (get) Token: 0x0600477D RID: 18301 RVA: 0x000EBA9C File Offset: 0x000E9C9C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ConsumerConnectionPoint ConsumerConnectionPoint
		{
			get
			{
				WebPart consumer = this.Consumer;
				if (consumer != null && this._webPartManager != null)
				{
					return this._webPartManager.GetConsumerConnectionPoint(consumer, this.ConsumerConnectionPointID);
				}
				return null;
			}
		}

		/// <summary>Gets or sets the property value on a connection that references the ID of the object serving as the consumer connection point for that connection.</summary>
		/// <returns>A string that contains the ID for the consumer connection point.</returns>
		// Token: 0x17001514 RID: 5396
		// (get) Token: 0x0600477E RID: 18302 RVA: 0x000EBACF File Offset: 0x000E9CCF
		// (set) Token: 0x0600477F RID: 18303 RVA: 0x000EBAEA File Offset: 0x000E9CEA
		[DefaultValue("default")]
		public string ConsumerConnectionPointID
		{
			get
			{
				if (string.IsNullOrEmpty(this._consumerConnectionPointID))
				{
					return ConnectionPoint.DefaultID;
				}
				return this._consumerConnectionPointID;
			}
			set
			{
				this._consumerConnectionPointID = value;
			}
		}

		/// <summary>Gets or sets the property value on a connection that references the ID of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control acting as a consumer for that connection.</summary>
		/// <returns>A string that contains the ID of the control acting as a consumer in a connection. </returns>
		// Token: 0x17001515 RID: 5397
		// (get) Token: 0x06004780 RID: 18304 RVA: 0x000EBAF3 File Offset: 0x000E9CF3
		// (set) Token: 0x06004781 RID: 18305 RVA: 0x000EBB09 File Offset: 0x000E9D09
		[DefaultValue("")]
		public string ConsumerID
		{
			get
			{
				if (this._consumerID == null)
				{
					return string.Empty;
				}
				return this._consumerID;
			}
			set
			{
				this._consumerID = value;
			}
		}

		// Token: 0x17001516 RID: 5398
		// (get) Token: 0x06004782 RID: 18306 RVA: 0x000EBB12 File Offset: 0x000E9D12
		// (set) Token: 0x06004783 RID: 18307 RVA: 0x000EBB1A File Offset: 0x000E9D1A
		internal bool Deleted
		{
			get
			{
				return this._deleted;
			}
			set
			{
				this._deleted = value;
			}
		}

		/// <summary>Gets or sets the ID of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> object.</summary>
		/// <returns>A string that contains the ID of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" />.</returns>
		// Token: 0x17001517 RID: 5399
		// (get) Token: 0x06004784 RID: 18308 RVA: 0x000EBB23 File Offset: 0x000E9D23
		// (set) Token: 0x06004785 RID: 18309 RVA: 0x000EBB39 File Offset: 0x000E9D39
		[DefaultValue("")]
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
			set
			{
				this._id = value;
			}
		}

		/// <summary>Gets a value that indicates whether a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> object is currently established and able to exchange data between its provider and consumer controls.</summary>
		/// <returns>
		///     <see langword="true" /> if the connection is active; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001518 RID: 5400
		// (get) Token: 0x06004786 RID: 18310 RVA: 0x000EBB42 File Offset: 0x000E9D42
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsActive
		{
			get
			{
				return this._isActive;
			}
		}

		/// <summary>Gets a value that indicates whether a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> object is visible to all users or only to the current user.</summary>
		/// <returns>
		///     <see langword="true" /> if the connection is shared; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001519 RID: 5401
		// (get) Token: 0x06004787 RID: 18311 RVA: 0x000EBB4A File Offset: 0x000E9D4A
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsShared
		{
			get
			{
				return this._isShared;
			}
		}

		/// <summary>Gets a value that indicates whether a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> object is declared in the markup of a Web page, or created programmatically. </summary>
		/// <returns>
		///     <see langword="true" /> if the connection is static; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700151A RID: 5402
		// (get) Token: 0x06004788 RID: 18312 RVA: 0x000EBB52 File Offset: 0x000E9D52
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsStatic
		{
			get
			{
				return this._isStatic;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control that acts as the provider in a Web Parts connection.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> that acts as the provider of data.</returns>
		/// <exception cref="T:System.InvalidOperationException">The length of the <see cref="P:System.Web.UI.WebControls.WebParts.WebPartConnection.ProviderID" /> property value is zero.</exception>
		// Token: 0x1700151B RID: 5403
		// (get) Token: 0x06004789 RID: 18313 RVA: 0x000EBB5C File Offset: 0x000E9D5C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public WebPart Provider
		{
			get
			{
				string providerID = this.ProviderID;
				if (providerID.Length == 0)
				{
					throw new InvalidOperationException(SR.GetString("WebPartConnection_ProviderIDNotSet"));
				}
				if (this._webPartManager != null)
				{
					return this._webPartManager.WebParts[providerID];
				}
				return null;
			}
		}

		/// <summary>Gets the object that serves as a connection point for a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control acting as a provider for a connection.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.ProviderConnectionPoint" /> associated with the provider control in a connection.</returns>
		// Token: 0x1700151C RID: 5404
		// (get) Token: 0x0600478A RID: 18314 RVA: 0x000EBBA4 File Offset: 0x000E9DA4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ProviderConnectionPoint ProviderConnectionPoint
		{
			get
			{
				WebPart provider = this.Provider;
				if (provider != null && this._webPartManager != null)
				{
					return this._webPartManager.GetProviderConnectionPoint(provider, this.ProviderConnectionPointID);
				}
				return null;
			}
		}

		/// <summary>Gets or sets the property value on a connection that references the ID of the object serving as the provider connection point for that connection.</summary>
		/// <returns>A string that contains the ID for a provider connection point object.</returns>
		// Token: 0x1700151D RID: 5405
		// (get) Token: 0x0600478B RID: 18315 RVA: 0x000EBBD7 File Offset: 0x000E9DD7
		// (set) Token: 0x0600478C RID: 18316 RVA: 0x000EBBF2 File Offset: 0x000E9DF2
		[DefaultValue("default")]
		public string ProviderConnectionPointID
		{
			get
			{
				if (string.IsNullOrEmpty(this._providerConnectionPointID))
				{
					return ConnectionPoint.DefaultID;
				}
				return this._providerConnectionPointID;
			}
			set
			{
				this._providerConnectionPointID = value;
			}
		}

		/// <summary>Gets or sets the property value on a connection that references the ID of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control acting as a provider for that connection.</summary>
		/// <returns>A string that contains the ID of the provider control.</returns>
		// Token: 0x1700151E RID: 5406
		// (get) Token: 0x0600478D RID: 18317 RVA: 0x000EBBFB File Offset: 0x000E9DFB
		// (set) Token: 0x0600478E RID: 18318 RVA: 0x000EBC11 File Offset: 0x000E9E11
		[DefaultValue("")]
		public string ProviderID
		{
			get
			{
				if (this._providerID == null)
				{
					return string.Empty;
				}
				return this._providerID;
			}
			set
			{
				this._providerID = value;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> object that is used to transform data between two otherwise incompatible connection points in a Web Parts connection.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" />. The default value is <see langword="null" />.</returns>
		// Token: 0x1700151F RID: 5407
		// (get) Token: 0x0600478F RID: 18319 RVA: 0x000EBC1A File Offset: 0x000E9E1A
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public WebPartTransformer Transformer
		{
			get
			{
				if (this._transformers == null || this._transformers.Count == 0)
				{
					return null;
				}
				return this._transformers[0];
			}
		}

		/// <summary>Gets a collection of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> objects used internally by the Web Parts control set. </summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformerCollection" /> containing <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> objects.</returns>
		// Token: 0x17001520 RID: 5408
		// (get) Token: 0x06004790 RID: 18320 RVA: 0x000EBC3F File Offset: 0x000E9E3F
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public WebPartTransformerCollection Transformers
		{
			get
			{
				if (this._transformers == null)
				{
					this._transformers = new WebPartTransformerCollection();
				}
				return this._transformers;
			}
		}

		// Token: 0x06004791 RID: 18321 RVA: 0x000EBC5C File Offset: 0x000E9E5C
		internal void Activate()
		{
			this.Transformers.SetReadOnly();
			WebPart provider = this.Provider;
			WebPart consumer = this.Consumer;
			Control control = provider.ToControl();
			Control control2 = consumer.ToControl();
			ProviderConnectionPoint providerConnectionPoint = this.ProviderConnectionPoint;
			if (!providerConnectionPoint.GetEnabled(control))
			{
				consumer.SetConnectErrorMessage(SR.GetString("WebPartConnection_DisabledConnectionPoint", new object[] { providerConnectionPoint.DisplayName, provider.DisplayTitle }));
				return;
			}
			ConsumerConnectionPoint consumerConnectionPoint = this.ConsumerConnectionPoint;
			if (!consumerConnectionPoint.GetEnabled(control2))
			{
				consumer.SetConnectErrorMessage(SR.GetString("WebPartConnection_DisabledConnectionPoint", new object[] { consumerConnectionPoint.DisplayName, consumer.DisplayTitle }));
				return;
			}
			if (!provider.IsClosed && !consumer.IsClosed)
			{
				WebPartTransformer transformer = this.Transformer;
				if (transformer == null)
				{
					object[] array;
					if (!(providerConnectionPoint.InterfaceType == consumerConnectionPoint.InterfaceType))
					{
						WebPart webPart = consumer;
						string text = "WebPartConnection_NoCommonInterface";
						array = new string[] { providerConnectionPoint.DisplayName, provider.DisplayTitle, consumerConnectionPoint.DisplayName, consumer.DisplayTitle };
						webPart.SetConnectErrorMessage(SR.GetString(text, array));
						return;
					}
					ConnectionInterfaceCollection secondaryInterfaces = providerConnectionPoint.GetSecondaryInterfaces(control);
					if (consumerConnectionPoint.SupportsConnection(control2, secondaryInterfaces))
					{
						object @object = providerConnectionPoint.GetObject(control);
						consumerConnectionPoint.SetObject(control2, @object);
						this._isActive = true;
						return;
					}
					WebPart webPart2 = consumer;
					string text2 = "WebPartConnection_IncompatibleSecondaryInterfaces";
					array = new string[] { consumerConnectionPoint.DisplayName, consumer.DisplayTitle, providerConnectionPoint.DisplayName, provider.DisplayTitle };
					webPart2.SetConnectErrorMessage(SR.GetString(text2, array));
					return;
				}
				else
				{
					Type type = transformer.GetType();
					if (!this._webPartManager.AvailableTransformers.Contains(type))
					{
						string text3;
						if (this._webPartManager.Context != null && this._webPartManager.Context.IsCustomErrorEnabled)
						{
							text3 = SR.GetString("WebPartConnection_TransformerNotAvailable");
						}
						else
						{
							text3 = SR.GetString("WebPartConnection_TransformerNotAvailableWithType", new object[] { type.FullName });
						}
						consumer.SetConnectErrorMessage(text3);
					}
					Type consumerType = WebPartTransformerAttribute.GetConsumerType(type);
					Type providerType = WebPartTransformerAttribute.GetProviderType(type);
					if (providerConnectionPoint.InterfaceType == consumerType && providerType == consumerConnectionPoint.InterfaceType)
					{
						if (consumerConnectionPoint.SupportsConnection(control2, ConnectionInterfaceCollection.Empty))
						{
							object object2 = providerConnectionPoint.GetObject(control);
							object obj = transformer.Transform(object2);
							consumerConnectionPoint.SetObject(control2, obj);
							this._isActive = true;
							return;
						}
						consumer.SetConnectErrorMessage(SR.GetString("WebPartConnection_ConsumerRequiresSecondaryInterfaces", new object[] { consumerConnectionPoint.DisplayName, consumer.DisplayTitle }));
						return;
					}
					else
					{
						if (providerConnectionPoint.InterfaceType != consumerType)
						{
							string text4;
							if (this._webPartManager.Context != null && this._webPartManager.Context.IsCustomErrorEnabled)
							{
								text4 = SR.GetString("WebPartConnection_IncompatibleProviderTransformer", new object[] { providerConnectionPoint.DisplayName, provider.DisplayTitle });
							}
							else
							{
								text4 = SR.GetString("WebPartConnection_IncompatibleProviderTransformerWithType", new object[] { providerConnectionPoint.DisplayName, provider.DisplayTitle, type.FullName });
							}
							consumer.SetConnectErrorMessage(text4);
							return;
						}
						string text5;
						if (this._webPartManager.Context != null && this._webPartManager.Context.IsCustomErrorEnabled)
						{
							text5 = SR.GetString("WebPartConnection_IncompatibleConsumerTransformer", new object[] { consumerConnectionPoint.DisplayName, consumer.DisplayTitle });
						}
						else
						{
							text5 = SR.GetString("WebPartConnection_IncompatibleConsumerTransformerWithType", new object[] { type.FullName, consumerConnectionPoint.DisplayName, consumer.DisplayTitle });
						}
						consumer.SetConnectErrorMessage(text5);
					}
				}
			}
		}

		// Token: 0x06004792 RID: 18322 RVA: 0x000EC001 File Offset: 0x000EA201
		internal bool ConflictsWith(WebPartConnection otherConnection)
		{
			return this.ConflictsWithConsumer(otherConnection) || this.ConflictsWithProvider(otherConnection);
		}

		// Token: 0x06004793 RID: 18323 RVA: 0x000EC015 File Offset: 0x000EA215
		internal bool ConflictsWithConsumer(WebPartConnection otherConnection)
		{
			return !this.ConsumerConnectionPoint.AllowsMultipleConnections && this.Consumer == otherConnection.Consumer && this.ConsumerConnectionPoint == otherConnection.ConsumerConnectionPoint;
		}

		// Token: 0x06004794 RID: 18324 RVA: 0x000EC042 File Offset: 0x000EA242
		internal bool ConflictsWithProvider(WebPartConnection otherConnection)
		{
			return !this.ProviderConnectionPoint.AllowsMultipleConnections && this.Provider == otherConnection.Provider && this.ProviderConnectionPoint == otherConnection.ProviderConnectionPoint;
		}

		// Token: 0x06004795 RID: 18325 RVA: 0x000EC06F File Offset: 0x000EA26F
		internal void SetIsShared(bool isShared)
		{
			this._isShared = isShared;
		}

		// Token: 0x06004796 RID: 18326 RVA: 0x000EC078 File Offset: 0x000EA278
		internal void SetIsStatic(bool isStatic)
		{
			this._isStatic = isStatic;
		}

		// Token: 0x06004797 RID: 18327 RVA: 0x000EC081 File Offset: 0x000EA281
		internal void SetTransformer(WebPartTransformer transformer)
		{
			if (this.Transformers.Count == 0)
			{
				this.Transformers.Add(transformer);
				return;
			}
			this.Transformers[0] = transformer;
		}

		// Token: 0x06004798 RID: 18328 RVA: 0x000EC0AB File Offset: 0x000EA2AB
		internal void SetWebPartManager(WebPartManager webPartManager)
		{
			this._webPartManager = webPartManager;
		}

		/// <summary>Overrides the inherited <see cref="M:System.Object.ToString" /> method and returns a short type name for the connection object.</summary>
		/// <returns>A string that contains the short (unqualified) type name of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" />.</returns>
		// Token: 0x06004799 RID: 18329 RVA: 0x000A988D File Offset: 0x000A7A8D
		public override string ToString()
		{
			return base.GetType().Name;
		}

		// Token: 0x040026F7 RID: 9975
		private string _consumerConnectionPointID;

		// Token: 0x040026F8 RID: 9976
		private string _consumerID;

		// Token: 0x040026F9 RID: 9977
		private bool _deleted;

		// Token: 0x040026FA RID: 9978
		private string _id;

		// Token: 0x040026FB RID: 9979
		private bool _isActive;

		// Token: 0x040026FC RID: 9980
		private bool _isShared;

		// Token: 0x040026FD RID: 9981
		private bool _isStatic;

		// Token: 0x040026FE RID: 9982
		private string _providerConnectionPointID;

		// Token: 0x040026FF RID: 9983
		private string _providerID;

		// Token: 0x04002700 RID: 9984
		private WebPartTransformerCollection _transformers;

		// Token: 0x04002701 RID: 9985
		private WebPartManager _webPartManager;
	}
}
