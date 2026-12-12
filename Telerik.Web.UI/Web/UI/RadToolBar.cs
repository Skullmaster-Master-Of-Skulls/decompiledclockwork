using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Drawing.Design;
using System.IO;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.WebControls;
using System.Xml.Serialization;
using Telerik.Licensing;
using Telerik.Web.UI.ToolBar.Renderers;

namespace Telerik.Web.UI
{
	/// <summary>
	///
	/// </summary>
	/// <summary>
	/// This partial class describes the client properties and events of <see cref="T:Telerik.Web.UI.RadToolBar" /> control.
	/// </summary>
	/// <summary>
	/// Telerik RadToolBar for ASP.NET AJAX lets you build tool bars used in ASP.NET applications.
	/// </summary>
	/// <summary>
	/// This Class defines <see cref="T:Telerik.Web.UI.RadToolBar" /> control.
	/// </summary>
	/// <summary>
	/// RadToolBar control class.
	/// </summary>
	// Token: 0x02000F17 RID: 3863
	[RequiredCss("Telerik.Web.UI.Skins.Common.fonticons.css", RenderMode.Lightweight, typeof(RadToolBar))]
	[LicenseProvider(typeof(TelerikLicenseProvider))]
	[TelerikToolboxCategory("Navigation")]
	[ToolboxBitmap(typeof(RadToolBar), "Telerik.Web.UI.ToolBar.png")]
	[ToolboxData("<{0}:RadToolBar Runat=\"server\"></{0}:RadToolBar>")]
	[Designer("Telerik.Web.Design.RadToolBarDesigner, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4")]
	[DefaultProperty("Items")]
	[DefaultEvent("ButtonClick")]
	[XmlRoot("ToolBar")]
	[RequiredCss("Telerik.Web.UI.Skins.Common.MaterialRipple.css", RenderMode.Lightweight, typeof(RadButton))]
	[ClientScriptResource("Telerik.Web.UI.RadToolBar", "Telerik.Web.UI.ToolBar.RadToolBarScripts.js")]
	[EmbeddedSkin("ToolBar", "Default", typeof(RadToolBar))]
	[EmbeddedSkin("ToolBar", typeof(RadToolBar))]
	[LightweightRendering]
	[RequiredScript(typeof(Core))]
	[RequiredScript(typeof(jQueryPlugins))]
	[RequiredScript(typeof(DropDown))]
	[RequiredScript(typeof(MaterialRipple))]
	public class RadToolBar : ControlItemContainer, IPostBackEventHandler, IRadToolBarItemContainer, IControlItemContainer
	{
		// Token: 0x060092F6 RID: 37622 RVA: 0x002107E0 File Offset: 0x0020E9E0
		protected internal override void DescribeClientProperties(IScriptDescriptor descriptor)
		{
			base.DescribeProperty<bool>(descriptor, "causesValidation", this.CausesValidation, true);
			base.DescribeProperty<string>(descriptor, "_cssClass", this.CssClass, null);
			base.DescribeProperty<bool>(descriptor, "enableImageSprites", this.EnableImageSprites, false);
			base.DescribeProperty<bool>(descriptor, "enableRoundedCorners", this.EnableRoundedCorners, false);
			base.DescribeProperty<bool>(descriptor, "enableShadows", this.EnableShadows, false);
			base.DescribeProperty<Orientation>(descriptor, "orientation", this.Orientation, Orientation.Horizontal);
			base.DescribeProperty<string>(descriptor, "postBackUrl", base.ResolveClientUrl(this.PostBackUrl), "");
			base.DescribeProperty<string>(descriptor, "validationGroup", this.ValidationGroup, "");
			base.DescribeClientProperties(descriptor);
		}

		// Token: 0x060092F7 RID: 37623 RVA: 0x0021089C File Offset: 0x0020EA9C
		protected internal override void DescribeClientEvents(IScriptDescriptor descriptor)
		{
			RadDataBoundControl.DescribeEvent(descriptor, "buttonClicked", this.OnClientButtonClicked);
			RadDataBoundControl.DescribeEvent(descriptor, "buttonClicking", this.OnClientButtonClicking);
			RadDataBoundControl.DescribeEvent(descriptor, "checkedStateChanged", this.OnClientCheckedStateChanged);
			RadDataBoundControl.DescribeEvent(descriptor, "checkedStateChanging", this.OnClientCheckedStateChanging);
			RadDataBoundControl.DescribeEvent(descriptor, "contextMenu", this.OnClientContextMenu);
			RadDataBoundControl.DescribeEvent(descriptor, "dropDownClosed", this.OnClientDropDownClosed);
			RadDataBoundControl.DescribeEvent(descriptor, "dropDownClosing", this.OnClientDropDownClosing);
			RadDataBoundControl.DescribeEvent(descriptor, "dropDownOpened", this.OnClientDropDownOpened);
			RadDataBoundControl.DescribeEvent(descriptor, "dropDownOpening", this.OnClientDropDownOpening);
			RadDataBoundControl.DescribeEvent(descriptor, "load", this.OnClientLoad);
			RadDataBoundControl.DescribeEvent(descriptor, "mouseOut", this.OnClientMouseOut);
			RadDataBoundControl.DescribeEvent(descriptor, "mouseOver", this.OnClientMouseOver);
			base.DescribeClientEvents(descriptor);
		}

		// Token: 0x060092F8 RID: 37624 RVA: 0x0021097C File Offset: 0x0020EB7C
		public RadToolBar()
		{
			this._expandAnimation = new ToolBarAnimationSettings("Expand", this.ViewState);
			this._collapseAnimation = new ToolBarAnimationSettings("Collapse", this.ViewState);
		}

		// Token: 0x17002E7A RID: 11898
		// (get) Token: 0x060092F9 RID: 37625 RVA: 0x002109DC File Offset: 0x0020EBDC
		internal bool PostBack
		{
			get
			{
				return (RadToolBarEventHandler)base.Events[RadToolBar.ButtonClickEvent] != null || !string.IsNullOrEmpty(this.PostBackUrl) || this.AutoPostBack;
			}
		}

		// Token: 0x17002E7B RID: 11899
		// (get) Token: 0x060092FA RID: 37626 RVA: 0x00210A17 File Offset: 0x0020EC17
		protected internal override bool SupportsRenderingMode
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060092FB RID: 37627 RVA: 0x00210A1A File Offset: 0x0020EC1A
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		// Token: 0x060092FC RID: 37628 RVA: 0x00210A24 File Offset: 0x0020EC24
		protected internal virtual void RaisePostBackEvent(string eventArgument)
		{
			RadToolBarItem radToolBarItem = (RadToolBarItem)this.FindItemByHierarchicalIndex(eventArgument);
			IRadToolBarButton radToolBarButton = radToolBarItem as IRadToolBarButton;
			if (radToolBarButton == null)
			{
				throw new InvalidOperationException(string.Format("Only items of type {0} can initiate postbacks", typeof(IRadToolBarButton)));
			}
			if (radToolBarItem != null && radToolBarItem.Enabled)
			{
				this.PerformValidation(radToolBarButton);
				this.OnButtonClick(new RadToolBarEventArgs(radToolBarItem));
			}
		}

		// Token: 0x060092FD RID: 37629 RVA: 0x00210A80 File Offset: 0x0020EC80
		private void PerformValidation(IRadToolBarButton button)
		{
			if (!button.CausesValidation)
			{
				return;
			}
			if (this.ValidationGroup != button.ValidationGroup)
			{
				this.Page.Validate(button.ValidationGroup);
				return;
			}
			this.Page.Validate(this.ValidationGroup);
		}

		// Token: 0x060092FE RID: 37630 RVA: 0x00210ACC File Offset: 0x0020ECCC
		protected virtual void OnButtonClick(RadToolBarEventArgs e)
		{
			this.RaiseEvent(RadToolBar.ButtonClickEvent, e);
			IRadToolBarButton radToolBarButton = (IRadToolBarButton)e.Item;
			base.RaiseBubbleEvent(this, new CommandEventArgs(radToolBarButton.CommandName, radToolBarButton.CommandArgument));
		}

		// Token: 0x060092FF RID: 37631 RVA: 0x00210B0C File Offset: 0x0020ED0C
		private void RaiseEvent(object eventKey, RadToolBarEventArgs e)
		{
			RadToolBarEventHandler radToolBarEventHandler = base.Events[eventKey] as RadToolBarEventHandler;
			if (radToolBarEventHandler != null)
			{
				radToolBarEventHandler(this, e);
			}
		}

		// Token: 0x06009300 RID: 37632 RVA: 0x00210B36 File Offset: 0x0020ED36
		protected internal override ControlItem CreateItem()
		{
			return new RadToolBarButton();
		}

		// Token: 0x06009301 RID: 37633 RVA: 0x00210B40 File Offset: 0x0020ED40
		protected override Type GetItemTypeFromXmlTagName(string xmlTagName)
		{
			Type[] array = new Type[]
			{
				typeof(RadToolBarButton),
				typeof(RadToolBarDropDown),
				typeof(RadToolBarSplitButton)
			};
			foreach (Type type in array)
			{
				if (type.Name.EndsWith(xmlTagName))
				{
					return type;
				}
			}
			return null;
		}

		// Token: 0x06009302 RID: 37634 RVA: 0x00210BAE File Offset: 0x0020EDAE
		protected internal override void RaiseItemDataBound(ControlItem item)
		{
			this.OnItemDataBound(new RadToolBarButtonEventArgs((RadToolBarButton)item));
		}

		// Token: 0x06009303 RID: 37635 RVA: 0x00210BC1 File Offset: 0x0020EDC1
		protected override void RaiseItemCreated(ControlItem item)
		{
			this.OnItemCreated(new RadToolBarEventArgs((RadToolBarItem)item));
		}

		// Token: 0x06009304 RID: 37636 RVA: 0x00210BD4 File Offset: 0x0020EDD4
		protected virtual void OnItemCreated(RadToolBarEventArgs e)
		{
			this.RaiseEvent(RadToolBar.ItemCreatedEvent, e);
		}

		// Token: 0x06009305 RID: 37637 RVA: 0x00210BE2 File Offset: 0x0020EDE2
		protected override void RaiseTemplateNeeded(ControlItem item)
		{
			this.OnTemplateNeeded(new RadToolBarEventArgs((RadToolBarItem)item));
		}

		// Token: 0x06009306 RID: 37638 RVA: 0x00210BF8 File Offset: 0x0020EDF8
		protected virtual void OnItemDataBound(RadToolBarButtonEventArgs e)
		{
			RadToolBarButtonEventHandler radToolBarButtonEventHandler = base.Events[RadToolBar.ButtonDataBoundEvent] as RadToolBarButtonEventHandler;
			if (radToolBarButtonEventHandler != null)
			{
				radToolBarButtonEventHandler(this, e);
			}
		}

		// Token: 0x06009307 RID: 37639 RVA: 0x00210C26 File Offset: 0x0020EE26
		protected override ControlItemCollection CreateChildItemCollection()
		{
			return new RadToolBarItemCollection(this);
		}

		// Token: 0x06009308 RID: 37640 RVA: 0x00210C30 File Offset: 0x0020EE30
		protected internal override ControlItem CreateItem(ClientStateLogEntry logEntry)
		{
			switch (this.GetItemType(logEntry))
			{
			case RadToolBarItemType.DropDown:
				return new RadToolBarDropDown();
			case RadToolBarItemType.SplitButton:
				return new RadToolBarSplitButton();
			default:
				return new RadToolBarButton();
			}
		}

		// Token: 0x06009309 RID: 37641 RVA: 0x00210C68 File Offset: 0x0020EE68
		private RadToolBarItemType GetItemType(ClientStateLogEntry logEntry)
		{
			string empty = string.Empty;
			string text = "itemType";
			if (!logEntry.Data.ContainsKey(text))
			{
				return RadToolBarItemType.Button;
			}
			return (RadToolBarItemType)logEntry.Data[text];
		}

		// Token: 0x17002E7C RID: 11900
		// (get) Token: 0x0600930A RID: 37642 RVA: 0x00210CA2 File Offset: 0x0020EEA2
		protected internal override IRenderer Renderer
		{
			get
			{
				if (this._renderer == null)
				{
					this._renderer = this.CreateControlRenderer();
				}
				return this._renderer;
			}
		}

		// Token: 0x0600930B RID: 37643 RVA: 0x00210CBE File Offset: 0x0020EEBE
		protected internal override IRenderer CreateControlRenderer()
		{
			if (this.ResolvedRenderMode == RenderMode.Lightweight)
			{
				return new ToolBarLiteRenderer(this);
			}
			return new ToolBarClassicRenderer(this);
		}

		// Token: 0x17002E7D RID: 11901
		// (get) Token: 0x0600930C RID: 37644 RVA: 0x00210CD8 File Offset: 0x0020EED8
		protected override string CssClassFormatString
		{
			get
			{
				string text = "RadToolBar RadToolBar_{0} RadToolBar_{{0}} RadToolBar_{{0}}_{0}";
				if (base.Attributes["dir"] == "rtl")
				{
					text += " RadToolBar_rtl RadToolBar_{{0}}_rtl";
				}
				return string.Format(text, this.Orientation.ToString("F"));
			}
		}

		// Token: 0x0600930D RID: 37645 RVA: 0x00210D2E File Offset: 0x0020EF2E
		protected override void RenderContents(HtmlTextWriter writer)
		{
			this.EnsureChildControls();
			this.RenderTrialMessage(writer);
			if (base.DesignMode)
			{
				writer.Write(SkinRegistrar.GetDesignTimeStyleSheet(this));
				writer.Write("<style type='text/css'>\r\n.RadToolBar,\r\n.RadToolBar .rtbOuter,\r\n.RadToolBar .rtbMiddle,\r\n.RadToolBar .rtbInner,\r\n.RadToolBar .rtbUL,\r\n.RadToolBar .rtbItem,\r\n.RadToolBar .rtbWrap,\r\n.RadToolBar .rtbOut,\r\n.RadToolBar .rtbMid,\r\n.RadToolBar .rtbIn,\r\n.RadToolBar .rtbText\r\n{\r\n    *display: inline-block;\r\n    *float: left;\r\n}\r\n</style>");
			}
			this.Renderer.RenderContents(writer);
		}

