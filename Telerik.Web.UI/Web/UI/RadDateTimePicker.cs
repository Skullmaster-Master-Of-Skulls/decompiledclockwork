using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Licensing;
using Telerik.Web.UI.Calendar;

namespace Telerik.Web.UI
{
	/// <summary>
	/// A <see cref="T:Telerik.Web.UI.RadDateInput" /> control with an integrated <see cref="T:Telerik.Web.UI.RadCalendar" />
	/// control and an integrated <see cref="T:Telerik.Web.UI.RadTimeView" /> control. This combines the 
	/// features of <see cref="T:Telerik.Web.UI.RadDatePicker" /> and <see cref="T:Telerik.Web.UI.RadTimePicker" /> in a 
	/// single control for selecting both a date and a time value.
	///     <para>
	/// 		You can find information on the server API of RadDateTimePicker at <a href="https://docs.telerik.com/devtools/aspnet-ajax/controls/datetimepicker/server-side-programming/raddatetimepicker-object"></a>.
	/// 	</para>
	/// </summary>
	/// <summary>
	/// A <see cref="T:Telerik.Web.UI.RadDateInput" /> control in time only mode with an integrated 
	/// <see cref="T:Telerik.Web.UI.RadTimeView" /> control to let users enter a time directly in the 
	/// input area or select it from the popup time view control. The values of the 
	/// two controls are synchronized to allow further change of the chosen time.
	/// </summary>
	// Token: 0x0200100A RID: 4106
	[DefaultEvent("SelectedDateChanged")]
	[ValidationProperty("ValidationDate")]
	[ClientScriptResource("Telerik.Web.UI.RadDateTimePicker", "Telerik.Web.UI.Calendar.RadDateTimePickerScript.js")]
	[ClientScriptResource("Telerik.Web.UI.RadDateTimePicker", "Telerik.Web.UI.Calendar.RadTimeViewScripts.js")]
	[LightweightRendering]
	[LicenseProvider(typeof(TelerikLicenseProvider))]
	[Designer("Telerik.Web.Design.RadDateTimePickerDesigner, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4")]
	[PersistChildren(false)]
	[EmbeddedSkin("DateTimePicker", "Default", typeof(RadDateTimePicker))]
	[ToolboxBitmap(typeof(RadDateTimePicker), "Telerik.Web.UI.DateTimePicker.png")]
	[ToolboxData("<{0}:RadDateTimePicker Runat=\"server\"></{0}:RadDateTimePicker>")]
	[TelerikToolboxCategory("Date/Color Picker")]
	[EmbeddedSkin("DateTimePicker", typeof(RadDateTimePicker))]
	[DefaultProperty("SelectedDate")]
	[Description("Telerik RadCalendar")]
	[ParseChildren(true)]
	[ControlValueProperty("SelectedDate")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class RadDateTimePicker : RadDatePicker
	{
		// Token: 0x170032DC RID: 13020
		// (get) Token: 0x0600A0D5 RID: 41173 RVA: 0x0023C8B4 File Offset: 0x0023AAB4
		internal new DateTimePickerStrings Localization
		{
			get
			{
				if (this._localization == null)
				{
					this._localization = new DateTimePickerStrings(new LocalizationProvider("RadDateTimePicker.Main", this, base.DesignMode ? "" : base.LocalizationPath));
				}
				return this._localization;
			}
		}

		/// <summary>
		/// Gets or sets the skin name for the control user interface.
		/// </summary>
		/// <remarks>
		/// If this property is not set, the control will render using the skin named "Default".
		/// If EnableEmbeddedSkins is set to false, the control will not render skin.
		/// </remarks>
		/// <value>
		/// A string containing the skin name for the control user interface. The default is string.Empty.
		/// </value>
		// Token: 0x170032DD RID: 13021
		// (get) Token: 0x0600A0D6 RID: 41174 RVA: 0x0023C8EF File Offset: 0x0023AAEF
		// (set) Token: 0x0600A0D7 RID: 41175 RVA: 0x0023C8F7 File Offset: 0x0023AAF7
		public override string Skin
		{
			get
			{
				return base.Skin;
			}
			set
			{
				base.Skin = value;
			}
		}

		// Token: 0x0600A0D8 RID: 41176 RVA: 0x0023C900 File Offset: 0x0023AB00
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.Calendar.Skin = base.RuntimeSkin;
			this.DateInput.Skin = base.RuntimeSkin;
			this.TimeView.Skin = base.RuntimeSkin;
		}

		/// <summary>
		/// Gets or sets default path for the grid images when EnableEmbeddedSkins is set to false.
		/// </summary>
		/// <remarks></remarks>
		/// <value>
		/// A string containing the path for the grid images. The default is string.Empty.
		/// </value>
		// Token: 0x170032DE RID: 13022
		// (get) Token: 0x0600A0D9 RID: 41177 RVA: 0x0023C93C File Offset: 0x0023AB3C
		// (set) Token: 0x0600A0DA RID: 41178 RVA: 0x0023C944 File Offset: 0x0023AB44
		public override string ImagesPath
		{
			get
			{
				return base.ImagesPath;
			}
			set
			{
				this.TimeView.ImagesPath = value;
				this.Calendar.ImagesPath = value;
				base.ImagesPath = value;
			}
		}

		/// <summary>
		/// Gets or sets the value, indicating whether to render links to the embedded skins or not.
		/// </summary>
		/// <remarks>
		/// If EnableEmbeddedSkins is set to false you will have to register the needed CSS files by hand.
		/// </remarks>
		/// <value></value>
		// Token: 0x170032DF RID: 13023
		// (get) Token: 0x0600A0DB RID: 41179 RVA: 0x0023C965 File Offset: 0x0023AB65
		// (set) Token: 0x0600A0DC RID: 41180 RVA: 0x0023C96D File Offset: 0x0023AB6D
		public override bool EnableEmbeddedSkins
		{
			get
			{
				return base.EnableEmbeddedSkins;
			}
			set
			{
				this.Calendar.EnableEmbeddedSkins = value;
				this.DateInput.EnableEmbeddedSkins = value;
				this.TimeView.EnableEmbeddedSkins = value;
				base.EnableEmbeddedSkins = value;
			}
		}

		/// <summary>
		/// Gets or sets the value, indicating whether to render script references to the embedded scripts or not.
		/// </summary>
		/// <remarks>
		/// <para>
		/// If EnableEmbeddedScripts is set to false you will have to register the needed Scripts files by hand.
		/// </para>
		/// </remarks>
		// Token: 0x170032E0 RID: 13024
		// (get) Token: 0x0600A0DD RID: 41181 RVA: 0x0023C99A File Offset: 0x0023AB9A
		// (set) Token: 0x0600A0DE RID: 41182 RVA: 0x0023C9A2 File Offset: 0x0023ABA2
		public override bool EnableEmbeddedScripts
		{
			get
			{
				return base.EnableEmbeddedScripts;
			}
			set
			{
				this.Calendar.EnableEmbeddedScripts = value;
				this.DateInput.EnableEmbeddedScripts = value;
				this.TimeView.EnableEmbeddedScripts = value;
				base.EnableEmbeddedScripts = value;
			}
		}

		/// <summary>Gets or sets the value, indicating whether to render the link to the embedded base stylesheet of the control or not.</summary>
		/// <remarks>
		/// <para>
		/// If EnableEmbeddedBaseStylesheet is set to false you will have to register the needed control base CSS file by hand.
		/// </para>
		/// </remarks>
		// Token: 0x170032E1 RID: 13025
		// (get) Token: 0x0600A0DF RID: 41183 RVA: 0x0023C9CF File Offset: 0x0023ABCF
		// (set) Token: 0x0600A0E0 RID: 41184 RVA: 0x0023C9D7 File Offset: 0x0023ABD7
		public override bool EnableEmbeddedBaseStylesheet
		{
			get
			{
				return base.EnableEmbeddedBaseStylesheet;
			}
			set
			{
				this.Calendar.EnableEmbeddedBaseStylesheet = value;
				this.DateInput.EnableEmbeddedBaseStylesheet = value;
				this.TimeView.EnableEmbeddedBaseStylesheet = value;
				base.EnableEmbeddedBaseStylesheet = value;
			}
		}

		/// <summary>
		/// Gets or sets the value, indicating whether to register with the ScriptManager control on the page.
		/// </summary>
		/// <remarks>
		/// If RegisterWithScriptManager is set to false the control can be rendered on the page using Web Services or normal callback requests/page methods.
		/// </remarks>
		/// <value></value>
		// Token: 0x170032E2 RID: 13026
		// (get) Token: 0x0600A0E1 RID: 41185 RVA: 0x0023CA04 File Offset: 0x0023AC04
		// (set) Token: 0x0600A0E2 RID: 41186 RVA: 0x0023CA0C File Offset: 0x0023AC0C
		[NotifyParentProperty(true)]
		public override bool RegisterWithScriptManager
		{
			get
			{
				return base.RegisterWithScriptManager;
			}
			set
			{
				this.Calendar.RegisterWithScriptManager = value;
				this.DateInput.RegisterWithScriptManager = value;
				this.TimeView.RegisterWithScriptManager = value;
				base.RegisterWithScriptManager = value;
			}
		}

		/// <summary>
		/// Gets or sets the enable client side navigation with keyboard.
		/// </summary>
		/// <value>The enable client side navigation with keyboard.</value>
		// Token: 0x170032E3 RID: 13027
		// (get) Token: 0x0600A0E3 RID: 41187 RVA: 0x0023CA3C File Offset: 0x0023AC3C
		// (set) Token: 0x0600A0E4 RID: 41188 RVA: 0x0023CA65 File Offset: 0x0023AC65
		[Description("Enable client side navigation with keyboard")]
		[DefaultValue(false)]
		public override bool EnableKeyboardNavigation
		{
			get
			{
				object obj = this.ViewState["EnableKeyboardNavigation"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["EnableKeyboardNavigation"] = value;
				this.TimeView.EnableKeyboardNavigation = value;
				this.Calendar.EnableKeyboardNavigation = value;
			}
		}

		/// <summary>
		/// This property is used by the RadDateTimeInput's internals only. It is subject to
		/// change in the future versions. Please do not use.
		/// </summary>
		// Token: 0x170032E4 RID: 13028
		// (get) Token: 0x0600A0E5 RID: 41189 RVA: 0x0023CA98 File Offset: 0x0023AC98
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public override string ValidationDate
		{
			get
			{
				if (this.SelectedDate != null)
				{
					return this.SelectedDate.Value.ToString("yyyy-MM-dd-HH-mm-ss", CultureInfo.InvariantCulture);
				}
				return "";
			}
		}

		/// <summary>
		/// Gets the RadTimeView instance of the datetimepicker control.
		/// </summary>
		// Token: 0x170032E5 RID: 13029
		// (get) Token: 0x0600A0E6 RID: 41190 RVA: 0x0023CADB File Offset: 0x0023ACDB
		[Description("Gets the RadTimeView instance.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Browsable(true)]
		[Category("Behavior")]
		[NotifyParentProperty(true)]
		public virtual RadTimeView TimeView
		{
			get
			{
				if (this._timeView == null)
				{
					this._timeView = new RadTimeView();
				}
				return this._timeView;
			}
		}

		/// <summary>
		/// Gets the TimePopupButton instance of the <strong>RadDateTimeView</strong>
		/// control.
		/// </summary>
		/// <remarks>
		/// You can use the object to customize the popup button's appearance and
		/// behavior.
		/// </remarks>
		// Token: 0x170032E6 RID: 13030
		// (get) Token: 0x0600A0E7 RID: 41191 RVA: 0x0023CAF6 File Offset: 0x0023ACF6
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Category("Behavior")]
		[NotifyParentProperty(true)]
		[Browsable(true)]
		[Description("Gets the TimePopupButton instance.")]
		public virtual TimePopupButton TimePopupButton
		{
			get
			{
				if (this._popupButton == null)
				{
					this._popupButton = new TimePopupButton(this);
				}
				return this._popupButton;
			}
		}

		/// <summary>
		/// 	<para>Gets or sets a value indicating whether a postback to the server
		///     automatically occurs when the user interacts with the control.</para>
		/// </summary>
		/// <value>The default value is <strong>false</strong>.</value>
		/// <remarks>
		/// Setting this property to true will make RadDateTimePicker postback to the server
		/// on date selection through the Calendar and Time popups or the DateInput
		/// components.
		/// </remarks>
		// Token: 0x170032E7 RID: 13031
		// (get) Token: 0x0600A0E8 RID: 41192 RVA: 0x0023CB12 File Offset: 0x0023AD12
		// (set) Token: 0x0600A0E9 RID: 41193 RVA: 0x0023CB1A File Offset: 0x0023AD1A
		[Browsable(false)]
		public override bool AutoPostBack
		{
			get
			{
				return base.AutoPostBack;
			}
			set
			{
				base.AutoPostBack = value;
			}
		}

		/// <summary>
		/// Gets or sets the culture used by RadDateTimePicker to format the date and time
		/// value.
		/// </summary>
		/// <value>
		///     A <see cref="T:System.Globalization.CultureInfo">CultureInfo</see> object that
		///     represents the current culture used. The default value is
		///     System.Threading.Thread.CurrentThread.CurrentUICulture.
		/// </value>
		/// <example>
		///     The following example demonstrates how to use the <strong>Culture</strong>
		///     property.
		///     <code lang="CS" title="Example 1 (CS)">
		/// private void Page_Load(object sender, System.EventArgs e)
		/// {
		///     RadDateTimePicker1.Culture = new CultureInfo("en-US");
		/// }
		///     </code>
		/// 	<code title="Example 2 (VB)">
		/// Private Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
		///     RadDateTimePicker1.Culture = New CultureInfo("en-US")
		/// End Sub
		///     </code>
		/// </example>
		// Token: 0x170032E8 RID: 13032
		// (get) Token: 0x0600A0EA RID: 41194 RVA: 0x0023CB23 File Offset: 0x0023AD23
		// (set) Token: 0x0600A0EB RID: 41195 RVA: 0x0023CB30 File Offset: 0x0023AD30
		public override CultureInfo Culture
		{
			get
			{
				return this.Calendar.Culture;
			}
			set
			{
				this.DateInput.Culture = value;
				this.TimeView.Culture = value;
				this.Calendar.CultureInfo = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether a postback to the server automatically
		/// occurs when the user changes the list selection.
		/// </summary>
		/// <value>The default value is None</value>
		/// <remarks>
		/// 	<para>Set this to Both, TimeView or Calendar if the server needs to capture the
		///     selection changed event.</para>
		///     <para>This property is effective only for RadDateTimePicker; for RadTimePicker use the AutoPostBack property.</para>
		/// </remarks>
		// Token: 0x170032E9 RID: 13033
		// (get) Token: 0x0600A0EC RID: 41196 RVA: 0x0023CB58 File Offset: 0x0023AD58
		// (set) Token: 0x0600A0ED RID: 41197 RVA: 0x0023CBA9 File Offset: 0x0023ADA9
		[Category("Behavior")]
		[DefaultValue(typeof(AutoPostBackControl), "None")]
		[ClientControlProperty]
		[Browsable(true)]
		[NotifyParentProperty(true)]
		[Bindable(true)]
		[Description("Gets or sets the AutoPostBack.")]
		public virtual AutoPostBackControl AutoPostBackControl
		{
			get
			{
				if (this.ViewState["AutoPostBackControl"] == null)
				{
					return AutoPostBackControl.None;
				}
				this.SetAutoPostBack((AutoPostBackControl)this.ViewState["AutoPostBackControl"]);
				return (AutoPostBackControl)this.ViewState["AutoPostBackControl"];
			}
			set
			{
				this.SetAutoPostBack(value);
				this.ViewState["AutoPostBackControl"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the ID of the timeview that will be used for picking time. This
		/// property allows you to configure several datetimepickers to use a single RadTimeView
		/// instance.
		/// </summary>
		/// <remarks>
		///     RadDateTimePicker will look for the RadTimeView instance in a way similar to how
		///     ASP.NET validators work. It will not go beyond the current naming container which
		///     means that you will not be able to configure a timeview that is inside a control in
		///     another naming container. You can still share a timeview, but you will have to pass
		///     a direct object reference via the <see cref="P:Telerik.Web.UI.RadDateTimePicker.SharedTimeView">SharedTimeView</see>
		///     property.
		/// </remarks>
		/// <value>The string ID of the RadTimeView if set; otherwise String.Empty.</value>
		// Token: 0x170032EA RID: 13034
		// (get) Token: 0x0600A0EE RID: 41198 RVA: 0x0023CBC8 File Offset: 0x0023ADC8
		// (set) Token: 0x0600A0EF RID: 41199 RVA: 0x0023CBF5 File Offset: 0x0023ADF5
		[DefaultValue("")]
		[Category("Behavior")]
		[Description("The ID of the RadTimeView that will be shared among several RadDateTimePickers.")]
		[TypeConverter("Telerik.Web.Design.TimeViewIdConverter")]
		public virtual string SharedTimeViewID
		{
			get
			{
				object obj = this.ViewState["SharedTimeViewID"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["SharedTimeViewID"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the reference to the timeview that will be used for picking time.
		/// This property allows you to configure several datetimepickers to use a single RadTimeView
		/// instance.
		/// </summary>
		/// <value>The RadTimeView instance if set; otherwise <strong>null</strong>;</value>
		/// <remarks>
		/// 	<para>This property is not accessible from the VS.NET designer and you will have to
		///     set it from the code-behind. It should be used when the shared timeview instance is
		///     in another naming container or is created dynamically at runtime.</para>
		/// </remarks>
		// Token: 0x170032EB RID: 13035
		// (get) Token: 0x0600A0F0 RID: 41200 RVA: 0x0023CC08 File Offset: 0x0023AE08
		// (set) Token: 0x0600A0F1 RID: 41201 RVA: 0x0023CC70 File Offset: 0x0023AE70
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public RadTimeView SharedTimeView
		{
			get
			{
				if (this._sharedTimeView == null && !string.IsNullOrEmpty(this.SharedTimeViewID))
				{
					this._sharedTimeView = this.NamingContainer.FindControl(this.SharedTimeViewID) as RadTimeView;
					if (this._sharedTimeView == null)
					{
						this._sharedTimeView = this.Page.FindControl(this.SharedTimeViewID) as RadTimeView;
					}
				}
				return this._sharedTimeView;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentException("You need to pass a valid reference to a RadTimeView instance in order to use the SharedTimeView functionality.");
				}
				this._sharedTimeView = value;
			}
		}

		// Token: 0x0600A0F2 RID: 41202 RVA: 0x0023CC87 File Offset: 0x0023AE87
		private void dataList_ItemCreated(object sender, DataListItemEventArgs e)
		{
			this.OnItemCreated(new TimePickerEventArgs(e.Item));
		}

		// Token: 0x0600A0F3 RID: 41203 RVA: 0x0023CC9A File Offset: 0x0023AE9A
		private void dataList_ItemDataBound(object sender, DataListItemEventArgs e)
		{
			this.OnItemDataBound(new TimePickerEventArgs(e.Item));
		}

		/// <summary>
		/// Occurs when an item is data bound to the <strong>RadTimeView</strong>
		/// control.
		/// </summary>
		/// <remarks>
		/// 	<para>The <strong>ItemDataBound</strong> event is raised after an item is data
		///     bound to the <strong>RadTimeView</strong> control. This event provides you with the
		///     last opportunity to access the data item before it is displayed on the client.
		///     After this event is raised, the data item is no longer available.</para>
		/// </remarks>
		/// <example>
		/// 	<para><font face="Courier New">[ASPX]</font></para>
		/// 	<para><font face="Courier New">&lt;%@ Page Language=<font class="string" color="black">"C#"</font> AutoEventWireup=<font class="string" color="black">"true"</font> CodeFile=<font class="string" color="black">"Default.aspx.cs"</font> Inherits=<font class="string" color="black">"_Default"</font> %&gt;<br />
		/// 			<br />
		///     &lt;%@ Register Assembly=<font class="string" color="black">"RadCalendar.Net2"</font> Namespace=<font class="string" color="black">"Telerik.WebControls"</font> TagPrefix=<font class="string" color="black">"radCln"</font> %&gt;<br />
		/// 			<br />
		///     &lt;!DOCTYPE html <font class="keyword" color="black">PUBLIC</font>
		/// 			<font class="string" color="black">"-//W3C//DTD XHTML 1.0 Transitional//EN"</font>
		/// 			<font class="string" color="black">"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd"</font>&gt;<br />
		/// 			<br />
		///     &lt;html xmlns=<font class="string" color="black">"http://www.w3.org/1999/xhtml"</font> &gt;<br />
		///     &lt;head runat=<font class="string" color="black">"server"</font>&gt;<br />
		///      &lt;title&gt;Untitled Page&lt;/title&gt;<br />
		///     &lt;/head&gt;<br />
		///     &lt;body&gt;<br />
		///      &lt;form id=<font class="string" color="black">"form1"</font>
		///     runat=<font class="string" color="black">"server"</font>&gt;<br />
		///      &lt;div&gt;<br />
		///      &lt;radCln:RadTimePicker<br />
		///      OnItemDataBound=</font><font color="black"><font face="Courier New"><font class="string">
		///     "RadTimePicker1_ItemDataBound"</font><br />
		///      ID=<font class="string">"RadTimePicker1"</font><br />
		///      runat=<font class="string">"server"</font>&gt;<br />
		///      &lt;/radCln:RadTimePicker&gt;<br />
		///      &lt;/div&gt;<br />
		///      &lt;/form&gt;<br />
		///     &lt;/body&gt;<br />
		///     &lt;/html&gt;</font></font></para>
		/// 	<code lang="CS">
		/// using System;
		/// using System.Data;
		/// using System.Configuration;
		/// using System.Web;
		/// using System.Web.Security;
		/// using System.Web.UI;
		/// using System.Web.UI.WebControls;
		/// using System.Web.UI.WebControls.WebParts;
		/// using System.Web.UI.HtmlControls;
		///
		/// public partial class _Default : System.Web.UI.Page
		/// {
		///     protected void RadTimePicker1_ItemDataBound(object sender, Telerik.WebControls.Base.Calendar.Events.TimePickerEventArgs e)
		///     {
		///         if (e.Item.ItemType == ListItemType.AlternatingItem)
		///         {
		///             e.Item.Controls.Add(new LiteralControl("AlternatingItem"));
		///         }
		///     }
		/// }
		///     </code>
		/// 	<code lang="VB">
		/// Imports System
		/// Imports System.Data
		/// Imports System.Configuration
		/// Imports System.Web
		/// Imports System.Web.Security
		/// Imports System.Web.UI
		/// Imports System.Web.UI.WebControls
		/// Imports System.Web.UI.WebControls.WebParts
		/// Imports System.Web.UI.HtmlControls
		/// Public Class _Default
		///     Inherits System.Web.UI.Page
		///
		///     Protected Sub RadTimePicker1_ItemDataBound(ByVal sender As Object, ByVal e As Telerik.WebControls.Base.Calendar.Events.TimePickerEventArgs)
		///         If (e.Item.ItemType = ListItemType.AlternatingItem) Then
		///             e.Item.Controls.Add(New LiteralControl("AlternatingItem"))
		///         End If
		///     End Sub
		/// End Class
		///     </code>
		/// </example>
		// Token: 0x1400017D RID: 381
		// (add) Token: 0x0600A0F4 RID: 41204 RVA: 0x0023CCAD File Offset: 0x0023AEAD
		// (remove) Token: 0x0600A0F5 RID: 41205 RVA: 0x0023CCC0 File Offset: 0x0023AEC0
		public event RadDateTimePicker.TimeItemEventHandler ItemDataBound
		{
			add
			{
				base.Events.AddHandler(RadDateTimePicker.EventItemDataBound, value);
			}
			remove
			{
				base.Events.RemoveHandler(RadDateTimePicker.EventItemDataBound, value);
			}
		}

		// Token: 0x0600A0F6 RID: 41206 RVA: 0x0023CCD4 File Offset: 0x0023AED4
		protected virtual void OnItemDataBound(TimePickerEventArgs e)
		{
			RadDateTimePicker.TimeItemEventHandler timeItemEventHandler = (RadDateTimePicker.TimeItemEventHandler)base.Events[RadDateTimePicker.EventItemDataBound];
			if (timeItemEventHandler != null)
			{
				timeItemEventHandler(this, e);
			}
		}

		// Token: 0x0600A0F7 RID: 41207 RVA: 0x0023CD04 File Offset: 0x0023AF04
		protected virtual void OnItemCreated(TimePickerEventArgs e)
		{
			RadDateTimePicker.TimeItemEventHandler timeItemEventHandler = (RadDateTimePicker.TimeItemEventHandler)base.Events[RadDateTimePicker.EventItemCreated];
			if (timeItemEventHandler != null)
			{
				timeItemEventHandler(this, e);
			}
		}

		/// <summary>
		/// Occurs on the server when an item in the <strong>RadTimeView</strong> control is
		/// created.
		/// </summary>
		/// <remarks>
		/// 	<para>The <strong>ItemCreated</strong> event is raised when an item in the
		///     <strong>RadTimeView</strong> control is created, both during round-trips and at the
		///     time data is bound to the control.</para>
		/// 	<para>The <strong>ItemCreated</strong> event is commonly used to control the
		///     content and appearance of a row in the RadTimeView control.</para>
		/// </remarks>
		/// <example>
		/// 	<para><font face="Courier New">The following code example demonstrates how to
		///     specify and code a handler for the ItemCreated event to set the CSS styles on the
		///     RadTimeView.</font></para>
		/// 	<para><font face="Courier New"><strong>[ASPX]</strong></font></para>
		/// 	<para><font face="Courier New">&lt;%@ Page Language=<font class="string" color="black">"C#"</font> AutoEventWireup=<font class="string" color="black">"true"</font> CodeFile=<font class="string" color="black">"Default.aspx.cs"</font> Inherits=<font class="string" color="black">"_Default"</font> %&gt;<br />
		/// 			<br />
		///     &lt;%@ Register Assembly=<font class="string" color="black">"RadCalendar.Net2"</font> Namespace=<font class="string" color="black">"Telerik.WebControls"</font> TagPrefix=<font class="string" color="black">"radCln"</font> %&gt;<br />
		/// 			<br />
		///     &lt;!DOCTYPE html <font class="keyword" color="black">PUBLIC</font>
		/// 			<font class="string" color="black">"-//W3C//DTD XHTML 1.0 Transitional//EN"</font>
		/// 			<font class="string" color="black">"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd"</font>&gt;<br />
		/// 			<br />
		///     &lt;html xmlns=<font class="string" color="black">"http://www.w3.org/1999/xhtml"</font> &gt;<br />
		///     &lt;head runat=<font class="string" color="black">"server"</font>&gt;<br />
		///      &lt;title&gt;Untitled Page&lt;/title&gt;<br />
		///      &lt;style type=<font class="string" color="black">"text/css"</font>&gt;<br />
		///      .TimeCss<br />
		///      {<br />
		///      background-color: Red;<br />
		///      }<br />
		///      .AlternatingTimeCss<br />
		///      {<br />
		///      background-color: Yellow;<br />
		///      }<br />
		///      &lt;/style&gt;<br />
		///     &lt;/head&gt;<br />
		///     &lt;body&gt;<br />
		///      &lt;form id=<font class="string" color="black">"form1"</font>
		///     runat=<font class="string" color="black">"server"</font>&gt;<br />
		///      &lt;div&gt;<br />
		///      &lt;radCln:RadTimePicker<br />
		///      OnItemCreated=</font><font color="black"><font face="Courier New"><font class="string">
		///     "RadTimePicker1_ItemCreated"</font><br />
		///      ID=<font class="string">"RadTimePicker1"</font><br />
		///      runat=<font class="string">"server"</font>&gt;<br />
		///      &lt;/radCln:RadTimePicker&gt;<br />
		///      &lt;/div&gt;<br />
		///      &lt;/form&gt;<br />
		///     &lt;/body&gt;<br />
		///     &lt;/html&gt;</font></font></para>
		/// 	<code lang="CS">
		///    protected void RadTimePicker1_ItemCreated(object sender, Telerik.WebControls.Base.Calendar.Events.TimePickerEventArgs e)
		///     {
		///         if (e.Item.ItemType == ListItemType.Item)
		///         {
		///             e.Item.CssClass = "TimeCss";
		///         }
		///
		///         if (e.Item.ItemType == ListItemType.AlternatingItem)
		///         {
		///             e.Item.CssClass = "AlternatingTimeCss";
		///         }
		///     }
		///     </code>
		/// 	<code lang="VB">
		/// Protected Sub RadTimePicker1_ItemCreated(sender As Object, e As Telerik.WebControls.Base.Calendar.Events.TimePickerEventArgs)
		///    If e.Item.ItemType = ListItemType.Item Then
		///       e.Item.CssClass = "TimeCss"
		///    End If
		///
		///    If e.Item.ItemType = ListItemType.AlternatingItem Then
		///       e.Item.CssClass = "AlternatingTimeCss"
		///    End If
		/// End Sub 'RadTimePicker1_ItemCreated
		///     </code>
		/// </example>
		// Token: 0x1400017E RID: 382
		// (add) Token: 0x0600A0F8 RID: 41208 RVA: 0x0023CD32 File Offset: 0x0023AF32
		// (remove) Token: 0x0600A0F9 RID: 41209 RVA: 0x0023CD45 File Offset: 0x0023AF45
		public event RadDateTimePicker.TimeItemEventHandler ItemCreated
		{
			add
			{
				base.Events.AddHandler(RadDateTimePicker.EventItemCreated, value);
			}
			remove
			{
				base.Events.RemoveHandler(RadDateTimePicker.EventItemCreated, value);
			}
		}

		// Token: 0x0600A0FA RID: 41210 RVA: 0x0023CD58 File Offset: 0x0023AF58
		protected override void CreateTimeControls()
		{
			if (!base.DesignMode && this.DateInput.DisplayDateFormat == this.DateInput.Culture.DateTimeFormat.ShortDatePattern)
			{
				this.DateInput.DisplayDateFormat = "g";
			}
			if (!base.DesignMode && this.DateInput.DateFormat == this.DateInput.Culture.DateTimeFormat.ShortDatePattern)
			{
				this.DateInput.DateFormat = "g";
			}
			this.TimePopupButton.ID = "timePopupLink";
			this.Controls.Add(this.TimePopupButton);
			this.TimeView.ID = "timeView";
			this.Controls.Add(this.TimeView);
			this.TimeView.DataList.ItemDataBound += this.dataList_ItemDataBound;
			this.TimeView.DataList.ItemCreated += this.dataList_ItemCreated;
		}

		// Token: 0x0600A0FB RID: 41211 RVA: 0x0023CE5D File Offset: 0x0023B05D
		protected override DateTime TruncateTimeComponent(DateTime value)
		{
			return value;
		}

		// Token: 0x0600A0FC RID: 41212 RVA: 0x0023CE60 File Offset: 0x0023B060
		protected override void SetRenderMode(RenderMode mode)
		{
			this.TimeView.RenderMode = mode;
			base.SetRenderMode(mode);
		}

		// Token: 0x0600A0FD RID: 41213 RVA: 0x0023CE75 File Offset: 0x0023B075
		private void SetAutoPostBack(AutoPostBackControl autoPostBackControl)
		{
			if (autoPostBackControl != AutoPostBackControl.None)
			{
				this.DateInput.AutoPostBack = true;
				return;
			}
			this.DateInput.AutoPostBack = false;
		}

		// Token: 0x0600A0FE RID: 41214 RVA: 0x0023CE93 File Offset: 0x0023B093
		internal override void ConfigureChildren()
		{
			base.ConfigureChildren();
			this.ConfigureTimeView();
		}

		// Token: 0x0600A0FF RID: 41215 RVA: 0x0023CEA4 File Offset: 0x0023B0A4
		internal void ConfigureTimeView()
		{
			this.TimeView.EnableAriaSupport = base.EnableAriaSupport;
			if (!base.DesignMode)
			{
				if (!string.IsNullOrEmpty(this.SharedTimeViewID) && this.SharedTimeView == null)
				{
					throw new ArgumentException("Could not find a RadTimeView control with ID of '" + this.SharedTimeViewID + "'.  \r\nUse the SharedTimeView property to pass a direct reference in your code-behind if the control is not in the current naming container.");
				}
				if (this.SharedTimeView != null)
				{
					this.TimeView.Visible = false;
					if (this.EnableEmbeddedSkins)
					{
						this.SharedTimeView.EnableEmbeddedSkins = this.EnableEmbeddedSkins;
					}
					if (this.EnableEmbeddedScripts)
					{
						this.SharedTimeView.EnableEmbeddedScripts = this.EnableEmbeddedScripts;
					}
					if (this.EnableEmbeddedBaseStylesheet)
					{
						this.SharedTimeView.EnableEmbeddedBaseStylesheet = this.EnableEmbeddedBaseStylesheet;
					}
					if (!string.IsNullOrEmpty(this.ImagesPath))
					{
						this.SharedTimeView.ImagesPath = this.ImagesPath;
					}
					if (base.EnableAriaSupport)
					{
						this.SharedTimeView.EnableAriaSupport = base.EnableAriaSupport;
					}
				}
			}
		}

		// Token: 0x0600A100 RID: 41216 RVA: 0x0023CF96 File Offset: 0x0023B196
		protected override void SetDefaultSize()
		{
			this.defaultWidth = Unit.Pixel(160);
		}

		// Token: 0x170032EC RID: 13036
		// (get) Token: 0x0600A101 RID: 41217 RVA: 0x0023CFA8 File Offset: 0x0023B1A8
		protected override string CssClassFormatString
		{
			get
			{
				if (!string.IsNullOrEmpty(base.RuntimeSkin))
				{
					return "RadPicker RadDateTimePicker RadPicker_{0}";
				}
				return "RadPicker RadDateTimePicker";
			}
		}

		// Token: 0x0600A102 RID: 41218 RVA: 0x0023CFC4 File Offset: 0x0023B1C4
		protected override void RenderChildren(HtmlTextWriter writer)
		{
			bool visible = this.Calendar.Visible;
			bool visible2 = this.TimeView.Visible;
			if (base.DesignMode)
			{
				this.Calendar.Visible = false;
				this.TimeView.Visible = false;
			}
			base.RenderChildren(writer);
			this.Calendar.Visible = visible;
			this.TimeView.Visible = visible2;
		}

		// Token: 0x0600A103 RID: 41219 RVA: 0x0023D028 File Offset: 0x0023B228
		protected override void AddControlComponents(HtmlTextWriter writer)
		{
			if (base.IsLightweightRendering)
			{
				if (!string.IsNullOrEmpty(this.DateInput.Label))
				{
					if (!string.IsNullOrEmpty(this.DateInput.LabelCssClass))
					{
						writer.AddAttribute("class", this.DateInput.LabelCssClass);
					}
					writer.AddAttribute("for", this.DateInput.ClientID);
					writer.AddAttribute("id", this.DateInput.ClientID + "_Label");
					writer.RenderBeginTag("label");
					writer.Write(this.DateInput.Label);
					writer.RenderEndTag();
				}
				if (this.DateInput.Visible)
				{
					this.DateInput.RenderControl(writer);
					return;
				}
			}
			else
			{
				if (this.DateInput.Visible)
				{
					writer.AddStyleAttribute("width", "100%");
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "rcInputCell");
					if (this.ShouldRenderAdditionalControls && base.Browser.IsBrowser("IE"))
					{
						writer.AddStyleAttribute(HtmlTextWriterStyle.PaddingRight, "4px");
					}
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					this.DateInput.RenderControl(writer);
					writer.RenderEndTag();
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				if (!this.isOnlyInputRendered())
				{
					this.DatePopupButton.RenderControl(writer);
				}
				this.Calendar.RenderControl(writer);
				writer.RenderEndTag();
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				if (!this.isOnlyInputRendered())
				{
					this.TimePopupButton.RenderControl(writer);
				}
				this.TimeView.RenderControl(writer);
				writer.RenderEndTag();
				this.AddAdditionalControlComponents(writer);
			}
		}

		// Token: 0x170032ED RID: 13037
		// (get) Token: 0x0600A104 RID: 41220 RVA: 0x0023D1C0 File Offset: 0x0023B3C0
		protected override bool ShouldRenderAdditionalControls
		{
			get
			{
				return this.Controls.Count > 5;
			}
		}

		// Token: 0x0600A105 RID: 41221 RVA: 0x0023D1D4 File Offset: 0x0023B3D4
		protected override void AddAdditionalControlComponents(HtmlTextWriter writer)
		{
			bool flag = false;
			foreach (object obj in this.Controls)
			{
				Control control = (Control)obj;
				if (!(control is RadDateInput) && !(control is RadCalendar) && !(control is CalendarPopupButton) && !(control is TimePopupButton) && !(control is RadTimeView))
				{
					if (!flag)
					{
						if (!base.DesignMode && (base.Browser.IsBrowser("Gecko") || base.Browser.IsBrowser("Firefox")))
						{
							writer.AddStyleAttribute(HtmlTextWriterStyle.Position, "relative");
							writer.AddStyleAttribute("outline", "none");
						}
						writer.RenderBeginTag(HtmlTextWriterTag.Td);
						flag = true;
					}
					control.RenderControl(writer);
				}
			}
			if (flag)
			{
				writer.RenderEndTag();
			}
		}

		// Token: 0x0600A106 RID: 41222 RVA: 0x0023D2BC File Offset: 0x0023B4BC
		protected internal override bool isOnlyInputRendered()
		{
			return !this.DatePopupButton.Visible && !this.TimePopupButton.Visible && this.Controls.Count == 5;
		}

		// Token: 0x0600A107 RID: 41223 RVA: 0x0023D2E8 File Offset: 0x0023B4E8
		protected override void DescribeProperties(IScriptDescriptor descriptor)
		{
			base.DescribeProperties(descriptor);
			descriptor.AddComponentProperty("timeView", (this.SharedTimeView != null) ? this.SharedTimeView.ClientID : this.TimeView.ClientID);
			descriptor.AddProperty("_timePopupControlID", this.TimePopupButton.ClientID);
			descriptor.AddScriptProperty("_TimePopupButtonSettings", string.Format("{{  ResolvedImageUrl : \"{0}\", ResolvedHoverImageUrl : \"{1}\"}}", this.TimePopupButton.ResolvedImageUrl, this.TimePopupButton.ResolvedHoverImageUrl));
			if (this != null && !(this is RadTimePicker))
			{
				string text = string.Format("{{ ShowAnimationDuration:{0},ShowAnimationType:{1},HideAnimationDuration:{2},HideAnimationType:{3}}}", new object[]
				{
					base.ShowAnimation.Duration,
					(int)base.ShowAnimation.Type,
					(this.AutoPostBackControl != AutoPostBackControl.None || base.SharedCalendar != null || this.SharedTimeView != null) ? 0 : base.HideAnimation.Duration,
					(int)base.HideAnimation.Type
				});
				descriptor.AddScriptProperty("_animationSettings", text);
			}
		}

		// Token: 0x0600A108 RID: 41224 RVA: 0x0023D3FF File Offset: 0x0023B5FF
		protected internal override void DescribeClientProperties(IScriptDescriptor descriptor)
		{
			base.DescribeProperty<object>(descriptor, "autoPostBackControl", this.AutoPostBackControl, Enum.Parse(typeof(AutoPostBackControl), "None"));
			base.DescribeClientProperties(descriptor);
		}

		// Token: 0x0600A109 RID: 41225 RVA: 0x0023D433 File Offset: 0x0023B633
		protected internal override void DescribeClientEvents(IScriptDescriptor descriptor)
		{
			base.DescribeClientEvents(descriptor);
		}

		// Token: 0x04002CF4 RID: 11508
		private TimePopupButton _popupButton;

		// Token: 0x04002CF5 RID: 11509
		private RadTimeView _timeView;

		// Token: 0x04002CF6 RID: 11510
		private static readonly object EventItemDataBound = new object();

		// Token: 0x04002CF7 RID: 11511
		private static readonly object EventItemCreated = new object();

		// Token: 0x04002CF8 RID: 11512
		private DateTimePickerStrings _localization;

		// Token: 0x04002CF9 RID: 11513
		private RadTimeView _sharedTimeView;

		// Token: 0x0200100B RID: 4107
		// (Invoke) Token: 0x0600A10C RID: 41228
		[SuppressMessage("Microsoft.Design", "CA1034:NestedTypesShouldNotBeVisible")]
		public delegate void TimeItemEventHandler(object sender, TimePickerEventArgs e);
	}
}
