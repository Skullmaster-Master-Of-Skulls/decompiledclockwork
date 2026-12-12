using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Licensing;
using Telerik.Web.UI.Calendar.Utils;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The RadTimeView control works only as a popup embedded in a <see cref="T:Telerik.Web.UI.RadTimePicker" /> or <see cref="T:Telerik.Web.UI.RadDateTimePicker" /> control. 
	/// The main reason to add a RadTimeView control from the toolbox to the Web page is when using it as a shared popup control.
	/// </summary>
	/// <summary>
	/// The RadTimeView control works only as a popup embedded in a <see cref="T:Telerik.Web.UI.RadTimePicker" /> or <see cref="T:Telerik.Web.UI.RadDateTimePicker" /> control. 
	/// The main reason to add a RadTimeView control from the toolbox to the Web page is when using it as a shared popup control.
	/// </summary>
	// Token: 0x0200100F RID: 4111
	[EmbeddedSkin("Calendar", "WebBlue", typeof(RadTimeView))]
	[EmbeddedSkin("Calendar", "Telerik", typeof(RadTimeView))]
	[EmbeddedSkin("Calendar", "Vista", typeof(RadTimeView))]
	[EmbeddedSkin("Calendar", "Web20", typeof(RadTimeView))]
	[EmbeddedSkin("Calendar", typeof(RadTimeView))]
	[EmbeddedSkin("Calendar", "Windows7", typeof(RadTimeView))]
	[ToolboxBitmap(typeof(RadTimeView), "Telerik.Web.UI.Calendar.png")]
	[ToolboxData("<{0}:RadTimeView Runat=\"server\"></{0}:RadTimeView>")]
	[TelerikToolboxCategory("Date/Color Picker")]
	[Designer("Telerik.Web.Design.RadTimeViewDesigner, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4")]
	[Description("Note that RadTimeView is not a stand-alone control. Use this class only when you need the SharedTimeView functionality for RadDateTimePicker / RadTimePicker.")]
	[ClientScriptResource("Telerik.Web.UI.RadTimeView", "Telerik.Web.UI.Calendar.RadTimeViewScripts.js")]
	[LightweightRendering]
	[LicenseProvider(typeof(TelerikLicenseProvider))]
	[EmbeddedSkin("Calendar", "Black", typeof(RadTimeView))]
	[EmbeddedSkin("Calendar", "Default", typeof(RadTimeView))]
	[EmbeddedSkin("Calendar", "Office2007", typeof(RadTimeView))]
	[EmbeddedSkin("Calendar", "Outlook", typeof(RadTimeView))]
	[EmbeddedSkin("Calendar", "Simple", typeof(RadTimeView))]
	[EmbeddedSkin("Calendar", "Sunset", typeof(RadTimeView))]
	public class RadTimeView : RadWebControl, INamingContainer, ICustomTypeDescriptor
	{
		/// <summary>Gets a data bound list control that displays items using templates.</summary>
		// Token: 0x170032FB RID: 13051
		// (get) Token: 0x0600A132 RID: 41266 RVA: 0x0023DB44 File Offset: 0x0023BD44
		[NotifyParentProperty(true)]
		[Browsable(false)]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public DataList DataList
		{
			get
			{
				if (this.dataList == null)
				{
					this.dataList = new TimeDataList();
				}
				this.EnsureChildControls();
				return this.dataList;
			}
		}

		/// <summary>
		/// Gets or sets DataList ReapeatDirection
		/// </summary>
		// Token: 0x170032FC RID: 13052
		// (get) Token: 0x0600A133 RID: 41267 RVA: 0x0023DB65 File Offset: 0x0023BD65
		// (set) Token: 0x0600A134 RID: 41268 RVA: 0x0023DB72 File Offset: 0x0023BD72
		[DefaultValue(RepeatDirection.Horizontal)]
		[NotifyParentProperty(true)]
		[Browsable(true)]
		public RepeatDirection RenderDirection
		{
			get
			{
				return this.DataList.RepeatDirection;
			}
			set
			{
				this.DataList.RepeatDirection = value;
			}
		}

		/// <summary>
		/// Gets or sets the enable client side navigation with keyboard.
		/// </summary>
		/// <value>The enable client side navigation with keyboard.</value>
		// Token: 0x170032FD RID: 13053
		// (get) Token: 0x0600A135 RID: 41269 RVA: 0x0023DB80 File Offset: 0x0023BD80
		// (set) Token: 0x0600A136 RID: 41270 RVA: 0x0023DBA9 File Offset: 0x0023BDA9
		[Description("Enable client side navigation with keyboard")]
		[DefaultValue(false)]
		public bool EnableKeyboardNavigation
		{
			get
			{
				object obj = this.ViewState["EnableKeyboardNavigation"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["EnableKeyboardNavigation"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the custom time values to be displayed in the time picker
		/// <value>
		/// Allowed objects are: array of strings, array of DateTime objects, array of TimeSpan values;
		/// Allowed values should fall between 00:00:00 and 23:59:59 to specify the time of the day
		/// </value>
		/// </summary>
		// Token: 0x170032FE RID: 13054
		// (get) Token: 0x0600A137 RID: 41271 RVA: 0x0023DBC1 File Offset: 0x0023BDC1
		// (set) Token: 0x0600A138 RID: 41272 RVA: 0x0023DBD3 File Offset: 0x0023BDD3
		[Browsable(false)]
		public object CustomTimeValues
		{
			get
			{
				return this.ViewState["ctv"];
			}
			set
			{
				if (value is string[] || value is DateTime[] || value is TimeSpan[])
				{
					this.ViewState["ctv"] = value;
					return;
				}
				throw new NotSupportedException("Only string arrays, DateTime arrays and TimeSpan arrays are supported");
			}
		}

		/// <summary>
		///  Gets or sets a value indicating whether the TimeView should use client time zone offset for the values bound to a custom collection.
		/// </summary>
		/// <remarks>
		/// Setting this property to true will make the timeview to convert its values from UTC to the current user time zone.
		/// </remarks>
		/// <value>
		/// The default value is <strong>false</strong>.
		/// </value>
		// Token: 0x170032FF RID: 13055
		// (get) Token: 0x0600A139 RID: 41273 RVA: 0x0023DC09 File Offset: 0x0023BE09
		// (set) Token: 0x0600A13A RID: 41274 RVA: 0x0023DC34 File Offset: 0x0023BE34
		[DefaultValue(false)]
		[NotifyParentProperty(true)]
		[Description("Gets or sets a value indicating whether the TimeView should use client time zone offset for the values bound to a custom collection")]
		[Category("Behavior")]
		protected virtual bool UseClientTimeOffset
		{
			get
			{
				return this.ViewState["UseClientTimeOffset"] != null && (bool)this.ViewState["UseClientTimeOffset"];
			}
			set
			{
				this.ViewState["UseClientTimeOffset"] = value;
			}
		}

		/// <summary>
		/// When set to true enables support for WAI-ARIA
		/// </summary>
		// Token: 0x17003300 RID: 13056
		// (get) Token: 0x0600A13B RID: 41275 RVA: 0x0023DC4C File Offset: 0x0023BE4C
		// (set) Token: 0x0600A13C RID: 41276 RVA: 0x0023DC6D File Offset: 0x0023BE6D
		[DefaultValue(false)]
		[Description("When set to true enables support for WAI-ARIA")]
		[Category("Behavior")]
		public bool EnableAriaSupport
		{
			get
			{
				return (bool)(this.ViewState["EnableAriaSupport"] ?? false);
			}
			set
			{
				this.ViewState["EnableAriaSupport"] = value;
			}
		}

		/// <summary>Gets or sets the template for alternating time cells in the RadTimeView.</summary>
		/// <remarks>
		/// 	<para>Use the <strong>AlternatingTimeTemplate</strong> property to control the
		///     contents of alternating items in the <strong>RadTimeView</strong> control. The
		///     appearance of alternating time cells is controlled by the
		///     <strong>AlternatingTimeStyle</strong> property.</para>
		/// 	<para>To specify a template for the alternating time cells, place the
		///     &lt;AlternatingTimeTemplate&gt; tags between the opening and closing tags of the
		///     <strong>RadTimeView</strong> control. You can then list the contents of the
		///     template between the opening and closing &lt;AlternatingTimeTemplate&gt;
		///     tags.</para>
		/// </remarks>
		/// <example>
		/// 	<para>The following code example demonstrates how to use the
		///     <strong>AlternatingTimeTemplate</strong> property to control the contents of
		///     alternating items in the <strong>RadTimeView</strong> control.</para>
		/// 	<div class="LanguageSpecific" name="Code_VB">
		/// 		<table class="CodeContainerTable" cellspacing="0" cellpadding="0" border="0">
		/// 			<tbody>
		/// 				<tr>
		/// 					<td nowrap="nowrap"></td>
		/// 				</tr>
		/// 			</tbody>
		/// 		</table>
		/// 	</div>
		/// 	<code title="[New Example]">
		/// &lt;%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %&gt;
		///
		/// &lt;%@ Register Assembly="RadCalendar.Net2" Namespace="Telerik.WebControls" TagPrefix="radCln" %&gt;
		///
		/// &lt;!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd"&gt;
		///
		/// &lt;html xmlns="http://www.w3.org/1999/xhtml" &gt;
		/// &lt;head runat="server"&gt;
		///     &lt;title&gt;Untitled Page&lt;/title&gt;
		/// &lt;/head&gt;
		/// &lt;body&gt;
		///     &lt;form id="form1" runat="server"&gt;
		///     &lt;div&gt;
		///         &lt;radCln:RadTimePicker
		///             ID="RadTimePicker1"
		///             runat="server"&gt;
		///             &lt;TimeView&gt;
		///                 &lt;AlternatingTimeTemplate&gt;
		///                     &lt;input type="button" id="button1" value='&lt;%# DataBinder.Eval(((DataListItem)Container).DataItem, "time", "{0:t}") %&gt;' /&gt;
		///                 &lt;/AlternatingTimeTemplate&gt;
		///             &lt;/TimeView&gt;
		///         &lt;/radCln:RadTimePicker&gt;
		///     &lt;/div&gt;
		///     &lt;/form&gt;
		/// &lt;/body&gt;
		/// &lt;/html&gt;
		///     </code>
		/// </example>
		// Token: 0x17003301 RID: 13057
		// (get) Token: 0x0600A13D RID: 41277 RVA: 0x0023DC85 File Offset: 0x0023BE85
		// (set) Token: 0x0600A13E RID: 41278 RVA: 0x0023DC92 File Offset: 0x0023BE92
		[Browsable(false)]
		[DefaultValue(typeof(ITemplate), "")]
		[Description("Control template")]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ITemplate AlternatingTimeTemplate
		{
			get
			{
				return this.DataList.AlternatingItemTemplate;
			}
			set
			{
				this.DataList.AlternatingItemTemplate = value;
			}
		}

		/// <summary>
		/// Gets or sets the template for the footer section of the
		/// <strong>RadTimeView</strong> control.
		/// </summary>
		/// <remarks>
		/// 	<para>To specify a template for the footer section, place the
		///     &lt;FooterTemplate&gt; tags between the opening and closing tags of the
		///     <strong>RadTimeView</strong> control. You can then list the contents of the
		///     template between the opening and closing &lt;FooterTemplate&gt; tags.</para>
		/// 	<para>The ShowFooter property must be set to true for this property to be
		///     visible.</para>
		/// </remarks>
		/// <example>
		/// 	<para>The following code example demonstrates how to use the
		///     <strong>FooterTemplate</strong> property to control the contents of the footer
		///     section of the <strong>RadTimeView</strong> control.</para>
		/// 	<code title="[New Example]">
		/// &lt;%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %&gt;
		///
		/// &lt;%@ Register Assembly="RadCalendar.Net2" Namespace="Telerik.WebControls" TagPrefix="radCln" %&gt;
		///
		/// &lt;!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd"&gt;
		///
		/// &lt;html xmlns="http://www.w3.org/1999/xhtml" &gt;
		/// &lt;head runat="server"&gt;
		///     &lt;title&gt;Untitled Page&lt;/title&gt;
		/// &lt;/head&gt;
		/// &lt;body&gt;
		///     &lt;form id="form1" runat="server"&gt;
		///     &lt;div&gt;
		///         &lt;radCln:RadTimePicker
		///             ID="RadTimePicker1"
		///             runat="server"&gt;
		///             &lt;TimeView ShowFooter="true"&gt;
		///                 &lt;FooterTemplate&gt;
		///                     &lt;asp:Label ID="Label1" runat="server" Text="Footer"&gt;&lt;/asp:Label&gt;
		///                 &lt;/FooterTemplate&gt;
		///             &lt;/TimeView&gt;
		///         &lt;/radCln:RadTimePicker&gt;
		///     &lt;/div&gt;
		///     &lt;/form&gt;
		/// &lt;/body&gt;
		/// &lt;/html&gt;
		///     </code>
		/// </example>
		// Token: 0x17003302 RID: 13058
		// (get) Token: 0x0600A13F RID: 41279 RVA: 0x0023DCA0 File Offset: 0x0023BEA0
		// (set) Token: 0x0600A140 RID: 41280 RVA: 0x0023DCAD File Offset: 0x0023BEAD
		[Browsable(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Description("Control template")]
		[NotifyParentProperty(true)]
		[DefaultValue(typeof(ITemplate), "")]
		public ITemplate FooterTemplate
		{
			get
			{
				return this.DataList.FooterTemplate;
			}
			set
			{
				this.DataList.FooterTemplate = value;
			}
		}

		/// <summary>
		/// Gets or sets the template for the heading section of the RadTimeView
		/// control.
		/// </summary>
		/// <remarks>
		/// 	<para>Use the <strong>HeaderTemplate</strong> property to control the contents of
		///     the heading section. The appearance of the header section is controlled by the
		///     <strong>HeaderStyle</strong> property.</para>
		/// 	<para>To specify a template for the heading section, place the
		///     &lt;HeadingTemplate&gt; tags between the opening and closing tags of the
		///     <strong>RadTimeView</strong> control. You can then list the contents of the
		///     template between the opening and closing &lt;HeadingTemplate&gt; tags.</para>
		/// 	<para>The ShowHeader property must be set to true for this property to be
		///     visible.</para>
		/// </remarks>
		/// <example>
		///     The following code example demonstrates how to use the
		///     <strong>HeaderTemplate</strong> property to control the contents of the heading
		///     section of the <strong>RadTimeView</strong> control.
		///     <code title="[New Example]">
		/// &lt;%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %&gt;
		///
		/// &lt;%@ Register Assembly="RadCalendar.Net2" Namespace="Telerik.WebControls" TagPrefix="radCln" %&gt;
		///
		/// &lt;!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd"&gt;
		///
		/// &lt;html xmlns="http://www.w3.org/1999/xhtml" &gt;
		/// &lt;head runat="server"&gt;
		///     &lt;title&gt;Untitled Page&lt;/title&gt;
		/// &lt;/head&gt;
		/// &lt;body&gt;
		///     &lt;form id="form1" runat="server"&gt;
		///     &lt;div&gt;
		///         &lt;radCln:RadTimePicker
		///             ID="RadTimePicker1"
		///             runat="server"&gt;
		///             &lt;TimeView&gt;
		///                 &lt;HeaderTemplate&gt;
		///                     &lt;asp:Label ID="Label1" runat="server" Text="Header"&gt;&lt;/asp:Label&gt;
		///                 &lt;/HeaderTemplate&gt;
		///             &lt;/TimeView&gt;
		///         &lt;/radCln:RadTimePicker&gt;
		///     &lt;/div&gt;
		///     &lt;/form&gt;
		/// &lt;/body&gt;
		/// &lt;/html&gt;
		///     </code>
		/// </example>
		// Token: 0x17003303 RID: 13059
		// (get) Token: 0x0600A141 RID: 41281 RVA: 0x0023DCBB File Offset: 0x0023BEBB
		// (set) Token: 0x0600A142 RID: 41282 RVA: 0x0023DCC8 File Offset: 0x0023BEC8
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[DefaultValue(typeof(ITemplate), "")]
		[Description("Control template")]
		[Browsable(false)]
		[NotifyParentProperty(true)]
		public ITemplate HeaderTemplate
		{
			get
			{
				return this.DataList.HeaderTemplate;
			}
			set
			{
				this.DataList.HeaderTemplate = value;
			}
		}

		/// <summary>
		/// Gets or sets the template for the heading section of the RadTimeView
		/// control.
		/// </summary>
		/// <remarks>
		/// 	<para>Use the <strong>HeaderTemplate</strong> property to control the contents of
		///     the heading section. The appearance of the header section is controlled by the
		///     <strong>HeaderStyle</strong> property.</para>
		/// 	<para>To specify a template for the heading section, place the
		///     &lt;HeadingTemplate&gt; tags between the opening and closing tags of the
		///     <strong>RadTimeView</strong> control. You can then list the contents of the
		///     template between the opening and closing &lt;HeadingTemplate&gt; tags.</para>
		/// 	<para>The ShowHeader property must be set to true for this property to be
		///     visible.</para>
		/// </remarks>
		/// <example>
		///     The following code example demonstrates how to use the
		///     <strong>HeaderTemplate</strong> property to control the contents of the heading
		///     section of the <strong>RadTimeView</strong> control.
		///     <code title="[New Example]">
		/// &lt;%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %&gt;
		///
		/// &lt;%@ Register Assembly="RadCalendar.Net2" Namespace="Telerik.WebControls" TagPrefix="radCln" %&gt;
		///
		/// &lt;!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd"&gt;
		///
		/// &lt;html xmlns="http://www.w3.org/1999/xhtml" &gt;
		/// &lt;head runat="server"&gt;
		///     &lt;title&gt;Untitled Page&lt;/title&gt;
		/// &lt;/head&gt;
		/// &lt;body&gt;
		///     &lt;form id="form1" runat="server"&gt;
		///     &lt;div&gt;
		///         &lt;radCln:RadTimePicker
		///             ID="RadTimePicker1"
		///             runat="server"&gt;
		///             &lt;TimeView&gt;
		///                 &lt;HeaderTemplate&gt;
		///                     &lt;asp:Label ID="Label1" runat="server" Text="Header"&gt;&lt;/asp:Label&gt;
		///                 &lt;/HeaderTemplate&gt;
		///             &lt;/TimeView&gt;
		///         &lt;/radCln:RadTimePicker&gt;
		///     &lt;/div&gt;
		///     &lt;/form&gt;
		/// &lt;/body&gt;
		/// &lt;/html&gt;
		///     </code>
		/// </example>
		// Token: 0x17003304 RID: 13060
		// (get) Token: 0x0600A143 RID: 41283 RVA: 0x0023DCD6 File Offset: 0x0023BED6
		// (set) Token: 0x0600A144 RID: 41284 RVA: 0x0023DCE3 File Offset: 0x0023BEE3
		[Description("Control template")]
		[Browsable(false)]
		[DefaultValue(typeof(ITemplate), "")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[NotifyParentProperty(true)]
		public ITemplate TimeTemplate
		{
			get
			{
				return this.DataList.ItemTemplate;
			}
			set
			{
				this.DataList.ItemTemplate = value;
			}
		}

		// Token: 0x17003305 RID: 13061
		// (get) Token: 0x0600A145 RID: 41285 RVA: 0x0023DCF1 File Offset: 0x0023BEF1
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return this.tagKey;
			}
		}

		/// <summary>
		/// Gets or sets the foreground color (typically the color of the text) of the
		/// <strong>RadTimeView</strong> control.
		/// </summary>
		/// <value>
		/// A System.Drawing.Color that represents the foreground color of the control. The
		/// default is Color.Empty.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>ForeColor</strong> property to specify the foreground color
		///     of the <strong>RadTimeView</strong> control. The foreground color is usually the
		///     color of the text. This property will render on browsers earlier than Microsoft
		///     Internet Explorer version 4.</para>
		/// 	<para>Note: On browsers that do not support styles, this property is rendered as a
		///     FONT element.</para>
		/// </remarks>
		/// <notes>
		/// On browsers that do not support styles, this property is rendered as a FONT
		/// element.
		/// </notes>
		// Token: 0x17003306 RID: 13062
		// (get) Token: 0x0600A146 RID: 41286 RVA: 0x0023DCF9 File Offset: 0x0023BEF9
		// (set) Token: 0x0600A147 RID: 41287 RVA: 0x0023DD06 File Offset: 0x0023BF06
		[NotifyParentProperty(true)]
		public override Color ForeColor
		{
			get
			{
				return this.DataList.ForeColor;
			}
			set
			{
				this.DataList.ForeColor = value;
			}
		}

		/// <summary>
		/// Gets or sets the background color of the <strong>RadTimeView</strong>
		/// control.
		/// </summary>
		/// <remarks>
		/// 	<para>Use the <strong>BackColor</strong> property to specify the background color
		///     of the <strong>RadTimeView</strong> control. This property is set using a
		///     System.Drawing.Color object.</para>
		/// 	<para>In general, only controls that render as a &lt;table&gt; tag can display a
		///     background color in HTML 3.2, whereas almost any control can in HTML 4.0.</para>
		/// 	<para>For controls that render as a &lt;span&gt; tag (including Label, all
		///     validation controls, and list controls with their RepeatLayout property set to
		///     RepeatLayout.Flow), this property will work in Microsoft Internet Explorer version
		///     5 or later, but not for Microsoft Internet Explorer version 4.</para>
		/// </remarks>
		// Token: 0x17003307 RID: 13063
		// (get) Token: 0x0600A148 RID: 41288 RVA: 0x0023DD14 File Offset: 0x0023BF14
		// (set) Token: 0x0600A149 RID: 41289 RVA: 0x0023DD21 File Offset: 0x0023BF21
		[NotifyParentProperty(true)]
		public override Color BackColor
		{
			get
			{
				return this.DataList.BackColor;
			}
			set
			{
				this.DataList.BackColor = value;
			}
		}

		/// <summary>Gets or sets the border color of the <strong>RadTimeView</strong> control.</summary>
		/// <remarks>
		/// Use the <strong>BorderColor</strong> property to specify the border color of the
		/// <strong>RadTimeView</strong> control. This property is set using a System.Drawing.Color
		/// object.
		/// </remarks>
		/// <value>
		/// A System.Drawing.Color that represents the border color of the control. The
		/// default is Color.Empty, which indicates that this property is not set.
		/// </value>
		// Token: 0x17003308 RID: 13064
		// (get) Token: 0x0600A14A RID: 41290 RVA: 0x0023DD2F File Offset: 0x0023BF2F
		// (set) Token: 0x0600A14B RID: 41291 RVA: 0x0023DD3C File Offset: 0x0023BF3C
		[NotifyParentProperty(true)]
		public override Color BorderColor
		{
			get
			{
				return this.DataList.BorderColor;
			}
			set
			{
				this.DataList.BorderColor = value;
			}
		}

		/// <summary>Gets or sets the border style of the <strong>RadTimeView</strong> control.</summary>
		/// <value>
		/// One of the <strong>BorderStyle</strong> enumeration values. The default is
		/// <strong>NotSet</strong>.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>BorderStyle</strong> property to specify the border style for
		///     the <strong>RadTimeView</strong> control. This property is set using one of the
		///     <strong>BorderStyle</strong> enumeration values. The following table lists the
		///     possible values.</para>
		/// 	<para>
		/// 		<list type="table">
		/// 			<item>
		/// 				<term><strong>Border Style</strong></term>
		/// 				<description><strong>Description</strong></description>
		/// 			</item>
		/// 			<item>
		/// 				<term>NotSet</term>
		/// 				<description>The border style is not set.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>None</term>
		/// 				<description>No border</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>Dotted</term>
		/// 				<description>A dotted line border.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>Dashed</term>
		/// 				<description>A dashed line border.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>Solid</term>
		/// 				<description>A solid line border.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>Double</term>
		/// 				<description>A solid double line border.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>Groove</term>
		/// 				<description>A grooved border for a sunken border
		///                 appearance.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>Ridge</term>
		/// 				<description>A ridged border for a raised border
		///                 appearance.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>Inset</term>
		/// 				<description>An inset border for a sunken control
		///                 appearance.</description>
		/// 			</item>
		/// 		</list>
		/// 	</para>
		/// 	<para>Note: This property will not render on some browsers.</para>
		/// </remarks>
		// Token: 0x17003309 RID: 13065
		// (get) Token: 0x0600A14C RID: 41292 RVA: 0x0023DD4A File Offset: 0x0023BF4A
		// (set) Token: 0x0600A14D RID: 41293 RVA: 0x0023DD57 File Offset: 0x0023BF57
		[NotifyParentProperty(true)]
		public override BorderStyle BorderStyle
		{
			get
			{
				return this.DataList.BorderStyle;
			}
			set
			{
				this.DataList.BorderStyle = value;
			}
		}

		/// <summary>Gets or sets the border width of the <strong>RadTimeView</strong> control.</summary>
		/// <value>
		/// A Unit that represents the border width of a RadTimeView control. The default
		/// value is Unit.Empty, which indicates that this property is not set.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>BorderWidth</strong> property to specify a border width for a
		///     control.</para>
		/// 	<para>This property is set with a Unit object. If the Value property of the Unit
		///     contains a negative number, an exception is thrown.</para>
		/// </remarks>
		// Token: 0x1700330A RID: 13066
		// (get) Token: 0x0600A14E RID: 41294 RVA: 0x0023DD65 File Offset: 0x0023BF65
		// (set) Token: 0x0600A14F RID: 41295 RVA: 0x0023DD72 File Offset: 0x0023BF72
		[NotifyParentProperty(true)]
		public override Unit BorderWidth
		{
			get
			{
				return this.DataList.BorderWidth;
			}
			set
			{
				this.DataList.BorderWidth = value;
			}
		}

		/// <summary>
		/// Gets or sets the cascading style sheet (CSS) class rendered by the
		/// <strong>RadTimeView</strong> on the client.
		/// </summary>
		/// <value>
		/// The CSS class rendered by the <strong>RadTimeView</strong> control on the client.
		/// The default is String.Empty.
		/// </value>
		/// <remarks>
		/// 	<para>Use the CssClass property to specify the CSS class to render on the client
		///     for the <strong>RadTimeView</strong> control. This property will render on browsers
		///     for all controls. It will always be rendered as the class attribute, regardless of
		///     the browser.</para>
		/// 	<para>For example, suppose you have the following <strong>RadTimeVeiw</strong>
		///     control declaration:</para>
		/// 	<para>&lt;asp:TextBox id="TextBox1" ForeColor="Red" CssClass="class1" /&gt;</para>
		/// 	<para>The following HTML is rendered on the client for the previous
		///     <strong>RadTimeView</strong> control declaration:</para>
		/// </remarks>
		// Token: 0x1700330B RID: 13067
		// (get) Token: 0x0600A150 RID: 41296 RVA: 0x0023DD80 File Offset: 0x0023BF80
		// (set) Token: 0x0600A151 RID: 41297 RVA: 0x0023DD8D File Offset: 0x0023BF8D
		[NotifyParentProperty(true)]
		public override string CssClass
		{
			get
			{
				return this.DataList.CssClass;
			}
			set
			{
				this.DataList.CssClass = value;
			}
		}

		/// <summary>Gets or sets the height of the <strong>RadTimeView</strong> control.</summary>
		/// <value>
		/// 	<para>A Unit that represents the height of the <strong>RadTimeView</strong>
		///     control. The default is Empty.</para>
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>Height</strong> property to specify the height of the
		///     <strong>RadTimeView</strong> control.</para>
		/// </remarks>
		// Token: 0x1700330C RID: 13068
		// (get) Token: 0x0600A152 RID: 41298 RVA: 0x0023DD9B File Offset: 0x0023BF9B
		// (set) Token: 0x0600A153 RID: 41299 RVA: 0x0023DDA8 File Offset: 0x0023BFA8
		[NotifyParentProperty(true)]
		public override Unit Height
		{
			get
			{
				return this.DataList.Height;
			}
			set
			{
				this.DataList.Height = value;
			}
		}

		/// <summary>Gets or sets the width of the <strong>RadTimeView</strong> control.</summary>
		/// <value>
		/// A Unit that represents the width of the <strong>RadTimeView</strong> control. The
		/// default is Empty.
		/// </value>
		/// <remarks>
		/// Use the <strong>Width</strong> property to specify the width of the
		/// <strong>RadTimeView</strong> control.
		/// </remarks>
		// Token: 0x1700330D RID: 13069
		// (get) Token: 0x0600A154 RID: 41300 RVA: 0x0023DDB6 File Offset: 0x0023BFB6
		// (set) Token: 0x0600A155 RID: 41301 RVA: 0x0023DDC3 File Offset: 0x0023BFC3
		[NotifyParentProperty(true)]
		public override Unit Width
		{
			get
			{
				return this.DataList.Width;
			}
			set
			{
				this.DataList.Width = value;
			}
		}

		/// <summary>
		/// Gets the font properties associated with the <strong>RadTimeView</strong>
		/// control.
		/// </summary>
		/// <value>A FontInfo that represents the font properties of the Web server control.</value>
		/// <remarks>
		/// Use the Font property to specify the font properties of the
		/// <strong>RadTimeView</strong> control. This property includes subproperties that can be
		/// accessed declaratively in the form of Property-Subproperty (for example Font-Bold) or
		/// programmatically in the form of Property.Subproperty (for example Font.Bold).
		/// </remarks>
		// Token: 0x1700330E RID: 13070
		// (get) Token: 0x0600A156 RID: 41302 RVA: 0x0023DDD1 File Offset: 0x0023BFD1
		[NotifyParentProperty(true)]
		public override FontInfo Font
		{
			get
			{
				return this.DataList.Font;
			}
		}

		/// <summary>
		/// Gets or sets the access key.
		/// </summary>
		/// <value>The access key.</value>
		// Token: 0x1700330F RID: 13071
		// (get) Token: 0x0600A157 RID: 41303 RVA: 0x0023DDDE File Offset: 0x0023BFDE
		// (set) Token: 0x0600A158 RID: 41304 RVA: 0x0023DDE6 File Offset: 0x0023BFE6
		[NotifyParentProperty(true)]
		public override string AccessKey
		{
			get
			{
				return base.AccessKey;
			}
			set
			{
				base.AccessKey = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether the Web server control is enabled.
		/// </summary>
		/// <returns>true if control is enabled; otherwise, false. The default is true.</returns>
		/// <value></value>
		// Token: 0x17003310 RID: 13072
		// (get) Token: 0x0600A159 RID: 41305 RVA: 0x0023DDEF File Offset: 0x0023BFEF
		// (set) Token: 0x0600A15A RID: 41306 RVA: 0x0023DDF7 File Offset: 0x0023BFF7
		[NotifyParentProperty(true)]
		public override bool Enabled
		{
			get
			{
				return base.Enabled;
			}
			set
			{
				base.Enabled = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether themes apply to this control.
		/// </summary>
		/// <returns>true to use themes; otherwise, false. The default is true. </returns>
		/// <exception cref="T:System.InvalidOperationException">The Page_PreInit event has
		/// already occurred.- or -The control has already been added to the Controls collection.
		/// </exception>
		/// <value></value>
		// Token: 0x17003311 RID: 13073
		// (get) Token: 0x0600A15B RID: 41307 RVA: 0x0023DE00 File Offset: 0x0023C000
		// (set) Token: 0x0600A15C RID: 41308 RVA: 0x0023DE08 File Offset: 0x0023C008
		[NotifyParentProperty(true)]
		public override bool EnableTheming
		{
			get
			{
				return base.EnableTheming;
			}
			set
			{
				base.EnableTheming = value;
			}
		}

		/// <summary>Gets or sets the skin to apply to the control.</summary>
		/// <returns>The name of the skin to apply to the control. The default is <see cref="F:System.String.Empty" />.
		/// </returns>
		/// <exception cref="T:System.ArgumentException">The skin specified in the <see cref="P:System.Web.UI.WebControls.WebControl.SkinID" />
		/// property does not exist in the theme.</exception>
		// Token: 0x17003312 RID: 13074
		// (get) Token: 0x0600A15D RID: 41309 RVA: 0x0023DE11 File Offset: 0x0023C011
		// (set) Token: 0x0600A15E RID: 41310 RVA: 0x0023DE19 File Offset: 0x0023C019
		[NotifyParentProperty(true)]
		public override string SkinID
		{
			get
			{
				return base.SkinID;
			}
			set
			{
				base.SkinID = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether the server control persists
		/// its view state, and the view state of any child controls it contains, to the
		/// requesting client.
		/// </summary>
		/// <returns>true if the server control maintains its view state; otherwise false.
		/// The default is true.</returns>
		/// <value></value>
		// Token: 0x17003313 RID: 13075
		// (get) Token: 0x0600A15F RID: 41311 RVA: 0x0023DE22 File Offset: 0x0023C022
		// (set) Token: 0x0600A160 RID: 41312 RVA: 0x0023DE2A File Offset: 0x0023C02A
		[NotifyParentProperty(true)]
		public override bool EnableViewState
		{
			get
			{
				return base.EnableViewState;
			}
			set
			{
				base.EnableViewState = value;
			}
		}

		/// <summary>
		/// Gets or sets the tab index of the Web server control.
		/// </summary>
		/// <returns>The tab index of the Web server control. The default is 0, which indicates
		/// that this property is not set.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified tab index
		/// is not between -32768 and 32767. </exception>
		/// <value></value>
		// Token: 0x17003314 RID: 13076
		// (get) Token: 0x0600A161 RID: 41313 RVA: 0x0023DE33 File Offset: 0x0023C033
		// (set) Token: 0x0600A162 RID: 41314 RVA: 0x0023DE3B File Offset: 0x0023C03B
		[NotifyParentProperty(true)]
		public override short TabIndex
		{
			get
			{
				return base.TabIndex;
			}
			set
			{
				base.TabIndex = value;
			}
		}

		/// <summary>
		/// Gets or sets the text displayed when the mouse pointer hovers over the
		/// Web server control.
		/// </summary>
		/// <returns>The text displayed when the mouse pointer hovers over the Web server
		/// control. The default is <see cref="F:System.String.Empty" />.</returns>
		/// <value></value>
		// Token: 0x17003315 RID: 13077
		// (get) Token: 0x0600A163 RID: 41315 RVA: 0x0023DE44 File Offset: 0x0023C044
		// (set) Token: 0x0600A164 RID: 41316 RVA: 0x0023DE4C File Offset: 0x0023C04C
		[NotifyParentProperty(true)]
		public override string ToolTip
		{
			get
			{
				return base.ToolTip;
			}
			set
			{
				base.ToolTip = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether a server control is rendered
		/// as UI on the page.</summary>
		/// <returns>true if the control is visible on the page; otherwise false.</returns>
		// Token: 0x17003316 RID: 13078
		// (get) Token: 0x0600A165 RID: 41317 RVA: 0x0023DE55 File Offset: 0x0023C055
		// (set) Token: 0x0600A166 RID: 41318 RVA: 0x0023DE5D File Offset: 0x0023C05D
		[NotifyParentProperty(true)]
		public override bool Visible
		{
			get
			{
				return base.Visible;
			}
			set
			{
				base.Visible = value;
			}
		}

		/// <summary>Gets or sets default path for the grid images when EnableEmbeddedSkins is set to false.</summary>
		/// <value>A string containing the path for the grid images. The default is string.Empty.</value>
		/// <remarks>
		/// <para>
		///
		/// </para>
		/// </remarks>
		// Token: 0x17003317 RID: 13079
		// (get) Token: 0x0600A167 RID: 41319 RVA: 0x0023DE66 File Offset: 0x0023C066
		// (set) Token: 0x0600A168 RID: 41320 RVA: 0x0023DE95 File Offset: 0x0023C095
		internal string ImagesPath
		{
			get
			{
				if (this.ViewState["ImagesPath"] == null)
				{
					return "";
				}
				return (string)this.ViewState["ImagesPath"];
			}
			set
			{
				this.ViewState["ImagesPath"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value that specifies whether the border between the cells of the
		/// <strong>RadTimeView</strong> control is displayed.
		/// </summary>
		/// <value>
		/// One of the <strong>GridLines</strong> enumeration values. The default is
		/// Both.
		/// </value>
		/// <requirements>
		/// Use the <strong>GridLines</strong> property to specify whether the border between
		/// the cells of the data list control is displayed. This property is set with one of the
		/// <strong>GridLines</strong> enumeration values.
		/// </requirements>
		// Token: 0x17003318 RID: 13080
		// (get) Token: 0x0600A169 RID: 41321 RVA: 0x0023DEA8 File Offset: 0x0023C0A8
		// (set) Token: 0x0600A16A RID: 41322 RVA: 0x0023DEB5 File Offset: 0x0023C0B5
		[NotifyParentProperty(true)]
		[Bindable(true)]
		[Category("Appearance")]
		[DefaultValue(typeof(GridLines), "None")]
		[Description("Settings for grid lines between cells.")]
		public virtual GridLines GridLines
		{
			get
			{
				return this.DataList.GridLines;
			}
			set
			{
				this.DataList.GridLines = value;
			}
		}

		/// <summary>
		/// Gets or sets the header associated with the <strong>RadTimeView</strong>
		/// control.
		/// </summary>
		/// <value>Use <strong>HeaderText</strong> when UseAccessibleHeader is set to true</value>
		// Token: 0x17003319 RID: 13081
		// (get) Token: 0x0600A16B RID: 41323 RVA: 0x0023DEC3 File Offset: 0x0023C0C3
		// (set) Token: 0x0600A16C RID: 41324 RVA: 0x0023DEF2 File Offset: 0x0023C0F2
		[Category("Accessibility")]
		[Bindable(true)]
		[Localizable(true)]
		[DefaultValue("Time Picker")]
		[Description("The hetader associated with the control.")]
		[NotifyParentProperty(true)]
		public virtual string HeaderText
		{
			get
			{
				if (this.ViewState["HeaderText"] == null)
				{
					return "Time Picker";
				}
				return (string)this.ViewState["HeaderText"];
			}
			set
			{
				this.ViewState["HeaderText"] = value;
				this.defaultTimeHeaderTemplate.HeaderText = value;
			}
		}

		/// <summary>Gets or sets the alignment of the associated caption.</summary>
		// Token: 0x1700331A RID: 13082
		// (get) Token: 0x0600A16D RID: 41325 RVA: 0x0023DF11 File Offset: 0x0023C111
		// (set) Token: 0x0600A16E RID: 41326 RVA: 0x0023DF1E File Offset: 0x0023C11E
		[NotifyParentProperty(true)]
		[Bindable(true)]
		[Category("Accessibility")]
		[DefaultValue(typeof(TableCaptionAlign), "NotSet")]
		[Description("The alignemt of the associated caption.")]
		public virtual TableCaptionAlign CaptionAlign
		{
			get
			{
				return this.DataList.CaptionAlign;
			}
			set
			{
				this.DataList.CaptionAlign = value;
			}
		}

		/// <summary>
		/// Indicates that the control should use accessible header cells in its containing
		/// table control.
		/// </summary>
		// Token: 0x1700331B RID: 13083
		// (get) Token: 0x0600A16F RID: 41327 RVA: 0x0023DF2C File Offset: 0x0023C12C
		// (set) Token: 0x0600A170 RID: 41328 RVA: 0x0023DF39 File Offset: 0x0023C139
		[Category("Accessibility")]
		[Bindable(true)]
		[DefaultValue(typeof(bool), "True")]
		[Description("Indicates that the control should use accessible header cells in its containing table control.")]
		[NotifyParentProperty(true)]
		public virtual bool UseAccessibleHeader
		{
			get
			{
				return this.DataList.UseAccessibleHeader;
			}
			set
			{
				this.DataList.UseAccessibleHeader = value;
			}
		}

		/// <summary>
		/// Gets or sets the summary attribute for the RadTimeView.
		/// </summary>
		/// <remarks>
		/// Setting this property to empty string will force Telerik RadTimeView to not render summary attribute.
		/// </remarks>
		/// <value>
		/// The default value is <strong>"Table holding time picker for selecting time of day."</strong>.
		/// </value>
		// Token: 0x1700331C RID: 13084
		// (get) Token: 0x0600A171 RID: 41329 RVA: 0x0023DF47 File Offset: 0x0023C147
		// (set) Token: 0x0600A172 RID: 41330 RVA: 0x0023DF76 File Offset: 0x0023C176
		[DefaultValue("Table holding time picker for selecting time of day.")]
		[Category("Accessibility")]
		[NotifyParentProperty(true)]
		[Description("Gets or sets the summary attribute for the RadTimeView.")]
		[Localizable(true)]
		public virtual string Summary
		{
			get
			{
				if (this.ViewState["Summary"] == null)
				{
					return "Table holding time picker for selecting time of day.";
				}
				return (string)this.ViewState["Summary"];
			}
			set
			{
				this.ViewState["Summary"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the caption for the table RadTimeView.
		/// </summary>
		/// <remarks>
		/// Setting this property to empty string will force Telerik RadTimeView to not render caption tag.
		/// </remarks>
		/// <value>
		/// The default value is <strong>"RadTimeView"</strong>.
		/// </value>
		// Token: 0x1700331D RID: 13085
		// (get) Token: 0x0600A173 RID: 41331 RVA: 0x0023DF89 File Offset: 0x0023C189
		// (set) Token: 0x0600A174 RID: 41332 RVA: 0x0023DFB8 File Offset: 0x0023C1B8
		[DefaultValue("Time picker")]
		[Localizable(true)]
		[NotifyParentProperty(true)]
		[Description("Gets or sets the caption for the RadTimeView")]
		public virtual string Caption
		{
			get
			{
				if (this.ViewState["Caption"] == null)
				{
					return "Time picker";
				}
				return (string)this.ViewState["Caption"];
			}
			set
			{
				this.ViewState["Caption"] = value;
			}
		}

		/// <summary>
		/// Occurs on the client when an time sell in the <strong>RadTimeView</strong>
		/// control is selected.
		/// </summary>
		/// <value>The default value is String.Empty</value>
		/// <example>
		/// 	<para>The following example demonstrates how to attach the
		///     <strong>OnClientSelectedEvent</strong></para>
		/// 	<code title="[New Example]">
		/// &lt;%@ Page Language="C#" AutoEventWireup="true"  CodeFile="Default.aspx.cs" Inherits="_Default" %&gt;
		///
		/// &lt;%@ Register Assembly="RadCalendar.Net2" Namespace="Telerik.WebControls" TagPrefix="radCln" %&gt;
		///
		/// &lt;!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd"&gt;
		///
		/// &lt;html xmlns="http://www.w3.org/1999/xhtml" &gt;
		/// &lt;head runat="server"&gt;
		///     &lt;title&gt;Untitled Page&lt;/title&gt;
		///     &lt;script language="javascript"&gt;
		///     function ClientTimeSelected(sender, args)
		///     {   
		///         alert(args.oldTime);
		///         alert(args.newTime);                
		///     }
		///     &lt;/script&gt;
		/// &lt;/head&gt;
		/// &lt;body&gt;
		///     &lt;form id="form1" runat="server"&gt;
		///     &lt;div&gt;
		///         &lt;radCln:RadTimePicker  
		///             ID="RadTimePicker1" 
		///             runat="server"&gt;
		///             &lt;TimeView OnClientTimeSelected="ClientTimeSelected"&gt;
		///             &lt;/TimeView&gt;
		///         &lt;/radCln:RadTimePicker&gt;
		///     &lt;/div&gt;
		///     &lt;/form&gt;
		/// &lt;/body&gt;
		/// &lt;/html&gt;
		///     </code>
		/// </example>
		// Token: 0x1700331E RID: 13086
		// (get) Token: 0x0600A175 RID: 41333 RVA: 0x0023DFCB File Offset: 0x0023C1CB
		// (set) Token: 0x0600A176 RID: 41334 RVA: 0x0023DFFA File Offset: 0x0023C1FA
		[NotifyParentProperty(true)]
		[Bindable(true)]
		[Category("Appearance")]
		[DefaultValue(typeof(string), "")]
		[Description("Occurs on the client when an time sell in the RadTimeView control is selected.")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientControlEvent]
		[ClientPropertyName("clientTimeSelected")]
		public virtual string OnClientTimeSelected
		{
			get
			{
				if (this.ViewState["OnClientTimeSelected"] == null)
				{
					return string.Empty;
				}
				return (string)this.ViewState["OnClientTimeSelected"];
			}
			set
			{
				this.ViewState["OnClientTimeSelected"] = value;
			}
		}

		/// <summary>
		/// Occurs on the client when a time cell in <strong>RadTimeView</strong> is about to be selected
		/// </summary>
		/// <value>The default value is String.Empty</value>
		// Token: 0x1700331F RID: 13087
		// (get) Token: 0x0600A177 RID: 41335 RVA: 0x0023E00D File Offset: 0x0023C20D
		// (set) Token: 0x0600A178 RID: 41336 RVA: 0x0023E03C File Offset: 0x0023C23C
		[ClientPropertyName("clientTimeSelecting")]
		[NotifyParentProperty(true)]
		[Bindable(true)]
		[Category("Appearance")]
		[DefaultValue("")]
		[Description("Occurs on the client when a time cell in RadTimeView is about to be selected")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientControlEvent]
		public virtual string OnClientTimeSelecting
		{
			get
			{
				if (this.ViewState["OnClientTimeSelecting"] == null)
				{
					return string.Empty;
				}
				return (string)this.ViewState["OnClientTimeSelecting"];
			}
			set
			{
				this.ViewState["OnClientTimeSelecting"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the horizontal alignment of the <strong>RadTimeView</strong>
		/// control.
		/// </summary>
		/// <value>
		/// One of the <strong>HorizontalAlign</strong> enumeration values. The default is
		/// <strong>NotSet</strong>.
		/// </value>
		/// <remarks>
		/// Use the <strong>HorizontalAlign</strong> property to specify the horizontal
		/// alignment of the data list control within its container. This property is set with one
		/// of the <strong>HorizontalAlign</strong> enumeration values.
		/// </remarks>
		// Token: 0x17003320 RID: 13088
		// (get) Token: 0x0600A179 RID: 41337 RVA: 0x0023E04F File Offset: 0x0023C24F
		// (set) Token: 0x0600A17A RID: 41338 RVA: 0x0023E05C File Offset: 0x0023C25C
		[Bindable(true)]
		[NotifyParentProperty(true)]
		[Category("Layout")]
		[DefaultValue(typeof(HorizontalAlign), "NotSet")]
		[Description("The horizontal aligment of the control.")]
		public virtual HorizontalAlign HorizontalAlign
		{
			get
			{
				return this.DataList.HorizontalAlign;
			}
			set
			{
				this.DataList.HorizontalAlign = value;
			}
		}

		/// <summary>
		/// Gets or sets the amount of space between the contents of the cell and the cell's
		/// border.
		/// </summary>
		/// <value>
		/// The distance (in pixels) between the contents of a cell and the cell's border.
		/// The default is -1, which indicates that this property is not set.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>CellPadding</strong> property to control the spacing between
		///     the contents of a cell and the cell's border. The padding amount specified is added
		///     to all four sides of a cell.</para>
		/// 	<para>All cells in the same column of a data listing control share the same cell
		///     width. Therefore, if the content of one cell is longer than the content of other
		///     cells in the same column, the padding amount is applied to the widest cell. All
		///     other cells in the column are also set with this cell width.</para>
		/// 	<para>Similarly, all cells in the same row share the same height. The padding
		///     amount is applied to the height of the tallest cell in the row. All other cells in
		///     the same row are set with this cell height. Individual cell sizes cannot be
		///     specified.</para>
		/// 	<para>The value of this property is stored in view state.</para>
		/// </remarks>
		// Token: 0x17003321 RID: 13089
		// (get) Token: 0x0600A17B RID: 41339 RVA: 0x0023E06A File Offset: 0x0023C26A
		// (set) Token: 0x0600A17C RID: 41340 RVA: 0x0023E077 File Offset: 0x0023C277
		[NotifyParentProperty(true)]
		[Bindable(true)]
		[Category("Layout")]
		[DefaultValue(typeof(int), "-1")]
		[Description("The padding within cells.")]
		public virtual int CellPadding
		{
			get
			{
				return this.DataList.CellPadding;
			}
			set
			{
				this.DataList.CellPadding = value;
			}
		}

		/// <summary>
		/// Gets or sets the distance between time cells of the
		/// <strong>RadTimeView</strong>.
		/// </summary>
		/// <value>
		/// The distance (in pixels) between table cells. The default is -1, which indicates
		/// that this property is not set.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>CellSpacing</strong> property to control the spacing between
		///     adjacent cells in a data listing control. This spacing is applied both vertically
		///     and horizontally. The cell spacing is uniform for the entire data list control.
		///     Individual cell spacing between each row or column cannot be specified.</para>
		/// 	<para>The value of this property is stored in view state.</para>
		/// </remarks>
		// Token: 0x17003322 RID: 13090
		// (get) Token: 0x0600A17D RID: 41341 RVA: 0x0023E085 File Offset: 0x0023C285
		// (set) Token: 0x0600A17E RID: 41342 RVA: 0x0023E092 File Offset: 0x0023C292
		[Category("Layout")]
		[Bindable(true)]
		[DefaultValue(typeof(int), "0")]
		[Description("The spacing between cells.")]
		[NotifyParentProperty(true)]
		public virtual int CellSpacing
		{
			get
			{
				return this.DataList.CellSpacing;
			}
			set
			{
				this.DataList.CellSpacing = value;
			}
		}

		/// <summary>
		/// Gets or sets the number of columns to display in the <strong>RadTimeView</strong>
		/// control.
		/// </summary>
		/// <remarks>
		/// Use this property to specify the number of columns that display items in the
		/// <strong>RadTimeView</strong> control. For example, if you set this property to 5, the
		/// <strong>RadTimeView</strong> control displays its items in five columns.
		/// </remarks>
		/// <example>
		///     The following code example demonstrates how to use the <strong>Columns</strong>
		///     property to specify the number of columns to display in the
		///     <strong>RadTimeView</strong> control.
		///     <code title="[New Example]">
		/// &lt;%@ Page Language="C#" AutoEventWireup="true"  CodeFile="Default.aspx.cs" Inherits="_Default" %&gt;
		///
		/// &lt;%@ Register Assembly="RadCalendar.Net2" Namespace="Telerik.WebControls" TagPrefix="radCln" %&gt;
		///
		/// &lt;!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd"&gt;
		///
		/// &lt;html xmlns="http://www.w3.org/1999/xhtml" &gt;
		/// &lt;head runat="server"&gt;
		///     &lt;title&gt;Untitled Page&lt;/title&gt;
		/// &lt;/head&gt;
		/// &lt;body&gt;
		///     &lt;form id="form1" runat="server"&gt;
		///     &lt;div&gt;
		///         &lt;radCln:RadTimePicker  
		///             ID="RadTimePicker1" 
		///             runat="server"&gt;
		///             &lt;TimeView Columns="5" &gt;
		///             &lt;/TimeView&gt;
		///         &lt;/radCln:RadTimePicker&gt;
		///     &lt;/div&gt;
		///     &lt;/form&gt;
		/// &lt;/body&gt;
		/// &lt;/html&gt;
		///     </code>
		/// </example>
		// Token: 0x17003323 RID: 13091
		// (get) Token: 0x0600A17F RID: 41343 RVA: 0x0023E0A0 File Offset: 0x0023C2A0
		// (set) Token: 0x0600A180 RID: 41344 RVA: 0x0023E0AD File Offset: 0x0023C2AD
		[NotifyParentProperty(true)]
		[Bindable(true)]
		[Category("Layout")]
		[DefaultValue(3)]
		[Description("The number of columns to be used for the layout.")]
		[ClientControlProperty]
		public virtual int Columns
		{
			get
			{
				return this.DataList.RepeatColumns;
			}
			set
			{
				this.DataList.RepeatColumns = value;
			}
		}

		/// <summary>
		/// 	<para>Gets or sets a value indicating whether the footer section is displayed in
		///     the <strong>RadTimeView</strong> control.</para>
		/// </summary>
		/// <value>
		/// true if the footer section is displayed; otherwise, false. The default value is
		/// true, however this property is only examined when the <strong>FooterTemplate</strong>
		/// property is not a null reference (Nothing in Visual Basic).
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>ShowFooter</strong> property to specify whether the footer
		///     section is displayed in the <strong>RadTimeView</strong> control.</para>
		/// 	<para>You can control the appearance of the footer section by setting the
		///     <strong>FooterStyle</strong> property. The contents of the footer section are
		///     controlled by the <strong>FooterTemplate</strong> property.</para>
		/// </remarks>
		/// <example>
		/// 	<para>The following code example demonstrates how to use the
		///     <strong>ShowFooter</strong> property to display the footer section in the
		///     <strong>RadTimeView</strong> control.</para>
		/// 	<code title="[New Example]">
		/// &lt;%@ Page Language="C#" AutoEventWireup="true"  CodeFile="Default.aspx.cs" Inherits="_Default" %&gt;
		///
		/// &lt;%@ Register Assembly="RadCalendar.Net2" Namespace="Telerik.WebControls" TagPrefix="radCln" %&gt;
		///
		/// &lt;!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd"&gt;
		///
		/// &lt;html xmlns="http://www.w3.org/1999/xhtml" &gt;
		/// &lt;head runat="server"&gt;
		///     &lt;title&gt;Untitled Page&lt;/title&gt;
		/// &lt;/head&gt;
		/// &lt;body&gt;
		///     &lt;form id="form1" runat="server"&gt;
		///     &lt;div&gt;
		///         &lt;radCln:RadTimePicker  
		///             ID="RadTimePicker1" 
		///             runat="server"&gt;
		///             &lt;TimeView ShowFooter="true" &gt;
		///                 &lt;FooterTemplate&gt;
		///                     &lt;asp:Label ID="Label1" runat="server" Text="Hello Footer!"&gt;&lt;/asp:Label&gt;
		///                 &lt;/FooterTemplate&gt;
		///             &lt;/TimeView&gt;
		///         &lt;/radCln:RadTimePicker&gt;
		///     &lt;/div&gt;
		///     &lt;/form&gt;
		/// &lt;/body&gt;
		/// &lt;/html&gt;
		///     </code>
		/// </example>
		// Token: 0x17003324 RID: 13092
		// (get) Token: 0x0600A181 RID: 41345 RVA: 0x0023E0BB File Offset: 0x0023C2BB
		// (set) Token: 0x0600A182 RID: 41346 RVA: 0x0023E0C8 File Offset: 0x0023C2C8
		[DefaultValue(true)]
		[Bindable(true)]
		[Category("Appearance")]
		[NotifyParentProperty(true)]
		[Description("Whether to the show the control's footer.")]
		[ClientControlProperty]
		public virtual bool ShowFooter
		{
			get
			{
				return this.DataList.ShowFooter;
			}
			set
			{
				this.DataList.ShowFooter = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether the header section is displayed in the
		/// <strong>RadTimeView</strong> control.
		/// </summary>
		/// <value>
		/// true if the header is displayed; otherwise, false. The default value is true,
		/// however this property is only examined when the <strong>HeaderTemplate</strong>
		/// property is not a null reference (Nothing in Visual Basic).
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>ShowHeader</strong> property to specify whether the header
		///     section is displayed in the <strong>RadTimeView</strong> control.</para>
		/// 	<para>You can control appearance of the header section by setting the
		///     <strong>HeaderStyle</strong> property. The contents of the header section are
		///     controlled by the <strong>HeaderTemplate</strong> property.</para>
		/// </remarks>
		/// <example>
		/// 	<para>The following code example demonstrates how to use the
		///     <strong>ShowHeader</strong> property to display the header section in the
		///     <strong>RadTimeView</strong> control.</para>
		/// 	<code title="[New Example]">
		/// &lt;%@ Page Language="C#" AutoEventWireup="true"  CodeFile="Default.aspx.cs" Inherits="_Default" %&gt;
		///
		/// &lt;%@ Register Assembly="RadCalendar.Net2" Namespace="Telerik.WebControls" TagPrefix="radCln" %&gt;
		///
		/// &lt;!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd"&gt;
		///
		/// &lt;html xmlns="http://www.w3.org/1999/xhtml" &gt;
		/// &lt;head runat="server"&gt;
		///     &lt;title&gt;Untitled Page&lt;/title&gt;
		/// &lt;/head&gt;
		/// &lt;body&gt;
		///     &lt;form id="form1" runat="server"&gt;
		///     &lt;div&gt;
		///         &lt;radCln:RadTimePicker  
		///             ID="RadTimePicker1" 
		///             runat="server"&gt;
		///             &lt;TimeView ShowHeader="true"&gt;
		///                 &lt;HeaderTemplate&gt;
		///                     &lt;asp:Label ID="Label1" runat="server" Text="Hello Header!"&gt;&lt;/asp:Label&gt;
		///                 &lt;/HeaderTemplate&gt;
		///             &lt;/TimeView&gt;
		///         &lt;/radCln:RadTimePicker&gt;
		///     &lt;/div&gt;
		///     &lt;/form&gt;
		/// &lt;/body&gt;
		/// &lt;/html&gt;
		///     </code>
		/// </example>
		// Token: 0x17003325 RID: 13093
		// (get) Token: 0x0600A183 RID: 41347 RVA: 0x0023E0D6 File Offset: 0x0023C2D6
		// (set) Token: 0x0600A184 RID: 41348 RVA: 0x0023E0E3 File Offset: 0x0023C2E3
		[NotifyParentProperty(true)]
		[Bindable(true)]
		[Category("Appearance")]
		[DefaultValue(true)]
		[Description("Whether to the show the control's header.")]
		[ClientControlProperty]
		public virtual bool ShowHeader
		{
			get
			{
				return this.DataList.ShowHeader;
			}
			set
			{
				this.DataList.ShowHeader = value;
			}
		}

		/// <summary>Gets or sets the start time of the control.</summary>
		// Token: 0x17003326 RID: 13094
		// (get) Token: 0x0600A185 RID: 41349 RVA: 0x0023E0F1 File Offset: 0x0023C2F1
		// (set) Token: 0x0600A186 RID: 41350 RVA: 0x0023E123 File Offset: 0x0023C323
		[Description("The start time of the TimePicker.")]
		[NotifyParentProperty(true)]
		[Bindable(true)]
		[Category("Behavior")]
		[DefaultValue(typeof(TimeSpan), "0:0:0")]
		[ClientControlProperty]
		public virtual TimeSpan StartTime
		{
			get
			{
				if (this.ViewState["StartTime"] == null)
				{
					return new TimeSpan(0, 0, 0);
				}
				return (TimeSpan)this.ViewState["StartTime"];
			}
			set
			{
				this.ViewState["StartTime"] = value;
			}
		}

		/// <summary>
		/// Provides information about a specific culture. The information includes the names
		/// for the culture, the writing system, the calendar used, and formatting for the
		/// times.
		/// </summary>
		/// <remarks>
		/// 	<para>The <strong>CultureInfo</strong> class renders culture-specific information,
		///     such as the associated language, sublanguage, country/region, calendar, and
		///     cultural conventions. This class also provides access to culture-specific instances
		///     of DateTimeFormatInfo, NumberFormatInfo, CompareInfo, and TextInfo. These objects
		///     contain the information required for culture-specific operations, such as casing,
		///     formatting dates and numbers, and comparing strings.</para>
		/// </remarks>
		// Token: 0x17003327 RID: 13095
		// (get) Token: 0x0600A187 RID: 41351 RVA: 0x0023E13B File Offset: 0x0023C33B
		// (set) Token: 0x0600A188 RID: 41352 RVA: 0x0023E16A File Offset: 0x0023C36A
		[Category("Appearance")]
		[Description("Gets or sets the information about a specific culture that will be applied to the calendar representation.")]
		[NotifyParentProperty(true)]
		[TypeConverter(typeof(CultureInfoConverter))]
		[DefaultValue(typeof(CultureInfo), "en-US")]
		public virtual CultureInfo Culture
		{
			get
			{
				if (this.ViewState["Culture"] == null)
				{
					return CultureInfo.CurrentCulture;
				}
				return (CultureInfo)this.ViewState["Culture"];
			}
			set
			{
				this.ViewState["Culture"] = value;
				this.defaultTimeTemplate.Culture = value;
			}
		}

		/// <summary>ite</summary>
		// Token: 0x17003328 RID: 13096
		// (get) Token: 0x0600A189 RID: 41353 RVA: 0x0023E189 File Offset: 0x0023C389
		// (set) Token: 0x0600A18A RID: 41354 RVA: 0x0023E1BE File Offset: 0x0023C3BE
		[DefaultValue(typeof(TimeSpan), "23:59:59")]
		[Bindable(true)]
		[Category("Behavior")]
		[NotifyParentProperty(true)]
		[Description("The end time of the TimePicker.")]
		[ClientControlProperty]
		public virtual TimeSpan EndTime
		{
			get
			{
				if (this.ViewState["EndTime"] == null)
				{
					return new TimeSpan(23, 59, 59);
				}
				return (TimeSpan)this.ViewState["EndTime"];
			}
			set
			{
				this.ViewState["EndTime"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the interval between <strong>StartTime</strong> and
		/// <strong>EndTime</strong>
		/// </summary>
		// Token: 0x17003329 RID: 13097
		// (get) Token: 0x0600A18B RID: 41355 RVA: 0x0023E1D6 File Offset: 0x0023C3D6
		// (set) Token: 0x0600A18C RID: 41356 RVA: 0x0023E208 File Offset: 0x0023C408
		[NotifyParentProperty(true)]
		[Bindable(true)]
		[Category("Behavior")]
		[DefaultValue(typeof(TimeSpan), "1:00:00")]
		[Description("")]
		[ClientControlProperty]
		public virtual TimeSpan Interval
		{
			get
			{
				if (this.ViewState["Interval"] == null)
				{
					return new TimeSpan(1, 0, 0);
				}
				return (TimeSpan)this.ViewState["Interval"];
			}
			set
			{
				TimeSpan timeSpan = value;
				if (timeSpan.Days > 0 && timeSpan.Minutes == 0 && timeSpan.Hours == 0 && timeSpan.Seconds == 0)
				{
					timeSpan = new TimeSpan(0, timeSpan.Days, 0);
				}
				this.ViewState["Interval"] = timeSpan;
			}
		}

		/// <summary>Gets or sets the format of the time.</summary>
		/// <remarks>
		/// 	<para>A custom Time format string consists of one or more custom Time format
		///     specifiers, and that format string defines the text representation of a DateTime
		///     object that is produced by a formatting operation.</para>
		/// 	<para><strong>Custom Time format specifiers.</strong></para>
		/// 	<para>
		/// 		<list type="table">
		/// 			<item>
		/// 				<term>h</term>
		/// 				<description>Represents the hour as a number from 1 through 12, that
		///                 is, the hour as represented by a 12-hour clock that counts the whole
		///                 hours since midnight or noon. Consequently, a particular hour after
		///                 midnight is indistinguishable from the same hour after noon. The hour
		///                 is not rounded, and a single-digit hour is formatted without a leading
		///                 zero. For example, given a time of 5:43, this format specifier displays
		///                 "5". For more information about using a single format specifier, see
		///                 Using Single Custom Format Specifiers.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>hh, hh (plus any number of additional "h" specifiers)</term>
		/// 				<description>Represents the hour as a number from 01 through 12, that
		///                 is, the hour as represented by a 12-hour clock that counts the whole
		///                 hours since midnight or noon. Consequently, a particular hour after
		///                 midnight is indistinguishable from the same hour after noon. The hour
		///                 is not rounded, and a single-digit hour is formatted with a leading
		///                 zero.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>H</term>
		/// 				<description>Represents the hour as a number from 0 through 23, that
		///                 is, the hour as represented by a zero-based 24-hour clock that counts
		///                 the hours since midnight. A single-digit hour is formatted without a
		///                 leading zero.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>HH, HH (plus any number of additional "H" specifiers)</term>
		/// 				<description>Represents the hour as a number from 00 through 23, that
		///                 is, the hour as represented by a zero-based 24-hour clock that counts
		///                 the hours since midnight. A single-digit hour is formatted with a
		///                 leading zero.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>m</term>
		/// 				<description>Represents the minute as a number from 0 through 59. The
		///                 minute represents whole minutes passed since the last hour. A
		///                 single-digit minute is formatted without a leading zero.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>mm, mm (plus any number of additional "m" specifiers)</term>
		/// 				<description>Represents the minute as a number from 00 through 59. The
		///                 minute represents whole minutes passed since the last hour. A
		///                 single-digit minute is formatted with a leading zero.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>s</term>
		/// 				<description>Represents the seconds as a number from 0 through 59. The
		///                 second represents whole seconds passed since the last minute. A
		///                 single-digit second is formatted without a leading zero.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>ss, ss (plus any number of additional "s" specifiers)</term>
		/// 				<description>Represents the seconds as a number from 00 through 59. The
		///                 second represents whole seconds passed since the last minute. A
		///                 single-digit second is formatted with a leading zero.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>t</term>
		/// 				<description>Represents the first character of the A.M./P.M. designator
		///                 defined in the current
		///                 System.Globalization.DateTimeFormatInfo.AMDesignator or
		///                 System.Globalization.DateTimeFormatInfo.PMDesignator property. The A.M.
		///                 designator is used if the hour in the time being formatted is less than
		///                 12; otherwise, the P.M. designator is used.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>tt, tt (plus any number of additional "t" specifiers)</term>
		/// 				<description>Represents the A.M./P.M. designator as defined in the
		///                 current System.Globalization.DateTimeFormatInfo.AMDesignator or
		///                 System.Globalization.DateTimeFormatInfo.PMDesignator property. The A.M.
		///                 designator is used if the hour in the time being formatted is less than
		///                 12; otherwise, the P.M. designator is used.</description>
		/// 			</item>
		/// 		</list>
		/// 	</para>
		/// 	<para><br />
		/// 		<strong>Standard Time Format Specifiers</strong></para>
		/// 	<para>
		/// 		<list type="table">
		/// 			<item>
		/// 				<term>t</term>
		/// 				<description>ShortTimePattern - For example, the custom format string
		///                 for the invariant culture is "HH:mm".</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>T</term>
		/// 				<description>LongTimePattern - For example, the custom format string
		///                 for the invariant culture is "HH:mm:ss".</description>
		/// 			</item>
		/// 		</list>
		/// 	</para>
		/// </remarks>
		// Token: 0x1700332A RID: 13098
		// (get) Token: 0x0600A18D RID: 41357 RVA: 0x0023E262 File Offset: 0x0023C462
		// (set) Token: 0x0600A18E RID: 41358 RVA: 0x0023E291 File Offset: 0x0023C491
		[Bindable(true)]
		[NotifyParentProperty(true)]
		[Category("Appearance")]
		[DefaultValue("t")]
		[Description("The format of the time.")]
		[Localizable(true)]
		public virtual string TimeFormat
		{
			get
			{
				if (this.ViewState["TimeFormat"] == null)
				{
					return "t";
				}
				return (string)this.ViewState["TimeFormat"];
			}
			set
			{
				this.ViewState["TimeFormat"] = value;
				this.defaultTimeTemplate.Format = value;
			}
		}

		// Token: 0x0600A18F RID: 41359 RVA: 0x0023E2B0 File Offset: 0x0023C4B0
		protected override void DescribeComponent(IScriptDescriptor descriptor)
		{
			base.DescribeComponent(descriptor);
			this.DescribeProperties(descriptor);
		}

		// Token: 0x0600A190 RID: 41360 RVA: 0x0023E2C0 File Offset: 0x0023C4C0
		protected virtual void DescribeProperties(IScriptDescriptor descriptor)
		{
			descriptor.AddProperty("_OwnerDatePickerID", this.Parent.ClientID);
			descriptor.AddProperty("_ItemsCount", this.DataList.Items.Count);
			descriptor.AddProperty("_TimeOverStyleCss", this.TimeOverStyle.CssClass);
			descriptor.AddProperty("_culture", this.Culture.Name);
			descriptor.AddProperty("_timeFormat", this.TimeFormat);
			descriptor.AddProperty("_renderDirection", this.RenderDirection.ToString());
			if (this.UseClientTimeOffset)
			{
				descriptor.AddProperty("_useClientTimeOffset", this.UseClientTimeOffset.ToString().ToLower());
			}
			descriptor.AddScriptProperty("itemStyles", this.GetStyles());
			if (this.shouldSerializeDataSource)
			{
				descriptor.AddScriptProperty("dataSource", new JavaScriptSerializer().Serialize(this.DataList.DataSource));
			}
			if (this.EnableAriaSupport)
			{
				descriptor.AddProperty("_enableAriaSupport", this.EnableAriaSupport);
			}
			descriptor.AddProperty("_enableKeyboardNavigation", this.EnableKeyboardNavigation);
		}

		/// <summary>
		/// Gets the style properties for the time cells in the <strong>RadTimeView</strong>
		/// control.
		/// </summary>
		/// <remarks>
		/// 	<para>Use this property to provide a custom style for the items of the
		///     <strong>RadTimeView</strong> control. Common style attributes that can be adjusted
		///     include foreground color, background color, font, and content alignment within the
		///     cell. Providing a different style enhances the appearance of the
		///     <strong>RadTimeView</strong> control.</para>
		/// 	<para>If you specify a red font for the <strong>TimeStyle</strong> property, all
		///     other item style properties in the <strong>RadTimeView</strong> control will also
		///     have a red font. This allows you to provide a common appearance for the control by
		///     setting a single item style property. You can override the inherited style settings
		///     for an item style property that is higher in the hierarchy by setting its style
		///     properties. For example, you can specify a blue font for the
		///     <strong>AlternatingTimeStyle</strong> property, overriding the red font specified
		///     in the <strong>TimeStyle</strong> property.</para>
		/// 	<para>To specify a custom style for the items of the <strong>RadTimeView</strong>
		///     control, place the &lt;TimeStyle&gt; tags between the opening and closing tags of
		///     the <strong>RadTimeView</strong> control. You can then list the style attributes
		///     within the opening &lt;TimeStyle&gt; tag.</para>
		/// 	<para>You can also use the AlternatingTimeStyle property to provide a different
		///     appearance for the alternating items in the <strong>RadTimeView</strong>
		///     control.</para>
		/// </remarks>
		/// <example>
		///     The following code example demonstrates how to use the <strong>TimeStyle</strong>
		///     property to specify a different background color for the time cells in the
		///     <strong>RadTimeView</strong> control.
		///     <code title="[New Example]">
		/// &lt;%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %&gt;
		///
		/// &lt;%@ Register Assembly="RadCalendar.Net2" Namespace="Telerik.WebControls" TagPrefix="radCln" %&gt;
		///
		/// &lt;!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd"&gt;
		///
		/// &lt;html xmlns="http://www.w3.org/1999/xhtml" &gt;
		/// &lt;head runat="server"&gt;
		///     &lt;title&gt;Untitled Page&lt;/title&gt;
		/// &lt;/head&gt;
		/// &lt;body&gt;
		///     &lt;form id="form1" runat="server"&gt;
		///     &lt;div&gt;
		///         &lt;div&gt;
		///             &lt;asp:DropDownList AutoPostBack="true" ID="DropDownList1" runat="server" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged"&gt;
		///                 &lt;asp:ListItem Text="Select" Value=""&gt;&lt;/asp:ListItem&gt;
		///                 &lt;asp:ListItem Text="DarkGray" Value="DarkGray"&gt;&lt;/asp:ListItem&gt;
		///                 &lt;asp:ListItem Text="Khaki" Value="Khaki"&gt;&lt;/asp:ListItem&gt;
		///                 &lt;asp:ListItem Text="DarkKhaki" Value="DarkKhaki"&gt;&lt;/asp:ListItem&gt;
		///             &lt;/asp:DropDownList&gt;
		///         &lt;/div&gt;
		///         &lt;radCln:RadTimePicker
		///             ID="RadTimePicker1"
		///             runat="server"&gt;
		///             &lt;TimePopupButton ImageUrl="clock.gif" HoverImageUrl="clock.gif" /&gt;
		///             &lt;TimeView Skin="None"&gt;
		///             &lt;/TimeView&gt;
		///         &lt;/radCln:RadTimePicker&gt;
		///     &lt;/div&gt;
		///     &lt;/form&gt;
		/// &lt;/body&gt;
		/// &lt;/html&gt;
		///     </code>
		/// 	<code title="[New Example]">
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
		///     protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
		///     {
		///         this.RadTimePicker1.TimeView.TimeStyle.BackColor =
		///             System.Drawing.Color.FromName(this.DropDownList1.SelectedItem.Value);
		///     }
		/// }
		///     </code>
		/// </example>
		// Token: 0x1700332B RID: 13099
		// (get) Token: 0x0600A191 RID: 41361 RVA: 0x0023E3EE File Offset: 0x0023C5EE
		[DefaultValue(null)]
		[Description("The style applied to items.")]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public virtual TableItemStyle TimeStyle
		{
			get
			{
				return this.DataList.ItemStyle;
			}
		}

		/// <summary>
		/// Gets the style applied to items
		/// </summary>
		/// <value>The style applied to items.</value>
		// Token: 0x1700332C RID: 13100
		// (get) Token: 0x0600A192 RID: 41362 RVA: 0x0023E3FB File Offset: 0x0023C5FB
		[DefaultValue(null)]
		[Description("The style applied to items.")]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public TableItemStyle TimeOverStyle
		{
			get
			{
				if (this.timeOverStyle == null)
				{
					this.timeOverStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.timeOverStyle).TrackViewState();
					}
				}
				return this.timeOverStyle;
			}
		}

		/// <summary>
		/// Gets the style properties for alternating time sells in the
		/// <strong>RadTimeView</strong> control.
		/// </summary>
		/// <remarks>
		/// 	<para>Use the <strong>AlternatingTimeStyle</strong> property to provide a custom
		///     style for the alternating time cells in the <strong>RadTimeView</strong> control.
		///     Common style attributes that can be adjusted include foreground color, background
		///     color, font, and content alignment within the cell. Providing a different style
		///     enhances the appearance of the <strong>RadTimeView</strong> control.</para>
		/// 	<para>If you specify a red font for the <strong>TimeStyle</strong> property, all
		///     other item style properties in the <strong>RadTimeView</strong> control will also
		///     have a red font. This allows you to provide a common appearance for the control by
		///     setting a single item style property. You can override the inherited style settings
		///     for an item style property that is higher in the hierarchy by setting its style
		///     properties. For example, you can specify a blue font for the
		///     <strong>AlternatingTimeStyle</strong> property, overriding the red font specified
		///     in the <strong>TimeStyle</strong> property.</para>
		/// 	<para>To specify a custom style for the alternating items, place the
		///     &lt;AlternatingTimeStyle&gt; tags between the opening and closing tags of the
		///     <strong>RadTimeView</strong> control. You can then list the style attributes within
		///     the opening &lt;AlternatingTimeStyle&gt; tag.</para>
		/// </remarks>
		/// <example>
		///     The following code example demonstrates how to use the
		///     <strong>AlternatingTimeStyle</strong> property to specify a different background
		///     color for alternating items in the <strong>RadTimeView</strong> control.
		///     <code title="[New Example]">
		/// &lt;%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %&gt;
		///
		/// &lt;%@ Register Assembly="RadCalendar.Net2" Namespace="Telerik.WebControls" TagPrefix="radCln" %&gt;
		///
		/// &lt;!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd"&gt;
		///
		/// &lt;html xmlns="http://www.w3.org/1999/xhtml" &gt;
		/// &lt;head runat="server"&gt;
		///     &lt;title&gt;Untitled Page&lt;/title&gt;
		/// &lt;/head&gt;
		/// &lt;body&gt;
		///     &lt;form id="form1" runat="server"&gt;
		///     &lt;div&gt;
		///         &lt;div&gt;
		///             &lt;asp:DropDownList AutoPostBack="true" ID="DropDownList1" runat="server" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged"&gt;
		///                 &lt;asp:ListItem Text="Select" Value=""&gt;&lt;/asp:ListItem&gt;
		///                 &lt;asp:ListItem Text="DarkGray" Value="DarkGray"&gt;&lt;/asp:ListItem&gt;
		///                 &lt;asp:ListItem Text="Khaki" Value="Khaki"&gt;&lt;/asp:ListItem&gt;
		///                 &lt;asp:ListItem Text="DarkKhaki" Value="DarkKhaki"&gt;&lt;/asp:ListItem&gt;
		///             &lt;/asp:DropDownList&gt;
		///         &lt;/div&gt;
		///         &lt;radCln:RadTimePicker
		///             ID="RadTimePicker1"
		///             runat="server"&gt;
		///             &lt;TimePopupButton ImageUrl="clock.gif" HoverImageUrl="clock.gif" /&gt;
		///             &lt;TimeView Skin="None"&gt;
		///             &lt;/TimeView&gt;
		///         &lt;/radCln:RadTimePicker&gt;
		///     &lt;/div&gt;
		///     &lt;/form&gt;
		/// &lt;/body&gt;
		/// &lt;/html&gt;
		///     </code>
		/// 	<code title="[New Example]">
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
		///     protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
		///     {
		///         this.RadTimePicker1.TimeView.AlternatingTimeStyle.BackColor =
		///             System.Drawing.Color.FromName(this.DropDownList1.SelectedItem.Value);
		///     }
		/// }
		///     </code>
		/// </example>
		// Token: 0x1700332D RID: 13101
		// (get) Token: 0x0600A193 RID: 41363 RVA: 0x0023E429 File Offset: 0x0023C629
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The style applied to alternating items.")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[DefaultValue(null)]
		public virtual TableItemStyle AlternatingTimeStyle
		{
			get
			{
				return this.DataList.AlternatingItemStyle;
			}
		}

		/// <summary>
		/// Gets the style properties for the heading section of the
		/// <strong>RadTimeView</strong> control.
		/// </summary>
		/// <remarks>
		/// 	<para>Use this property to provide a custom style for the heading of the
		///     <strong>RadTimeView</strong> control. Common style attributes that can be adjusted
		///     include foreground color, background color, font, and content alignment within the
		///     cell. Providing a different style enhances the appearance of the
		///     <strong>RadTimeView</strong> control.</para>
		/// 	<para>To specify a custom style for the heading section, place the
		///     &lt;HeaderStyle&gt; tags between the opening and closing tags of the
		///     <strong>RadTimeView</strong> control. You can then list the style attributes within
		///     the opening &lt;HeaderStyle&gt; tag.</para>
		/// 	<para><strong>Note</strong>: The <strong>ShowHeader</strong> property must be set
		///     to true for this property to be visible.</para>
		/// </remarks>
		/// <example>
		///     The following code example demonstrates how to use the <strong>HeaderStyle</strong>
		///     property to specify a custom background color for the heading section of the
		///     <strong>RadTimeView</strong> control.
		///     <code title="[New Example]">
		/// &lt;%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %&gt;
		///
		/// &lt;%@ Register Assembly="RadCalendar.Net2" Namespace="Telerik.WebControls" TagPrefix="radCln" %&gt;
		///
		/// &lt;!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd"&gt;
		///
		/// &lt;html xmlns="http://www.w3.org/1999/xhtml" &gt;
		/// &lt;head runat="server"&gt;
		///     &lt;title&gt;Untitled Page&lt;/title&gt;
		/// &lt;/head&gt;
		/// &lt;body&gt;
		///     &lt;form id="form1" runat="server"&gt;
		///     &lt;div&gt;
		///         &lt;radCln:RadTimePicker
		///             ID="RadTimePicker1"
		///             runat="server"&gt;
		///             &lt;TimePopupButton ImageUrl="clock.gif" HoverImageUrl="clock.gif" /&gt;
		///             &lt;TimeView Skin="None" ShowHeader="true"&gt;
		///                 &lt;HeaderStyle BackColor="red" /&gt;
		///             &lt;/TimeView&gt;
		///         &lt;/radCln:RadTimePicker&gt;
		///     &lt;/div&gt;
		///     &lt;/form&gt;
		/// &lt;/body&gt;
		/// &lt;/html&gt;
		///     </code>
		/// </example>
		// Token: 0x1700332E RID: 13102
		// (get) Token: 0x0600A194 RID: 41364 RVA: 0x0023E436 File Offset: 0x0023C636
		[Description("The style applied to the header.")]
		[DefaultValue(null)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public virtual TableItemStyle HeaderStyle
		{
			get
			{
				return this.DataList.HeaderStyle;
			}
		}

		/// <summary>
		/// Gets the style properties for the footer section of the
		/// <strong>RadTimeView</strong> control.
		/// </summary>
		/// <remarks>
		/// 	<para>Use this property to provide a custom style for the footer section of the
		///     <strong>radTimeView</strong> control. Common style attributes that can be adjusted
		///     include foreground color, background color, font, and content alignment within the
		///     cell. Providing a different style enhances the appearance of the
		///     <strong>RadTimeView</strong> control.</para>
		/// 	<para>The <strong>FooterStyle</strong> property of the <strong>RadTimeView</strong>
		///     control inherits the style settings of the ControlStyle property. For example, if
		///     you specify a red font for the ControlStyle property, the
		///     <strong>FooterStyle</strong> property will also have a red font. This allows you to
		///     provide a common appearance for the control by setting a single style property. You
		///     can override the inherited style settings by setting the
		///     <strong>FooterStyle</strong> property. For example, you can specify a blue font for
		///     the <strong>FooterStyle</strong> property, overriding the red font specified in the
		///     ControlStyle property.</para>
		/// 	<para>To specify a custom style for the footer section, place the
		///     &lt;FooterStyle&gt; tags between the opening and closing tags of the
		///     <strong>RadTimeView</strong> control. You can then list the style attributes within
		///     the opening &lt;FooterStyle&gt; tag.</para>
		/// 	<para><strong>Note</strong>: The <strong>ShowFooter</strong> property must be set
		///     to true for this property to be visible.</para>
		/// </remarks>
		/// <example>
		/// 	<para>The following code example demonstrates how to use the
		///     <strong>FooterStyle</strong> property to specify a custom background color for the
		///     footer section of the <strong>RadTimeView</strong> control.</para>
		/// 	<code title="[New Example]">
		/// &lt;%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %&gt;
		///
		/// &lt;%@ Register Assembly="RadCalendar.Net2" Namespace="Telerik.WebControls" TagPrefix="radCln" %&gt;
		///
		/// &lt;!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd"&gt;
		///
		/// &lt;html xmlns="http://www.w3.org/1999/xhtml" &gt;
		/// &lt;head runat="server"&gt;
		///     &lt;title&gt;Untitled Page&lt;/title&gt;
		/// &lt;/head&gt;
		/// &lt;body&gt;
		///     &lt;form id="form1" runat="server"&gt;
		///     &lt;div&gt;
		///         &lt;radCln:RadTimePicker
		///             ID="RadTimePicker1"
		///             runat="server"&gt;
		///             &lt;TimePopupButton ImageUrl="clock.gif" HoverImageUrl="clock.gif" /&gt;
		///             &lt;TimeView Skin="None" ShowFooter="true"&gt;
		///                 &lt;FooterStyle BackColor="Aqua" /&gt;
		///             &lt;/TimeView&gt;
		///         &lt;/radCln:RadTimePicker&gt;
		///     &lt;/div&gt;
		///     &lt;/form&gt;
		/// &lt;/body&gt;
		/// &lt;/html&gt;
		///     </code>
		/// </example>
		// Token: 0x1700332F RID: 13103
		// (get) Token: 0x0600A195 RID: 41365 RVA: 0x0023E443 File Offset: 0x0023C643
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[DefaultValue(null)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Description("The style applied to the footer.")]
		public virtual TableItemStyle FooterStyle
		{
			get
			{
				return this.DataList.FooterStyle;
			}
		}

		// Token: 0x0600A196 RID: 41366 RVA: 0x0023E450 File Offset: 0x0023C650
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			this.DataList.ID = "tdl";
			if (!string.IsNullOrEmpty(this.Summary))
			{
				this.DataList.Attributes["summary"] = this.Summary;
			}
			if (!string.IsNullOrEmpty(this.Caption))
			{
				this.DataList.Caption = string.Format("<span style='display: none'>{0}</span>", this.Caption);
			}
			int cellSpacing = this.CellSpacing;
			this.DataList.CellSpacing = -1;
			this.DataList.Attributes["cellspacing"] = cellSpacing.ToString();
			if (!base.DesignMode)
			{
				this.Controls.Add(this.DataList);
				if (this.DataList.ItemTemplate == null)
				{
					this.defaultTimeTemplate.Culture = this.Culture;
					this.defaultTimeTemplate.Format = this.TimeFormat;
					this.DataList.ItemTemplate = this.defaultTimeTemplate;
				}
				if (this.DataList.HeaderTemplate == null)
				{
					this.defaultTimeHeaderTemplate.HeaderText = this.HeaderText;
					this.DataList.HeaderTemplate = this.defaultTimeHeaderTemplate;
				}
			}
		}

		/// <summary>
		/// Binds a data source to the invoked server control and all its child
		/// controls.
		/// </summary>
		// Token: 0x0600A197 RID: 41367 RVA: 0x0023E584 File Offset: 0x0023C784
		public override void DataBind()
		{
			this.EnsureChildControls();
			if (this.DataList.DataSource == null)
			{
				this.CalculateTimeCollection();
			}
			else if (this.DataList.DataSource is IList && ((IList)this.DataList.DataSource).Count > 0 && ((IList)this.DataList.DataSource)[0] is DateTime)
			{
				this.shouldSerializeDataSource = true;
				if (((DateTime)((IList)this.DataList.DataSource)[0]).Kind == DateTimeKind.Utc)
				{
					this.UseClientTimeOffset = true;
				}
			}
			else if (this.DataList.DataSource is object[] && ((object[])this.DataList.DataSource).Length > 0 && (((object[])this.DataList.DataSource)[0] is DateTime || this.DataList.DataSource is DateTime[]))
			{
				this.shouldSerializeDataSource = true;
				if (((DateTime)((object[])this.DataList.DataSource)[0]).Kind == DateTimeKind.Utc)
				{
					this.UseClientTimeOffset = true;
				}
			}
			else if (!this.isBound || !(this.DataList.DataSource is DataView))
			{
				throw new NotSupportedException(string.Format("Provided DataSource for {0} is not supported", this.ID));
			}
			this.isBound = true;
			base.DataBind();
		}

		// Token: 0x0600A198 RID: 41368 RVA: 0x0023E6F4 File Offset: 0x0023C8F4
		protected virtual void CalculateTimeCollection()
		{
			if (this.CustomTimeValues == null)
			{
				this.PopulateStandard();
				return;
			}
			if (this.CustomTimeValues is string[])
			{
				this.PopulateStringValues();
				return;
			}
			if (this.CustomTimeValues is TimeSpan[])
			{
				this.PopulateTimeSpanValues();
				return;
			}
			if (this.CustomTimeValues is DateTime[])
			{
				this.PopulateDateTimeValues();
			}
		}

		// Token: 0x0600A199 RID: 41369 RVA: 0x0023E74C File Offset: 0x0023C94C
		protected void PopulateStandard()
		{
			DataTable dataTable = new DataTable();
			DataColumn dataColumn = new DataColumn(RadTimeView.TimeColName);
			dataColumn.DataType = typeof(DateTime);
			dataTable.Columns.Add(dataColumn);
			TimeSpan timeSpan = this.StartTime;
			TimeSpan endTime = this.EndTime;
			TimeSpan interval = this.Interval;
			while (timeSpan < endTime)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow[RadTimeView.TimeColName] = new DateTime(1990, 1, 1, timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds, timeSpan.Milliseconds);
				dataTable.Rows.Add(dataRow);
				timeSpan += interval;
			}
			this.DataList.DataSource = dataTable.DefaultView;
		}

		// Token: 0x0600A19A RID: 41370 RVA: 0x0023E810 File Offset: 0x0023CA10
		protected void PopulateStringValues()
		{
			List<DateTime> list = new List<DateTime>();
			string[] array = this.CustomTimeValues as string[];
			foreach (string text in array)
			{
				TimeSpan timeSpanFromString = this.GetTimeSpanFromString(text);
				list.Add(new DateTime(1990, 1, 1, timeSpanFromString.Hours, timeSpanFromString.Minutes, timeSpanFromString.Seconds));
			}
			this.SetDateTimeValuesToTimeMatrix(list);
		}

		// Token: 0x0600A19B RID: 41371 RVA: 0x0023E884 File Offset: 0x0023CA84
		protected void PopulateTimeSpanValues()
		{
			List<DateTime> list = new List<DateTime>();
			TimeSpan[] array = this.CustomTimeValues as TimeSpan[];
			foreach (TimeSpan timeSpan in array)
			{
				list.Add(new DateTime(1990, 1, 1, timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds));
			}
			this.SetDateTimeValuesToTimeMatrix(list);
		}

		// Token: 0x0600A19C RID: 41372 RVA: 0x0023E8F3 File Offset: 0x0023CAF3
		protected void PopulateDateTimeValues()
		{
			this.SetDateTimeValuesToTimeMatrix(((DateTime[])this.CustomTimeValues).ToList<DateTime>());
		}

		// Token: 0x0600A19D RID: 41373 RVA: 0x0023E90C File Offset: 0x0023CB0C
		private void SetDateTimeValuesToTimeMatrix(List<DateTime> timeValues)
		{
			this.ValidateTimes(timeValues);
			DataTable dataTable = new DataTable();
			DataColumn dataColumn = new DataColumn(RadTimeView.TimeColName);
			dataColumn.DataType = typeof(DateTime);
			dataTable.Columns.Add(dataColumn);
			foreach (DateTime dateTime in timeValues)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow[RadTimeView.TimeColName] = dateTime;
				dataTable.Rows.Add(dataRow);
			}
			this.DataList.DataSource = dataTable.DefaultView;
		}

		// Token: 0x0600A19E RID: 41374 RVA: 0x0023E9C0 File Offset: 0x0023CBC0
		protected List<TimeSpan> GetCustomTimes()
		{
			List<TimeSpan> list = new List<TimeSpan>();
			if (this.CustomTimeValues != null)
			{
				if (this.CustomTimeValues is string[])
				{
					string[] array = this.CustomTimeValues as string[];
					foreach (string text in array)
					{
						list.Add(this.GetTimeSpanFromString(text));
					}
				}
				else if (this.CustomTimeValues is TimeSpan[])
				{
					list = ((TimeSpan[])this.CustomTimeValues).ToList<TimeSpan>();
				}
				else if (this.CustomTimeValues is DateTime[])
				{
					DateTime[] array3 = this.CustomTimeValues as DateTime[];
					foreach (DateTime dateTime in array3)
					{
						list.Add(dateTime.TimeOfDay);
					}
				}
			}
			return list;
		}

		// Token: 0x0600A19F RID: 41375 RVA: 0x0023EA90 File Offset: 0x0023CC90
		protected override void Render(HtmlTextWriter writer)
		{
			string text = this.ClientID + "_wrapper";
			string text2 = string.Empty;
			if (!base.DesignMode)
			{
				string text3 = string.Empty;
				if (!this.Width.IsEmpty)
				{
					text3 = string.Format("width:{0};overflow-x:auto;", this.Width.ToString());
				}
				string text4 = string.Empty;
				if (!this.Height.IsEmpty)
				{
					text4 = string.Format("height:{0};overflow-y:auto;", this.Height.ToString());
				}
				text2 = string.Format(" style=\"display:none;{0}{1}\" ", text3, text4);
			}
			writer.Write(string.Format("<div id=\"{0}\"{1}>", text, text2));
			base.Render(writer);
			writer.WriteEndTag("div");
		}

		// Token: 0x0600A1A0 RID: 41376 RVA: 0x0023EB5B File Offset: 0x0023CD5B
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.SetStyleClasses();
			if (!base.DesignMode && !this.isBound)
			{
				this.DataBind();
			}
		}

		// Token: 0x0600A1A1 RID: 41377 RVA: 0x0023EB80 File Offset: 0x0023CD80
		protected virtual void SetStyleClasses()
		{
			this.TimeStyle.CssClass = this.FormatCssClass("", this.TimeStyle.CssClass);
			this.AlternatingTimeStyle.CssClass = this.FormatCssClass("", this.AlternatingTimeStyle.CssClass);
			this.HeaderStyle.CssClass = this.FormatCssClass("rcHeader", this.HeaderStyle.CssClass);
			this.FooterStyle.CssClass = this.FormatCssClass("rcFooter", this.FooterStyle.CssClass);
			this.TimeOverStyle.CssClass = this.FormatCssClass("rcHover", this.TimeOverStyle.CssClass);
			this.CssClass = this.FormatCssClass("RadCalendarTimeView", this.CssClass);
		}

		// Token: 0x0600A1A2 RID: 41378 RVA: 0x0023EC4C File Offset: 0x0023CE4C
		private string FormatCssClass(string prefix, string userDefined)
		{
			string text;
			if (prefix == "RadCalendarTimeView")
			{
				text = (this.EmptySkin ? prefix : string.Format("{0} {0}_{1}", prefix, base.RuntimeSkin));
			}
			else
			{
				text = prefix;
			}
			userDefined = Regex.Replace(userDefined, prefix + "_\\S+\\s?", "");
			if (userDefined.IndexOf(text) >= 0)
			{
				return userDefined;
			}
			if (string.IsNullOrEmpty(userDefined))
			{
				return text;
			}
			return string.Format("{0} {1}", text, userDefined);
		}

		// Token: 0x0600A1A3 RID: 41379 RVA: 0x0023ECC8 File Offset: 0x0023CEC8
		private TimeSpan GetTimeSpanFromString(string timeString)
		{
			TimeSpan timeSpan = default(TimeSpan);
			string[] timeParts = this.GetTimeParts(timeString);
			int num2;
			int num3;
			if (timeParts.Length == 5)
			{
				int num;
				int num4;
				int num5;
				if (int.TryParse(timeParts[0], out num) && int.TryParse(timeParts[1], out num2) && int.TryParse(timeParts[2], out num3) && int.TryParse(timeParts[3], out num4) && int.TryParse(timeParts[4], out num5))
				{
					timeSpan = new TimeSpan(num, num2, num3, num4, num5);
				}
			}
			else if (timeParts.Length == 4)
			{
				int num4;
				int num5;
				if (int.TryParse(timeParts[0], out num2) && int.TryParse(timeParts[1], out num3) && int.TryParse(timeParts[2], out num4) && int.TryParse(timeParts[3], out num5))
				{
					timeSpan = new TimeSpan(num2, num3, num4, num5);
				}
			}
			else if (timeParts.Length == 3)
			{
				int num4;
				if (int.TryParse(timeParts[0], out num2) && int.TryParse(timeParts[1], out num3) && int.TryParse(timeParts[2], out num4))
				{
					timeSpan = new TimeSpan(num2, num3, num4);
				}
			}
			else if (int.TryParse(timeParts[0], out num2) && int.TryParse(timeParts[1], out num3))
			{
				timeSpan = new TimeSpan(num2, num3, 0);
			}
			return timeSpan;
		}

		// Token: 0x0600A1A4 RID: 41380 RVA: 0x0023EE00 File Offset: 0x0023D000
		private string[] GetTimeParts(string timeString)
		{
			string[] array = timeString.Split(new char[] { ':' });
			if (array.Length == 1)
			{
				array = timeString.Split(new char[] { '-' });
				if (array.Length == 1)
				{
					array = timeString.Split(new char[] { ',' });
				}
			}
			return array;
		}

		// Token: 0x0600A1A5 RID: 41381 RVA: 0x0023EE58 File Offset: 0x0023D058
		private int GetCustomTimeValuesArrayLength(object customTimes)
		{
			int num = 0;
			if (customTimes is string[])
			{
				num = ((string[])this.CustomTimeValues).Length;
			}
			else if (customTimes is TimeSpan[])
			{
				num = ((TimeSpan[])this.CustomTimeValues).Length;
			}
			else if (customTimes is DateTime[])
			{
				num = ((DateTime[])this.CustomTimeValues).Length;
			}
			return num;
		}

		// Token: 0x0600A1A6 RID: 41382 RVA: 0x0023EEB0 File Offset: 0x0023D0B0
		private string GetStyles()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{");
			stringBuilder.Append(Utility.GetStyle("TimeStyle", this.TimeStyle) + ",");
			stringBuilder.Append(Utility.GetStyle("AlternatingTimeStyle", this.AlternatingTimeStyle) + ",");
			stringBuilder.Append(Utility.GetStyle("HeaderStyle", this.HeaderStyle) + ",");
			stringBuilder.Append(Utility.GetStyle("FooterStyle", this.FooterStyle) + ",");
			stringBuilder.Append(Utility.GetStyle("TimeOverStyle", this.TimeOverStyle));
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}

		// Token: 0x0600A1A7 RID: 41383 RVA: 0x0023EF7C File Offset: 0x0023D17C
		private void ValidateTime(TimeSpan time)
		{
			if (time < new TimeSpan(0, 0, 0) || time > this.EndTime)
			{
				throw new ArgumentOutOfRangeException("Time values was out of range. Must be non-negative and less than the EndTime");
			}
		}

		// Token: 0x0600A1A8 RID: 41384 RVA: 0x0023EFA8 File Offset: 0x0023D1A8
		private void ValidateTimes()
		{
			this.ValidateTime(this.StartTime);
			if (this.Interval < new TimeSpan(0, 0, 0) || this.Interval > this.EndTime - this.StartTime)
			{
				throw new ArgumentOutOfRangeException("Interval was out of range. Must be non-negative and less than (EndTime - StartTime)");
			}
		}

		// Token: 0x0600A1A9 RID: 41385 RVA: 0x0023F000 File Offset: 0x0023D200
		private void ValidateTimes(List<DateTime> dates)
		{
			foreach (DateTime dateTime in dates)
			{
				this.ValidateTime(dateTime.TimeOfDay);
			}
		}

		// Token: 0x0600A1AA RID: 41386 RVA: 0x0023F054 File Offset: 0x0023D254
		private void ValidateTimes(List<TimeSpan> times)
		{
			foreach (TimeSpan timeSpan in times)
			{
				this.ValidateTime(timeSpan);
			}
		}

		// Token: 0x17003330 RID: 13104
		// (get) Token: 0x0600A1AB RID: 41387 RVA: 0x0023F0A4 File Offset: 0x0023D2A4
		protected internal bool EmptySkin
		{
			get
			{
				return string.IsNullOrEmpty(base.RuntimeSkin);
			}
		}

		/// <summary>
		/// Restores view-state information from a previous page request that was saved by the <see cref="M:Telerik.Web.UI.RadTimeView.SaveViewState">SaveViewState</see> method.
		/// </summary>
		/// <param name="savedState">The saved view state.</param>
		// Token: 0x0600A1AC RID: 41388 RVA: 0x0023F0B4 File Offset: 0x0023D2B4
		protected override void LoadViewState(object savedState)
		{
			if (!this.EnableViewState)
			{
				return;
			}
			if (savedState == null)
			{
				base.LoadViewState(null);
				return;
			}
			object[] array = (object[])savedState;
			base.LoadViewState(array[0]);
			if (array[1] != null)
			{
				((IStateManager)this.TimeOverStyle).LoadViewState(array[1]);
			}
		}

		/// <summary>
		/// Saves any server control view-state changes that have occurred since the time the page was posted back to the server.
		/// </summary>
		/// <returns>The saved view state.</returns>
		// Token: 0x0600A1AD RID: 41389 RVA: 0x0023F0F8 File Offset: 0x0023D2F8
		protected override object SaveViewState()
		{
			return new object[]
			{
				base.SaveViewState(),
				(this.timeOverStyle != null) ? ((IStateManager)this.timeOverStyle).SaveViewState() : null
			};
		}

		// Token: 0x0600A1AE RID: 41390 RVA: 0x0023F12F File Offset: 0x0023D32F
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this.timeOverStyle != null)
			{
				((IStateManager)this.timeOverStyle).TrackViewState();
			}
		}

		// Token: 0x0600A1AF RID: 41391 RVA: 0x0023F14A File Offset: 0x0023D34A
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.defaultTimeTemplate.Format = this.TimeFormat;
			this.defaultTimeTemplate.Culture = this.Culture;
		}

		/// <summary>
		/// Returns a collection of custom attributes for this instance of a component.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.ComponentModel.AttributeCollection" /> containing
		/// the attributes for this object.
		/// </returns>
		// Token: 0x0600A1B0 RID: 41392 RVA: 0x0023F175 File Offset: 0x0023D375
		public global::System.ComponentModel.AttributeCollection GetAttributes()
		{
			return TypeDescriptor.GetAttributes(this, true);
		}

		/// <summary>
		/// Returns the class name of this instance of a component.
		/// </summary>
		/// <returns>
		/// The class name of the object, or null if the class does not have a name.
		/// </returns>
		// Token: 0x0600A1B1 RID: 41393 RVA: 0x0023F17E File Offset: 0x0023D37E
		public string GetClassName()
		{
			return TypeDescriptor.GetClassName(this, true);
		}

		/// <summary>
		/// Returns the name of this instance of a component.
		/// </summary>
		/// <returns>
		/// The name of the object, or null if the object does not have a name.
		/// </returns>
		// Token: 0x0600A1B2 RID: 41394 RVA: 0x0023F187 File Offset: 0x0023D387
		public string GetComponentName()
		{
			return TypeDescriptor.GetComponentName(this, true);
		}

		/// <summary>
		/// Returns a type converter for this instance of a component.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.ComponentModel.TypeConverter" /> that is the converter
		/// for this object, or null if there is no <see cref="T:System.ComponentModel.TypeConverter" />
		/// for this object.
		/// </returns>
		// Token: 0x0600A1B3 RID: 41395 RVA: 0x0023F190 File Offset: 0x0023D390
		public TypeConverter GetConverter()
		{
			return TypeDescriptor.GetConverter(this, true);
		}

		/// <summary>
		/// Returns the default event for this instance of a component.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.ComponentModel.EventDescriptor" /> that represents
		/// the default event for this object, or null if this object does not have events.
		/// </returns>
		// Token: 0x0600A1B4 RID: 41396 RVA: 0x0023F199 File Offset: 0x0023D399
		public EventDescriptor GetDefaultEvent()
		{
			return TypeDescriptor.GetDefaultEvent(this, true);
		}

		/// <summary>
		/// Returns the default property for this instance of a component.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.ComponentModel.PropertyDescriptor" /> that represents
		/// the default property for this object, or null if this object does not have properties.
		/// </returns>
		// Token: 0x0600A1B5 RID: 41397 RVA: 0x0023F1A2 File Offset: 0x0023D3A2
		public PropertyDescriptor GetDefaultProperty()
		{
			return TypeDescriptor.GetDefaultProperty(this, true);
		}

		/// <summary>
		/// Returns an editor of the specified type for this instance of a component.
		/// </summary>
		/// <param name="editorBaseType">A <see cref="T:System.Type" /> that represents the
		/// editor for this object.</param>
		/// <returns>
		/// An <see cref="T:System.Object" /> of the specified type that is the editor
		/// for this object, or null if the editor cannot be found.
		/// </returns>
		// Token: 0x0600A1B6 RID: 41398 RVA: 0x0023F1AB File Offset: 0x0023D3AB
		public object GetEditor(Type editorBaseType)
		{
			return TypeDescriptor.GetEditor(this, editorBaseType, true);
		}

		/// <summary>
		/// Returns the events for this instance of a component.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.ComponentModel.EventDescriptorCollection" /> that
		/// represents the events for this component instance.
		/// </returns>
		// Token: 0x0600A1B7 RID: 41399 RVA: 0x0023F1B5 File Offset: 0x0023D3B5
		public EventDescriptorCollection GetEvents()
		{
			return new EventDescriptorCollection(new EventDescriptor[0]);
		}

		/// <summary>
		/// Returns the events for this instance of a component using the specified
		/// attribute array as a filter.
		/// </summary>
		/// <param name="attributes">An array of type <see cref="T:System.Attribute" /> that
		/// is used as a filter.</param>
		/// <returns>
		/// An <see cref="T:System.ComponentModel.EventDescriptorCollection" /> that
		/// represents the filtered events for this component instance.
		/// </returns>
		// Token: 0x0600A1B8 RID: 41400 RVA: 0x0023F1C2 File Offset: 0x0023D3C2
		public EventDescriptorCollection GetEvents(Attribute[] attributes)
		{
			return new EventDescriptorCollection(new EventDescriptor[0]);
		}

		/// <summary>
		/// Returns the properties for this instance of a component.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.ComponentModel.PropertyDescriptorCollection" />
		/// that represents the properties for this component instance.
		/// </returns>
		// Token: 0x0600A1B9 RID: 41401 RVA: 0x0023F1D0 File Offset: 0x0023D3D0
		public PropertyDescriptorCollection GetProperties()
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(this, true);
			return PropertyFilter.Filter(properties);
		}

		/// <summary>
		/// Returns the properties for this instance of a component using the attribute
		/// array as a filter.
		/// </summary>
		/// <param name="attributes">An array of type <see cref="T:System.Attribute" /> that
		/// is used as a filter.</param>
		/// <returns>
		/// A <see cref="T:System.ComponentModel.PropertyDescriptorCollection" />
		/// that represents the filtered properties for this component instance.
		/// </returns>
		// Token: 0x0600A1BA RID: 41402 RVA: 0x0023F1EC File Offset: 0x0023D3EC
		public PropertyDescriptorCollection GetProperties(Attribute[] attributes)
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(this, attributes, true);
			return PropertyFilter.Filter(properties);
		}

		/// <summary>
		/// Returns an object that contains the property described by the specified
		/// property descriptor.
		/// </summary>
		/// <param name="pd">A <see cref="T:System.ComponentModel.PropertyDescriptor" /> that
		/// represents the property whose owner is to be found.</param>
		/// <returns>
		/// An <see cref="T:System.Object" /> that represents the owner of the specified
		/// property.
		/// </returns>
		// Token: 0x0600A1BB RID: 41403 RVA: 0x0023F208 File Offset: 0x0023D408
		public object GetPropertyOwner(PropertyDescriptor pd)
		{
			return this;
		}

		// Token: 0x0600A1BC RID: 41404 RVA: 0x0023F20C File Offset: 0x0023D40C
		internal string GetProperWebResourceUrl(string webResourceName)
		{
			string webResourceUrl = this.Page.ClientScript.GetWebResourceUrl(this.GetWebResourceType(), webResourceName);
			return webResourceUrl.Replace("&t", "&amp;t");
		}

		// Token: 0x0600A1BD RID: 41405 RVA: 0x0023F244 File Offset: 0x0023D444
		internal Type GetWebResourceType()
		{
			Type type = base.GetType();
			while (type != typeof(RadTimeView))
			{
				type = type.BaseType;
			}
			return type;
		}

		// Token: 0x17003331 RID: 13105
		// (get) Token: 0x0600A1BE RID: 41406 RVA: 0x0023F274 File Offset: 0x0023D474
		protected internal override bool SupportsRenderingMode
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600A1BF RID: 41407 RVA: 0x0023F278 File Offset: 0x0023D478
		protected internal string GetImage(string fileName)
		{
			if (!VirtualPathUtility.IsAbsolute(fileName) && VirtualPathUtility.IsAppRelative(fileName))
			{
				return VirtualPathUtility.ToAbsolute(fileName);
			}
			if (!string.IsNullOrEmpty(this.ImagesPath.TrimStart(new char[0]).TrimEnd(new char[0])))
			{
				return base.ResolveUrl(Path.Combine(this.ImagesPath.TrimStart(new char[0]).TrimEnd(new char[0]), fileName));
			}
			return string.Empty;
		}

		// Token: 0x0600A1C0 RID: 41408 RVA: 0x0023F2F0 File Offset: 0x0023D4F0
		protected internal override void DescribeClientProperties(IScriptDescriptor descriptor)
		{
			base.DescribeProperty<int>(descriptor, "columns", this.Columns, 3);
			base.DescribeProperty<string>(descriptor, "endTime", RadTimeView.SerializeTimeSpan(this.EndTime), RadTimeView.SerializeTimeSpan(TimeSpan.Parse("23:59:59")));
			base.DescribeProperty<string>(descriptor, "interval", RadTimeView.SerializeTimeSpan(this.Interval), RadTimeView.SerializeTimeSpan(TimeSpan.Parse("1:00:00")));
			base.DescribeProperty<bool>(descriptor, "showFooter", this.ShowFooter, true);
			base.DescribeProperty<bool>(descriptor, "showHeader", this.ShowHeader, true);
			base.DescribeProperty<string>(descriptor, "startTime", RadTimeView.SerializeTimeSpan(this.StartTime), RadTimeView.SerializeTimeSpan(TimeSpan.Parse("0:0:0")));
			if (this.CustomTimeValues != null)
			{
				base.DescribeProperty<List<string>>(descriptor, "customTimes", this.SerializeCustomTimes(), null);
			}
			base.DescribeClientProperties(descriptor);
		}

		// Token: 0x0600A1C1 RID: 41409 RVA: 0x0023F3CA File Offset: 0x0023D5CA
		protected internal override void DescribeClientEvents(IScriptDescriptor descriptor)
		{
			RadWebControl.DescribeEvent(descriptor, "clientTimeSelected", this.OnClientTimeSelected);
			RadWebControl.DescribeEvent(descriptor, "clientTimeSelecting", this.OnClientTimeSelecting);
			base.DescribeClientEvents(descriptor);
		}

		// Token: 0x0600A1C2 RID: 41410 RVA: 0x0023F3F8 File Offset: 0x0023D5F8
		private static string SerializeTimeSpan(TimeSpan value)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}-{1}-{2}-{3}-{4}", new object[] { value.Days, value.Hours, value.Minutes, value.Seconds, value.Milliseconds });
		}

		// Token: 0x0600A1C3 RID: 41411 RVA: 0x0023F484 File Offset: 0x0023D684
		private List<string> SerializeCustomTimes()
		{
			List<string> customTimes = new List<string>();
			this.GetCustomTimes().ForEach(delegate(TimeSpan t)
			{
				customTimes.Add(RadTimeView.SerializeTimeSpan(t));
			});
			return customTimes;
		}

		// Token: 0x04002CFF RID: 11519
		private bool isBound;

		// Token: 0x04002D00 RID: 11520
		private TableItemStyle timeOverStyle;

		// Token: 0x04002D01 RID: 11521
		internal static readonly string TimeColName = "Time";

		// Token: 0x04002D02 RID: 11522
		private TimeDataList dataList;

		// Token: 0x04002D03 RID: 11523
		private HtmlTextWriterTag tagKey = HtmlTextWriterTag.Div;

		// Token: 0x04002D04 RID: 11524
		private DefaultTimeTemplate defaultTimeTemplate = new DefaultTimeTemplate();

		// Token: 0x04002D05 RID: 11525
		private DefaultTimeHeaderTemplate defaultTimeHeaderTemplate = new DefaultTimeHeaderTemplate();

		// Token: 0x04002D06 RID: 11526
		internal bool shouldSerializeDataSource;
	}
}