		// Token: 0x0600930E RID: 37646 RVA: 0x00210D68 File Offset: 0x0020EF68
		internal void BaseRenderChildren(HtmlTextWriter writer)
		{
			this.RenderChildren(writer);
		}

		// Token: 0x0600930F RID: 37647 RVA: 0x00210D74 File Offset: 0x0020EF74
		protected override void DescribeComponent(IScriptDescriptor descriptor)
		{
			List<JavaScriptConverter> list = new List<JavaScriptConverter>();
			list.Add(new RadToolBarItemConverter());
			list.Add(new AttributeCollectionConverter());
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			javaScriptSerializer.RegisterConverters(list);
			descriptor.AddScriptProperty("itemData", javaScriptSerializer.Serialize(this.Items.VisibleItems));
			if (this.ResolvedRenderMode != RenderMode.Classic)
			{
				descriptor.AddProperty("_renderMode", this.ResolvedRenderMode);
			}
			if (base.Attributes.Count > 0)
			{
				descriptor.AddScriptProperty("attributes", javaScriptSerializer.Serialize(base.Attributes));
			}
			if (this.PostBack)
			{
				string postbackEventReference = this.GetPostbackEventReference();
				if (!this.DoesRequireValidation && string.IsNullOrEmpty(this.PostBackUrlParameter))
				{
					descriptor.AddProperty("_postBackReference", postbackEventReference);
					descriptor.AddProperty("_simplePostBack", true);
				}
				else
				{
					descriptor.AddProperty("_rawPostBackReference", postbackEventReference);
				}
			}
			ControlItemContainer.AddProperty(descriptor, "_singleClick", this.SingleClick, ToolBarSingleClick.None);
			ControlItemContainer.AddProperty(descriptor, "_skin", base.RuntimeSkin, string.Empty);
			this.ExpandAnimation.Describe("expandAnimation", javaScriptSerializer, descriptor);
			this.CollapseAnimation.Describe("collapseAnimation", javaScriptSerializer, descriptor);
			base.DescribeComponent(descriptor);
		}

		// Token: 0x06009310 RID: 37648 RVA: 0x00210EB6 File Offset: 0x0020F0B6
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			this._toolBarWidth = this.Width;
			this._toolBarHeight = this.Height;
			this.Renderer.AddAttributesToRender(writer);
			base.AddAttributesToRender(writer);
		}

		// Token: 0x06009311 RID: 37649 RVA: 0x00210EE4 File Offset: 0x0020F0E4
		protected override string GetPostbackEventReference()
		{
			string postBackEventReference = this.Page.ClientScript.GetPostBackEventReference(base.GetPostBackOptions(this, "{0}", "{1}", this.PostBackUrlParameter));
			return postBackEventReference.Replace("\"", "'");
		}

		// Token: 0x06009312 RID: 37650 RVA: 0x00210F29 File Offset: 0x0020F129
		private string GetPostBackUrlParameter()
		{
			if (!string.IsNullOrEmpty(this.PostBackUrl))
			{
				return "{2}";
			}
			return this.GetChildPostBackUrlParameter(this.Items, "{2}");
		}

		// Token: 0x06009313 RID: 37651 RVA: 0x00210F50 File Offset: 0x0020F150
		[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily")]
		private string GetChildPostBackUrlParameter(RadToolBarItemCollection items, string existingParameterValue)
		{
			foreach (object obj in items)
			{
				RadToolBarItem radToolBarItem = (RadToolBarItem)obj;
				if (radToolBarItem is IRadToolBarButton)
				{
					IRadToolBarButton radToolBarButton = (IRadToolBarButton)radToolBarItem;
					if (!string.IsNullOrEmpty(radToolBarButton.PostBackUrl))
					{
						return existingParameterValue;
					}
				}
				if (radToolBarItem is IRadToolBarButtonContainer)
				{
					IRadToolBarButtonContainer radToolBarButtonContainer = (IRadToolBarButtonContainer)radToolBarItem;
					string childPostBackUrlParameter = this.GetChildPostBackUrlParameter(radToolBarButtonContainer.Buttons, existingParameterValue);
					if (!string.IsNullOrEmpty(childPostBackUrlParameter))
					{
						return childPostBackUrlParameter;
					}
				}
			}
			return string.Empty;
		}

		// Token: 0x06009314 RID: 37652 RVA: 0x00210FF8 File Offset: 0x0020F1F8
		internal override bool RequiresValidation()
		{
			if (base.RequiresValidation())
			{
				this.DoesRequireValidation = true;
			}
			else
			{
				this.DoesRequireValidation = this.DoesChildRequireValidation(this.Items);
			}
			return this.DoesRequireValidation;
		}

		// Token: 0x06009315 RID: 37653 RVA: 0x00211024 File Offset: 0x0020F224
		[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily")]
		private bool DoesChildRequireValidation(RadToolBarItemCollection items)
		{
			foreach (object obj in items)
			{
				RadToolBarItem radToolBarItem = (RadToolBarItem)obj;
				if (radToolBarItem is IRadToolBarButton)
				{
					IRadToolBarButton radToolBarButton = (IRadToolBarButton)radToolBarItem;
					if (radToolBarButton.CausesValidation && this.Page.GetValidators(radToolBarButton.ValidationGroup).Count > 0)
					{
						return true;
					}
				}
				if (radToolBarItem is IRadToolBarButtonContainer)
				{
					IRadToolBarButtonContainer radToolBarButtonContainer = (IRadToolBarButtonContainer)radToolBarItem;
					bool flag = this.DoesChildRequireValidation(radToolBarButtonContainer.Buttons);
					if (flag)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x17002E7E RID: 11902
		// (get) Token: 0x06009316 RID: 37654 RVA: 0x002110D8 File Offset: 0x0020F2D8
		// (set) Token: 0x06009317 RID: 37655 RVA: 0x002110F4 File Offset: 0x0020F2F4
		private bool DoesRequireValidation
		{
			get
			{
				if (!this._doesRequireValidationSet)
				{
					this.DoesRequireValidation = this.RequiresValidation();
				}
				return this._doesRequireValidation;
			}
			set
			{
				this._doesRequireValidation = value;
				this._doesRequireValidationSet = true;
			}
		}

		// Token: 0x17002E7F RID: 11903
		// (get) Token: 0x06009318 RID: 37656 RVA: 0x00211104 File Offset: 0x0020F304
		private string PostBackUrlParameter
		{
			get
			{
				if (this._postBackUrlParameter == null)
				{
					this._postBackUrlParameter = this.GetPostBackUrlParameter();
				}
				return this._postBackUrlParameter;
			}
		}

		// Token: 0x06009319 RID: 37657 RVA: 0x00211120 File Offset: 0x0020F320
		protected internal override ControlItem FindItemByHierarchicalIndex(string hierarchicalIndex)
		{
			string[] array = hierarchicalIndex.Split(new char[] { ':' });
			if (array.Length == 0)
			{
				return null;
			}
			IList<ControlItem> visibleItems = this.Items.VisibleItems;
			if (array.Length != 1)
			{
				IRadToolBarButtonContainer radToolBarButtonContainer = (IRadToolBarButtonContainer)this.Items.VisibleItems[int.Parse(array[0])];
				return radToolBarButtonContainer.Buttons.VisibleItems[int.Parse(array[1])];
			}
			int num = int.Parse(array[0]);
			if (num >= visibleItems.Count)
			{
				return null;
			}
			return this.Items.VisibleItems[num];
		}

		// Token: 0x0600931A RID: 37658 RVA: 0x002111BC File Offset: 0x0020F3BC
		internal void ClearGroupButtonsCheckedState(string group)
		{
			foreach (RadToolBarButton radToolBarButton in this.GetGroupButtons(group))
			{
				if (radToolBarButton.CheckOnClick)
				{
					radToolBarButton.Checked = false;
				}
			}
		}

		// Token: 0x0600931B RID: 37659 RVA: 0x00211214 File Offset: 0x0020F414
		protected override bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			if (string.IsNullOrEmpty(postCollection[base.ClientStateFieldID]))
			{
				return false;
			}
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			try
			{
				this.LoadClientState(javaScriptSerializer.Deserialize<ToolBarClientState>(postCollection[base.ClientStateFieldID]));
			}
			catch (InvalidOperationException)
			{
			}
			catch (ArgumentException)
			{
			}
			return false;
		}

		// Token: 0x0600931C RID: 37660 RVA: 0x0021127C File Offset: 0x0020F47C
		private void LoadClientState(ToolBarClientState state)
		{
			if (state.LogEntries != null)
			{
				this.LoadLogEntries(state);
			}
		}

		// Token: 0x0600931D RID: 37661 RVA: 0x00211290 File Offset: 0x0020F490
		private void LoadLogEntries(ToolBarClientState state)
		{
			ClientStateLogPlayer<RadToolBarItem> clientStateLogPlayer = new ClientStateLogPlayer<RadToolBarItem>(this);
			this._clientChanges = clientStateLogPlayer.Play(state.LogEntries);
		}

		// Token: 0x17002E80 RID: 11904
		// (get) Token: 0x0600931E RID: 37662 RVA: 0x002112B6 File Offset: 0x0020F4B6
		// (set) Token: 0x0600931F RID: 37663 RVA: 0x002112BE File Offset: 0x0020F4BE
		[SimplePersistenceSetting]
		internal List<int> CheckedIndices
		{
			get
			{
				return this.GetCheckedButtonsIndices();
			}
			set
			{
				this.CheckButtons(value);
			}
		}

		// Token: 0x06009320 RID: 37664 RVA: 0x002112E0 File Offset: 0x0020F4E0
		private void CheckButtons(List<int> indices)
		{
			IList<RadToolBarItem> allItems = this.GetAllItems();
			int count = allItems.Count;
			int i;
			for (i = 0; i < count; i++)
			{
				RadToolBarButton radToolBarButton = allItems[i] as RadToolBarButton;
				if (radToolBarButton != null)
				{
					if (indices.Exists((int x) => x.Equals(i)))
					{
						radToolBarButton.Checked = true;
					}
					else
					{
						radToolBarButton.Checked = false;
					}
				}
			}
		}

		// Token: 0x06009321 RID: 37665 RVA: 0x00211368 File Offset: 0x0020F568
		private List<int> GetCheckedButtonsIndices()
		{
			IList<RadToolBarItem> allItems = this.GetAllItems();
			List<int> list = new List<int>();
			for (int i = 0; i < allItems.Count; i++)
			{
				RadToolBarButton radToolBarButton = allItems[i] as RadToolBarButton;
				if (radToolBarButton != null && radToolBarButton.Checked)
				{
					list.Add(i);
				}
			}
			return list;
		}

		/// <summary>
		///             		Gets a list of all client-side changes (adding an item, removing an item, changing an item's property) which have occurred.
		/// </summary>
		/// <value>
		///             		A list of <see cref="T:Telerik.Web.UI.ClientOperation`1" /> objects which represent all client-side changes the user has performed. 
		///             		By default the ClientChanges property returns empty list. Client-changes are recorded if and only if the client-side
		///             		methods trackChanges()/commitChanges() have been invoked.
		/// </value>
		/// <remarks>
		///             		You can use the ClientChanges property to respond to client-side modifications such as
		///             		<list type="bullet">
		///             			<item>adding a new item</item>
		///             			<item>removing existing item</item>
		///             			<item>clearing the children of an item or the control itself</item>
		///             			<item>changing a property of the item</item>
		///             		</list>
		///             		The ClientChanges property is available in the first postback (ajax) request after the client-side modifications
		///             		have taken place. After this moment the property will return empty list.
		/// </remarks>
		/// <example>
		///             		The following example demonstrates how to use the ClientChanges property
		///             		<code lang="CS">
		///             		foreach (ClientOperation&lt;RadToolBarItem&gt; operation in RadToolBar1.ClientChanges)
		///             		{
		///             			RadToolBarItem item = operation.Item;
		///
		///             			switch (operation.Type)
		///             			{
		///             				case ClientOperationType.Insert:
		///             					//An item has been inserted - operation.Item contains the inserted item
		///             				break;
		///             				case ClientOperationType.Remove:
		///             					//An item has been inserted - operation.Item contains the removed item. 
		///                 //Keep in mind the item has been removed from the toolbar.
		///             				break;
		///             				case ClientOperationType.Update:
		///             					UpdateClientOperation&lt;RadToolBarItem&gt; update = operation as UpdateClientOperation&lt;RadToolBarItem&gt;
		///             					//The "UpdateOperation" provides an additional property "PropertyName". This is the property whose value was changed from the client side.
		///             				break;
		///             				case ClientOperationType.Clear:
		///             					//All children of have been removed - operation.Item contains the parent item whose children have been removed. If operation.Item is null then the root items have been removed.
		///             				break;
		///             			}
		///             		}
		///             		</code>
		///             		<code lang="VB">
		///             			For Each operation As ClientOperation(Of RadToolBarItem) In RadToolBar1.ClientChanges
		///             				Dim item As RadToolBarItem = operation.Item
		///             				Select Case operation.Type
		///             					Case ClientOperationType.Insert
		///             						'An item has been inserted - operation.Item contains the inserted item
		///             					Exit Select
		///             					Case ClientOperationType.Remove
		///             						'An item has been inserted - operation.Item contains the removed item. 
		///             						'Keep in mind the item has been removed from the toolbar.
		///             					Exit Select
		///             					Case ClientOperationType.Update
		///             						Dim update As UpdateClientOperation(Of RadToolBarItem) = TryCast(operation, UpdateClientOperation(Of RadToolBarItem))
		///             						'The "UpdateOperation" provides an additional property "PropertyName". This is the property whose value was changed from the client side.
		///             					Exit Select
		///             					Case ClientOperationType.Clear
		///             						'All children of have been removed - operation.Item contains the parent item whose children have been removed. If operation.Item is Nothing then the root items have been removed.
		///             					Exist Select
		///             				End Select
		///             			Next
		///             		</code>
		/// </example>
		// Token: 0x17002E81 RID: 11905
		// (get) Token: 0x06009322 RID: 37666 RVA: 0x002113B3 File Offset: 0x0020F5B3
		[Browsable(false)]
		public IList<ClientOperation<RadToolBarItem>> ClientChanges
		{
			get
			{
				return this._clientChanges;
			}
		}

		/// <summary>
		/// Gets a collection of <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> objects representing
		/// the individual items within the <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see>.
		/// </summary>
		/// <value>
		/// A <see cref="T:Telerik.Web.UI.RadToolBarItemCollection">RadToolBarItemCollection</see> that contains a collection of
		/// <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> objects representing
		/// the individual items within the <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see>.
		/// </value>
		/// <remarks>
		/// Use the Items collection to programmatically control the items in the
		/// <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> control.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to declare a <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see>
		/// 	with different items.
		///     <para class="sourcecode">
		/// 		&lt;telerik:RadToolBar ID="RadToolBar1" runat="server"&gt;
		/// 			&lt;Items&gt;
		/// 				&lt;telerik:RadToolBarButton ImageUrl="~/ToolBarImages/CreateNew.gif"
		/// 					Text="Create new" CommandName="CreateNew"/&gt;
		/// 				&lt;telerik:RadToolBarButton IsSeparator="true" /&gt;
		/// 				&lt;telerik:RadToolBarDropDown ImageUrl="~/ToolbarImages/Manage.gif" Text="Manage"&gt;
		/// 					&lt;Buttons&gt;
		/// 						&lt;telerik:RadToolBarButton ImageUrl="~/ToolbarImages/ManageUsers.gif"
		/// 							Text="Users" /&gt;
		/// 						&lt;telerik:RadToolBarButton ImageUrl="~/ToolbarImages/ManageOrders.gif"
		/// 							Text="Orders" /&gt;
		/// 					&lt;/Buttons&gt;
		/// 				&lt;/telerik:RadToolBarDropDown&gt;
		/// 				&lt;telerik:RadToolBarSplitButton ImageUrl="~/ToolBarImages/RegisterPurchase.gif"
		/// 					Text="Register Purchase"&gt;
		/// 					&lt;Buttons&gt;
		/// 						&lt;telerik:RadToolBarButton ImageUrl="~/ToolBarImages/RegisterCachePurchase.gif"
		/// 							Text="Cache Purchase" /&gt;
		/// 						&lt;telerik:RadToolBarButton ImageUrl="~/ToolBarImages/RegisterCheckPurchase.gif"
		/// 							Text="Check Purchase" /&gt;
		/// 						&lt;telerik:RadToolBarButton ImageUrl="~/ToolBarImages/RegisterDirectBankPurchase.gif"
		/// 							Text="Bank Purchase" /&gt;
		/// 					&lt;/Buttons&gt;
		/// 				&lt;/telerik:RadToolBarSplitButton&gt;
		/// 			&lt;/Items&gt;
		/// 		&lt;/telerik:RadToolBar&gt;
		/// 	</para>
		/// </example>
		// Token: 0x17002E82 RID: 11906
		// (get) Token: 0x06009323 RID: 37667 RVA: 0x002113BB File Offset: 0x0020F5BB
		[Editor("Telerik.Web.Design.ControlItemCollectionEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[DefaultValue(null)]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public RadToolBarItemCollection Items
		{
			get
			{
				return (RadToolBarItemCollection)base.Children;
			}
		}

		/// <summary>
		/// Gets or sets the direction in which to render the <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> control.
		/// </summary>
		/// <value>
		/// One of the Orientation enumeration values. The default is Orientation.Horizontal.
		/// </value>
		/// <remarks>
		/// Use the Orientation property to specify the direction in which to render the <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see>
		/// control. The following table lists the available directions.
		/// 	<para>
		/// 		<list type="table">
		/// 			<item>
		/// 				<term>Orientation</term>
		/// 				<description>Description</description>
		/// 			</item>
		/// 			<item>
		/// 				<term><strong>Orientation.Horizontal</strong></term>
		/// 				<description>The <strong>RadToolBar</strong> control is rendered horizontally.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term><strong>Orientation.Vertical</strong></term>
		/// 				<description>The <strong>RadToolBar</strong> control is rendered vertically.</description>
		/// 			</item>
		/// 		</list>
		/// 	</para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the Orientation property
		/// 	to display a vertical <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see>.
		///     <para class="sourcecode">
		/// 		&lt;telerik:RadToolBar ID="RadToolBar1" runat="server"&gt;
		/// 			&lt;Items&gt;
		/// 				&lt;telerik:RadToolBarButton ImageUrl="~/ToolBarImages/CreateNew.gif"
		/// 					Text="Create new" CommandName="CreateNew"/&gt;
		/// 				&lt;telerik:RadToolBarButton IsSeparator="true" /&gt;
		/// 				&lt;telerik:RadToolBarDropDown ImageUrl="~/ToolbarImages/Manage.gif" Text="Manage"&gt;
		/// 					&lt;Buttons&gt;
		/// 						&lt;telerik:RadToolBarButton ImageUrl="~/ToolbarImages/ManageUsers.gif"
		/// 							Text="Users" /&gt;
		/// 						&lt;telerik:RadToolBarButton ImageUrl="~/ToolbarImages/ManageOrders.gif"
		/// 							Text="Orders" /&gt;
		/// 					&lt;/Buttons&gt;
		/// 				&lt;/telerik:RadToolBarDropDown&gt;
		/// 				&lt;telerik:RadToolBarSplitButton ImageUrl="~/ToolBarImages/RegisterPurchase.gif"
		/// 					Text="Register Purchase"&gt;
		/// 					&lt;Buttons&gt;
		/// 						&lt;telerik:RadToolBarButton ImageUrl="~/ToolBarImages/RegisterCachePurchase.gif"
		/// 							Text="Cache Purchase" /&gt;
		/// 						&lt;telerik:RadToolBarButton ImageUrl="~/ToolBarImages/RegisterCheckPurchase.gif"
		/// 							Text="Check Purchase" /&gt;
		/// 						&lt;telerik:RadToolBarButton ImageUrl="~/ToolBarImages/RegisterDirectBankPurchase.gif"
		/// 							Text="Bank Purchase" /&gt;
		/// 					&lt;/Buttons&gt;
		/// 				&lt;/telerik:RadToolBarSplitButton&gt;
		/// 			&lt;/Items&gt;
		/// 		&lt;/telerik:RadToolBar&gt;
		/// 	</para>
		/// </example>
		// Token: 0x17002E83 RID: 11907
		// (get) Token: 0x06009324 RID: 37668 RVA: 0x002113C8 File Offset: 0x0020F5C8
		// (set) Token: 0x06009325 RID: 37669 RVA: 0x002113E9 File Offset: 0x0020F5E9
		[DefaultValue(Orientation.Horizontal)]
		[ClientControlProperty]
		[ClientPropertyName("orientation")]
		[Category("Behavior")]
		public Orientation Orientation
		{
			get
			{
				return (Orientation)(this.ViewState["Orientation"] ?? Orientation.Horizontal);
			}
			set
			{
				this.ViewState["Orientation"] = value;
			}
		}

		/// <summary>Gets the settings for the animation played when a dropdown opens.</summary>
		/// <value>
		///     An <see cref="T:Telerik.Web.UI.AnimationSettings">AnnimationSettings</see> that represents the
		///     expand animation.
		/// </value>
		/// <remarks>
		/// 	<para>
		///         Use the <strong>ExpandAnimation</strong> property to customize the expand
		///         animation of the <strong>RadToolBar</strong> dropdown items -
		/// 		<see cref="T:Telerik.Web.UI.RadToolBarDropDown">RadToolBarDropDown</see> and
		/// 		<see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see>. You can specify the
		///         <see cref="P:Telerik.Web.UI.AnimationSettings.Type">Type</see> and
		///         the <see cref="P:Telerik.Web.UI.AnimationSettings.Duration">Duration</see> of the expand animation.
		///         To disable expand animation effects you should set the
		///         <see cref="P:Telerik.Web.UI.AnimationSettings.Type">Type</see> to
		///         <strong>AnimationType.None</strong>.<br />
		///         To customize the collapse animation you can use the
		///         <see cref="P:Telerik.Web.UI.RadToolBar.CollapseAnimation">CollapseAnimation</see> property.
		///     </para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to set the <strong>ExpandAnimation</strong>
		///     of the <strong>RadToolBar</strong> dropdown items.
		///     <para>
		/// 		<para><strong>ASPX:</strong></para>
		/// 	</para>
		/// 	<para>
		/// 		<para>&lt;telerik:RadToolBar ID="RadToolBar1" runat="server"&gt;</para>
		/// 		<para><strong>&lt;ExpandAnimation Type="OutQuint" Duration="300"
		///         /&gt;</strong></para>
		/// 		<para>&lt;Items&gt;</para>
		/// 		<para>&lt;telerik:RadToolBarDropDown Text="Insert Html Element" &gt;</para>
		/// 		<para>	&lt;Buttons&gt;</para>
		/// 		<para>		&lt;telerik:RadToolBarButton Text="Image" /&gt;</para>
		/// 		<para>		&lt;telerik:RadToolBarButton Text="Editable Div element" /&gt;</para>
		/// 		<para>	&lt;/Buttons&gt;</para>
		/// 		<para>&lt;/telerik:RadToolBarDropDown&gt;</para>
		/// 		<para>&lt;telerik:RadToolBarSplitButton Text="Insert Form Element" &gt;</para>
		/// 		<para>&lt;Buttons&gt;</para>
		/// 		<para>	&lt;telerik:RadToolBarButton Text="Button" /&gt;</para>
		/// 		<para>	&lt;telerik:RadToolBarButton Text="TextBox" /&gt;</para>
		/// 		<para>	&lt;telerik:RadToolBarButton Text="TextArea" /&gt;</para>
		/// 		<para>	&lt;telerik:RadToolBarButton Text="CheckBox" /&gt;</para>
		/// 		<para>	&lt;telerik:RadToolBarButton Text="RadioButton" /&gt;</para>
		/// 		<para>&lt;/Buttons&gt;</para>
		/// 		<para>&lt;/telerik:RadToolBarSplitButton&gt;</para>
		/// 		<para>&lt;/Items&gt;</para>
		/// 		<para>&lt;/telerik:RadToolBar&gt;</para>
		/// 	</para>
		/// 	<code lang="CS">
		/// void Page_Load(object sender, EventArgs e)
		/// {
		///     RadToolBar1.ExpandAnimation.Type = AnimationType.Linear;
		///     RadToolBar1.ExpandAnimation.Duration = 300;
		/// }
		///     </code>
		/// 	<code lang="VB">
		/// Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		///     RadToolBar1.ExpandAnimation.Type = AnimationType.Linear
		///     RadToolBar1.ExpandAnimation.Duration = 300
		/// End Sub
		///     </code>
		/// </example>
		// Token: 0x17002E84 RID: 11908
		// (get) Token: 0x06009326 RID: 37670 RVA: 0x00211401 File Offset: 0x0020F601
		[NotifyParentProperty(true)]
		[Description("The animation played when a dropdown item is opened")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[DefaultValue(null)]
		[Category("Behavior")]
		public AnimationSettings ExpandAnimation
		{
			get
			{
				return this._expandAnimation;
			}
		}

		/// <summary>Gets the settings for the animation played when a dropdown closes.</summary>
		/// <value>
		///     An <see cref="T:Telerik.Web.UI.AnimationSettings">AnnimationSettings</see> that represents the
		///     collapse animation.
		/// </value>
		/// <remarks>
		/// 	<para>
		///         Use the <strong>CollapseAnimation</strong> property to customize the collapse
		///         animation of the <strong>RadToolBar</strong> dropdown items -
		/// 		<see cref="T:Telerik.Web.UI.RadToolBarDropDown">RadToolBarDropDown</see> and
		/// 		<see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see>. You can specify the
		///         <see cref="P:Telerik.Web.UI.AnimationSettings.Type">Type</see> and
		///         the <see cref="P:Telerik.Web.UI.AnimationSettings.Duration">Duration</see> of the collapse animation.
		///         To disable collapse animation effects you should set the
		///         <see cref="P:Telerik.Web.UI.AnimationSettings.Type">Type</see> to
		///         <strong>AnimationType.None</strong>.<br />
		///         To customize the expand animation you can use the
		///         <see cref="P:Telerik.Web.UI.RadToolBar.ExpandAnimation">ExpandAnimation</see> property.
		///     </para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to set the <strong>CollapseAnimation</strong>
		///     of the <strong>RadToolBar</strong> dropdown items.
		///     <para>
		/// 		<para><strong>ASPX:</strong></para>
		/// 	</para>
		/// 	<para>
		/// 		<para>&lt;telerik:RadToolBar ID="RadToolBar1" runat="server"&gt;</para>
		/// 		<para><strong>&lt;CollapseAnimation Type="OutQuint" Duration="300"
		///         /&gt;</strong></para>
		/// 		<para>&lt;Items&gt;</para>
		/// 		<para>&lt;telerik:RadToolBarDropDown Text="Insert Html Element" &gt;</para>
		/// 		<para>	&lt;Buttons&gt;</para>
		/// 		<para>		&lt;telerik:RadToolBarButton Text="Image" /&gt;</para>
		/// 		<para>		&lt;telerik:RadToolBarButton Text="Editable Div element" /&gt;</para>
		/// 		<para>	&lt;/Buttons&gt;</para>
		/// 		<para>&lt;/telerik:RadToolBarDropDown&gt;</para>
		/// 		<para>&lt;telerik:RadToolBarSplitButton Text="Insert Form Element" &gt;</para>
		/// 		<para>&lt;Buttons&gt;</para>
		/// 		<para>	&lt;telerik:RadToolBarButton Text="Button" /&gt;</para>
		/// 		<para>	&lt;telerik:RadToolBarButton Text="TextBox" /&gt;</para>
		/// 		<para>	&lt;telerik:RadToolBarButton Text="TextArea" /&gt;</para>
		/// 		<para>	&lt;telerik:RadToolBarButton Text="CheckBox" /&gt;</para>
		/// 		<para>	&lt;telerik:RadToolBarButton Text="RadioButton" /&gt;</para>
		/// 		<para>&lt;/Buttons&gt;</para>
		/// 		<para>&lt;/telerik:RadToolBarSplitButton&gt;</para>
		/// 		<para>&lt;/Items&gt;</para>
		/// 		<para>&lt;/telerik:RadToolBar&gt;</para>
		/// 	</para>
		/// 	<code lang="CS">
		/// void Page_Load(object sender, EventArgs e)
		/// {
		///     RadToolBar1.CollapseAnimation.Type = AnimationType.Linear;
		///     RadToolBar1.CollapseAnimation.Duration = 300;
		/// }
		///     </code>
		/// 	<code lang="VB">
		/// Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		///     RadToolBar1.CollapseAnimation.Type = AnimationType.Linear
		///     RadToolBar1.CollapseAnimation.Duration = 300
		/// End Sub
		///     </code>
		/// </example>
		// Token: 0x17002E85 RID: 11909
		// (get) Token: 0x06009327 RID: 37671 RVA: 0x00211409 File Offset: 0x0020F609
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The animation played when a dropdown item is closed")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[DefaultValue(null)]
		[Category("Behavior")]
		public AnimationSettings CollapseAnimation
		{
			get
			{
				return this._collapseAnimation;
			}
		}

		/// <summary>
		/// 	<para>Gets or sets the name of the validation group to which this validation
		///     control belongs.</para>
		/// </summary>
		/// <value>
		/// The name of the validation group to which this validation control belongs. The
		/// default is an empty string (""), which indicates that this property is not set.
		/// </value>
		/// <remarks>
		///     This property works only when <see cref="P:Telerik.Web.UI.RadToolBar.CausesValidation">CausesValidation</see>
		///     is set to true.
		/// </remarks>
		// Token: 0x17002E86 RID: 11910
		// (get) Token: 0x06009328 RID: 37672 RVA: 0x00211411 File Offset: 0x0020F611
		// (set) Token: 0x06009329 RID: 37673 RVA: 0x00211419 File Offset: 0x0020F619
		[ClientPropertyName("validationGroup")]
		[Category("Behavior")]
		[DefaultValue("")]
		[Description("Gets or sets the name of the validation group to which this validation control belongs.")]
		[ClientControlProperty]
		public override string ValidationGroup
		{
			get
			{
				return base.ValidationGroup;
			}
			set
			{
				base.ValidationGroup = value;
			}
		}

		/// <summary>
		/// 	Gets or sets the URL of the page to post to from the current page when a button item
		///     from the <strong>RadToolBar</strong> control is clicked.
		/// </summary>
		/// <value>
		/// 	The URL of the Web page to post to from the current page when a tab from the
		/// 	tabstrip control is clicked. The default value is an empty string (""), which causes
		/// 	the page to post back to itself.
		/// </value>
		// Token: 0x17002E87 RID: 11911
		// (get) Token: 0x0600932A RID: 37674 RVA: 0x00211422 File Offset: 0x0020F622
		// (set) Token: 0x0600932B RID: 37675 RVA: 0x0021142A File Offset: 0x0020F62A
		[UrlProperty("*.aspx")]
		[Editor(typeof(UrlEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		[Category("Behavior")]
		[ClientControlProperty]
		[ClientPropertyName("postBackUrl")]
		public override string PostBackUrl
		{
			get
			{
				return base.PostBackUrl;
			}
			set
			{
				base.PostBackUrl = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether validation is performed when a button item within
		/// the <strong>RadToolBar</strong> control is clicked.
		/// </summary>
		/// <value>
		/// 	<strong>true</strong> if validation is performed when a button item is clicked;
		/// otherwise, <b>false</b>. The default value is <b>true</b>.
		/// </value>
		/// <remarks>
		/// 	<para>By default, page validation is performed when a button item is clicked. Page
		///     validation determines whether the input controls associated with a validation
		///     control on the page all pass the validation rules specified by the validation
		///     control. You can specify or determine whether validation is performed on both the
		///     client and the server when a tab is clicked by using the <b>CausesValidation</b>
		///     property. To prevent validation from being performed, set the
		///     <b>CausesValidation</b> property to <b>false</b>.</para>
		/// </remarks>
		// Token: 0x17002E88 RID: 11912
		// (get) Token: 0x0600932C RID: 37676 RVA: 0x00211433 File Offset: 0x0020F633
		// (set) Token: 0x0600932D RID: 37677 RVA: 0x0021143B File Offset: 0x0020F63B
		[ClientControlProperty]
		[ClientPropertyName("causesValidation")]
		[DefaultValue(true)]
		[Category("Behavior")]
		public override bool CausesValidation
		{
			get
			{
				return base.CausesValidation;
			}
			set
			{
				base.CausesValidation = value;
			}
		}

		/// <summary>
		/// 	Gets or sets a value indicating whether button items should postback when clicked.
		/// </summary>
		/// <value>
		/// 	<c>True</c> if button items should postback; otherwise <c>false</c>. The default
		/// 	value is <strong>false</strong>.
		/// </value>
		/// <remarks>
		/// 	RadToolBar will postback provided one of the following conditions is met:
		/// 	<list type="bullet">
		/// 		<item>
		/// 			The <see cref="P:Telerik.Web.UI.RadToolBar.AutoPostBack">AutoPostBack</see> property is set to <c>true</c>.
		/// 		</item>
		/// 		<item>
		/// 			The user has subscribed to the <see cref="E:Telerik.Web.UI.RadToolBar.ButtonClick">ButtonClick</see> event.
		/// 		</item>
		/// 	</list>
		/// </remarks>
		// Token: 0x17002E89 RID: 11913
		// (get) Token: 0x0600932E RID: 37678 RVA: 0x00211444 File Offset: 0x0020F644
		// (set) Token: 0x0600932F RID: 37679 RVA: 0x00211465 File Offset: 0x0020F665
		[Description("Postback to the server when tabs are clicked.")]
		[Category("Behavior")]
		[DefaultValue(false)]
		public bool AutoPostBack
		{
			get
			{
				return (bool)(this.ViewState["AutoPostBack"] ?? false);
			}
			set
			{
				this.ViewState["AutoPostBack"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether child items should have rounded corners.
		/// </summary>
		/// <value>
		/// 	<strong>True</strong> if the child items should have rounded corners; otherwise
		/// <strong>false</strong>. The default value is <strong>false</strong>.
		/// </value>
		// Token: 0x17002E8A RID: 11914
		// (get) Token: 0x06009330 RID: 37680 RVA: 0x0021147D File Offset: 0x0020F67D
		// (set) Token: 0x06009331 RID: 37681 RVA: 0x0021149E File Offset: 0x0020F69E
		[DefaultValue(false)]
		[ClientControlProperty]
		[Description("Specifying if child items should have rounded corners.")]
		[Category("Appearance")]
		[ClientPropertyName("enableRoundedCorners")]
		public bool EnableRoundedCorners
		{
			get
			{
				return (bool)(this.ViewState["EnableRoundedCorners"] ?? false);
			}
			set
			{
				this.ViewState["EnableRoundedCorners"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether child items should have shadows.
		/// </summary>
		/// <value>
		/// 	<strong>True</strong> if the child items should have shadows; otherwise
		/// <strong>false</strong>. The default value is <strong>false</strong>.
		/// </value>
		// Token: 0x17002E8B RID: 11915
		// (get) Token: 0x06009332 RID: 37682 RVA: 0x002114B6 File Offset: 0x0020F6B6
		// (set) Token: 0x06009333 RID: 37683 RVA: 0x002114D7 File Offset: 0x0020F6D7
		[ClientPropertyName("enableShadows")]
		[DefaultValue(false)]
		[Category("Appearance")]
		[ClientControlProperty]
		[Description("Specifying if child items should have shadows.")]
		public bool EnableShadows
		{
			get
			{
				return (bool)(this.ViewState["EnableShadows"] ?? false);
			}
			set
			{
				this.ViewState["EnableShadows"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether item images should have sprite support.
		/// </summary>
		/// <value>
		/// 	<strong>True</strong> if the child items should have sprite support; otherwise
		///     <strong>False</strong>. The default value is <strong>False</strong>.
		/// </value>
		// Token: 0x17002E8C RID: 11916
		// (get) Token: 0x06009334 RID: 37684 RVA: 0x002114EF File Offset: 0x0020F6EF
		// (set) Token: 0x06009335 RID: 37685 RVA: 0x00211510 File Offset: 0x0020F710
		[DefaultValue(false)]
		[ClientControlProperty]
		[Category("Behavior")]
		[ClientPropertyName("enableImageSprites")]
		[Description("A value indicating if an image sprite containers should be used instead of the default images")]
		public bool EnableImageSprites
		{
			get
			{
				return (bool)(this.ViewState["EnableImageSprites"] ?? false);
			}
			set
			{
				this.ViewState["EnableImageSprites"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the Cascading Style Sheet (CSS) class rendered by the Web
		/// server control on the client.
		/// </summary>
		/// <returns>The CSS class rendered by the Web server control on the client. The
		/// default is <see cref="F:System.String.Empty" />.</returns>
		/// <value></value>
		// Token: 0x17002E8D RID: 11917
		// (get) Token: 0x06009336 RID: 37686 RVA: 0x00211528 File Offset: 0x0020F728
		// (set) Token: 0x06009337 RID: 37687 RVA: 0x00211530 File Offset: 0x0020F730
		[ClientPropertyName("_cssClass")]
		[ClientControlProperty]
		public override string CssClass
		{
			get
			{
				return base.CssClass;
			}
			set
			{
				base.CssClass = value;
			}
		}

		/// <summary>
		/// Gets or Sets SingleClick state
		/// </summary>
		// Token: 0x17002E8E RID: 11918
		// (get) Token: 0x06009338 RID: 37688 RVA: 0x0021153C File Offset: 0x0020F73C
		// (set) Token: 0x06009339 RID: 37689 RVA: 0x00211571 File Offset: 0x0020F771
		[DefaultValue(ToolBarSingleClick.None)]
		public virtual ToolBarSingleClick SingleClick
		{
			get
			{
				ToolBarSingleClick? toolBarSingleClick = (ToolBarSingleClick?)this.ViewState["SingleClick"];
				if (toolBarSingleClick == null)
				{
					return ToolBarSingleClick.None;
				}
				return toolBarSingleClick.GetValueOrDefault();
			}
			set
			{
				this.ViewState["SingleClick"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the javascript function called when the control is fully
		/// initialized on the client side.
		/// </summary>
		/// <value>
		/// A string specifying the name of the javascript function called when the control
		/// is fully initialized on the client side. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>OnClientLoad</strong> property to specify a JavaScript
		///     function that is executed after the control is initialized on the client side.
		///     <font color="black">A single parameter is passed to the handler, which is the
		///     client-side RadToolBar object.</font></para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the <strong>OnClientLoad</strong>
		///     property. 
		///     <para>
		/// 		<para class="sourcecode">&lt;script language="javascript"&gt;<br />
		///         function <strong>onClientToolBarLoad</strong>(toolBar, eventArgs)<br />
		///         {<br />
		/// 			alert(toolBar.get_id() + " is loaded.");<br />
		///         }<br />
		///         &lt;/script&gt;<br />
		/// 			<br />
		///         &lt;telerik:RadToolBar id="RadToolBar1" runat="server"
		///         <strong>OnClientButtonClicking="onButtonClicking"</strong>&gt;<br />
		///         &lt;Items&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Save"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Load"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarDropDown Text="Align"&gt;<br />
		/// 				&lt;Buttons&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Left"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Center"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Right"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 				&lt;/Buttons&gt;<br />
		/// 			&lt;/telerik:RadToolBarDropDown&gt;<br />
		/// 			&lt;telerik:RadToolBarSplitButton Text="Apply Color (Red)"&gt;<br />
		/// 				&lt;Buttons&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Red"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Yellow"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Blue"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 				&lt;/Buttons&gt;<br />
		/// 			&lt;/telerik:RadToolBarSplitButton&gt;<br />
		///         &lt;/Items&gt;<br />
		///         &lt;/telerik:RadToolBar&gt;</para>
		/// 	</para>
		/// </example>
		// Token: 0x17002E8F RID: 11919
		// (get) Token: 0x0600933A RID: 37690 RVA: 0x00211589 File Offset: 0x0020F789
		// (set) Token: 0x0600933B RID: 37691 RVA: 0x002115A9 File Offset: 0x0020F7A9
		[Description("The name of the javascript function called when the control is fully initialized on the client side.")]
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientControlEvent]
		[ClientPropertyName("load")]
		[Category("Client-side events")]
		public string OnClientLoad
		{
			get
			{
				return (string)(this.ViewState["OnClientLoad"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientLoad"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called just
		/// prior to clicking a toolbar button item (RadToolBarButton or RadToolBarSplitButton).
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>OnClientButtonClicking</strong> property to specify a
		///     JavaScript function that will be executed prior to button item clicking - either by
		///     left-clicking it with the mouse or hitting enter after tabbing to that button. You can
		///     cancel that event (prevent button clicking) by seting the cancel property of the event argument to <c>true</c>.
		/// 	<para>Two parameters are passed to the handler</para>
		/// 	<list type="bullet">
		/// 		<item>sender (the client-side RadToolBar object)</item>
		/// 		<item>
		///             eventArgs with three properties
		///             <ul>
		/// 				<li>item - the instance of the button item being clicked</li>
		/// 				<li>cancel - whether to cancel the event</li>
		/// 				<li>domEvent - the reference to the browser DOM event</li>
		/// 			</ul>
		/// 		</item>
		/// 	</list>
		/// 	</para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the
		///     <strong>OnClientButtonClicking</strong> property. 
		///     <para>
		/// 		<para class="sourcecode">&lt;script language="javascript"&gt;<br />
		///         function <strong>clientButtonClicking</strong>(sender, eventArgs)<br />
		///         {<br />
		/// 			var toolBar = sender;<br />
		/// 			var button = eventArgs.get_item();<br />
		/// 			<br />
		/// 			alert("You are clicking the '" + button.get_text() + "' button in the '" + toolBar.get_id() +
		///         "' toolBar.");<br />
		/// 			<br />
		/// 			if (button.get_text() == "Right")<br />
		/// 			{<br />
		/// 				alert("Right alignment is not available");<br />
		/// 				<strong>eventArgs.set_cancel(true);</strong><br />
		/// 			}<br />
		///         }<br />
		///         &lt;/script&gt;<br />
		/// 			<br />
		///         &lt;telerik:RadToolBar id="RadToolBar1" runat="server"
		///         <strong>OnClientButtonClicking="clientButtonClicking"</strong>&gt;<br />
		///         &lt;Items&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Left"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Center"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Right"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarDropDown Text="Align"&gt;<br />
		/// 				&lt;Buttons&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Left"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Center"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Right"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 				&lt;/Buttons&gt;<br />
		/// 			&lt;/telerik:RadToolBarDropDown&gt;<br />
		/// 			&lt;telerik:RadToolBarSplitButton Text="Right"&gt;<br />
		/// 				&lt;Buttons&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Left"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Center"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Right"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 				&lt;/Buttons&gt;<br />
		/// 			&lt;/telerik:RadToolBarSplitButton&gt;<br />
		///         &lt;/Items&gt;<br />
		///         &lt;/telerik:RadToolBar&gt;</para>
		/// 	</para>
		/// </example>
		// Token: 0x17002E90 RID: 11920
		// (get) Token: 0x0600933C RID: 37692 RVA: 0x002115BC File Offset: 0x0020F7BC
		// (set) Token: 0x0600933D RID: 37693 RVA: 0x002115DC File Offset: 0x0020F7DC
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[DefaultValue("")]
		[Description("The name of the javascript function called before a button item is clicked.")]
		[ClientControlEvent]
		[ClientPropertyName("buttonClicking")]
		[Category("Client-side events")]
		public string OnClientButtonClicking
		{
			get
			{
				return (string)(this.ViewState["OnClientButtonClicking"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientButtonClicking"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets a value indicating the client-side event handler that is called
		///     after clicking a button item (RadToolBarButton or RadToolBarSplitButton).
		/// </summary>
		/// <value>
		/// 	A string specifying the name of the JavaScript function that will handle the
		/// 	event. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>OnClientButtonClicked</strong> property to specify a JavaScript
		///     function that will be executed after a button is clicked - either by left-clicking it
		///     with the mouse or hitting enter after tabbing to that button item.</para>
		/// 	<para>Two parameters are passed to the handler</para>
		/// 	<list type="bullet">
		/// 		<item>sender (the client-side RadToolBar object)</item>
		/// 		<item>
		///             eventArgs with two properties
		///             <ul>
		/// 				<li>item - the instance of the clicked button</li>
		/// 				<li>domEvent - the reference to the browser DOM event</li>
		/// 			</ul>
		/// 		</item>
		/// 	</list>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the
		///     <strong>OnClientButtonClicked</strong> property. 
		///     <para>
		/// 		<para class="sourcecode">&lt;script language="javascript"&gt;<br />
		///         function <strong>clientButtonClicked</strong>(sender, eventArgs)<br />
		///         {<br />
		/// 			var toolBar = sender;<br />
		/// 			var button = eventArgs.get_item();<br />
		/// 			<br />
		/// 			alert(String.format("You clicked the '{0}' button in the '{1}' toolBar.",
		/// 				button.get_text(), toolBar.get_id()));<br />
		///         }<br />
		///         &lt;/script&gt;</para>
		///         &lt;telerik:RadToolBar id="RadToolBar1" runat="server"
		///         <strong>OnClientButtonClicked="clientButtonClicked"</strong>&gt;<br />
		///         &lt;Items&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Left"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Center"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Right"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarDropDown Text="Align"&gt;<br />
		/// 				&lt;Buttons&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Left"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Center"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Right"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 				&lt;/Buttons&gt;<br />
		/// 			&lt;/telerik:RadToolBarDropDown&gt;<br />
		/// 			&lt;telerik:RadToolBarSplitButton Text="Right"&gt;<br />
		/// 				&lt;Buttons&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Left"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Center"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Right"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 				&lt;/Buttons&gt;<br />
		/// 			&lt;/telerik:RadToolBarSplitButton&gt;<br />
		///         &lt;/Items&gt;<br />
		///         &lt;/telerik:RadToolBar&gt;</para>
		/// </example>
		// Token: 0x17002E91 RID: 11921
		// (get) Token: 0x0600933E RID: 37694 RVA: 0x002115EF File Offset: 0x0020F7EF
		// (set) Token: 0x0600933F RID: 37695 RVA: 0x0021160F File Offset: 0x0020F80F
		[DefaultValue("")]
		[Description("The name of the javascript function called after a button item has been clicked.")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientControlEvent]
		[ClientPropertyName("buttonClicked")]
		[Category("Client-side events")]
		public string OnClientButtonClicked
		{
			get
			{
				return (string)(this.ViewState["OnClientButtonClicked"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientButtonClicked"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called just
		/// prior to opening a toolbar dropdown item (RadToolBarDropDown or RadToolBarSplitButton).
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>OnClientDropDownOpening</strong> property to specify a
		///     JavaScript function that will be executed prior to dropdown item opening - either by
		///     left-clicking it with the mouse or hitting the down arrow after tabbing to that item. You can
		///     cancel that event (prevent dropdown opening) by seting the cancel property of the event argument to <c>true</c>.
		/// 	<para>Two parameters are passed to the handler</para>
		/// 	<list type="bullet">
		/// 		<item>sender (the client-side RadToolBar object)</item>
		/// 		<item>
		///             eventArgs with three properties
		///             <ul>
		/// 				<li>item - the instance of the dropdown item being opened</li>
		/// 				<li>cancel - whether to cancel the event</li>
		/// 				<li>domEvent - the reference to the browser DOM event (null if the event was initiated by
		/// 		calling a client-side method such as dropDownItem.showDropDown();)</li>
		/// 			</ul>
		/// 		</item>
		/// 	</list>
		/// 	</para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the
		///     <strong>OnClientDropDownOpening</strong> property. 
		///     <para>
		/// 		<para class="sourcecode">&lt;script language="javascript"&gt;<br />
		///         function <strong>clientDropDownOpening</strong>(sender, eventArgs)<br />
		///         {<br />
		/// 			var toolBar = sender;<br />
		/// 			var dropDownItem = eventArgs.get_item();<br />
		/// 			<br />
		/// 			alert("You are opening the '" + dropDownItem.get_text() + "' dropDown in the '" + toolBar.get_id() +
		///         "' toolBar.");<br />
		/// 			<br />
		/// 			if (dropDownItem.get_text() == "Align")<br />
		/// 			{<br />
		/// 				alert("Alignment is not available");<br />
		/// 				<strong>eventArgs.set_cancel(true);</strong><br />
		/// 			}<br />
		///         }<br />
		///         &lt;/script&gt;<br />
		/// 			<br />
		///         &lt;telerik:RadToolBar id="RadToolBar1" runat="server"
		///         <strong>OnClientDropDownOpening="clientDropDownOpening"</strong>&gt;<br />
		///         &lt;Items&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Left"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Center"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Right"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarDropDown Text="Align"&gt;<br />
		/// 				&lt;Buttons&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Left"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Center"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Right"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 				&lt;/Buttons&gt;<br />
		/// 			&lt;/telerik:RadToolBarDropDown&gt;<br />
		/// 			&lt;telerik:RadToolBarSplitButton Text="Right"&gt;<br />
		/// 				&lt;Buttons&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Left"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Center"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Right"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 				&lt;/Buttons&gt;<br />
		/// 			&lt;/telerik:RadToolBarSplitButton&gt;<br />
		///         &lt;/Items&gt;<br />
		///         &lt;/telerik:RadToolBar&gt;</para>
		/// 	</para>
		/// </example>
		// Token: 0x17002E92 RID: 11922
		// (get) Token: 0x06009340 RID: 37696 RVA: 0x00211622 File Offset: 0x0020F822
		// (set) Token: 0x06009341 RID: 37697 RVA: 0x00211642 File Offset: 0x0020F842
		[ClientControlEvent]
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientPropertyName("dropDownOpening")]
		[Category("Client-side events")]
		[Description("The name of the javascript function called before a dropdown item is opened.")]
		public string OnClientDropDownOpening
		{
			get
			{
				return (string)(this.ViewState["OnClientDropDownOpening"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientDropDownOpening"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called after a
		/// toolbar dropdown item (RadToolBarDropDown or RadToolBarSplitButton) is opened.
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>OnClientDropDownOpened</strong> property to specify a
		///     JavaScript function that will be executed  after a toolbar dropdown item
		/// 	is opened - either by left-clicking it with the mouse or hitting the down arrow
		/// 	after tabbing to that item.
		/// 	<para>Two parameters are passed to the handler</para>
		/// 	<list type="bullet">
		/// 		<item>sender (the client-side RadToolBar object)</item>
		/// 		<item>
		///             eventArgs with two properties
		///             <ul>
		/// 				<li>item - the instance of the dropdown item which is opened</li>
		/// 				<li>domEvent - the reference to the browser DOM event (null if the event was initiated by
		/// 		calling a client-side method such as dropDownItem.showDropDown())</li>
		/// 			</ul>
		/// 		</item>
		/// 	</list>
		/// 	</para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the
		///     <strong>OnClientDropDownOpened</strong> property. 
		///     <para>
		/// 		<para class="sourcecode">&lt;script language="javascript"&gt;<br />
		///         function <strong>clientDropDownOpened</strong>(sender, eventArgs)<br />
		///         {<br />
		/// 			var toolBar = sender;<br />
		/// 			var dropDownItem = eventArgs.get_item();<br />
		/// 			<br />
		/// 			alert("You just opened the '" + dropDownItem.get_text() + "' dropDown in the '" + toolBar.get_id() +
		///         "' toolBar.");<br />
		/// 			<br />
		///         }<br />
		///         &lt;/script&gt;<br />
		/// 			<br />
		///         &lt;telerik:RadToolBar id="RadToolBar1" runat="server"
		///         <strong>OnClientDropDownOpened="clientDropDownOpened"</strong>&gt;<br />
		///         &lt;Items&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Left"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Center"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Right"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarDropDown Text="Align"&gt;<br />
		/// 				&lt;Buttons&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Left"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Center"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Right"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 				&lt;/Buttons&gt;<br />
		/// 			&lt;/telerik:RadToolBarDropDown&gt;<br />
		/// 			&lt;telerik:RadToolBarSplitButton Text="Right"&gt;<br />
		/// 				&lt;Buttons&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Left"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Center"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Right"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 				&lt;/Buttons&gt;<br />
		/// 			&lt;/telerik:RadToolBarSplitButton&gt;<br />
		///         &lt;/Items&gt;<br />
		///         &lt;/telerik:RadToolBar&gt;</para>
		/// 	</para>
		/// </example>
		// Token: 0x17002E93 RID: 11923
		// (get) Token: 0x06009342 RID: 37698 RVA: 0x00211655 File Offset: 0x0020F855
		// (set) Token: 0x06009343 RID: 37699 RVA: 0x00211675 File Offset: 0x0020F875
		[ClientPropertyName("dropDownOpened")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientControlEvent]
		[DefaultValue("")]
		[Category("Client-side events")]
		[Description("The name of the javascript function called after a dropdown item is opened.")]
		public string OnClientDropDownOpened
		{
			get
			{
				return (string)(this.ViewState["OnClientDropDownOpened"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientDropDownOpened"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called just
		/// prior to closing a toolbar dropdown item (RadToolBarDropDown or RadToolBarSplitButton).
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>OnClientDropDownClosing</strong> property to specify a
		///     JavaScript function that will be executed prior to dropdown item closing - either by
		///     left-clicking an open dropdown with the mouse, hitting the ESC key when the dropdown or
		/// 	a button in it is focused, or clicking a non-checkable button in the dropdown. You can
		///     cancel that event (prevent dropdown closing) by seting the cancel property of the event argument to <c>true</c>.
		/// 	<para>Two parameters are passed to the handler</para>
		/// 	<list type="bullet">
		/// 		<item>sender (the client-side RadToolBar object)</item>
		/// 		<item>
		///             eventArgs with three properties
		///             <ul>
		/// 				<li>item - the instance of the dropdown item being closed</li>
		/// 				<li>cancel - whether to cancel the event</li>
		/// 				<li>domEvent - the reference to the browser DOM event (null if the event was initiated by
		/// 		calling a client-side method such as dropDownItem.hideDropDown())</li>
		/// 			</ul>
		/// 		</item>
		/// 	</list>
		/// 	</para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the
		///     <strong>OnClientDropDownClosing</strong> property. 
		///     <para>
		/// 		<para class="sourcecode">&lt;script language="javascript"&gt;<br />
		///         function <strong>clientDropDownClosing</strong>(sender, eventArgs)<br />
		///         {<br />
		/// 			var toolBar = sender;<br />
		/// 			var dropDownItem = eventArgs.get_item();<br />
		/// 			<br />
		/// 			alert("You are about to close the '" + dropDownItem.get_text() + "' dropDown in the '" + toolBar.get_id() +
		///         "' toolBar.");<br />
		/// 			<br />
		/// 			if (dropDownItem.get_text() == "Align")<br />
		/// 			{<br />
		/// 				alert("You cannot close the Align dropdown!");<br />
		/// 				<strong>eventArgs.set_cancel(true);</strong><br />
		/// 			}<br />
		///         }<br />
		///         &lt;/script&gt;<br />
		/// 			<br />
		///         &lt;telerik:RadToolBar id="RadToolBar1" runat="server"
		///         <strong>OnClientDropDownClosing="clientDropDownClosing"</strong>&gt;<br />
		///         &lt;Items&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Left"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Center"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Right"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarDropDown Text="Align"&gt;<br />
		/// 				&lt;Buttons&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Left"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Center"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Right"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 				&lt;/Buttons&gt;<br />
		/// 			&lt;/telerik:RadToolBarDropDown&gt;<br />
		/// 			&lt;telerik:RadToolBarSplitButton Text="Right"&gt;<br />
		/// 				&lt;Buttons&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Left"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Center"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Right"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 				&lt;/Buttons&gt;<br />
		/// 			&lt;/telerik:RadToolBarSplitButton&gt;<br />
		///         &lt;/Items&gt;<br />
		///         &lt;/telerik:RadToolBar&gt;</para>
		/// 	</para>
		/// </example>
		// Token: 0x17002E94 RID: 11924
		// (get) Token: 0x06009344 RID: 37700 RVA: 0x00211688 File Offset: 0x0020F888
		// (set) Token: 0x06009345 RID: 37701 RVA: 0x002116A8 File Offset: 0x0020F8A8
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientControlEvent]
		[ClientPropertyName("dropDownClosing")]
		[Category("Client-side events")]
		[Description("The name of the javascript function called before a dropdown item is closed.")]
		public string OnClientDropDownClosing
		{
			get
			{
				return (string)(this.ViewState["OnClientDropDownClosing"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientDropDownClosing"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called after a
		/// toolbar dropdown item (RadToolBarDropDown or RadToolBarSplitButton) is closed.
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>OnClientDropDownClosed</strong> property to specify a
		///     JavaScript function that will be executed  after a toolbar dropdown item
		/// 	is closed - either by left-clicking an open dropdown with the mouse, hitting
		/// 	the ESC key when the dropdown or a button in it is focused, or clicking a
		/// 	non-checkable button in the dropdown.
		/// <para>Two parameters are passed to the handler</para>
		/// 	<list type="bullet">
		/// 		<item>sender (the client-side RadToolBar object)</item>
		/// 		<item>
		///             eventArgs with two properties
		///             <ul>
		/// 				<li>item - the instance of the dropdown item which is closed</li>
		/// 				<li>domEvent - the reference to the browser DOM event (null if the event was initiated by
		/// 		calling a client-side method such as dropDownItem.hideDropDown())</li>
		/// 			</ul>
		/// 		</item>
		/// 	</list>
		/// 	</para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the
		///     <strong>OnClientDropDownClosed</strong> property. 
		///     <para>
		/// 		<para class="sourcecode">&lt;script language="javascript"&gt;<br />
		///         function <strong>clientDropDownClosed</strong>(sender, eventArgs)<br />
		///         {<br />
		/// 			var toolBar = sender;<br />
		/// 			var dropDownItem = eventArgs.get_item();<br />
		/// 			<br />
		/// 			alert("You just closed the '" + dropDownItem.get_text() + "' dropDown in the '" + toolBar.get_id() +
		///         "' toolBar.");<br />
		/// 			<br />
		///         }<br />
		///         &lt;/script&gt;<br />
		/// 			<br />
		///         &lt;telerik:RadToolBar id="RadToolBar1" runat="server"
		///         <strong>OnClientDropDownClosed="clientDropDownClosed"</strong>&gt;<br />
		///         &lt;Items&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Left"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Center"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Right"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarDropDown Text="Align"&gt;<br />
		/// 				&lt;Buttons&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Left"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Center"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Right"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 				&lt;/Buttons&gt;<br />
		/// 			&lt;/telerik:RadToolBarDropDown&gt;<br />
		/// 			&lt;telerik:RadToolBarSplitButton Text="Right"&gt;<br />
		/// 				&lt;Buttons&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Left"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Center"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Right"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 				&lt;/Buttons&gt;<br />
		/// 			&lt;/telerik:RadToolBarSplitButton&gt;<br />
		///         &lt;/Items&gt;<br />
		///         &lt;/telerik:RadToolBar&gt;</para>
		/// 	</para>
		/// </example>
		// Token: 0x17002E95 RID: 11925
		// (get) Token: 0x06009346 RID: 37702 RVA: 0x002116BB File Offset: 0x0020F8BB
		// (set) Token: 0x06009347 RID: 37703 RVA: 0x002116DB File Offset: 0x0020F8DB
		[ClientControlEvent]
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientPropertyName("dropDownClosed")]
		[Category("Client-side events")]
		[Description("The name of the javascript function called after a dropdown item is closed.")]
		public string OnClientDropDownClosed
		{
			get
			{
				return (string)(this.ViewState["OnClientDropDownClosed"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientDropDownClosed"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called
		/// before the browser context menu shows (after right-clicking an item).
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>OnClientContextMenu</strong> property to specify a JavaScript
		///     function that will be executed before the context menu shows after right clicking an
		///     item.</para>
		/// 	<para>Two parameters are passed to the handler</para>
		/// 	<list type="bullet">
		/// 		<item>sender (the client-side RadToolBar object)</item>
		/// 		<item>
		///             eventArgs with two properties 
		///             <ul>
		/// 				<li>item - the instance of the selected toolbar item</li>
		/// 				<li>domEvent - the reference to the browser DOM event</li>
		/// 			</ul>
		/// 		</item>
		/// 	</list>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the
		///     <strong>OnClientContextMenu</strong> property.
		///     <para>
		/// 		<para class="sourcecode">&lt;script language="javascript"&gt;<br />
		///         function <strong>onContextMenuHandler</strong>(sender, eventArgs)<br />
		///         {<br />
		/// 			var toolBar = sender;<br />
		/// 			var item = eventArgs.get_item();<br />
		/// 			<br />
		/// 			alert(String.format("You have right-clicked the {0} item in the {1} toolBar.", item.get_text(), toolBar.get_id());<br />
		///         }<br />
		///         &lt;/script&gt;</para>
		/// 		<para class="sourcecode">&lt;telerik:RadToolBar id="RadToolBar1" runat="server"
		///         <strong>OnClientContextMenu="onContextMenuHandler"</strong>&gt;<br />
		///         &lt;Items&gt;<br />
		///         &lt;telerik:RadToolBarButton Text="Bold"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		///         &lt;telerik:RadToolBarButton Text="Italic"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		///         &lt;telerik:RadToolBarButton Text="Underline"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		///         &lt;/Items&gt;<br />
		///         &lt;/telerik:RadToolBar&gt;</para>
		/// 	</para>
		/// </example>
		// Token: 0x17002E96 RID: 11926
		// (get) Token: 0x06009348 RID: 37704 RVA: 0x002116EE File Offset: 0x0020F8EE
		// (set) Token: 0x06009349 RID: 37705 RVA: 0x0021170E File Offset: 0x0020F90E
		[Description("The name of the javascript function called before context menu shows.")]
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientControlEvent]
		[ClientPropertyName("contextMenu")]
		[Category("Client-side events")]
		public string OnClientContextMenu
		{
			get
			{
				return (string)(this.ViewState["OnClientContextMenu"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientContextMenu"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called when
		/// the mouse hovers an item in the <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> control.
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>OnClientMouseOver</strong> property to specify a JavaScript
		///     function that is called when the user hovers an item with the mouse.</para>
		/// 	<para>Two parameters are passed to the handler:</para>
		/// 	<list type="bullet">
		/// 		<item>sender (the client-side RadToolBar object);</item>
		/// 		<item>
		///             eventArgs with two properties 
		///             <ul>
		/// 				<li>item - the instance of the toolbar item that is being hovered</li>
		/// 				<li>domEvent - the reference to the browser DOM event</li>
		/// 			</ul>
		/// 		</item>
		/// 	</list>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the
		///     <strong>OnClientMouseOver</strong> property. 
		///     <para class="sourcecode">
		/// 		&lt;script language="javascript"&gt;<br />
		///         function <strong>onClientMouseOver</strong>(sender, eventArgs)<br />
		///         {<br />
		/// 			var toolBar = sender;<br />
		/// 			var item = eventArgs.get_item();<br />
		/// 			var domEvent = eventArgs.get_domEvent();<br />
		/// 			<br />
		/// 			alert(String.format("You have just moved over the {0} item in the {1} toolBar", item.get_text(), toolBar.get_id());<br />
		/// 			alert(String.format("Mouse coordinates: \n\nx = {0};\ny = {1}", domEvent.clientX, domEvent.clientY));<br />
		///         }<br />
		///         &lt;/script&gt;<br />
		/// 			<br />
		/// 		&lt;telerik:RadToolBar id="RadToolBar1" runat="server"
		///         <strong>OnClientMouseOver="onClientMouseOver"</strong>&gt;<br />
		///         &lt;Items&gt;<br />
		///         &lt;telerik:RadToolBarButton Text="Bold"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		///         &lt;telerik:RadToolBarButton Text="Italic"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		///         &lt;telerik:RadToolBarButton Text="Underline"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		///         &lt;/Items&gt;<br />
		///         &lt;/telerik:RadToolBar&gt;</para>
		/// </example>
		// Token: 0x17002E97 RID: 11927
		// (get) Token: 0x0600934A RID: 37706 RVA: 0x00211721 File Offset: 0x0020F921
		// (set) Token: 0x0600934B RID: 37707 RVA: 0x00211741 File Offset: 0x0020F941
		[ClientControlEvent]
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[Description("The name of the javascript function called after the mouse has hovered a toolbar item.")]
		[ClientPropertyName("mouseOver")]
		[Category("Client-side events")]
		public string OnClientMouseOver
		{
			get
			{
				return (string)(this.ViewState["OnClientMouseOver"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientMouseOver"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called when
		/// the mouse leaves an item in the <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> control.
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>OnClientMouseOut</strong> property to specify a JavaScript
		///     function that is executed <font color="black">whenever the user moves the mouse
		///     away from a particular item in the RadToolBar control.</font></para>
		/// 	<para><font color="black">Two parameters are passed to the handler:</font></para>
		/// 	<list type="bullet">
		/// 		<item>sender (the client-side RadToolBar object);</item>
		/// 		<item>
		///             eventArgs with two properties:
		/// 			<ul>
		/// 				<li>item - the instance of the item which the mouse is moving
		///                 away from;</li>
		/// 				<li>domEvent - the reference to the browser DOM event</li>
		/// 			</ul>
		/// 		</item>
		/// 	</list>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the <strong>OnClientMouseOut</strong>
		///     property.
		///     <para>
		/// 		<para class="sourcecode">&lt;script language="javascript"&gt;<br />
		///         function <strong>onClientMouseOut</strong>(sender, eventArgs)<br />
		///         {<br />
		/// 			var toolBar = sender;<br />
		/// 			var item = eventArgs.get_item();<br />
		/// 			var domEvent = eventArgs.get_domEvent();
		/// 			alert(String.format("You have just moved out of '{0}' item in the {1} toolBar.",
		/// 				item.get_text(), toolBar.get_id()));<br />
		/// 			alert(String.format("Mouse coordinates: \n\nx = {0}\ny = {1}",
		/// 				domEvent.clientX, domEvent.clientY));<br />
		///         }<br />
		///         &lt;/script&gt;<br />
		/// 		&lt;telerik:RadToolBar id="RadToolBar1" runat="server"
		///         <strong>OnClientMouseOut="onClientMouseOut"</strong>&gt;<br />
		///         &lt;Items&gt;<br />
		///         &lt;telerik:RadToolBarButton Text="Bold"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		///         &lt;telerik:RadToolBarButton Text="Italic"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		///         &lt;telerik:RadToolBarButton Text="Underline"&gt;&lt;/telerik:RadToolBarButton&gt;<br />
		///         &lt;/Items&gt;<br />
		///         &lt;/telerik:RadToolBar&gt;
		/// 	</para>
		/// 	</para>
		/// </example>
		// Token: 0x17002E98 RID: 11928
		// (get) Token: 0x0600934C RID: 37708 RVA: 0x00211754 File Offset: 0x0020F954
		// (set) Token: 0x0600934D RID: 37709 RVA: 0x00211774 File Offset: 0x0020F974
		[Description("The name of the javascript function called after the mouse has left an item.")]
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientControlEvent]
		[ClientPropertyName("mouseOut")]
		[Category("Client-side events")]
		public string OnClientMouseOut
		{
			get
			{
				return (string)(this.ViewState["OnClientMouseOut"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientMouseOut"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called just
		/// prior to changing the state of a checkable <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see>.
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>OnClientCheckedStateChanging</strong> property to specify a
		///     JavaScript function that will be executed prior to button checked state changing - either by
		///     left-clicking a checkable button or pressing the ENTER key after tabbing to that button. You can
		///     cancel that event (prevent button checked state changing) by seting the cancel property of the
		/// 	event argument to <c>true</c>.
		/// 	<para>Two parameters are passed to the handler</para>
		/// 	<list type="bullet">
		/// 		<item>sender (the client-side RadToolBar object)</item>
		/// 		<item>
		///             eventArgs with three properties
		///             <ul>
		/// 				<li>item - the instance of the button which checked state is being changed</li>
		/// 				<li>cancel - whether to cancel the event</li>
		/// 				<li>domEvent - the reference to the browser DOM event (null if the event was initiated by
		/// 		calling a client-side method such as button.toggle())</li>
		/// 			</ul>
		/// 		</item>
		/// 	</list>
		/// 	</para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the
		///     <strong>OnClientCheckedStateChanging</strong> property. 
		///     <para>
		/// 		<para class="sourcecode">&lt;script language="javascript"&gt;<br />
		///         function <strong>clientCheckedStateChanging</strong>(sender, eventArgs)<br />
		///         {<br />
		/// 			var toolBar = sender;<br />
		/// 			var button = eventArgs.get_item();<br />
		/// 			<br />
		/// 			alert(String.format("You are about to change the checked state of the '{0}' button in the '{1}' toolBar.",
		/// 				button.get_text(), toolBar.get_id()));<br />
		/// 			<br />
		/// 			if (item.get_text() == "Left" &amp;&amp; item.get_group() == "Align")<br />
		/// 			{<br />
		/// 				alert("You cannot change the checked state of the 'Align Left' button!");<br />
		/// 				<strong>eventArgs.set_cancel(true);</strong><br />
		/// 			}<br />
		///         }<br />
		///         &lt;/script&gt;<br />
		/// 			<br />
		///         &lt;telerik:RadToolBar id="RadToolBar1" runat="server"
		///         <strong>OnClientCheckedStateChanging="clientCheckedStateChanging"</strong>&gt;<br />
		///         &lt;Items&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Left" CheckOnClick="true" Group="Align" &gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Center" CheckOnClick="true" Group="Align" &gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Right" CheckOnClick="true" Group="Align" &gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarDropDown Text="Align"&gt;<br />
		/// 				&lt;Buttons&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Left" CheckOnClick="true" Group="Align" &gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Center" CheckOnClick="true" Group="Align" &gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Right" CheckOnClick="true" Group="Align" &gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 				&lt;/Buttons&gt;<br />
		/// 			&lt;/telerik:RadToolBarDropDown&gt;<br />
		/// 			&lt;telerik:RadToolBarSplitButton Text="Reset"&gt;<br />
		/// 				&lt;Buttons&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Left" CheckOnClick="true" Group="Align" &gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Center" CheckOnClick="true" Group="Align" &gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Right" CheckOnClick="true" Group="Align" &gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 				&lt;/Buttons&gt;<br />
		/// 			&lt;/telerik:RadToolBarSplitButton&gt;<br />
		///         &lt;/Items&gt;<br />
		///         &lt;/telerik:RadToolBar&gt;</para>
		/// 	</para>
		/// </example>
		// Token: 0x17002E99 RID: 11929
		// (get) Token: 0x0600934E RID: 37710 RVA: 0x00211787 File Offset: 0x0020F987
		// (set) Token: 0x0600934F RID: 37711 RVA: 0x002117A7 File Offset: 0x0020F9A7
		[DefaultValue("")]
		[Description("The name of the javascript function called before button is checked.")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientControlEvent]
		[ClientPropertyName("checkedStateChanging")]
		[Category("Client-side events")]
		public string OnClientCheckedStateChanging
		{
			get
			{
				return (string)(this.ViewState["OnClientCheckedStateChanging"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientCheckedStateChanging"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called after a
		/// <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> is checked.
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>OnClientCheckedStateChanged</strong> property to specify a
		///     JavaScript function that will be executed  after a toolbar dropdown button
		/// 	is checked - either by left-clicking a checkable button or pressing the ENTER
		/// 	key after tabbing to that button.
		/// 	<para>Two parameters are passed to the handler</para>
		/// 	<list type="bullet">
		/// 		<item>sender (the client-side RadToolBar object)</item>
		/// 		<item>
		///             eventArgs with two properties
		///             <ul>
		/// 				<li>item - the instance of the button which is checked</li>
		/// 				<li>domEvent - the reference to the browser DOM event (null if the event was initiated by
		/// 		calling a client-side method such as button.toggle())</li>
		/// 			</ul>
		/// 		</item>
		/// 	</list>
		/// 	</para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the
		///     <strong>OnClientCheckedStateChanged</strong> property. 
		///     <para>
		/// 		<para class="sourcecode">&lt;script language="javascript"&gt;<br />
		///         function <strong>clientCheckedStateChanged</strong>(sender, eventArgs)<br />
		///         {<br />
		/// 			var toolBar = sender;<br />
		/// 			var button = eventArgs.get_item();<br />
		/// 			<br />
		/// 			alert(String.format("You just changed the checked state of the '{0}' button in the '{1}' toolBar.",
		/// 				button.get_text(), toolBar.get_id()));<br />
		/// 			<br />
		///         }<br />
		///         &lt;/script&gt;<br />
		/// 			<br />
		///         &lt;telerik:RadToolBar id="RadToolBar1" runat="server"
		///         <strong>OnClientCheckedStateChanged="clientCheckedStateChanged"</strong>&gt;<br />
		///         &lt;Items&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Left" CheckOnClick="true" Group="Align" &gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Center" CheckOnClick="true" Group="Align" &gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarButton Text="Right" CheckOnClick="true" Group="Align" &gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 			&lt;telerik:RadToolBarDropDown Text="Align"&gt;<br />
		/// 				&lt;Buttons&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Left" CheckOnClick="true" Group="Align" &gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Center" CheckOnClick="true" Group="Align" &gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Right" CheckOnClick="true" Group="Align" &gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 				&lt;/Buttons&gt;<br />
		/// 			&lt;/telerik:RadToolBarDropDown&gt;<br />
		/// 			&lt;telerik:RadToolBarSplitButton Text="Reset"&gt;<br />
		/// 				&lt;Buttons&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Left" CheckOnClick="true" Group="Align" &gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Center" CheckOnClick="true" Group="Align" &gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 					&lt;telerik:RadToolBarButton Text="Right" CheckOnClick="true" Group="Align" &gt;&lt;/telerik:RadToolBarButton&gt;<br />
		/// 				&lt;/Buttons&gt;<br />
		/// 			&lt;/telerik:RadToolBarSplitButton&gt;<br />
		///         &lt;/Items&gt;<br />
		///         &lt;/telerik:RadToolBar&gt;</para>
		/// 	</para>
		/// </example>
		// Token: 0x17002E9A RID: 11930
		// (get) Token: 0x06009350 RID: 37712 RVA: 0x002117BA File Offset: 0x0020F9BA
		// (set) Token: 0x06009351 RID: 37713 RVA: 0x002117DA File Offset: 0x0020F9DA
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[DefaultValue("")]
		[Category("Client-side events")]
		[ClientControlEvent]
		[ClientPropertyName("checkedStateChanged")]
		[Description("The name of the javascript function called after a button checked state is changed.")]
		public string OnClientCheckedStateChanged
		{
			get
			{
				return (string)(this.ViewState["OnClientCheckedStateChanged"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientCheckedStateChanged"] = value;
			}
		}

		/// <summary>Occurs when a toolbar item is created.</summary>
		/// <remarks>
		/// 	The ItemCreated event is raised when an item in the <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see>
		/// 	control is created, both during round-trips and at the time data is bound to the control.
		/// 	The ItemCreated event is not raised for items which are defined inline in the page or user control.
		/// 	<para>The ItemCreated event is commonly used to initialize item properties.</para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the <strong>ItemCreated</strong> event
		///     to set the <strong>ToolTip</strong> property of each item. 
		///     <code lang="CS">
		/// 		 protected void RadToolBar1_ItemCreated(object sender, Telerik.Web.UI.RadToolBarEventArgs e)
		/// 		 {
		/// 		     e.Item.ToolTip = e.Item.Text;
		/// 		 }
		///     </code>
		/// 	<code lang="VB">
		/// 		 Sub RadToolBar1_ItemCreated(ByVal sender As Object, ByVal e As Telerik.Web.UI.RadToolBarEventArgs) Handles RadToolBar1.ItemCreated
		/// 		     e.Item.ToolTip = e.Item.Text
		/// 		 End Sub
		///     </code>
		/// </example>		
		// Token: 0x14000165 RID: 357
		// (add) Token: 0x06009352 RID: 37714 RVA: 0x002117ED File Offset: 0x0020F9ED
		// (remove) Token: 0x06009353 RID: 37715 RVA: 0x00211800 File Offset: 0x0020FA00
		public event RadToolBarEventHandler ItemCreated
		{
			add
			{
				base.Events.AddHandler(RadToolBar.ItemCreatedEvent, value);
			}
			remove
			{
				base.Events.RemoveHandler(RadToolBar.ItemCreatedEvent, value);
			}
		}

		/// <summary>Occurs before template is being applied to the item.</summary>
		/// <remarks>
		/// 	The TemplateNeeded event is raised before a template is been applied on the item, 
		/// 	both during round-trips (postbacks) and at the time data is bound to the control. The TemplateNeeded event is not raised for items
		/// 	which are defined inline in the page or user control.
		/// 	<para>The TemplateNeeded event is commonly used for dynamic templating.</para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the <strong>TemplateNeeded</strong> event
		///     to apply templates with respect to the <strong>Value</strong> property the nodes. 
		///     <code lang="CS">
		/// 		 protected void RadToolBar1_TemplateNeeded(object sender, Telerik.Web.UI.RadToolBarEventArgs e)
		/// 		 {
		/// 		    string value = e.Item.Value;
		///             if (value != null)
		///             {
		///                // if the value is an even number
		///                if ((Int32.Parse(value) % 2) == 0)
		///                {
		///                   var textBoxTemplate = new TextBoxTemplate();
		///                   textBoxTemplate.InstantiateIn(e.Item);        
		///                }
		///             }
		/// 		 }
		///     </code>
		/// 	<code lang="VB">
		/// 		 Sub RadToolBar1_Template(ByVal sender As Object, ByVal e As Telerik.Web.UI.RadToolBarEventArgs) Handles RadToolBar1.TemplateNeeded
		///              Dim value As String = e.Item.Value
		///              If value IsNot Nothing Then
		///                  ' if the value is an even number
		///                  If ((Int32.Parse(value) Mod 2) = 0) Then
		///                      Dim textBoxTemplate As TextBoxTemplate = New TextBoxTemplate()
		///                      textBoxTemplate.InstantiateIn(e.Item)
		///                  End If
		///              End If
		/// 		 End Sub
		///     </code>
		/// </example>
		// Token: 0x14000166 RID: 358
		// (add) Token: 0x06009354 RID: 37716 RVA: 0x00211813 File Offset: 0x0020FA13
		// (remove) Token: 0x06009355 RID: 37717 RVA: 0x00211826 File Offset: 0x0020FA26
		public event RadToolBarEventHandler TemplateNeeded
		{
			add
			{
				base.Events.AddHandler(RadToolBar.TemplateNeededEvent, value);
			}
			remove
			{
				base.Events.RemoveHandler(RadToolBar.TemplateNeededEvent, value);
			}
		}

		// Token: 0x06009356 RID: 37718 RVA: 0x00211839 File Offset: 0x0020FA39
		protected virtual void OnTemplateNeeded(RadToolBarEventArgs e)
		{
			this.RaiseEvent(RadToolBar.TemplateNeededEvent, e);
		}

		/// <summary>Occurs when a button is data bound.</summary>
		/// <remarks>
		/// 	<para>
		///         The <strong>ButtonDataBound</strong> event is raised for each button upon
		///         databinding. You can retrieve the button being bound using the event arguments.
		///         The <strong>DataItem</strong> associated with the button can be retrieved using
		///         the <see cref="P:Telerik.Web.UI.RadToolBarButton.DataItem">DataItem</see> property.
		///     </para>
		/// 	<para>The <strong>ButtonDataBound</strong> event is often used in scenarios when you
		///     want to perform additional mapping of fields from the DataItem to their respective
		///     properties in the RadToolBarButton class.</para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to map fields from the data item to
		///     <see cref="T:Telerik.Web.UI.RadToolBarButton">button</see> properties using the <strong>ButtonDataBound</strong>
		/// 	event.
		/// 	<code lang="CS">
		/// 		protected void RadToolBar1_ButtonDataBound(object sender, Telerik.Web.UI.RadToolBarButtonEventArgs e)
		/// 		{
		/// 			e.Button.ImageUrl = "~/ToolBarImages/tool" + (string)DataBinder.Eval(e.Button.DataItem, "Text") + ".gif";
		/// 			e.Button.NavigateUrl = (string)DataBinder.Eval(e.Button.DataItem, "URL");
		/// 		}
		///     </code>
		/// 	<code lang="VB">
		/// 		Sub RadToolBar1_ButtonDataBound(ByVal sender As Object, ByVal e As Telerik.Web.UI.RadToolBarButtonEventArgs) Handles RadToolBar1.ButtonDataBound
		/// 			e.Button.ImageUrl = "~/ToolBarImages/tool" &amp; CStr(DataBinder.Eval(e.Button.DataItem, "Text")) &amp; ".gif"
		/// 			e.Button.NavigateUrl = CStr(DataBinder.Eval(e.Button.DataItem, "URL"))
		/// 		End Sub
		///     </code>
		/// </example>
		// Token: 0x14000167 RID: 359
		// (add) Token: 0x06009357 RID: 37719 RVA: 0x00211847 File Offset: 0x0020FA47
		// (remove) Token: 0x06009358 RID: 37720 RVA: 0x0021185A File Offset: 0x0020FA5A
		public event RadToolBarButtonEventHandler ButtonDataBound
		{
			add
			{
				base.Events.AddHandler(RadToolBar.ButtonDataBoundEvent, value);
			}
			remove
			{
				base.Events.RemoveHandler(RadToolBar.ButtonDataBoundEvent, value);
			}
		}

		/// <summary>
		///     Occurs on the server when a button or in the <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see>
		///     control is clicked.
		/// </summary>
		/// <example>
		/// 	The following example demonstrates how to use the <b>ButtonClick</b> event to
		/// 	determine the clicked button.
		/// 	<code lang="CS">
		/// 		protected void RadToolBar1_ButtonClick(object sender, Telerik.Web.UI.RadToolBarButtonEventArgs e)
		/// 		{
		/// 			Label1.Text = "Clicked button is " + e.Item.Text;
		/// 		}
		/// 	</code>
		/// 	<code lang="VB">
		/// 		Sub RadToolBar1_ButtonClick(ByVal sender As Object, ByVal e As Telerik.Web.UI.RadToolBarButtonEventArgs) Handles RadToolBar1.ButtonClick
		/// 			Label1.Text = "Clicked button is " &amp; e.Item.Text;
		/// 		End Sub
		/// 	</code>
		/// </example>
		// Token: 0x14000168 RID: 360
		// (add) Token: 0x06009359 RID: 37721 RVA: 0x0021186D File Offset: 0x0020FA6D
		// (remove) Token: 0x0600935A RID: 37722 RVA: 0x00211880 File Offset: 0x0020FA80
		public event RadToolBarEventHandler ButtonClick
		{
			add
			{
				base.Events.AddHandler(RadToolBar.ButtonClickEvent, value);
			}
			remove
			{
				base.Events.RemoveHandler(RadToolBar.ButtonClickEvent, value);
			}
		}

		/// <summary>
		/// Populates the <strong>RadToolBar</strong> control from external XML file.
		/// </summary>
		/// <remarks>
		/// The newly added items will be appended after any existing ones.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to populate <strong>RadToolBar</strong> control
		///     from XML file. 
		///     <code lang="CS">
		/// private void Page_Load(object sender, EventArgs e)
		/// {
		///     if (!Page.IsPostBack)
		///     {
		///         RadToolBar1.LoadContentFile("~/ToolBarData.xml");
		///     }
		/// }
		///     </code>
		/// 	<code lang="VB">
		/// Private Sub Page_Load(sender As Object, e As EventArgs) Handles MyBase.Load
		///     If Not Page.IsPostBack Then
		///         RadToolBar1.LoadContentFile("~/ToolBarData.xml")
		///     End If
		/// End Sub
		///     </code>
		/// </example>
		/// <param name="xmlFileName">The name of the XML file.</param>
		// Token: 0x0600935B RID: 37723 RVA: 0x00211894 File Offset: 0x0020FA94
		public void LoadContentFile(string xmlFileName)
		{
			string text = File.ReadAllText(this.Context.Server.MapPath(xmlFileName));
			base.LoadXml(text);
		}

		/// <summary>
		/// 	Gets a linear list of all toolbar items in the <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> control.
		/// </summary>
		/// <returns>
		/// 	An <see cref="T:System.Collections.Generic.IList`1">IList</see> object containing 
		/// 	all items in the current RadToolBar control.
		/// </returns>		
		// Token: 0x0600935C RID: 37724 RVA: 0x002118BF File Offset: 0x0020FABF
		public IList<RadToolBarItem> GetAllItems()
		{
			return base.GetAllChildren<RadToolBarItem>();
		}

		/// <summary>
		/// 	Gets a linear list of all toolbar buttons in the <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> control,
		/// 	which belong to the specified group
		/// </summary>
		/// <param name="group">The name of the group to search for.</param>
		/// <returns>An <see cref="T:System.Collections.Generic.IList`1">IList</see> object containing 
		/// 	all the buttons in the current RadToolBar control, which belong to the specified group.
		/// </returns>
		// Token: 0x0600935D RID: 37725 RVA: 0x002118C8 File Offset: 0x0020FAC8
		public IList<RadToolBarButton> GetGroupButtons(string group)
		{
			List<RadToolBarButton> list = new List<RadToolBarButton>();
			foreach (RadToolBarItem radToolBarItem in this.GetAllItems())
			{
				RadToolBarButton radToolBarButton = radToolBarItem as RadToolBarButton;
				if (radToolBarItem.ItemType == RadToolBarItemType.Button && radToolBarButton.Group == group)
				{
					list.Add(radToolBarButton);
				}
			}
			return list;
		}

		/// <summary>
		/// 	Gets the checked button which belongs to the specified group in the
		/// 	<see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> control
		/// </summary>
		/// <param name="group">The name of the group to search for.</param>
		/// <returns>A <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> object which
		/// 	CheckOnClick and Checked properties are set to <strong>true</strong>.
		/// </returns>
		// Token: 0x0600935E RID: 37726 RVA: 0x0021193C File Offset: 0x0020FB3C
		public RadToolBarButton GetCheckedGroupButton(string group)
		{
			foreach (RadToolBarButton radToolBarButton in this.GetGroupButtons(group))
			{
				if (radToolBarButton.CheckOnClick && radToolBarButton.Checked)
				{
					return radToolBarButton;
				}
			}
			return null;
		}

		/// <summary>
		///     Searches the <strong>RadToolBar</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> whose <see cref="P:Telerik.Web.UI.RadToolBarItem.Text">Text</see>
		/// 	property is equal to the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> whose <see cref="P:Telerik.Web.UI.RadToolBarItem.Text">Text</see>
		/// 	property is equal to the specified value. If an item is not found, null
		/// 	(Nothing in Visual Basic) is returned.
		/// </returns>
		/// <param name="text">The value to search for.</param>
		// Token: 0x0600935F RID: 37727 RVA: 0x0021199C File Offset: 0x0020FB9C
		public RadToolBarItem FindItemByText(string text)
		{
			return base.FindChildByText<RadToolBarItem>(text);
		}

		/// <summary>
		///     Searches the <strong>RadToolBar</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> whose <see cref="P:Telerik.Web.UI.RadToolBarItem.Text">Text</see>
		/// 	property is equal to the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> whose <see cref="P:Telerik.Web.UI.RadToolBarItem.Text">Text</see>
		/// 	property is equal to the specified value. If an item is not found, null
		/// 	(Nothing in Visual Basic) is returned.
		/// </returns>
		/// <param name="text">The value to search for.</param>
		/// <param name="ignoreCase">A Boolean indicating a case-sensitive or insensitive comparison (true indicates a case-insensitive comparison).</param>
		// Token: 0x06009360 RID: 37728 RVA: 0x002119A5 File Offset: 0x0020FBA5
		public RadToolBarItem FindItemByText(string text, bool ignoreCase)
		{
			return base.FindChildByText<RadToolBarItem>(text, ignoreCase);
		}

		/// <summary>
		///     Searches the <strong>RadToolBar</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> or
		/// 	<see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see> which
		/// 	<see cref="P:Telerik.Web.UI.RadToolBarButton.Value">Value</see>
		/// 	property is equal to the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> or
		/// 	<see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see> which
		/// 	<see cref="P:Telerik.Web.UI.RadToolBarButton.Value">Value</see>
		/// 	property is equal to the specified value. If an item is not found, null
		/// 	(Nothing in Visual Basic) is returned.
		/// </returns>
		/// <param name="value">The value to search for.</param>
		// Token: 0x06009361 RID: 37729 RVA: 0x002119AF File Offset: 0x0020FBAF
		public RadToolBarItem FindItemByValue(string value)
		{
			return this.FindItemByValue(value, false);
		}

		/// <summary>
		///     Searches the <strong>RadToolBar</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> or
		/// 	<see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see> which
		/// 	<see cref="P:Telerik.Web.UI.RadToolBarButton.Value">Value</see>
		/// 	property is equal to the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> or
		/// 	<see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see> which
		/// 	<see cref="P:Telerik.Web.UI.RadToolBarButton.Value">Value</see>
		/// 	property is equal to the specified value. If an item is not found, null
		/// 	(Nothing in Visual Basic) is returned.
		/// </returns>
		/// <param name="value">The value to search for.</param>
		/// <param name="ignoreCase">A Boolean indicating a case-sensitive or insensitive comparison (true indicates a case-insensitive comparison).</param>
		// Token: 0x06009362 RID: 37730 RVA: 0x002119BC File Offset: 0x0020FBBC
		public RadToolBarItem FindItemByValue(string value, bool ignoreCase)
		{
			IList<RadToolBarItem> allChildren = base.GetAllChildren<RadToolBarItem>();
			foreach (RadToolBarItem radToolBarItem in allChildren)
			{
				if (!(radToolBarItem is RadToolBarDropDown) && string.Compare(radToolBarItem.Value, value, ignoreCase) == 0)
				{
					return radToolBarItem;
				}
			}
			return null;
		}

		/// <summary>
		/// Finds the child by value.
		/// </summary>
		/// <param name="value">The value.</param>
		/// <returns></returns>
		// Token: 0x06009363 RID: 37731 RVA: 0x00211A48 File Offset: 0x0020FC48
		public override TControlItem FindChildByValue<TControlItem>(string value)
		{
			return this.FindChildByValue<TControlItem>((TControlItem item) => item.Value == value);
		}

		/// <summary>
		/// Finds the child by value.
		/// </summary>
		/// <param name="value">The value.</param>
		/// <param name="ignoreCase">The ignore case.</param>
		/// <returns></returns>
		// Token: 0x06009364 RID: 37732 RVA: 0x00211AA0 File Offset: 0x0020FCA0
		public override TControlItem FindChildByValue<TControlItem>(string value, bool ignoreCase)
		{
			return this.FindChildByValue<TControlItem>((TControlItem item) => string.Compare(item.Value, value, ignoreCase) == 0);
		}

		// Token: 0x06009365 RID: 37733 RVA: 0x00211AD4 File Offset: 0x0020FCD4
		private TControlItem FindChildByValue<TControlItem>(Predicate<TControlItem> predicate) where TControlItem : ControlItem
		{
			IList<RadToolBarItem> allItems = this.GetAllItems();
			foreach (RadToolBarItem radToolBarItem in allItems)
			{
				TControlItem tcontrolItem = radToolBarItem as TControlItem;
				if (tcontrolItem != null && predicate(tcontrolItem))
				{
					return tcontrolItem;
				}
			}
			return default(TControlItem);
		}

		/// <summary>
		///     Searches the <strong>RadToolBar</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> or
		/// 	<see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see> which
		/// 	<see cref="P:Telerik.Web.UI.RadToolBarButton.NavigateUrl">NavigateUrl</see>
		/// 	property is equal to the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadToolBarButton">RadToolBarButton</see> or
		/// 	<see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see> which
		/// 	<see cref="P:Telerik.Web.UI.RadToolBarButton.NavigateUrl">NavigateUrl</see>
		/// 	property is equal to the specified value. If an item is not found, null
		/// 	(Nothing in Visual Basic) is returned.
		/// </returns>
		/// <param name="url">The url to search for.</param>
		// Token: 0x06009366 RID: 37734 RVA: 0x00211B50 File Offset: 0x0020FD50
		public RadToolBarItem FindItemByUrl(string url)
		{
			IList<RadToolBarItem> allItems = this.GetAllItems();
			foreach (RadToolBarItem radToolBarItem in allItems)
			{
				IRadToolBarButton radToolBarButton = radToolBarItem as IRadToolBarButton;
				if (radToolBarButton != null && string.Compare(radToolBarItem.ResolveUrl(radToolBarButton.NavigateUrl), HttpUtility.UrlDecode(url), true) == 0)
				{
					return radToolBarItem;
				}
			}
			return null;
		}

		/// <summary>
		///     Searches the <strong>RadToolBar</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.IRadToolBarButton">IRadToolBarButton</see>
		/// 	<see cref="P:Telerik.Web.UI.IRadToolBarButton.CommandName">CommandName</see>
		/// 	property is equal to the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.IRadToolBarButton">IRadToolBarButton</see> which
		/// 	<see cref="P:Telerik.Web.UI.IRadToolBarButton.CommandName">CommandName</see>
		/// 	property is equal to the specified value. If an item is not found, null
		/// 	(Nothing in Visual Basic) is returned.
		/// </returns>
		/// <param name="commandName">The commandName to search for.</param>
		// Token: 0x06009367 RID: 37735 RVA: 0x00211BC8 File Offset: 0x0020FDC8
		public IRadToolBarButton FindButtonByCommandName(string commandName)
		{
			IList<RadToolBarItem> allItems = this.GetAllItems();
			foreach (RadToolBarItem radToolBarItem in allItems)
			{
				IRadToolBarButton radToolBarButton = radToolBarItem as IRadToolBarButton;
				if (radToolBarButton != null && string.Compare(radToolBarButton.CommandName, commandName, true) == 0)
				{
					return radToolBarButton;
				}
			}
			return null;
		}

		/// <summary>
		/// Returns  the first <strong>RadToolBarItem</strong> 
		/// that matches the conditions defined by the specified predicate.
		/// The predicate should returns a boolean value.
		/// </summary>
		/// <example>
		/// The following example demonstrates how to use the <strong>FindItem</strong> method.
		/// <code lang="CS">	
		/// void Page_Load(object sender, EventArgs e)
		/// {
		///     RadToolBar1.FindItem(ItemWithEqualsTextAndValue);
		/// }
		/// private static bool ItemWithEqualsTextAndValue(RadToolBarItem item)
		/// {
		///     if (item.Text == item.Value)
		///     {
		///         return true;
		///     }
		///     else
		///     {
		///         return false;
		///     }
		/// }
		/// </code>
		/// <code lang="VB">
		/// Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs)
		///     RadToolBar1.FindItem(ItemWithEqualsTextAndValue)
		/// End Sub
		/// Private Shared Function ItemWithEqualsTextAndValue(ByVal item As RadToolBarItem) As Boolean
		///     If item.Text = item.Value Then
		///         Return True
		///     Else
		///         Return False
		///     End If
		/// End Function
		/// </code>
		/// </example>
		/// <param name="match">The Predicate &lt;&gt; that defines the conditions of the element to search for.</param>
		// Token: 0x06009368 RID: 37736 RVA: 0x00211C38 File Offset: 0x0020FE38
		public RadToolBarItem FindItem(Predicate<RadToolBarItem> match)
		{
			return base.FindChild<RadToolBarItem>(match);
		}

		// Token: 0x06009369 RID: 37737 RVA: 0x00211C41 File Offset: 0x0020FE41
		// Note: this type is marked as 'beforefieldinit'.
		static RadToolBar()
		{
			RadToolBar.ItemCreatedEvent = new object();
			RadToolBar.TemplateNeededEvent = new object();
			RadToolBar.ButtonDataBoundEvent = new object();
			RadToolBar.ButtonClickEvent = new object();
		}

		// Token: 0x04002A45 RID: 10821
		private IRenderer _renderer;

		// Token: 0x04002A46 RID: 10822
		private AnimationSettings _expandAnimation;

		// Token: 0x04002A47 RID: 10823
		private AnimationSettings _collapseAnimation;

		// Token: 0x04002A48 RID: 10824
		internal Unit _toolBarWidth = Unit.Empty;

		// Token: 0x04002A49 RID: 10825
		internal Unit _toolBarHeight = Unit.Empty;

		// Token: 0x04002A4A RID: 10826
		private bool _doesRequireValidation;

		// Token: 0x04002A4B RID: 10827
		private bool _doesRequireValidationSet;

		// Token: 0x04002A4C RID: 10828
		private string _postBackUrlParameter;

		// Token: 0x04002A4D RID: 10829
		private IList<ClientOperation<RadToolBarItem>> _clientChanges = new List<ClientOperation<RadToolBarItem>>();
	}
}
