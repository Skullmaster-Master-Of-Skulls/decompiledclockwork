using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Telerik.Licensing;
using Telerik.Web.UI.Calendar;
using Telerik.Web.UI.Calendar.Collections;
using Telerik.Web.UI.Calendar.Persistence;
using Telerik.Web.UI.Calendar.Utils;
using Telerik.Web.UI.Calendar.View;
using Telerik.Web.UI.Common;
using Telerik.Web.UI.Design.DatePickerAttributes;

namespace Telerik.Web.UI
{
	/// <summary>
	///
	/// </summary>
	/// <summary>
	/// RadCalendar class
	/// <para>You can find information on the server API of RadCalendar at <a href="https://docs.telerik.com/devtools/aspnet-ajax/controls/calendar/server-side-programming/Events/overview"></a>.</para>
	/// </summary>
	/// <summary>
	/// A highly configurable control for displaying and selecting date values from an interface laid out like a standard calendar.
	/// </summary>
	// Token: 0x02000199 RID: 409
	[ControlValueProperty("SelectedDate")]
	[ClientScriptResource("Telerik.Web.UI.RadCalendar", "Telerik.Web.UI.Calendar.RadCalendarCommonScript.js")]
	[EmbeddedSkin("Calendar", typeof(RadCalendar))]
	[LicenseProvider(typeof(TelerikLicenseProvider))]
	[RequiredCss("Telerik.Web.UI.Skins.Common.fonticons.css", RenderMode.Lightweight, typeof(RadCalendar))]
	[ToolboxBitmap(typeof(RadCalendar), "Telerik.Web.UI.Calendar.png")]
	[ToolboxData("<{0}:RadCalendar Runat=\"server\"></{0}:RadCalendar>")]
	[TelerikToolboxCategory("Calendar, Scheduler and Gantt")]
	[Designer("Telerik.Web.Design.RadCalendarDesigner, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4")]
	[ParseChildren(true)]
	[PersistChildren(false)]
	[DefaultEvent("SelectionChanged")]
	[DefaultProperty("SelectedDate")]
	[RequiredCss("Telerik.Web.UI.Skins.Common.MaterialRipple.css", RenderMode.Lightweight, typeof(RadCalendar))]
	[Description("Telerik RadCalendar")]
	[ClientScriptResource("Telerik.Web.UI.RadCalendar", "Telerik.Web.UI.Calendar.RadCalendarScript.js")]
	[EmbeddedSkin("Calendar", "Default", typeof(RadCalendar))]
	[ClientScriptResource("Telerik.Web.UI.RadCalendar", "Telerik.Web.UI.Common.Navigation.OverlayScript.js")]
	[RequiredScript(typeof(MaterialRipple))]
	[RequiredScript(typeof(jQuery))]
	[LightweightRendering]
	[RequiredCss("Telerik.Web.UI.Skins.Common.fonticons.css", RenderMode.Lightweight, typeof(RadCalendar))]
	[RequiredCss("Telerik.Web.UI.Skins.Common.common.css", RenderMode.Lightweight, typeof(RadCalendar))]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class RadCalendar : PropertiesControl, ILocalizableControl, IPostBackEventHandler, INamingContainer
	{
		// Token: 0x06000DDB RID: 3547 RVA: 0x0003467D File Offset: 0x0003287D
		public RadCalendar()
		{
			this._CalendarDayTemplates = new CalendarDayTemplateCollection();
		}

		/// <summary>
		/// Gets or sets the
		/// <a href="RadCalendar~Telerik.Web.UI.MonthYearFastNavigationSettings.html">MonthYearFastNavigationSettings</a>
		/// object whose inner properties can be used to modify the fast Month/Year client
		/// navigation settings.
		/// </summary>
		/// <value><see cref="T:Telerik.Web.UI.MonthYearFastNavigationSettings">MonthYearFastNavigationSettings</see></value>
		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06000DDD RID: 3549 RVA: 0x000346F0 File Offset: 0x000328F0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Category("Navigation Management")]
		[Description("The subproperties can be used to modify the fast Month/Year navigation popup settings.")]
		public MonthYearFastNavigationSettings FastNavigationSettings
		{
			get
			{
				if (this._fastNavigaionSettings == null)
				{
					this._fastNavigaionSettings = new MonthYearFastNavigationSettings(this.ViewState, this);
				}
				return this._fastNavigaionSettings;
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06000DDE RID: 3550 RVA: 0x00034712 File Offset: 0x00032912
		protected internal override bool SupportsRenderingMode
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Returns whether RadCalendar is currently in design mode.
		/// </summary>
		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06000DDF RID: 3551 RVA: 0x00034715 File Offset: 0x00032915
		internal bool IsDesignMode
		{
			get
			{
				return base.DesignMode;
			}
		}

		/// <summary>Gets or sets default path for the grid images when EnableEmbeddedSkins is set to false.</summary>
		/// <value>A string containing the path for the grid images. The default is string.Empty.</value>
		/// <remarks>
		/// <para>
		///
		/// </para>
		/// </remarks>
		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06000DE0 RID: 3552 RVA: 0x0003471D File Offset: 0x0003291D
		// (set) Token: 0x06000DE1 RID: 3553 RVA: 0x0003474C File Offset: 0x0003294C
		[Category("Appearance")]
		[DefaultValue("")]
		[NotifyParentProperty(true)]
		[Description("Specifies default path for the grid images when EnableEmbeddedSkins is set to false.")]
		public virtual string ImagesPath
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

		/// <summary>Gets or sets whether popup shadows will appear.</summary>
		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06000DE2 RID: 3554 RVA: 0x0003475F File Offset: 0x0003295F
		// (set) Token: 0x06000DE3 RID: 3555 RVA: 0x0003478A File Offset: 0x0003298A
		[ClientControlProperty]
		[Description("Gets or sets whether popup shadows will appear around the month-year fast navigation.")]
		[DefaultValue(true)]
		[Category("Appearance")]
		[ClientPropertyName("_enableShadows")]
		public bool EnableShadows
		{
			get
			{
				return this.ViewState["EnableShadows"] == null || (bool)this.ViewState["EnableShadows"];
			}
			set
			{
				this.ViewState["EnableShadows"] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the calendar will create an overlay element to ensure popups are over a flash element or Java applet.</summary>
		/// <value>The default value is <strong>false</strong>.</value>
		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x000347A4 File Offset: 0x000329A4
		// (set) Token: 0x06000DE5 RID: 3557 RVA: 0x000347DE File Offset: 0x000329DE
		[Category("Behavior")]
		[Description("Gets or sets a value indicating whether the calendar will create an overlay element to ensure popups are over a flash element or Java applet.")]
		[DefaultValue(false)]
		[Browsable(true)]
		[Bindable(true)]
		public bool Overlay
		{
			get
			{
				bool? flag = this.ViewState["Overlay"] as bool?;
				return flag != null && flag.Value;
			}
			set
			{
				this.ViewState["Overlay"] = value;
			}
		}

		/// <summary>
		/// Set this property to false if like to disable the selection of weekends.
		/// The default value is true.
		/// </summary>
		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x000347F8 File Offset: 0x000329F8
		// (set) Token: 0x06000DE7 RID: 3559 RVA: 0x00034832 File Offset: 0x00032A32
		[Browsable(true)]
		[Category("Behavior")]
		[Description("Set this property to false if like to disable the selection of weekends.")]
		[DefaultValue(false)]
		[Bindable(true)]
		public bool EnableWeekends
		{
			get
			{
				bool? flag = this.ViewState["_EW"] as bool?;
				return flag == null || flag.Value;
			}
			set
			{
				this.ViewState["_EW"] = value;
			}
		}

		/// <summary>
		/// When set to true enables support for WAI-ARIA
		/// </summary>
		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x0003484A File Offset: 0x00032A4A
		// (set) Token: 0x06000DE9 RID: 3561 RVA: 0x0003486B File Offset: 0x00032A6B
		[Category("Behavior")]
		[DefaultValue(false)]
		[Description("When set to true enables support for WAI-ARIA")]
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

		/// <summary>
		/// Gets or sets the enable client side navigation with arrow keys.
		/// </summary>
		/// <value>The enable client side navigation with arrow keys.</value>
		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06000DEA RID: 3562 RVA: 0x00034884 File Offset: 0x00032A84
		// (set) Token: 0x06000DEB RID: 3563 RVA: 0x000348AD File Offset: 0x00032AAD
		[Category("Action")]
		[Description("Enable client side navigation with arrow keys")]
		[DefaultValue(false)]
		[NotifyParentProperty(true)]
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
		/// Gets or sets the <strong>RadCalendar</strong> range selection mode.
		/// Default value is <strong>None</strong>.
		/// </summary>
		/// <remarks>
		/// 	<list type="table">
		/// 		<listheader>
		/// 			<term>Member</term>
		/// 			<description>Description</description>
		/// 		</listheader>
		/// 		<item>
		/// 			<term><strong>None</strong></term>
		/// 			<description>Does not allow range selection.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><strong>OnKeyHold</strong></term>
		/// 			<description>Allow range selection by pressing [Shift] key and clicking on the date.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><strong>None</strong></term>
		/// 			<description>Allow range selection by clicking consecutively two dates.</description>
		/// 		</item>
		/// 	</list>
		/// </remarks>
		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06000DEC RID: 3564 RVA: 0x000348C8 File Offset: 0x00032AC8
		// (set) Token: 0x06000DED RID: 3565 RVA: 0x000348F1 File Offset: 0x00032AF1
		[Description("Gets or sets the range selection mode of the calendar component.")]
		[NotifyParentProperty(true)]
		[Category("Action")]
		[DefaultValue(RangeSelectionMode.None)]
		public RangeSelectionMode RangeSelectionMode
		{
			get
			{
				object obj = this.Properties["RangeSelectionMode"];
				if (obj != null)
				{
					return (RangeSelectionMode)obj;
				}
				return RangeSelectionMode.None;
			}
			set
			{
				this.Properties["RangeSelectionMode"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the Cascading Style Sheet (CSS) class rendered by the Web server
		/// control on the client.
		/// </summary>
		/// <value>
		/// The CSS class rendered by the Web server control on the client. The default is
		/// <strong>calendarWrapper_[skin name]</strong>.
		/// </value>
		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06000DEE RID: 3566 RVA: 0x00034909 File Offset: 0x00032B09
		// (set) Token: 0x06000DEF RID: 3567 RVA: 0x00034911 File Offset: 0x00032B11
		[NotifyParentProperty(true)]
		[DefaultValue("")]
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
		/// Gets or sets the visibility of the control.
		/// </summary>
		/// <value>The visibility of the control.</value>
		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x0003491A File Offset: 0x00032B1A
		// (set) Token: 0x06000DF1 RID: 3569 RVA: 0x00034922 File Offset: 0x00032B22
		[DatePickerBrowsable(false)]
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

		/// <summary>
		/// Gets or sets a collection of type
		/// <a href="RadCalendar~Telerik.Web.UI.Base.Calendar.Collections.CalendarDayTemplateCollection.html">
		/// CalendarDayTemplateCollection</a> which stores the created templates to use with
		/// <a href="RadCalendar~Telerik.Web.UI.RadCalendar.html">RadCalendar</a>. All of the
		/// items are represented by
		/// <a href="RadCalendar~Telerik.Web.UI.DayTemplate.html">DayTemplate</a>
		/// instances.
		/// </summary>
		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x0003492B File Offset: 0x00032B2B
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Category("Appearance")]
		[Description("The collection of the CalendarDayTemplates of RadCalendar.")]
		[DatePickerBrowsable(false)]
		public CalendarDayTemplateCollection CalendarDayTemplates
		{
			get
			{
				return this._CalendarDayTemplates;
			}
		}

		/// <summary>
		/// Gets the instance of
		/// <a href="RadCalendar~Telerik.Web.UI.Base.Calendar.Clientside.CalendarClientEvents.html">
		/// CalendarClientEvents</a> class which defines the JavaScript functions (client-side
		/// event handlers) that are invoked when specific client-side events are raised.
		/// </summary>
		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06000DF3 RID: 3571 RVA: 0x00034934 File Offset: 0x00032B34
		[Description("A set of properties that get or set the names of the JavaScript functions that are invoked upon specific client-side events.")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Category("Client Settings")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public CalendarClientEvents ClientEvents
		{
			get
			{
				object obj = this.Properties["ClientEvents"];
				if (obj == null)
				{
					obj = (this.Properties["ClientEvents"] = new CalendarClientEvents());
				}
				return (CalendarClientEvents)obj;
			}
		}

		/// <summary>
		/// Gets or sets whether the repeatable days logic should be supported on the client
		/// (effective for client calendar - with set property
		/// <a href="RadCalendar~Telerik.Web.UI.RadCalendar~AutoPostBack.html">AutoPostBack</a>="false").
		/// </summary>
		/// <value>
		/// 	<strong>true</strong>, if the repeatable days logic should be supported on the
		/// client; otherwise, <strong>false</strong>. The default value is
		/// <strong>true</strong>.
		/// </value>
		/// <remarks>
		/// The <strong>EnableRepeatableDaysOnClient</strong> property has effect over the
		/// logic of the recurring events to the calendar. It should be true, if you wants the
		/// repeatable days to be supported by a calendar with AutoPostBack="false". If you are not
		/// using repeatable days or/and client calendar, you can improve the calendar performance
		/// by setting it to false.
		/// </remarks>
		/// <seealso cref="P:Telerik.Web.UI.RadCalendar.SpecialDays">SpecialDays Property</seealso>
		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06000DF4 RID: 3572 RVA: 0x00034974 File Offset: 0x00032B74
		// (set) Token: 0x06000DF5 RID: 3573 RVA: 0x000349A2 File Offset: 0x00032BA2
		[ClientControlProperty]
		[DefaultValue(true)]
		[Description("Gets or sets whether the repeatable days logic should be supported on the client (effective for client calendar).")]
		[Category("Client Settings")]
		[NotifyParentProperty(true)]
		public bool EnableRepeatableDaysOnClient
		{
			get
			{
				object obj = this.Properties["EnableRepeatableDaysOnClient"];
				return !(obj is bool) || (bool)obj;
			}
			set
			{
				this.Properties["EnableRepeatableDaysOnClient"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the format string that will be applied to the dates presented in the
		/// calendar area.
		/// </summary>
		/// <remarks>
		/// For additional details see <a href="DateFormat.html">Date Format Pattern</a>
		/// topic
		/// </remarks>
		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x000349BC File Offset: 0x00032BBC
		// (set) Token: 0x06000DF7 RID: 3575 RVA: 0x000349E9 File Offset: 0x00032BE9
		[Localizable(true)]
		[NotifyParentProperty(true)]
		[Description("Gets or sets the formatting string that will be applied to the days in the calendar.")]
		[Category("MonthView Specific Settings")]
		[ClientControlProperty]
		[DefaultValue("%d")]
		public string CellDayFormat
		{
			get
			{
				string text = (string)this.Properties["CellDayFormat"];
				if (text != null)
				{
					return text;
				}
				return "%d";
			}
			set
			{
				this.Properties["CellDayFormat"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the the count of rows to be displayed by a single
		/// <a href="RadCalendar~Telerik.Web.UI.Base.Calendar.CalendarView.html">CalendarView</a>.
		/// </summary>
		/// <remarks>
		/// If the calendar represents a multi view, this property applies to the child views
		/// inside the multi view.
		/// </remarks>
		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06000DF8 RID: 3576 RVA: 0x000349FC File Offset: 0x00032BFC
		// (set) Token: 0x06000DF9 RID: 3577 RVA: 0x00034A25 File Offset: 0x00032C25
		[NotifyParentProperty(true)]
		[ClientControlProperty]
		[Category("General View Settings")]
		[DefaultValue(6)]
		[Description("The the count of rows to be displayed by a single CalendarView")]
		public int SingleViewRows
		{
			get
			{
				object obj = this.Properties["SingleViewRows"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 6;
			}
			set
			{
				this.Properties["SingleViewRows"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the the count of columns to be displayed by a single
		/// <a href="RadCalendar~Telerik.Web.UI.Base.Calendar.CalendarView.html">CalendarView</a>.
		/// </summary>
		/// <remarks>
		/// If the calendar represents a multi view, this property applies to the child views
		/// inside the multi view.
		/// </remarks>
		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06000DFA RID: 3578 RVA: 0x00034A40 File Offset: 0x00032C40
		// (set) Token: 0x06000DFB RID: 3579 RVA: 0x00034A69 File Offset: 0x00032C69
		[DefaultValue(7)]
		[Category("General View Settings")]
		[NotifyParentProperty(true)]
		[Description("The the count of columns to be displayed by a single CalendarView")]
		[ClientControlProperty]
		public int SingleViewColumns
		{
			get
			{
				object obj = this.Properties["SingleViewColumns"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 7;
			}
			set
			{
				this.Properties["SingleViewColumns"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the Width applied to a single
		/// <a href="RadCalendar~Telerik.Web.UI.Base.Calendar.CalendarView.html">CalendarView</a>.
		/// </summary>
		/// <remarks>
		/// If the calendar represents a multi view, this property applies to the child views
		/// inside the multi view.
		/// </remarks>
		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06000DFC RID: 3580 RVA: 0x00034A84 File Offset: 0x00032C84
		// (set) Token: 0x06000DFD RID: 3581 RVA: 0x00034AB6 File Offset: 0x00032CB6
		[Description("The width applied to a single CalendarView")]
		[DefaultValue(typeof(Unit), "0px")]
		[NotifyParentProperty(true)]
		[Category("General View Settings")]
		public Unit SingleViewWidth
		{
			get
			{
				object obj = this.Properties["SingleViewWidth"];
				if (obj != null)
				{
					return (Unit)obj;
				}
				return new Unit("0px");
			}
			set
			{
				this.Properties["SingleViewWidth"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the Height applied to a single
		/// <a href="RadCalendar~Telerik.Web.UI.Base.Calendar.CalendarView.html">CalendarView</a>.
		/// </summary>
		/// <remarks>
		/// If the calendar represents a multi view, this property applies to the child views
		/// inside the multi view.
		/// </remarks>
		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06000DFE RID: 3582 RVA: 0x00034AD0 File Offset: 0x00032CD0
		// (set) Token: 0x06000DFF RID: 3583 RVA: 0x00034B02 File Offset: 0x00032D02
		[DefaultValue(typeof(Unit), "0px")]
		[Category("General View Settings")]
		[Description("The Height applied to a single CalendarView")]
		[NotifyParentProperty(true)]
		public Unit SingleViewHeight
		{
			get
			{
				object obj = this.Properties["SingleViewHeight"];
				if (obj != null)
				{
					return (Unit)obj;
				}
				return new Unit("0px");
			}
			set
			{
				this.Properties["SingleViewHeight"] = value;
			}
		}

		/// <summary>
		/// 	<para>Gets or sets the predefined pairs of rows and columns, so that the product of
		///     the two values is exactly 42, which guarantees valid calendar layout. It is applied
		///     on a single view level to every
		///     <a href="RadCalendar~Telerik.Web.UI.Base.Calendar.MonthView.html">MonthView</a>
		///     instance in the calendar.</para>
		/// </summary>
		/// <remarks>
		/// 	<para>The following values are applicable and defined in the MonthLayout
		///     enumeration:<br />
		/// 		<br />
		///     Layout_7columns_x_6rows - horizontal layout<br />
		/// 		<br />
		///     Layout_14columns_x_3rows - horizontal layout<br />
		/// 		<br />
		///     Layout_21columns_x_2rows - horizontal layout<br />
		/// 		<br />
		///     Layout_7rows_x_6columns - vertical layout, required when
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~UseDaysAsSelectors.html">UseDaysAsSelectors</a>
		///     is true and
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~Orientation.html">Orientation</a>
		///     is set to
		///     <a href="RadCalendar~Telerik.Web.UI.Base.Calendar.Enumerations.Orientation.html">
		///     RenderInColumns</a>.<br />
		/// 		<br />
		///     Layout_14rows_x_3columns - vertical layout, required when
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~UseDaysAsSelectors.html">UseDaysAsSelectors</a>
		///     is true and
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~Orientation.html">Orientation</a>
		///     is set to
		///     <a href="RadCalendar~Telerik.Web.UI.Base.Calendar.Enumerations.Orientation.html">
		///     RenderInColumns</a>.<br />
		/// 		<br />
		///     Layout_21rows_x_2columns - vertical layout, required when
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~UseDaysAsSelectors.html">UseDaysAsSelectors</a>
		///     is true and
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~Orientation.html">Orientation</a>
		///     is set to
		///     <a href="RadCalendar~Telerik.Web.UI.Base.Calendar.Enumerations.Orientation.html">
		///     RenderInColumns</a>.</para>
		/// </remarks>
		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06000E00 RID: 3584 RVA: 0x00034B1C File Offset: 0x00032D1C
		// (set) Token: 0x06000E01 RID: 3585 RVA: 0x00034B48 File Offset: 0x00032D48
		[Description("This property allows using presets, regarding the layout of the calendar area. Sets or gets predefined pairs of rows and columns, so that the product of the two values is exactly 42, which guarantees valid calendar layout.")]
		[DefaultValue(MonthLayout.Layout_7columns_x_6rows)]
		[NotifyParentProperty(true)]
		[Category("General View Settings")]
		public MonthLayout MonthLayout
		{
			get
			{
				object obj = this.Properties["MonthLayout"];
				if (obj != null)
				{
					return (MonthLayout)obj;
				}
				return MonthLayout.Layout_7columns_x_6rows;
			}
			set
			{
				this.Properties["MonthLayout"] = value;
				if (value <= MonthLayout.Layout_7rows_x_6columns)
				{
					switch (value)
					{
					case MonthLayout.Layout_7columns_x_6rows:
						this.SingleViewRows = 6;
						this.SingleViewColumns = 7;
						return;
					case MonthLayout.Layout_14columns_x_3rows:
						this.SingleViewRows = 3;
						this.SingleViewColumns = 14;
						return;
					case (MonthLayout)3:
						break;
					case MonthLayout.Layout_21columns_x_2rows:
						this.SingleViewRows = 2;
						this.SingleViewColumns = 21;
						return;
					default:
						if (value != MonthLayout.Layout_7rows_x_6columns)
						{
							return;
						}
						this.SingleViewRows = 7;
						this.SingleViewColumns = 6;
						return;
					}
				}
				else
				{
					if (value == MonthLayout.Layout_14rows_x_3columns)
					{
						this.SingleViewRows = 14;
						this.SingleViewColumns = 3;
						return;
					}
					if (value != MonthLayout.Layout_21rows_x_2columns)
					{
						return;
					}
					this.SingleViewRows = 21;
					this.SingleViewColumns = 2;
				}
			}
		}

		/// <summary>
		/// 	<para>Gets or sets the horizontal alignment of the date cells content inside the
		///     calendar area.</para>
		/// 	<para>The HorizontalAlign enumeration is defined in
		///     <strong>System.Web.UI.WebControls</strong></para>
		/// </summary>
		/// <remarks>
		/// 	<list type="table">
		/// 		<listheader>
		/// 			<term>
		/// 				<para align="left">Member name</para>
		/// 			</term>
		/// 			<description>
		/// 				<para align="left">Description</para>
		/// 			</description>
		/// 		</listheader>
		/// 		<item>
		/// 			<term>
		/// 				<para align="left"><b>Center</b></para>
		/// 			</term>
		/// 			<description>The contents of a container are centered.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><b>Justify</b></term>
		/// 			<description>The contents of a container are uniformly spread out and
		///             aligned with both the left and right margins.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><b>Left</b></term>
		/// 			<description>The contents of a container are left justified.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><b>NotSet</b></term>
		/// 			<description>The horizontal alignment is not set.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><b>Right</b></term>
		/// 			<description>The contents of a container are right justified.</description>
		/// 		</item>
		/// 	</list>
		/// </remarks>
		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06000E02 RID: 3586 RVA: 0x00034BF8 File Offset: 0x00032DF8
		// (set) Token: 0x06000E03 RID: 3587 RVA: 0x00034C21 File Offset: 0x00032E21
		[Category("General View Settings")]
		[Description("Specifies the horizonal alignment of the day cells in the calendar")]
		[DefaultValue(HorizontalAlign.Center)]
		[NotifyParentProperty(true)]
		public HorizontalAlign CellAlign
		{
			get
			{
				object obj = this.Properties["CellAlign"];
				if (obj != null)
				{
					return (HorizontalAlign)obj;
				}
				return HorizontalAlign.Center;
			}
			set
			{
				this.Properties["CellAlign"] = value;
			}
		}

		/// <summary>
		/// 	<para>Gets or sets the vertical alignment of the date cells content inside the
		///     calendar area.</para>
		/// 	<para>The VerticalAlign enumeration is defined in
		///     <strong>System.Web.UI.WebControls</strong></para>
		/// </summary>
		/// <remarks>
		/// 	<list type="table">
		/// 		<listheader>
		/// 			<term>Member name</term>
		/// 			<description>Description</description>
		/// 		</listheader>
		/// 		<item>
		/// 			<term><b>Bottom</b></term>
		/// 			<description>Text or object is aligned with the bottom of the enclosing
		///             control.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><b>Middle</b></term>
		/// 			<description>Text or object is aligned with the center of the enclosing
		///             control.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><b>NotSet</b></term>
		/// 			<description>Vertical alignment is not set.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><b>Top</b></term>
		/// 			<description>Text or object is aligned with the top of the enclosing
		///             control.</description>
		/// 		</item>
		/// 	</list>
		/// </remarks>
		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06000E04 RID: 3588 RVA: 0x00034C3C File Offset: 0x00032E3C
		// (set) Token: 0x06000E05 RID: 3589 RVA: 0x00034C65 File Offset: 0x00032E65
		[Category("General View Settings")]
		[Description("Specifies the vertical alignment of the day cells in the calendar.")]
		[NotifyParentProperty(true)]
		[DefaultValue(VerticalAlign.Middle)]
		public VerticalAlign CellVAlign
		{
			get
			{
				object obj = this.Properties["CellVAlign"];
				if (obj != null)
				{
					return (VerticalAlign)obj;
				}
				return VerticalAlign.Middle;
			}
			set
			{
				this.Properties["CellVAlign"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the the count of rows to be displayed by a multi month
		/// <a href="RadCalendar~Telerik.Web.UI.Base.Calendar.CalendarView.html">CalendarView</a>.
		/// </summary>
		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06000E06 RID: 3590 RVA: 0x00034C80 File Offset: 0x00032E80
		// (set) Token: 0x06000E07 RID: 3591 RVA: 0x00034CA9 File Offset: 0x00032EA9
		[DefaultValue(1)]
		[ClientControlProperty]
		[NotifyParentProperty(true)]
		[Description("Gets or sets the number of month rows in a multi view calendar.")]
		[DatePickerBrowsable(false)]
		[Category("General View Settings")]
		public int MultiViewRows
		{
			get
			{
				object obj = this.Properties["MultiViewRows"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 1;
			}
			set
			{
				this.Properties["MultiViewRows"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the the count of columns to be displayed by a multi month
		/// <a href="RadCalendar~Telerik.Web.UI.Base.Calendar.CalendarView.html">CalendarView</a>.
		/// </summary>
		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06000E08 RID: 3592 RVA: 0x00034CC4 File Offset: 0x00032EC4
		// (set) Token: 0x06000E09 RID: 3593 RVA: 0x00034CED File Offset: 0x00032EED
		[Category("General View Settings")]
		[Description("Gets or sets the number of month columns in a multi view calendar.")]
		[DatePickerBrowsable(false)]
		[ClientControlProperty]
		[NotifyParentProperty(true)]
		[DefaultValue(1)]
		public int MultiViewColumns
		{
			get
			{
				object obj = this.Properties["MultiViewColumns"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 1;
			}
			set
			{
				this.Properties["MultiViewColumns"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the maximum date valid for selection by
		/// Telerik RadCalendar. Must be interpreted as the Higher bound of the valid
		/// dates range available for selection. Telerik RadCalendar will not allow
		/// navigation or selection past this date.
		/// </summary>
		/// <remarks>
		/// This property has a default value of <font size="1"><strong>12/30/2099</strong>
		/// (Gregorian calendar date).</font>
		/// </remarks>
		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06000E0A RID: 3594 RVA: 0x00034D08 File Offset: 0x00032F08
		// (set) Token: 0x06000E0B RID: 3595 RVA: 0x00034D48 File Offset: 0x00032F48
		[DatePickerBrowsable(false)]
		[Category("Dates Management")]
		[NotifyParentProperty(true)]
		[DefaultValue(typeof(DateTime), "12/30/2099")]
		[Description("Gets or sets the maximal date valid for selection by Telerik RadCalendar. Must be interpreted as the Higher bound of the valid dates range available for selection. Telerik RadCalendar will not allow navigation or selection past this date.")]
		public DateTime RangeMaxDate
		{
			get
			{
				DateTime dateTime = new DateTime(2099, 12, 30);
				object obj = this.Properties["MaxD"];
				if (!(obj is DateTime))
				{
					return dateTime;
				}
				return (DateTime)obj;
			}
			set
			{
				DateTime dateTime = RadCalendar.TruncateTimeComponent(value);
				this.Properties["MaxD"] = dateTime;
			}
		}

		/// <summary>
		/// Gets or sets the minimal date valid for selection by
		/// Telerik RadCalendar. Must be interpreted as the Lower bound of the valid
		/// dates range available for selection. Telerik RadCalendar will not allow
		/// navigation or selection prior to this date.
		/// </summary>
		/// <remarks>
		/// This property has a default value of <font size="1"><strong>1/1/1980</strong>
		/// (Gregorian calendar date).</font>
		/// </remarks>
		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06000E0C RID: 3596 RVA: 0x00034D74 File Offset: 0x00032F74
		// (set) Token: 0x06000E0D RID: 3597 RVA: 0x00034DB0 File Offset: 0x00032FB0
		[DatePickerBrowsable(false)]
		[NotifyParentProperty(true)]
		[Description("Gets or sets the minimal date valid for selection by Telerik RadCalendar. Must be interpreted as the Lower bound of the valid dates range available for selection. Telerik RadCalendar will not allow navigation or selection prior to this date.")]
		[Category("Dates Management")]
		[DefaultValue(typeof(DateTime), "1/1/1980")]
		public DateTime RangeMinDate
		{
			get
			{
				DateTime dateTime = new DateTime(1980, 1, 1);
				object obj = this.Properties["MinD"];
				if (!(obj is DateTime))
				{
					return dateTime;
				}
				return (DateTime)obj;
			}
			set
			{
				DateTime dateTime = RadCalendar.TruncateTimeComponent(value);
				this.Properties["MinD"] = dateTime;
			}
		}

		/// <summary>
		/// 	<para>Specifies the day to display as the first day of the week on the
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar.html">RadCalendar</a>
		///     control.</para>
		/// 	<para>The FirstDayOfWeek enumeration can be found in
		///     <strong>System.Web.UI.WebControls</strong> Namespace.</para>
		/// </summary>
		/// <remarks>
		/// 	<para>The <b>FirstDayOfWeek</b> enumeration represents the values that specify
		///     which day to display as the first day of the week on the
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar.html">RadCalendar</a>
		///     control.</para>
		/// 	<list type="table">
		/// 		<listheader>
		/// 			<term>Member name</term>
		/// 			<description>Description</description>
		/// 		</listheader>
		/// 		<item>
		/// 			<term><b>Default</b></term>
		/// 			<description>The first day of the week is specified by the system
		///             settings.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><b>Friday</b></term>
		/// 			<description>The first day of the week is Friday.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><b>Monday</b></term>
		/// 			<description>The first day of the week is Monday.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><b>Saturday</b></term>
		/// 			<description>The first day of the week is Saturday.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><b>Sunday</b></term>
		/// 			<description>The first day of the week is Sunday.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><b>Thursday</b></term>
		/// 			<description>The first day of the week is Thursday.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><b>Tuesday</b></term>
		/// 			<description>The first day of the week is Tuesday.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><b>Wednesday</b></term>
		/// 			<description>The first day of the week is Wednesday.</description>
		/// 		</item>
		/// 	</list>
		/// </remarks>
		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06000E0E RID: 3598 RVA: 0x00034DDC File Offset: 0x00032FDC
		// (set) Token: 0x06000E0F RID: 3599 RVA: 0x00034E05 File Offset: 0x00033005
		[Category("Dates Management")]
		[Description("Specifies the day to display as the first day of the week.")]
		[NotifyParentProperty(true)]
		[DefaultValue(FirstDayOfWeek.Default)]
		public FirstDayOfWeek FirstDayOfWeek
		{
			get
			{
				object obj = this.Properties["FirstDayOfWeek"];
				if (obj != null)
				{
					return (FirstDayOfWeek)obj;
				}
				return FirstDayOfWeek.Default;
			}
			set
			{
				if (value < FirstDayOfWeek.Sunday || value > FirstDayOfWeek.Default)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.Properties["FirstDayOfWeek"] = value;
			}
		}

		/// <summary>
		/// Sets or returns the currently selected date. The default value is the value of
		/// <strong>System.DateTime.MinValue</strong>.
		/// </summary>
		/// <remarks>
		/// 	<para>Use the <b>SelectedDate</b> property to determine the selected date on the
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar.html">RadCalendar</a>
		///     control.</para>
		/// 	<para>The <b>SelectedDate</b> property and the
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~SelectedDates.html">SelectedDates</a>
		///     collection are closely related. When the
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~EnableMultiSelect.html">EnableMultiSelect</a>
		///     property is set to <b>false</b>, a mode that allows only a single date selection,
		///     <b>SelectedDate</b> and <b>SelectedDates[0]</b> have the same value and
		///     <b>SelectedDates.Count</b> equals 1. When the <b>EnableMultiSelect</b> property is
		///     set to <b>true</b>, mode that allows multiple date selections, <b>SelectedDate</b>
		///     and <b>SelectedDates[0]</b> have the same value.</para>
		/// 	<para>The <b>SelectedDate</b> property is set using a System.DateTime
		///     object.</para>
		/// 	<para>When the user selects a date on the <strong>RadCalendar</strong> control, the
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~SelectionChanged_EV.html">SelectionChanged</a>
		///     event is raised. The <b>SelectedDate</b> property is updated to the selected date.
		///     The <b>SelectedDates</b> collection is also updated to contain just this
		///     date.</para>
		/// 	<blockquote class="dtBlock">
		/// 		<b class="le">Note</b> Both the <b>SelectedDate</b> property and the
		///         <b>SelectedDates</b> collection are updated before the <b>SelectionChanged</b>
		///         event is raised. You can override the date selection by using the
		///         <strong>OnSelectionChanged</strong> event handler to manually set the
		///         <b>SelectedDate</b> property. The <b>SelectionChanged</b> event does not get
		///         raised when this property is programmatically set.
		///     </blockquote>
		/// </remarks>
		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06000E10 RID: 3600 RVA: 0x00034E30 File Offset: 0x00033030
		// (set) Token: 0x06000E11 RID: 3601 RVA: 0x00034E5C File Offset: 0x0003305C
		[SimplePersistenceSetting]
		[DatePickerBrowsable(false)]
		[Category("Dates Management")]
		public DateTime SelectedDate
		{
			get
			{
				if (this.SelectedDates.Count == 0)
				{
					return DateTime.MinValue;
				}
				return this.SelectedDates[0].Date;
			}
			set
			{
				DateTime dateTime = RadCalendar.TruncateTimeComponent(value);
				if (dateTime == DateTime.MinValue)
				{
					this.SelectedDates.Clear();
					return;
				}
				this.SelectedDates.SelectRange(dateTime, dateTime);
			}
		}

		/// <summary>
		/// Gets or sets the start date when calendar range selection is enabled.
		/// </summary>
		/// <value>The start date when calendar range selection is enabled.</value>
		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06000E12 RID: 3602 RVA: 0x00034E98 File Offset: 0x00033098
		// (set) Token: 0x06000E13 RID: 3603 RVA: 0x00034ED4 File Offset: 0x000330D4
		[DefaultValue(typeof(DateTime), "1/1/1980")]
		[NotifyParentProperty(true)]
		[Description("Gets or sets the start date when calendar range selection is enabled.")]
		[DatePickerBrowsable(false)]
		[Category("Dates Management")]
		public DateTime RangeSelectionStartDate
		{
			get
			{
				DateTime dateTime = new DateTime(1980, 1, 1);
				object obj = this.Properties["RangeSelectionStartDate"];
				if (!(obj is DateTime))
				{
					return dateTime;
				}
				return (DateTime)obj;
			}
			set
			{
				DateTime dateTime = RadCalendar.TruncateTimeComponent(value);
				this.Properties["RangeSelectionStartDate"] = dateTime;
			}
		}

		/// <summary>
		/// Gets or sets the end date when calendar range selection is enabled.
		/// </summary>
		/// <value>The end date when calendar range selection is enabled.</value>
		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06000E14 RID: 3604 RVA: 0x00034F00 File Offset: 0x00033100
		// (set) Token: 0x06000E15 RID: 3605 RVA: 0x00034F40 File Offset: 0x00033140
		[Description("Gets or sets the end date when calendar range selection is enabled.")]
		[DatePickerBrowsable(false)]
		[DefaultValue(typeof(DateTime), "12/30/2099")]
		[NotifyParentProperty(true)]
		[Category("Dates Management")]
		public DateTime RangeSelectionEndDate
		{
			get
			{
				DateTime dateTime = new DateTime(2099, 12, 30);
				object obj = this.Properties["RangeSelectionEndDate"];
				if (!(obj is DateTime))
				{
					return dateTime;
				}
				return (DateTime)obj;
			}
			set
			{
				DateTime dateTime = RadCalendar.TruncateTimeComponent(value);
				this.Properties["RangeSelectionEndDate"] = dateTime;
				if (this.RangeSelectionStartDate != new DateTime(1980, 1, 1) && dateTime != new DateTime(2099, 12, 30))
				{
					this.SelectedDates.SelectRange(this.RangeSelectionStartDate, dateTime);
				}
			}
		}

		/// <summary>
		/// Gets or sets the value that is used by
		/// <a href="RadCalendar~Telerik.Web.UI.RadCalendar.html">RadCalendar</a> to determine
		/// the viewable area displayed .
		/// </summary>
		/// <remarks>
		/// 	<para>By default, the <strong>FocusedDate</strong> property returns the current
		///     system date when in runtime, and in design mode defaults to
		///     <strong>System.DateTime.MinValue.</strong> When the <strong>FocusedDate</strong> is
		///     set, from that point, the value returned by the <strong>FocusedDate</strong>
		///     property is the one the user sets.</para>
		/// </remarks>
		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06000E16 RID: 3606 RVA: 0x00034FAC File Offset: 0x000331AC
		// (set) Token: 0x06000E17 RID: 3607 RVA: 0x00035034 File Offset: 0x00033234
		[DefaultValue(typeof(DateTime), "1/1/1980")]
		[Category("Dates Management")]
		[NotifyParentProperty(true)]
		[Description("The date used by RadCalendar to determine the viewable area displayed")]
		[DatePickerBrowsable(false)]
		[SimplePersistenceSetting]
		public DateTime FocusedDate
		{
			get
			{
				DateTime dateTime = (this.IsDesignMode ? new DateTime(1980, 1, 1) : DateTime.Today);
				object obj = this.Properties["FocD"];
				if (obj is DateTime)
				{
					dateTime = (DateTime)obj;
				}
				if (this.MultiViewColumns == 1 && this.MultiViewRows == 1)
				{
					if (dateTime > this.RangeMaxDate)
					{
						dateTime = this.RangeMaxDate;
					}
					else if (dateTime < this.RangeMinDate)
					{
						dateTime = this.RangeMinDate;
					}
				}
				return dateTime;
			}
			set
			{
				DateTime dateTime = RadCalendar.TruncateTimeComponent(value);
				this.Properties["FocD"] = dateTime;
			}
		}

		/// <summary>
		/// Gets or sets the row index where the
		/// <a href="RadCalendar~Telerik.Web.UI.RadCalendar~FocusedDate.html">FocusedDate</a>
		/// (and the month view it belongs to) will be positioned inside a multi view area.
		/// </summary>
		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06000E18 RID: 3608 RVA: 0x00035060 File Offset: 0x00033260
		// (set) Token: 0x06000E19 RID: 3609 RVA: 0x0003508E File Offset: 0x0003328E
		[Category("Dates Management")]
		[DefaultValue(0)]
		[Description("The row index where the focused date will be positioned inside a multi view area.")]
		[Obsolete("This property is obsolete and will be removed.")]
		[NotifyParentProperty(true)]
		public int FocusedDateRow
		{
			get
			{
				object obj = this.Properties["FocusedDateRow"];
				if (!(obj is int))
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.Properties["FocusedDateRow"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the column index where the
		/// <a href="RadCalendar~Telerik.Web.UI.RadCalendar~FocusedDate.html">FocusedDate</a>
		/// (and the month view it belongs to) will be positioned inside a multi view area.
		/// </summary>
		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06000E1A RID: 3610 RVA: 0x000350A8 File Offset: 0x000332A8
		// (set) Token: 0x06000E1B RID: 3611 RVA: 0x000350D6 File Offset: 0x000332D6
		[DefaultValue(0)]
		[NotifyParentProperty(true)]
		[Description("The column index where the focused date will be positioned inside a multi view area.")]
		[Obsolete("This property is obsolete and will be removed.")]
		[Category("Dates Management")]
		public int FocusedDateColumn
		{
			get
			{
				object obj = this.Properties["FocusedDateColumn"];
				if (!(obj is int))
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.Properties["FocusedDateColumn"] = value;
			}
		}

		/// <summary>
		/// Gets a collection of
		/// <a href="RadCalendar~Telerik.Web.UI.RadDate.html">RadDate</a> objects (that
		/// encapsulate values of type <strong>System.DateTime</strong>) that represent the
		/// selected dates on the <strong>RadCalendar</strong> control.
		/// </summary>
		/// <value>
		/// A
		/// <a href="RadCalendar~Telerik.Web.UI.Base.Calendar.Collections.DateTimeCollection.html">
		/// DateTimeCollection</a> that contains a collection of
		/// <a href="RadCalendar~Telerik.Web.UI.RadDate.html">RadDate</a> objects (that
		/// encapsulate values of type <strong>System.DateTime</strong>) representing the selected
		/// dates on the <strong>RadCalendar</strong> control. The default value is an empty
		/// <b>DateTimeCollection</b>.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <b>SelectedDates</b> collection to determine the currently selected
		///     dates on the
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar.html">RadCalendar</a>
		///     control.</para>
		/// 	<para>The
		///     <a href="frlrfsystemwebuiwebcontrolscalendarclassselecteddatetopic.htm">SelectedDate</a>
		///     property and the <b>SelectedDates</b> collection are closely related. When the
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~EnableMultiSelect.html">EnableMultiSelect</a>
		///     property is set to <b>false</b>, a mode that allows only a single date selection,
		///     <b>SelectedDate</b> and <b>SelectedDates[0]</b> have the same value and
		///     <b>SelectedDates.Count</b> equals 1. When the
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~EnableMultiSelect.html">EnableMultiSelect</a>
		///     property is set to <b>true</b>, mode that allows multiple date selections,
		///     <b>SelectedDate</b> and <b>SelectedDates[0]</b> have the same value.</para>
		/// 	<para>The <b>SelectedDates</b> property stores a collection of
		///     <a href="RadCalendar~Telerik.Web.UI.RadDate.html">RadDate</a> objects (that
		///     encapsulate values of type <strong>System.DateTime</strong>).</para>
		/// 	<para>When the user selects a date or date range (for example with the column or
		///     rows selectors) on the <strong>RadCalendar</strong> control, the
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~SelectionChanged_EV.html">SelectionChanged</a>
		///     event is raised. The selected dates are added to the <b>SelectedDates</b>
		///     collection, accumulating with previously selected dates. The range of dates are not
		///     sorted by default. The <strong>SelectedDate</strong> property is also updated to
		///     contain the first date in the <b>SelectedDates</b> collection.</para>
		/// 	<para>You can also use the <b>SelectedDates</b> collection to programmatically
		///     select dates on the <b>Calendar</b> control. Use the
		///     <a href="RadCalendar~Telerik.Web.UI.Base.Calendar.Collections.DateTimeCollection~Add.html">
		///     Add</a>,
		///     <a href="RadCalendar~Telerik.Web.UI.Base.Calendar.Collections.DateTimeCollection~Remove.html">
		///     Remove</a>,
		///     <a href="RadCalendar~Telerik.Web.UI.Base.Calendar.Collections.DateTimeCollection~Clear.html">
		///     Clear</a>, and
		///     <a href="RadCalendar~Telerik.Web.UI.Base.Calendar.Collections.DateTimeCollection~SelectRange.html">
		///     SelectRange</a> methods to programmatically manipulate the selected dates in the
		///     <b>SelectedDates</b> collection.</para>
		/// 	<blockquote class="dtBlock">
		/// 		<b class="le">Note</b> Both the <b>SelectedDate</b> property and the
		///         <b>SelectedDates</b> collection are updated before the <b>SelectionChanged</b>
		///         event is raised.You can override the dates selection by using the
		///         <strong>OnSelectionChanged</strong> event handler to manually set the
		///         <b>SelectedDates</b> collection. The <b>SelectionChanged</b> event is not
		///         raised when this collection is programmatically set.
		///     </blockquote>
		/// </remarks>
		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06000E1C RID: 3612 RVA: 0x000350F0 File Offset: 0x000332F0
		[DatePickerBrowsable(false)]
		[NotifyParentProperty(true)]
		[Description("RadDate objects collection that represent the selected dates.")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Category("Dates Management")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public DateTimeCollection SelectedDates
		{
			get
			{
				object obj = this.Properties["SelectedDates"];
				if (obj == null)
				{
					obj = (this.Properties["SelectedDates"] = new DateTimeCollection());
				}
				return (DateTimeCollection)obj;
			}
		}

		/// <summary>
		/// Gets or sets an integer value representing the number of
		/// <a href="RadCalendar~Telerik.Web.UI.Base.Calendar.CalendarView.html">CalendarView</a>
		/// views that will be scrolled when the user clicks on a fast navigation link.
		/// </summary>
		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06000E1D RID: 3613 RVA: 0x00035130 File Offset: 0x00033330
		// (set) Token: 0x06000E1E RID: 3614 RVA: 0x00035159 File Offset: 0x00033359
		[Description("Gets or sets the number of views that will be scrolled when the user clicks on a fast navigation link.")]
		[Category("Navigation Management")]
		[DefaultValue(3)]
		[NotifyParentProperty(true)]
		[ClientControlProperty]
		public int FastNavigationStep
		{
			get
			{
				object obj = this.Properties["FastNavigationStep"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 3;
			}
			set
			{
				this.Properties["FastNavigationStep"] = value;
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06000E1F RID: 3615 RVA: 0x00035171 File Offset: 0x00033371
		internal CalendarStrings Localization
		{
			get
			{
				if (this._localization == null)
				{
					this._localization = new CalendarStrings(new LocalizationProvider("RadCalendar.Main", this, base.DesignMode ? "" : this.LocalizationPath));
				}
				return this._localization;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating where RadCalendar will look for its .resx localization file.
		/// By default this file should be in the App_GlobalResources folder. However, if you cannot put
		/// the resource file in the default location or .resx files compilation is disabled for some reason
		/// (e.g. in a DotNetNuke environment), this property should be set to the location of the resource file.
		/// </summary>
		/// <value>
		/// A relative path to the dialogs location. For example: "~/controls/RadCalendarResources/".
		/// </value>
		/// <remarks>
		/// 	<para>If specified, the <strong>LocalizationPath</strong>
		/// property will allow you to load the grid localization file from any location in the
		/// web application.</para>
		/// </remarks>
		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06000E20 RID: 3616 RVA: 0x000351AC File Offset: 0x000333AC
		// (set) Token: 0x06000E21 RID: 3617 RVA: 0x000351CC File Offset: 0x000333CC
		[Description("Gets or sets a value indicating where RadCalendar will look for its .resx localization files.")]
		[Category("Misc")]
		[DefaultValue("")]
		public string LocalizationPath
		{
			get
			{
				return ((string)this.ViewState["LocalizationPath"]) ?? string.Empty;
			}
			set
			{
				string text = value.Replace("\\", "/");
				if (text.Length > 0 && !text.EndsWith("/"))
				{
					text += "/";
				}
				this.ViewState["LocalizationPath"] = text;
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06000E22 RID: 3618 RVA: 0x00035220 File Offset: 0x00033420
		// (set) Token: 0x06000E23 RID: 3619 RVA: 0x0003528A File Offset: 0x0003348A
		[Category("Appearance")]
		[Description("The selected culture. Localization strings will be loaded based on this value.")]
		[DefaultValue(typeof(CultureInfo), "en-US")]
		public CultureInfo Culture
		{
			get
			{
				CultureInfo cultureInfo = ((CultureInfo)this.ViewState["Culture"]) ?? CultureInfo.CurrentUICulture;
				if (cultureInfo.DateTimeFormat.Calendar.GetType() != typeof(GregorianCalendar))
				{
					cultureInfo = new CultureInfo(cultureInfo.Name);
					cultureInfo.DateTimeFormat.Calendar = new GregorianCalendar();
				}
				return cultureInfo;
			}
			set
			{
				if (value != this.ViewState["Culture"])
				{
					this._localization = null;
				}
				this.ViewState["Culture"] = value;
			}
		}

		/// <summary>
		/// Specifies the display formats for the days of the week used as selectors by
		/// <strong>RadCalendar</strong>.
		/// </summary>
		/// <remarks>
		/// 	<para>Use the <b>DayNameFormat</b> property to specify the name format for the days
		///     of the week. This property is set with one of the <strong>DayNameFormat</strong>
		///     enumeration values. You can specify whether the days of the week are displayed as
		///     the full name, short (abbreviated) name, first letter of the day, or first two
		///     letters of the day.</para>
		/// 	<para>The <b>DayNameFormat</b> enumeration represents the display formats for the
		///     days of the week used as selectors by <strong>RadCalendar</strong>.</para>
		/// 	<list type="table">
		/// 		<listheader>
		/// 			<term>Member name</term>
		/// 			<description>Description</description>
		/// 		</listheader>
		/// 		<item>
		/// 			<term><b>FirstLetter</b></term>
		/// 			<description>The days of the week displayed with just the first letter. For
		///             example, <strong>T</strong>.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><b>FirstTwoLetters</b></term>
		/// 			<description>The days of the week displayed with just the first two
		///             letters. For example, <strong>Tu</strong>.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><b>Full</b></term>
		/// 			<description>The days of the week displayed in full format. For example,
		///             <strong>Tuesday</strong>.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><b>Short</b></term>
		/// 			<description>The days of the week displayed in abbreviated format. For
		///             example, <strong>Tues</strong>.</description>
		/// 		</item>
		/// 	</list>
		/// </remarks>
		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06000E24 RID: 3620 RVA: 0x000352B8 File Offset: 0x000334B8
		// (set) Token: 0x06000E25 RID: 3621 RVA: 0x000352E6 File Offset: 0x000334E6
		[Description("Specifies the display format for the days of the week on RadCalendar.")]
		[DefaultValue(DayNameFormat.FirstLetter)]
		[NotifyParentProperty(true)]
		[Category("Localization Settings")]
		public DayNameFormat DayNameFormat
		{
			get
			{
				object obj = this.Properties["DayNameFormat"];
				if (!(obj is DayNameFormat))
				{
					return DayNameFormat.FirstLetter;
				}
				return (DayNameFormat)obj;
			}
			set
			{
				this.Properties["DayNameFormat"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a <strong>DateTimeFormatInfo</strong> instance that defines the
		/// culturally appropriate format of displaying dates and times as specified by the default
		/// culture.
		/// </summary>
		/// <remarks>
		/// 	<para>A <strong>DateTimeFormatInfo</strong> can be created only for the invariant
		///     culture or for specific cultures, not for neutral cultures.</para>
		/// 	<para>The cultures are generally grouped into three sets: the invariant culture,
		///     the neutral cultures, and the specific cultures.</para>
		/// 	<para>The invariant culture is culture-insensitive. You can specify the invariant
		///     culture by name using an empty string ("") or by its culture identifier 0x007F.
		///     <strong>InvariantCulture</strong> retrieves an instance of the invariant culture.
		///     It is associated with the English language but not with any country/region. It can
		///     be used in almost any method in the Globalization namespace that requires a
		///     culture. If a security decision depends on a string comparison or a case-change
		///     operation, use the <b>InvariantCulture</b> to ensure that the behavior will be
		///     consistent regardless of the culture settings of the system. However, the invariant
		///     culture must be used only by processes that require culture-independent results,
		///     such as system services; otherwise, it produces results that might be
		///     linguistically incorrect or culturally inappropriate.</para>
		/// 	<para>A neutral culture is a culture that is associated with a language but not
		///     with a country/region. A specific culture is a culture that is associated with a
		///     language and a country/region. For example, "fr" is a neutral culture and "fr-FR"
		///     is a specific culture. Note that "zh-CHS" (Simplified Chinese) and "zh-CHT"
		///     (Traditional Chinese) are neutral cultures.</para>
		/// 	<para>The user might choose to override some of the values associated with the
		///     current culture of Windows through Regional and Language Options (or Regional
		///     Options or Regional Settings) in Control Panel. For example, the user might choose
		///     to display the date in a different format or to use a currency other than the
		///     default for the culture.</para>
		/// 	<para>If <strong>UseUserOverride</strong> is <b>true</b> and the specified culture
		///     matches the current culture of Windows, the <strong>CultureInfo</strong> uses those
		///     overrides, including user settings for the properties of the
		///     <b>DateTimeFormatInfo</b> instance returned by the <b>DateTimeFormat</b> property,
		///     the properties of the <strong>NumberFormatInfo</strong> instance returned by the
		///     <strong>NumberFormat</strong> property, and the properties of the
		///     <strong>CompareInfo</strong> instance returned by the <strong>CompareInfo</strong>
		///     property. If the user settings are incompatible with the culture associated with
		///     the <b>CultureInfo</b> (for example, if the selected calendar is not one of the
		///     <strong>OptionalCalendars</strong> ), the results of the methods and the values of
		///     the properties are undefined.<br />
		/// 		<br />
		/// 		<strong>Note:</strong> In this version of <strong>RadCalendar</strong> the
		///     <strong>NumberFormatInfo</strong> instance returned by the
		///     <strong>NumberFormat</strong> property is not taken into account.</para>
		/// </remarks>
		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06000E26 RID: 3622 RVA: 0x000352FE File Offset: 0x000334FE
		[Category("Localization Settings")]
		[Description("Gets the default DateTimeFormatInfo instance as speified by the default culture.")]
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public DateTimeFormatInfo DateTimeFormat
		{
			get
			{
				return this.CultureInfo.DateTimeFormat;
			}
		}

		/// <summary>
		/// 	<para>Gets or sets the <strong>CultureInfo</strong> instance that represents
		///     information about the culture of this <strong>RadCalendar</strong> object.</para>
		/// 	<para>A <b>CultureInfo</b> class describes information about the culture of this
		///     RadCalendar instance including the names of the culture, the writing system, and
		///     the calendar used, as well as access to culture-specific objects that provide
		///     methods for common operations, such as formatting dates and sorting strings.</para>
		/// </summary>
		/// <remarks>
		/// 	<para>The culture names follow the RFC 1766 standard in the format
		///     "&lt;languagecode2&gt;-&lt;country/regioncode2&gt;", where &lt;languagecode2&gt; is
		///     a lowercase two-letter code derived from ISO 639-1 and &lt;country/regioncode2&gt;
		///     is an uppercase two-letter code derived from ISO 3166. For example, U.S. English is
		///     "en-US". In cases where a two-letter language code is not available, the
		///     three-letter code derived from ISO 639-2 is used; for example, the three-letter
		///     code "div" is used for cultures that use the Dhivehi language. Some culture names
		///     have suffixes that specify the script; for example, "-Cyrl" specifies the Cyrillic
		///     script, "-Latn" specifies the Latin script.</para>
		/// 	<para>The following predefined <b>CultureInfo</b> names and identifiers are
		///     accepted and used by this class and other classes in the System.Globalization
		///     namespace.</para>
		/// 	<table cellspacing="0">
		/// 		<tbody>
		/// 			<tr valign="top">
		/// 				<th width="32%">Culture Name</th>
		/// 				<th width="34%">Culture Identifier</th>
		/// 				<th width="34%">Language-Country/Region</th>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">"" (empty string)</td>
		/// 				<td width="34%">0x007F</td>
		/// 				<td width="34%">invariant culture</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">af</td>
		/// 				<td width="34%">0x0036</td>
		/// 				<td width="34%">Afrikaans</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">af-ZA</td>
		/// 				<td width="34%">0x0436</td>
		/// 				<td width="34%">Afrikaans - South Africa</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">sq</td>
		/// 				<td width="34%">0x001C</td>
		/// 				<td width="34%">Albanian</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">sq-AL</td>
		/// 				<td width="34%">0x041C</td>
		/// 				<td width="34%">Albanian - Albania</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ar</td>
		/// 				<td width="34%">0x0001</td>
		/// 				<td width="34%">Arabic</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ar-DZ</td>
		/// 				<td width="34%">0x1401</td>
		/// 				<td width="34%">Arabic - Algeria</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ar-BH</td>
		/// 				<td width="34%">0x3C01</td>
		/// 				<td width="34%">Arabic - Bahrain</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ar-EG</td>
		/// 				<td width="34%">0x0C01</td>
		/// 				<td width="34%">Arabic - Egypt</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ar-IQ</td>
		/// 				<td width="34%">0x0801</td>
		/// 				<td width="34%">Arabic - Iraq</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ar-JO</td>
		/// 				<td width="34%">0x2C01</td>
		/// 				<td width="34%">Arabic - Jordan</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ar-KW</td>
		/// 				<td width="34%">0x3401</td>
		/// 				<td width="34%">Arabic - Kuwait</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ar-LB</td>
		/// 				<td width="34%">0x3001</td>
		/// 				<td width="34%">Arabic - Lebanon</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ar-LY</td>
		/// 				<td width="34%">0x1001</td>
		/// 				<td width="34%">Arabic - Libya</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ar-MA</td>
		/// 				<td width="34%">0x1801</td>
		/// 				<td width="34%">Arabic - Morocco</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ar-OM</td>
		/// 				<td width="34%">0x2001</td>
		/// 				<td width="34%">Arabic - Oman</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ar-QA</td>
		/// 				<td width="34%">0x4001</td>
		/// 				<td width="34%">Arabic - Qatar</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ar-SA</td>
		/// 				<td width="34%">0x0401</td>
		/// 				<td width="34%">Arabic - Saudi Arabia</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ar-SY</td>
		/// 				<td width="34%">0x2801</td>
		/// 				<td width="34%">Arabic - Syria</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ar-TN</td>
		/// 				<td width="34%">0x1C01</td>
		/// 				<td width="34%">Arabic - Tunisia</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ar-AE</td>
		/// 				<td width="34%">0x3801</td>
		/// 				<td width="34%">Arabic - United Arab Emirates</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ar-YE</td>
		/// 				<td width="34%">0x2401</td>
		/// 				<td width="34%">Arabic - Yemen</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">hy</td>
		/// 				<td width="34%">0x002B</td>
		/// 				<td width="34%">Armenian</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">hy-AM</td>
		/// 				<td width="34%">0x042B</td>
		/// 				<td width="34%">Armenian - Armenia</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">az</td>
		/// 				<td width="34%">0x002C</td>
		/// 				<td width="34%">Azeri</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">az-AZ-Cyrl</td>
		/// 				<td width="34%">0x082C</td>
		/// 				<td width="34%">Azeri (Cyrillic) - Azerbaijan</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">az-AZ-Latn</td>
		/// 				<td width="34%">0x042C</td>
		/// 				<td width="34%">Azeri (Latin) - Azerbaijan</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">eu</td>
		/// 				<td width="34%">0x002D</td>
		/// 				<td width="34%">Basque</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">eu-ES</td>
		/// 				<td width="34%">0x042D</td>
		/// 				<td width="34%">Basque - Basque</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">be</td>
		/// 				<td width="34%">0x0023</td>
		/// 				<td width="34%">Belarusian</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">be-BY</td>
		/// 				<td width="34%">0x0423</td>
		/// 				<td width="34%">Belarusian - Belarus</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">bg</td>
		/// 				<td width="34%">0x0002</td>
		/// 				<td width="34%">Bulgarian</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">bg-BG</td>
		/// 				<td width="34%">0x0402</td>
		/// 				<td width="34%">Bulgarian - Bulgaria</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ca</td>
		/// 				<td width="34%">0x0003</td>
		/// 				<td width="34%">Catalan</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ca-ES</td>
		/// 				<td width="34%">0x0403</td>
		/// 				<td width="34%">Catalan - Catalan</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">zh-HK</td>
		/// 				<td width="34%">0x0C04</td>
		/// 				<td width="34%">Chinese - Hong Kong SAR</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">zh-MO</td>
		/// 				<td width="34%">0x1404</td>
		/// 				<td width="34%">Chinese - Macau SAR</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">zh-CN</td>
		/// 				<td width="34%">0x0804</td>
		/// 				<td width="34%">Chinese - China</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">zh-CHS</td>
		/// 				<td width="34%">0x0004</td>
		/// 				<td width="34%">Chinese (Simplified)</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">zh-SG</td>
		/// 				<td width="34%">0x1004</td>
		/// 				<td width="34%">Chinese - Singapore</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">zh-TW</td>
		/// 				<td width="34%">0x0404</td>
		/// 				<td width="34%">Chinese - Taiwan</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">zh-CHT</td>
		/// 				<td width="34%">0x7C04</td>
		/// 				<td width="34%">Chinese (Traditional)</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">hr</td>
		/// 				<td width="34%">0x001A</td>
		/// 				<td width="34%">Croatian</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">hr-HR</td>
		/// 				<td width="34%">0x041A</td>
		/// 				<td width="34%">Croatian - Croatia</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">cs</td>
		/// 				<td width="34%">0x0005</td>
		/// 				<td width="34%">Czech</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">cs-CZ</td>
		/// 				<td width="34%">0x0405</td>
		/// 				<td width="34%">Czech - Czech Republic</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">da</td>
		/// 				<td width="34%">0x0006</td>
		/// 				<td width="34%">Danish</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">da-DK</td>
		/// 				<td width="34%">0x0406</td>
		/// 				<td width="34%">Danish - Denmark</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">div</td>
		/// 				<td width="34%">0x0065</td>
		/// 				<td width="34%">Dhivehi</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">div-MV</td>
		/// 				<td width="34%">0x0465</td>
		/// 				<td width="34%">Dhivehi - Maldives</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">nl</td>
		/// 				<td width="34%">0x0013</td>
		/// 				<td width="34%">Dutch</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">nl-BE</td>
		/// 				<td width="34%">0x0813</td>
		/// 				<td width="34%">Dutch - Belgium</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">nl-NL</td>
		/// 				<td width="34%">0x0413</td>
		/// 				<td width="34%">Dutch - The Netherlands</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">en</td>
		/// 				<td width="34%">0x0009</td>
		/// 				<td width="34%">English</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">en-AU</td>
		/// 				<td width="34%">0x0C09</td>
		/// 				<td width="34%">English - Australia</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">en-BZ</td>
		/// 				<td width="34%">0x2809</td>
		/// 				<td width="34%">English - Belize</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">en-CA</td>
		/// 				<td width="34%">0x1009</td>
		/// 				<td width="34%">English - Canada</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">en-CB</td>
		/// 				<td width="34%">0x2409</td>
		/// 				<td width="34%">English - Caribbean</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">en-IE</td>
		/// 				<td width="34%">0x1809</td>
		/// 				<td width="34%">English - Ireland</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">en-JM</td>
		/// 				<td width="34%">0x2009</td>
		/// 				<td width="34%">English - Jamaica</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">en-NZ</td>
		/// 				<td width="34%">0x1409</td>
		/// 				<td width="34%">English - New Zealand</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">en-PH</td>
		/// 				<td width="34%">0x3409</td>
		/// 				<td width="34%">English - Philippines</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">en-ZA</td>
		/// 				<td width="34%">0x1C09</td>
		/// 				<td width="34%">English - South Africa</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">en-TT</td>
		/// 				<td width="34%">0x2C09</td>
		/// 				<td width="34%">English - Trinidad and Tobago</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">en-GB</td>
		/// 				<td width="34%">0x0809</td>
		/// 				<td width="34%">English - United Kingdom</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">en-US</td>
		/// 				<td width="34%">0x0409</td>
		/// 				<td width="34%">English - United States</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">en-ZW</td>
		/// 				<td width="34%">0x3009</td>
		/// 				<td width="34%">English - Zimbabwe</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">et</td>
		/// 				<td width="34%">0x0025</td>
		/// 				<td width="34%">Estonian</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">et-EE</td>
		/// 				<td width="34%">0x0425</td>
		/// 				<td width="34%">Estonian - Estonia</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">fo</td>
		/// 				<td width="34%">0x0038</td>
		/// 				<td width="34%">Faroese</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">fo-FO</td>
		/// 				<td width="34%">0x0438</td>
		/// 				<td width="34%">Faroese - Faroe Islands</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">fa</td>
		/// 				<td width="34%">0x0029</td>
		/// 				<td width="34%">Farsi</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">fa-IR</td>
		/// 				<td width="34%">0x0429</td>
		/// 				<td width="34%">Farsi - Iran</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">fi</td>
		/// 				<td width="34%">0x000B</td>
		/// 				<td width="34%">Finnish</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">fi-FI</td>
		/// 				<td width="34%">0x040B</td>
		/// 				<td width="34%">Finnish - Finland</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">fr</td>
		/// 				<td width="34%">0x000C</td>
		/// 				<td width="34%">French</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">fr-BE</td>
		/// 				<td width="34%">0x080C</td>
		/// 				<td width="34%">French - Belgium</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">fr-CA</td>
		/// 				<td width="34%">0x0C0C</td>
		/// 				<td width="34%">French - Canada</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">fr-FR</td>
		/// 				<td width="34%">0x040C</td>
		/// 				<td width="34%">French - France</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">fr-LU</td>
		/// 				<td width="34%">0x140C</td>
		/// 				<td width="34%">French - Luxembourg</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">fr-MC</td>
		/// 				<td width="34%">0x180C</td>
		/// 				<td width="34%">French - Monaco</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">fr-CH</td>
		/// 				<td width="34%">0x100C</td>
		/// 				<td width="34%">French - Switzerland</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">gl</td>
		/// 				<td width="34%">0x0056</td>
		/// 				<td width="34%">Galician</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">gl-ES</td>
		/// 				<td width="34%">0x0456</td>
		/// 				<td width="34%">Galician - Galician</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ka</td>
		/// 				<td width="34%">0x0037</td>
		/// 				<td width="34%">Georgian</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ka-GE</td>
		/// 				<td width="34%">0x0437</td>
		/// 				<td width="34%">Georgian - Georgia</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">de</td>
		/// 				<td width="34%">0x0007</td>
		/// 				<td width="34%">German</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">de-AT</td>
		/// 				<td width="34%">0x0C07</td>
		/// 				<td width="34%">German - Austria</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">de-DE</td>
		/// 				<td width="34%">0x0407</td>
		/// 				<td width="34%">German - Germany</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">de-LI</td>
		/// 				<td width="34%">0x1407</td>
		/// 				<td width="34%">German - Liechtenstein</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">de-LU</td>
		/// 				<td width="34%">0x1007</td>
		/// 				<td width="34%">German - Luxembourg</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">de-CH</td>
		/// 				<td width="34%">0x0807</td>
		/// 				<td width="34%">German - Switzerland</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">el</td>
		/// 				<td width="34%">0x0008</td>
		/// 				<td width="34%">Greek</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">el-GR</td>
		/// 				<td width="34%">0x0408</td>
		/// 				<td width="34%">Greek - Greece</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">gu</td>
		/// 				<td width="34%">0x0047</td>
		/// 				<td width="34%">Gujarati</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">gu-IN</td>
		/// 				<td width="34%">0x0447</td>
		/// 				<td width="34%">Gujarati - India</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">he</td>
		/// 				<td width="34%">0x000D</td>
		/// 				<td width="34%">Hebrew</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">he-IL</td>
		/// 				<td width="34%">0x040D</td>
		/// 				<td width="34%">Hebrew - Israel</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">hi</td>
		/// 				<td width="34%">0x0039</td>
		/// 				<td width="34%">Hindi</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">hi-IN</td>
		/// 				<td width="34%">0x0439</td>
		/// 				<td width="34%">Hindi - India</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">hu</td>
		/// 				<td width="34%">0x000E</td>
		/// 				<td width="34%">Hungarian</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">hu-HU</td>
		/// 				<td width="34%">0x040E</td>
		/// 				<td width="34%">Hungarian - Hungary</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">is</td>
		/// 				<td width="34%">0x000F</td>
		/// 				<td width="34%">Icelandic</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">is-IS</td>
		/// 				<td width="34%">0x040F</td>
		/// 				<td width="34%">Icelandic - Iceland</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">id</td>
		/// 				<td width="34%">0x0021</td>
		/// 				<td width="34%">Indonesian</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">id-ID</td>
		/// 				<td width="34%">0x0421</td>
		/// 				<td width="34%">Indonesian - Indonesia</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">it</td>
		/// 				<td width="34%">0x0010</td>
		/// 				<td width="34%">Italian</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">it-IT</td>
		/// 				<td width="34%">0x0410</td>
		/// 				<td width="34%">Italian - Italy</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">it-CH</td>
		/// 				<td width="34%">0x0810</td>
		/// 				<td width="34%">Italian - Switzerland</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ja</td>
		/// 				<td width="34%">0x0011</td>
		/// 				<td width="34%">Japanese</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ja-JP</td>
		/// 				<td width="34%">0x0411</td>
		/// 				<td width="34%">Japanese - Japan</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">kn</td>
		/// 				<td width="34%">0x004B</td>
		/// 				<td width="34%">Kannada</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">kn-IN</td>
		/// 				<td width="34%">0x044B</td>
		/// 				<td width="34%">Kannada - India</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">kk</td>
		/// 				<td width="34%">0x003F</td>
		/// 				<td width="34%">Kazakh</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">kk-KZ</td>
		/// 				<td width="34%">0x043F</td>
		/// 				<td width="34%">Kazakh - Kazakhstan</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">kok</td>
		/// 				<td width="34%">0x0057</td>
		/// 				<td width="34%">Konkani</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">kok-IN</td>
		/// 				<td width="34%">0x0457</td>
		/// 				<td width="34%">Konkani - India</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ko</td>
		/// 				<td width="34%">0x0012</td>
		/// 				<td width="34%">Korean</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ko-KR</td>
		/// 				<td width="34%">0x0412</td>
		/// 				<td width="34%">Korean - Korea</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ky</td>
		/// 				<td width="34%">0x0040</td>
		/// 				<td width="34%">Kyrgyz</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ky-KZ</td>
		/// 				<td width="34%">0x0440</td>
		/// 				<td width="34%">Kyrgyz - Kazakhstan</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">lv</td>
		/// 				<td width="34%">0x0026</td>
		/// 				<td width="34%">Latvian</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">lv-LV</td>
		/// 				<td width="34%">0x0426</td>
		/// 				<td width="34%">Latvian - Latvia</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">lt</td>
		/// 				<td width="34%">0x0027</td>
		/// 				<td width="34%">Lithuanian</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">lt-LT</td>
		/// 				<td width="34%">0x0427</td>
		/// 				<td width="34%">Lithuanian - Lithuania</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">mk</td>
		/// 				<td width="34%">0x002F</td>
		/// 				<td width="34%">Macedonian</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">mk-MK</td>
		/// 				<td width="34%">0x042F</td>
		/// 				<td width="34%">Macedonian - FYROM</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ms</td>
		/// 				<td width="34%">0x003E</td>
		/// 				<td width="34%">Malay</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ms-BN</td>
		/// 				<td width="34%">0x083E</td>
		/// 				<td width="34%">Malay - Brunei</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ms-MY</td>
		/// 				<td width="34%">0x043E</td>
		/// 				<td width="34%">Malay - Malaysia</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">mr</td>
		/// 				<td width="34%">0x004E</td>
		/// 				<td width="34%">Marathi</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">mr-IN</td>
		/// 				<td width="34%">0x044E</td>
		/// 				<td width="34%">Marathi - India</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">mn</td>
		/// 				<td width="34%">0x0050</td>
		/// 				<td width="34%">Mongolian</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">mn-MN</td>
		/// 				<td width="34%">0x0450</td>
		/// 				<td width="34%">Mongolian - Mongolia</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">no</td>
		/// 				<td width="34%">0x0014</td>
		/// 				<td width="34%">Norwegian</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">nb-NO</td>
		/// 				<td width="34%">0x0414</td>
		/// 				<td width="34%">Norwegian (Bokmal) - Norway</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">nn-NO</td>
		/// 				<td width="34%">0x0814</td>
		/// 				<td width="34%">Norwegian (Nynorsk) - Norway</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">pl</td>
		/// 				<td width="34%">0x0015</td>
		/// 				<td width="34%">Polish</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">pl-PL</td>
		/// 				<td width="34%">0x0415</td>
		/// 				<td width="34%">Polish - Poland</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">pt</td>
		/// 				<td width="34%">0x0016</td>
		/// 				<td width="34%">Portuguese</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">pt-BR</td>
		/// 				<td width="34%">0x0416</td>
		/// 				<td width="34%">Portuguese - Brazil</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">pt-PT</td>
		/// 				<td width="34%">0x0816</td>
		/// 				<td width="34%">Portuguese - Portugal</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">pa</td>
		/// 				<td width="34%">0x0046</td>
		/// 				<td width="34%">Punjabi</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">pa-IN</td>
		/// 				<td width="34%">0x0446</td>
		/// 				<td width="34%">Punjabi - India</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ro</td>
		/// 				<td width="34%">0x0018</td>
		/// 				<td width="34%">Romanian</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ro-RO</td>
		/// 				<td width="34%">0x0418</td>
		/// 				<td width="34%">Romanian - Romania</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ru</td>
		/// 				<td width="34%">0x0019</td>
		/// 				<td width="34%">Russian</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ru-RU</td>
		/// 				<td width="34%">0x0419</td>
		/// 				<td width="34%">Russian - Russia</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">sa</td>
		/// 				<td width="34%">0x004F</td>
		/// 				<td width="34%">Sanskrit</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">sa-IN</td>
		/// 				<td width="34%">0x044F</td>
		/// 				<td width="34%">Sanskrit - India</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">sr-SP-Cyrl</td>
		/// 				<td width="34%">0x0C1A</td>
		/// 				<td width="34%">Serbian (Cyrillic) - Serbia</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">sr-SP-Latn</td>
		/// 				<td width="34%">0x081A</td>
		/// 				<td width="34%">Serbian (Latin) - Serbia</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">sk</td>
		/// 				<td width="34%">0x001B</td>
		/// 				<td width="34%">Slovak</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">sk-SK</td>
		/// 				<td width="34%">0x041B</td>
		/// 				<td width="34%">Slovak - Slovakia</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">sl</td>
		/// 				<td width="34%">0x0024</td>
		/// 				<td width="34%">Slovenian</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">sl-SI</td>
		/// 				<td width="34%">0x0424</td>
		/// 				<td width="34%">Slovenian - Slovenia</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">es</td>
		/// 				<td width="34%">0x000A</td>
		/// 				<td width="34%">Spanish</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">es-AR</td>
		/// 				<td width="34%">0x2C0A</td>
		/// 				<td width="34%">Spanish - Argentina</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">es-BO</td>
		/// 				<td width="34%">0x400A</td>
		/// 				<td width="34%">Spanish - Bolivia</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">es-CL</td>
		/// 				<td width="34%">0x340A</td>
		/// 				<td width="34%">Spanish - Chile</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">es-CO</td>
		/// 				<td width="34%">0x240A</td>
		/// 				<td width="34%">Spanish - Colombia</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">es-CR</td>
		/// 				<td width="34%">0x140A</td>
		/// 				<td width="34%">Spanish - Costa Rica</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">es-DO</td>
		/// 				<td width="34%">0x1C0A</td>
		/// 				<td width="34%">Spanish - Dominican Republic</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">es-EC</td>
		/// 				<td width="34%">0x300A</td>
		/// 				<td width="34%">Spanish - Ecuador</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">es-SV</td>
		/// 				<td width="34%">0x440A</td>
		/// 				<td width="34%">Spanish - El Salvador</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">es-GT</td>
		/// 				<td width="34%">0x100A</td>
		/// 				<td width="34%">Spanish - Guatemala</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">es-HN</td>
		/// 				<td width="34%">0x480A</td>
		/// 				<td width="34%">Spanish - Honduras</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">es-MX</td>
		/// 				<td width="34%">0x080A</td>
		/// 				<td width="34%">Spanish - Mexico</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">es-NI</td>
		/// 				<td width="34%">0x4C0A</td>
		/// 				<td width="34%">Spanish - Nicaragua</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">es-PA</td>
		/// 				<td width="34%">0x180A</td>
		/// 				<td width="34%">Spanish - Panama</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">es-PY</td>
		/// 				<td width="34%">0x3C0A</td>
		/// 				<td width="34%">Spanish - Paraguay</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">es-PE</td>
		/// 				<td width="34%">0x280A</td>
		/// 				<td width="34%">Spanish - Peru</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">es-PR</td>
		/// 				<td width="34%">0x500A</td>
		/// 				<td width="34%">Spanish - Puerto Rico</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">es-ES</td>
		/// 				<td width="34%">0x0C0A</td>
		/// 				<td width="34%">Spanish - Spain</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">es-UY</td>
		/// 				<td width="34%">0x380A</td>
		/// 				<td width="34%">Spanish - Uruguay</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">es-VE</td>
		/// 				<td width="34%">0x200A</td>
		/// 				<td width="34%">Spanish - Venezuela</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">sw</td>
		/// 				<td width="34%">0x0041</td>
		/// 				<td width="34%">Swahili</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">sw-KE</td>
		/// 				<td width="34%">0x0441</td>
		/// 				<td width="34%">Swahili - Kenya</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">sv</td>
		/// 				<td width="34%">0x001D</td>
		/// 				<td width="34%">Swedish</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">sv-FI</td>
		/// 				<td width="34%">0x081D</td>
		/// 				<td width="34%">Swedish - Finland</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">sv-SE</td>
		/// 				<td width="34%">0x041D</td>
		/// 				<td width="34%">Swedish - Sweden</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">syr</td>
		/// 				<td width="34%">0x005A</td>
		/// 				<td width="34%">Syriac</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">syr-SY</td>
		/// 				<td width="34%">0x045A</td>
		/// 				<td width="34%">Syriac - Syria</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ta</td>
		/// 				<td width="34%">0x0049</td>
		/// 				<td width="34%">Tamil</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ta-IN</td>
		/// 				<td width="34%">0x0449</td>
		/// 				<td width="34%">Tamil - India</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">tt</td>
		/// 				<td width="34%">0x0044</td>
		/// 				<td width="34%">Tatar</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">tt-RU</td>
		/// 				<td width="34%">0x0444</td>
		/// 				<td width="34%">Tatar - Russia</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">te</td>
		/// 				<td width="34%">0x004A</td>
		/// 				<td width="34%">Telugu</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">te-IN</td>
		/// 				<td width="34%">0x044A</td>
		/// 				<td width="34%">Telugu - India</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">th</td>
		/// 				<td width="34%">0x001E</td>
		/// 				<td width="34%">Thai</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">th-TH</td>
		/// 				<td width="34%">0x041E</td>
		/// 				<td width="34%">Thai - Thailand</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">tr</td>
		/// 				<td width="34%">0x001F</td>
		/// 				<td width="34%">Turkish</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">tr-TR</td>
		/// 				<td width="34%">0x041F</td>
		/// 				<td width="34%">Turkish - Turkey</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">uk</td>
		/// 				<td width="34%">0x0022</td>
		/// 				<td width="34%">Ukrainian</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">uk-UA</td>
		/// 				<td width="34%">0x0422</td>
		/// 				<td width="34%">Ukrainian - Ukraine</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ur</td>
		/// 				<td width="34%">0x0020</td>
		/// 				<td width="34%">Urdu</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">ur-PK</td>
		/// 				<td width="34%">0x0420</td>
		/// 				<td width="34%">Urdu - Pakistan</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">uz</td>
		/// 				<td width="34%">0x0043</td>
		/// 				<td width="34%">Uzbek</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">uz-UZ-Cyrl</td>
		/// 				<td width="34%">0x0843</td>
		/// 				<td width="34%">Uzbek (Cyrillic) - Uzbekistan</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">uz-UZ-Latn</td>
		/// 				<td width="34%">0x0443</td>
		/// 				<td width="34%">Uzbek (Latin) - Uzbekistan</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">vi</td>
		/// 				<td width="34%">0x002A</td>
		/// 				<td width="34%">Vietnamese</td>
		/// 			</tr>
		/// 			<tr valign="top">
		/// 				<td width="32%">vi-VN</td>
		/// 				<td width="34%">0x042A</td>
		/// 				<td width="34%">Vietnamese - Vietnam</td>
		/// 			</tr>
		/// 		</tbody>
		/// 	</table>
		/// </remarks>
		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06000E27 RID: 3623 RVA: 0x0003530C File Offset: 0x0003350C
		// (set) Token: 0x06000E28 RID: 3624 RVA: 0x00035388 File Offset: 0x00033588
		[DatePickerBrowsable(false)]
		[DefaultValue(typeof(CultureInfo), "en-US")]
		[Category("Localization Settings")]
		[Description("Gets or sets the information about a specific culture that will be applied to the calendar representation.")]
		[NotifyParentProperty(true)]
		[TypeConverter(typeof(CultureInfoConverter))]
		public CultureInfo CultureInfo
		{
			get
			{
				CultureInfo cultureInfo = ((this.Properties["CultureInfoID"] == null) ? CultureInfo.CurrentCulture : ((CultureInfo)this.Properties["CultureInfoID"]));
				if (cultureInfo.DateTimeFormat.Calendar.GetType() != typeof(GregorianCalendar))
				{
					cultureInfo = new CultureInfo(cultureInfo.Name);
					cultureInfo.DateTimeFormat.Calendar = new GregorianCalendar();
				}
				return cultureInfo;
			}
			set
			{
				this.Properties["CultureNameID"] = value.Name;
				this.Properties["CultureID"] = value.LCID;
				this.Properties["CultureInfoID"] = value;
			}
		}

		/// <summary>
		/// Gets the default <strong>System.Globalization.Calendar</strong> instance as
		/// specified by the default culture.
		/// </summary>
		/// <remarks>
		/// 	<para>A calendar divides time into measures, such as weeks, months, and years. The
		///     number, length, and start of the divisions vary in each calendar.</para>
		/// 	<para>Any moment in time can be represented as a set of numeric values using a
		///     particular calendar. For example, the last vernal equinox occurred at (0.0, 0, 46,
		///     8, 20, 3, 1999) in the Gregorian calendar. An implementation of <b>Calendar</b> can
		///     map any <strong>DateTime</strong> value to a similar set of numeric values, and
		///     <b>DateTime</b> can map such sets of numeric values to a textual representation
		///     using information from <b>Calendar</b> and <strong>DateTimeFormatInfo</strong>. The
		///     textual representation can be culture-sensitive (for example, "8:46 AM March 20th
		///     1999 AD" for the en-US culture) or culture-insensitive (for example,
		///     "1999-03-20T08:46:00" in ISO 8601 format).</para>
		/// 	<para>A <b>Calendar</b> implementation can define one or more eras. The
		///     <b>Calendar</b> class identifies the eras as enumerated integers where the current
		///     era (<strong>CurrentEra</strong>) has the value 0.</para>
		/// 	<para>In order to make up for the difference between the calendar year and the
		///     actual time that the earth rotates around the sun or the actual time that the moon
		///     rotates around the earth, a leap year has a different number of days than a
		///     standard calendar year. Each <b>Calendar</b> implementation defines leap years
		///     differently.</para>
		/// 	<para>For consistency, the first unit in each interval (for example, the first
		///     month) is assigned the value 1.</para>
		/// 	<para>The <strong>System.Globalization</strong> namespace includes the following
		///     <b>Calendar</b> implementations: <strong>GregorianCalendar</strong>,
		///     <strong>HebrewCalendar</strong>, <strong>HijriCalendar</strong>,
		///     <strong>JapaneseCalendar</strong>, <strong>JulianCalendar</strong>,
		///     <strong>KoreanCalendar</strong>, <strong>TaiwanCalendar</strong>, and
		///     <strong>ThaiBuddhistCalendar</strong>.</para>
		/// </remarks>
		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06000E29 RID: 3625 RVA: 0x000353D7 File Offset: 0x000335D7
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Category("Localization Settings")]
		[NotifyParentProperty(true)]
		[Browsable(false)]
		[Description("Gets the default System.Globalization.Calendar instance as speified by the default culture.")]
		public global::System.Globalization.Calendar Calendar
		{
			get
			{
				if (this.CultureInfo.DateTimeFormat.Calendar.GetType() != typeof(GregorianCalendar))
				{
					return new GregorianCalendar();
				}
				return this.CultureInfo.DateTimeFormat.Calendar;
			}
		}

		/// <summary>
		/// Gets or sets the default type used by <strong>RadCalendar</strong> to handle its
		/// layout, and how will react to user interaction.
		/// </summary>
		/// <remarks>
		/// 	<list type="table">
		/// 		<listheader>
		/// 			<term>Member</term>
		/// 			<description>Description</description>
		/// 		</listheader>
		/// 		<item>
		/// 			<term><strong>Interactive</strong></term>
		/// 			<description>Interactive - user is allowed to select dates, navigate,
		///             etc.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><strong>Preview</strong></term>
		/// 			<description>Preview - does not allow user interaction, for presentation
		///             purposes only.</description>
		/// 		</item>
		/// 	</list>
		/// </remarks>
		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06000E2A RID: 3626 RVA: 0x00035418 File Offset: 0x00033618
		// (set) Token: 0x06000E2B RID: 3627 RVA: 0x00035446 File Offset: 0x00033646
		[Description("Gets the default type used by Telerik RadCalendar to handle its layout, and how will react to user interaction.")]
		[NotifyParentProperty(true)]
		[DefaultValue(PresentationType.Interactive)]
		[DatePickerBrowsable(false)]
		[ClientControlProperty]
		[Category("Appearance")]
		public PresentationType PresentationType
		{
			get
			{
				object obj = this.Properties["PresentationType"];
				if (!(obj is PresentationType))
				{
					return PresentationType.Interactive;
				}
				return (PresentationType)obj;
			}
			set
			{
				this.Properties["PresentationType"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the orientation (rendering direction) of the calendar component.
		/// Default value is <strong>RenderInRows</strong>.
		/// </summary>
		/// <remarks>
		/// 	<list type="table">
		/// 		<listheader>
		/// 			<term>Member</term>
		/// 			<description>Description</description>
		/// 		</listheader>
		/// 		<item>
		/// 			<term><strong>RenderInRows</strong></term>
		/// 			<description>Renders the calendar data row after row.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><strong>RenderInColumns</strong></term>
		/// 			<description>RenderInColumns - Renders the calendar data column after
		///             column.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><strong>None</strong></term>
		/// 			<description>Enforces fallback to the default Orientation for
		///             Telerik RadCalendar.</description>
		/// 		</item>
		/// 	</list>
		/// </remarks>
		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06000E2C RID: 3628 RVA: 0x00035460 File Offset: 0x00033660
		// (set) Token: 0x06000E2D RID: 3629 RVA: 0x00035489 File Offset: 0x00033689
		[DefaultValue(Telerik.Web.UI.Calendar.Orientation.RenderInRows)]
		[Category("Behavior")]
		[Description("Gets or sets the orientation (rendering direction) of the calendar component.")]
		[NotifyParentProperty(true)]
		[ClientControlProperty]
		public Telerik.Web.UI.Calendar.Orientation Orientation
		{
			get
			{
				object obj = this.Properties["Orientation"];
				if (obj != null)
				{
					return (Telerik.Web.UI.Calendar.Orientation)obj;
				}
				return Telerik.Web.UI.Calendar.Orientation.RenderInRows;
			}
			set
			{
				this.Properties["Orientation"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether a postback to the server automatically occurs when the user interacts with the control.
		/// </summary>
		/// <remarks>
		/// Setting this property to true will make Telerik RadCalendar postback to the server
		/// on date selection or when navigating to a different month.
		/// </remarks>
		/// <value>
		/// The default value is <strong>false</strong>.
		/// </value>
		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06000E2E RID: 3630 RVA: 0x000354A4 File Offset: 0x000336A4
		// (set) Token: 0x06000E2F RID: 3631 RVA: 0x000354CD File Offset: 0x000336CD
		[ClientControlProperty]
		[NotifyParentProperty(true)]
		[DefaultValue(false)]
		[Description("Gets or sets a value indicating whether a postback to the server automatically occurs when the user interacts with the control.")]
		public virtual bool AutoPostBack
		{
			get
			{
				object obj = this.Properties["AutoPostBack"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.Properties["AutoPostBack"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether a tooltips for day cells should be rendered.
		/// </summary>
		/// <remarks>
		/// Setting this property to false will force Telerik RadCalendar to not render day cell tooltips
		/// </remarks>
		/// <value>
		/// The default value is <strong>true</strong>.
		/// </value>
		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06000E30 RID: 3632 RVA: 0x000354E5 File Offset: 0x000336E5
		// (set) Token: 0x06000E31 RID: 3633 RVA: 0x00035510 File Offset: 0x00033710
		[Description("Gets or sets a value indicating whether a tooltips for day cells should be rendered.")]
		[ClientControlProperty]
		[DefaultValue(true)]
		[NotifyParentProperty(true)]
		public virtual bool ShowDayCellToolTips
		{
			get
			{
				return this.Properties["_sdctt"] == null || (bool)this.Properties["_sdctt"];
			}
			set
			{
				this.Properties["_sdctt"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value for DaysView summary.
		/// </summary>
		/// <remarks>
		/// Setting this property to empty string will force Telerik RadCalendar to not render summary attribute for the DaysView.
		/// </remarks>
		/// <value>
		/// The default value is <strong>"Table containing all dates for the currently selected month."</strong>.
		/// </value>
		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06000E32 RID: 3634 RVA: 0x00035528 File Offset: 0x00033728
		// (set) Token: 0x06000E33 RID: 3635 RVA: 0x00035557 File Offset: 0x00033757
		[Category("Accessibility")]
		[Localizable(true)]
		[NotifyParentProperty(true)]
		[Description("Gets or sets a value for DaysView summary.")]
		[DefaultValue("Table containing all dates for the currently selected month.")]
		public virtual string DaysViewSummary
		{
			get
			{
				if (this.Properties["DaysViewCaption"] == null)
				{
					return "Table containing all dates for the currently selected month.";
				}
				return (string)this.Properties["DaysViewCaption"];
			}
			set
			{
				this.Properties["DaysViewCaption"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value for navigation controls summary.
		/// </summary>
		/// <remarks>
		/// Setting this property to empty string will force Telerik RadCalendar to not render summary attribute
		/// </remarks>
		/// <value>
		/// The default value is <strong>"title and navigation"</strong>.
		/// </value>
		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06000E34 RID: 3636 RVA: 0x0003556A File Offset: 0x0003376A
		// (set) Token: 0x06000E35 RID: 3637 RVA: 0x00035599 File Offset: 0x00033799
		[Category("Accessibility")]
		[NotifyParentProperty(true)]
		[Localizable(true)]
		[DefaultValue("Title and navigation which can change and show the current year and month.")]
		[Description("Gets or sets a value for navigation controls summary.")]
		public virtual string NavigationSummary
		{
			get
			{
				if (this.Properties["_ns"] == null)
				{
					return "Title and navigation which can change and show the current year and month.";
				}
				return (string)this.Properties["_ns"];
			}
			set
			{
				this.Properties["_ns"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value for navigation controls caption.
		/// </summary>
		/// <remarks>
		/// Setting this property to empty string will force Telerik RadCalendar to not render caption tag
		/// </remarks>
		/// <value>
		/// The default value is <strong>"Title and navigation"</strong>.
		/// </value>
		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06000E36 RID: 3638 RVA: 0x000355AC File Offset: 0x000337AC
		// (set) Token: 0x06000E37 RID: 3639 RVA: 0x000355DB File Offset: 0x000337DB
		[Category("Accessibility")]
		[Localizable(true)]
		[Description("Gets or sets a value for navigation controls caption.")]
		[DefaultValue("Title and navigation")]
		[NotifyParentProperty(true)]
		public virtual string NavigationCaption
		{
			get
			{
				if (this.Properties["NavigationCaption"] == null)
				{
					return "Title and navigation";
				}
				return (string)this.Properties["NavigationCaption"];
			}
			set
			{
				this.Properties["NavigationCaption"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value for RadCalendar summary.
		/// </summary>
		/// <remarks>
		/// Setting this property to empty string will force Telerik RadCalendar to not render summary attribute
		/// </remarks>
		/// <value>
		/// The default value is <strong>"Calendar control which enables the selection of dates."</strong>.
		/// </value>
		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06000E38 RID: 3640 RVA: 0x000355EE File Offset: 0x000337EE
		// (set) Token: 0x06000E39 RID: 3641 RVA: 0x0003561D File Offset: 0x0003381D
		[Category("Accessibility")]
		[DefaultValue("Calendar control which enables the selection of dates.")]
		[NotifyParentProperty(true)]
		[Description("Gets or sets a value for RadCalendar summary.")]
		[Localizable(true)]
		public virtual string CalendarSummary
		{
			get
			{
				if (this.Properties["_cs"] == null)
				{
					return "Calendar control which enables the selection of dates.";
				}
				return (string)this.Properties["_cs"];
			}
			set
			{
				this.Properties["_cs"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value for RadCalendar caption.
		/// </summary>
		/// <remarks>
		/// Setting this property to empty string will force Telerik RadCalendar to not render caption tag
		/// </remarks>
		/// <value>
		/// The default value is <strong>"Calendar"</strong>.
		/// </value>
		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06000E3A RID: 3642 RVA: 0x00035630 File Offset: 0x00033830
		// (set) Token: 0x06000E3B RID: 3643 RVA: 0x0003565F File Offset: 0x0003385F
		[Category("Accessibility")]
		[DefaultValue("Calendar")]
		[NotifyParentProperty(true)]
		[Localizable(true)]
		[Description("Gets or sets a value for RadCalendar caption.")]
		public virtual string CalendarCaption
		{
			get
			{
				if (this.Properties["CalendarCaption"] == null)
				{
					return "Calendar";
				}
				return (string)this.Properties["_cs"];
			}
			set
			{
				this.Properties["CalendarCaption"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the <strong>System.Web.UI.ITemplate</strong> that defines how the
		/// header section of the <strong>RadCalendar</strong> control is displayed.
		/// </summary>
		/// <remarks>
		/// 	<para>Header section of the <strong>RadCalendar</strong> control is displayed under
		///     the title section and above the main calendar area (the section that displays the
		///     dates information).</para>
		/// 	<para>Use this property to create a template that controls how the header section
		///     of a <strong>RadCalendar</strong> control is displayed.</para>
		/// 	<blockquote class="dtBlock">
		/// 		<b class="le">CAUTION</b> This control can be used to display user input, which
		///         might include malicious client script. Check any information that is sent from
		///         a client for executable script, SQL statements, or other code before displaying
		///         it in your application. ASP.NET provides an input request validation feature to
		///         block script and HTML in user input. Validation server controls are also
		///         provided to assess user input. For more information, see <strong>Validation
		///         Server Controls</strong> in <strong>MSDN</strong><font color="black">.</font>
		/// 	</blockquote>
		/// </remarks>
		/// <value>The default value is a null reference (<b>Nothing</b> in Visual Basic).</value>
		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06000E3C RID: 3644 RVA: 0x00035672 File Offset: 0x00033872
		// (set) Token: 0x06000E3D RID: 3645 RVA: 0x0003567A File Offset: 0x0003387A
		[DefaultValue(null)]
		[Description("The header template of RadCalendar.")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(TemplateContainer))]
		[Category("Templates Management")]
		[NotifyParentProperty(true)]
		[Browsable(false)]
		public ITemplate HeaderTemplate
		{
			get
			{
				return this._headerTemplate;
			}
			set
			{
				this._headerTemplate = value;
			}
		}

		/// <value>The default value is a null reference (<b>Nothing</b> in Visual Basic).</value>
		/// <summary>
		/// Gets or sets the <strong>System.Web.UI.ITemplate</strong> that defines how the
		/// footer section of the <strong>RadCalendar</strong> control is displayed.
		/// </summary>
		/// <remarks>
		/// 	<para>Footer section of the <strong>RadCalendar</strong> control is displayed under
		///     the main calendar area (the section that displays the dates information).</para>
		/// 	<para>Use this property to create a template that controls how the footer section
		///     of a <strong>RadCalendar</strong> control is displayed.</para>
		/// 	<blockquote class="dtBlock">
		/// 		<b class="le">CAUTION</b> This control can be used to display user input, which
		///         might include malicious client script. Check any information that is sent from
		///         a client for executable script, SQL statements, or other code before displaying
		///         it in your application. ASP.NET provides an input request validation feature to
		///         block script and HTML in user input. Validation server controls are also
		///         provided to assess user input. For more information, see <strong>Validation
		///         Server Controls</strong> in <strong>MSDN</strong><font color="black">.</font>
		/// 	</blockquote>
		/// </remarks>
		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06000E3E RID: 3646 RVA: 0x00035683 File Offset: 0x00033883
		// (set) Token: 0x06000E3F RID: 3647 RVA: 0x0003568B File Offset: 0x0003388B
		[TemplateContainer(typeof(TemplateContainer))]
		[Description("The footer template of RadCalendar.")]
		[Browsable(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[DefaultValue(null)]
		[NotifyParentProperty(true)]
		[Category("Templates Management")]
		public ITemplate FooterTemplate
		{
			get
			{
				return this._footerTemplate;
			}
			set
			{
				this._footerTemplate = value;
			}
		}

		/// <summary>
		/// Gets or sets whether the navigation controls in the title section will be
		/// displayed.
		/// </summary>
		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06000E40 RID: 3648 RVA: 0x00035694 File Offset: 0x00033894
		// (set) Token: 0x06000E41 RID: 3649 RVA: 0x000356BD File Offset: 0x000338BD
		[DefaultValue(true)]
		[Category("Navigation Management")]
		[NotifyParentProperty(true)]
		[Description("Gets or sets whether the navigation controls will be shown.")]
		[ClientControlProperty]
		[ClientPropertyName("calendarEnableNavigation")]
		public bool EnableNavigation
		{
			get
			{
				object obj = this.Properties["EnableNavigation"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.Properties["EnableNavigation"] = value;
			}
		}

		/// <summary>
		/// Gets or sets whether the navigation buttons in the title section will be
		/// displayed.
		/// </summary>
		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x000356D8 File Offset: 0x000338D8
		// (set) Token: 0x06000E43 RID: 3651 RVA: 0x00035701 File Offset: 0x00033901
		[Description("Gets or sets whether the navigation buttons will be shown.")]
		[Category("Navigation Management")]
		[DefaultValue(true)]
		[NotifyParentProperty(true)]
		public bool ShowNavigationButtons
		{
			get
			{
				object obj = this.Properties["ShowNavigationButtons"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.Properties["ShowNavigationButtons"] = value;
			}
		}

		/// <summary>
		/// Gets or sets whether the fast navigation buttons in the title section will be
		/// displayed.
		/// </summary>
		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06000E44 RID: 3652 RVA: 0x0003571C File Offset: 0x0003391C
		// (set) Token: 0x06000E45 RID: 3653 RVA: 0x00035745 File Offset: 0x00033945
		[Description("Gets or sets whether the fast navigation buttons will be shown.")]
		[DefaultValue(true)]
		[NotifyParentProperty(true)]
		[Category("Navigation Management")]
		public bool ShowFastNavigationButtons
		{
			get
			{
				object obj = this.Properties["ShowFastNavigationButtons"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.Properties["ShowFastNavigationButtons"] = value;
			}
		}

		/// <summary>
		/// Gets or sets whether the month/year fast navigation controls in the title section will be
		/// enabled.
		/// </summary>
		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06000E46 RID: 3654 RVA: 0x00035760 File Offset: 0x00033960
		// (set) Token: 0x06000E47 RID: 3655 RVA: 0x00035789 File Offset: 0x00033989
		[Category("Navigation Management")]
		[ClientPropertyName("calendarEnableMonthYearFastNavigation")]
		[DefaultValue(true)]
		[NotifyParentProperty(true)]
		[Description("Gets or sets whether the month/year fast navigation controls will be enabled.")]
		[ClientControlProperty]
		public bool EnableMonthYearFastNavigation
		{
			get
			{
				object obj = this.Properties["EnableMonthYearFastNavigation"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.Properties["EnableMonthYearFastNavigation"] = value;
			}
		}

		/// <summary>
		///     Gets or sets the text displayed for the previous month navigation control. Will be
		///     applied only if there is no image set (see
		///     <see cref="P:Telerik.Web.UI.RadCalendar.NavigationPrevImage">NavigationPrevImage</see>).
		/// </summary>
		/// <remarks>
		/// 	<para>Use the <em>NavigationPrevText</em> property to provide custom text for the
		///     previous month navigation element in the title section of
		///     <strong>RadCalendar</strong>.</para>
		/// 	<para><strong>Note</strong> that the <em>NavigationPrevImage</em> has priority and
		///     its value should be set to an empty string in order to be applied the
		///     <em>NavigationPrevText</em> value.</para>
		/// 	<div>
		/// 		<list type="table">
		/// 			<item>
		/// 				<term><img src="images/hs-tip.gif" /></term>
		/// 				<description>
		/// 					<para>This property does not automatically encode to HTML. You need
		///                     to convert special characters to the appropriate HTML value, unless
		///                     you want the characters to be treated as HTML. For example, to
		///                     explicitly display the greater than symbol (&gt;), you must use the
		///                     value <strong>&amp;gt;</strong>.</para>
		/// 				</description>
		/// 			</item>
		/// 		</list>
		/// 	</div>
		/// 	<para>Because this property does not automatically encode to HTML, it is possible
		///     to specify an HTML tag for the <em>NavigationPrevText</em> property. For example,
		///     if you want to display an image for the next month navigation control, you can set
		///     this property to an expression that contains an <strong>&lt;img&gt;</strong>
		///     element. However note that
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~NavigationPrevImage.html">NavigationPrevImage</a>
		///     property is available for this type of functionality.</para>
		/// 	<para>This property applies only if the <strong>EnableNavigation</strong> property
		///     is set to <strong>true</strong>.</para>
		/// </remarks>
		/// <value>
		/// The text displayed for the <strong>CalendarView</strong> previous month
		/// navigation cell. The default value is <b>"&amp;lt;"</b>.
		/// </value>
		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06000E48 RID: 3656 RVA: 0x000357A1 File Offset: 0x000339A1
		// (set) Token: 0x06000E49 RID: 3657 RVA: 0x000357C7 File Offset: 0x000339C7
		[DefaultValue("&lt;")]
		[Description("Gets or sets the text displayed for the previous month navigation control.")]
		[Localizable(true)]
		[Category("Navigation Management")]
		[NotifyParentProperty(true)]
		public string NavigationPrevText
		{
			get
			{
				return ((string)this.Properties["NavigationPrevText"]) ?? this.Localization.NavigationPrevText;
			}
			set
			{
				this.Properties["NavigationPrevText"] = value;
			}
		}

		/// <summary>
		///     Gets or sets the text displayed for the next month navigation control. Will be
		///     applied if there is no image set (see
		///     <see cref="P:Telerik.Web.UI.RadCalendar.NavigationNextImage">NavigationNextImage</see>).
		/// </summary>
		/// <value>
		/// The text displayed for the <strong>CalendarView</strong> next month navigation
		/// cell. The default value is <b>"&amp;gt;"</b>.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <em>NavigationNextText</em> property to provide custom text for the
		///     next month navigation element in the title section of
		///     <strong>RadCalendar</strong>.</para>
		/// 	<para><strong>Note</strong> that the <em>NavigationNextImage</em> has priority and
		///     its value should be set to an empty string in order to be applied the
		///     <em>NavigationNextText</em> value.</para>
		/// 	<div>
		/// 		<list type="table">
		/// 			<item>
		/// 				<term><img src="images/hs-tip.gif" /></term>
		/// 				<description>
		/// 					<para>This property does not automatically encode to HTML. You need
		///                     to convert special characters to the appropriate HTML value, unless
		///                     you want the characters to be treated as HTML. For example, to
		///                     explicitly display the greater than symbol (&gt;), you must use the
		///                     value <strong>&amp;gt;</strong>.</para>
		/// 				</description>
		/// 			</item>
		/// 		</list>
		/// 	</div>
		/// 	<para>Because this property does not automatically encode to HTML, it is possible
		///     to specify an HTML tag for the <em>NavigationNextText</em> property. For example,
		///     if you want to display an image for the next month navigation control, you can set
		///     this property to an expression that contains an <strong>&lt;img&gt;</strong>
		///     element. However note that
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~NavigationNextImage.html">NavigationNextImage</a>
		///     property is available for this type of functionality.</para>
		/// 	<para>This property applies only if the <strong>EnableNavigation</strong> property
		///     is set to <strong>true</strong>.</para>
		/// </remarks>
		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06000E4A RID: 3658 RVA: 0x000357DA File Offset: 0x000339DA
		// (set) Token: 0x06000E4B RID: 3659 RVA: 0x00035800 File Offset: 0x00033A00
		[Category("Navigation Management")]
		[Localizable(true)]
		[NotifyParentProperty(true)]
		[Description("Gets or sets the text displayed for the next month navigation control.")]
		[DefaultValue("&gt;")]
		public string NavigationNextText
		{
			get
			{
				return ((string)this.Properties["NavigationNextText"]) ?? this.Localization.NavigationNextText;
			}
			set
			{
				this.Properties["NavigationNextText"] = value;
			}
		}

		/// <summary>
		///     Gets or sets the text displayed for the fast navigation previous month control.
		///     Will be applied if there is no image set (see
		///     <see cref="P:Telerik.Web.UI.RadCalendar.FastNavigationPrevImage">FastNavigationPrevImage</see>).
		/// </summary>
		/// <value>
		/// The text displayed for the <strong>CalendarView</strong> selection element in the
		/// fast navigation previous month cell. The default value is
		/// <b>"&amp;lt;&amp;lt;"</b>.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <em>FastNavigationPrevText</em> property to provide custom text for
		///     the next month navigation element in the title section of
		///     <strong>RadCalendar</strong>.</para>
		/// 	<para><strong>Note</strong> that the <em>FastNavigationPrevImage</em> has priority
		///     and its value should be set to an empty string in order to be applied the
		///     <em>FastNavigationPrevText</em> value.</para>
		/// 	<div>
		/// 		<list type="table">
		/// 			<item>
		/// 				<term><img src="images/hs-tip.gif" /></term>
		/// 				<description>
		/// 					<para>This property does not automatically encode to HTML. You need
		///                     to convert special characters to the appropriate HTML value, unless
		///                     you want the characters to be treated as HTML. For example, to
		///                     explicitly display the greater than symbol (&gt;), you must use the
		///                     value <strong>&amp;gt;</strong>.</para>
		/// 				</description>
		/// 			</item>
		/// 		</list>
		/// 	</div>
		/// 	<para>Because this property does not automatically encode to HTML, it is possible
		///     to specify an HTML tag for the <em>FastNavigationPrevText</em> property. For
		///     example, if you want to display an image for the next month navigation control, you
		///     can set this property to an expression that contains an
		///     <strong>&lt;img&gt;</strong> element. However note that
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~FastNavigationPrevImage.html">FastNavigationPrevImage</a>
		///     property is available for this type of functionality.</para>
		/// 	<para>This property applies only if the <strong>EnableNavigation</strong> property
		///     is set to <strong>true</strong>.</para>
		/// </remarks>
		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06000E4C RID: 3660 RVA: 0x00035813 File Offset: 0x00033A13
		// (set) Token: 0x06000E4D RID: 3661 RVA: 0x00035839 File Offset: 0x00033A39
		[DefaultValue("&lt;&lt;")]
		[Description("(Classic Mode Only) Gets or sets the text displayed for the fast previous navigation control.")]
		[Localizable(true)]
		[NotifyParentProperty(true)]
		[Category("Navigation Management")]
		public string FastNavigationPrevText
		{
			get
			{
				return ((string)this.Properties["FastNavigationPrevText"]) ?? this.Localization.FastNavigationPrevText;
			}
			set
			{
				this.Properties["FastNavigationPrevText"] = value;
			}
		}

		/// <summary>
		///     Gets or sets the text displayed for the fast navigation next month control. Will be
		///     applied if there is no image set (see
		///     <see cref="P:Telerik.Web.UI.RadCalendar.FastNavigationNextImage">FastNavigationNextImage</see>).
		/// </summary>
		/// <value>
		/// The text displayed for the <strong>CalendarView</strong> selection element in the
		/// fast navigation next month cell. The default value is <b>"&amp;gt;&amp;gt;"</b>.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <em>FastNavigationNextText</em> property to provide custom text for
		///     the next month navigation element in the title section of
		///     <strong>RadCalendar</strong>.</para>
		/// 	<para><strong>Note</strong> that the <em>FastNavigationNextImage</em> has priority
		///     and its value should be set to an empty string in order to be applied the
		///     <em>FastNavigationNextText</em> value.</para>
		/// 	<div>
		/// 		<list type="table">
		/// 			<item>
		/// 				<term><img src="images/hs-tip.gif" /></term>
		/// 				<description>
		/// 					<para>This property does not automatically encode to HTML. You need
		///                     to convert special characters to the appropriate HTML value, unless
		///                     you want the characters to be treated as HTML. For example, to
		///                     explicitly display the greater than symbol (&gt;), you must use the
		///                     value <strong>&amp;gt;</strong>.</para>
		/// 				</description>
		/// 			</item>
		/// 		</list>
		/// 	</div>
		/// 	<para>Because this property does not automatically encode to HTML, it is possible
		///     to specify an HTML tag for the <em>FastNavigationNextText</em> property. For
		///     example, if you want to display an image for the next month navigation control, you
		///     can set this property to an expression that contains an
		///     <strong>&lt;img&gt;</strong> element. However note that
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~FastNavigationNextImage.html">FastNavigationNextImage</a>
		///     property is available for this type of functionality.</para>
		/// 	<para>This property applies only if the <strong>EnableNavigation</strong> property
		///     is set to <strong>true</strong>.</para>
		/// </remarks>
		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06000E4E RID: 3662 RVA: 0x0003584C File Offset: 0x00033A4C
		// (set) Token: 0x06000E4F RID: 3663 RVA: 0x00035872 File Offset: 0x00033A72
		[DefaultValue("&gt;&gt;")]
		[Localizable(true)]
		[NotifyParentProperty(true)]
		[Category("Navigation Management")]
		[Description("Gets or sets the text displayed for the fast next navigation control.")]
		public string FastNavigationNextText
		{
			get
			{
				return (this.Properties["FastNavigationNextText"] as string) ?? this.Localization.FastNavigationNextText;
			}
			set
			{
				this.Properties["FastNavigationNextText"] = value;
			}
		}

		/// <summary>
		/// Gets or sets name of the image that is displayed for the previous month navigation control.
		/// </summary>
		/// <remarks>
		/// 	<para>When using this property, the whole image URL is generated using also the
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~ImagesBaseDir.html">ImagesBaseDir</a>
		///     (if no skin is applied) or the
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~SkinsPath.html">SkinPath</a>
		///     (if skin is applied) properties values.</para>
		/// 	<para><br />
		///     Example when skin is <strong>NOT</strong> defined:<br />
		/// 		<strong>ImagesBaseDir</strong> = "Img/"<br />
		/// 		<strong>RowSelectorImage</strong> = "nav.gif"<br />
		/// 		<strong>complete image URL</strong> : "Img/nav.gif"</para>
		/// 	<para>Example when skin is defined:<br />
		/// 		<strong>SkinPath</strong> = "RadControls/Calendar/Skins/"<br />
		/// 		<strong>RowSelectorImage</strong> = "nav.gif"<br />
		/// 		<strong>complete image URL</strong> : "RadControls/Calendar/Skins/nav.gif"</para>
		/// </remarks>
		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06000E50 RID: 3664 RVA: 0x00035888 File Offset: 0x00033A88
		// (set) Token: 0x06000E51 RID: 3665 RVA: 0x000358B5 File Offset: 0x00033AB5
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[Localizable(true)]
		[Category("Navigation Management")]
		[Description("Gets or sets name of the image that is displayed for the previous month navigation control.")]
		[DefaultValue("")]
		[NotifyParentProperty(true)]
		public string NavigationPrevImage
		{
			get
			{
				string text = (string)this.Properties["NavigationPrevImage"];
				if (text != null)
				{
					return text;
				}
				return "";
			}
			set
			{
				this.Properties["NavigationPrevImage"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the image that is displayed for the next month navigation control.
		/// </summary>
		/// <remarks>
		/// 	<para>When using this property, the whole image URL is generated using also the
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~ImagesBaseDir.html">ImagesBaseDir</a>
		///     (if no skin is applied) or the
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~SkinsPath.html">SkinPath</a>
		///     (if skin is applied) properties values.</para>
		/// 	<para><br />
		///     Example when skin is <strong>NOT</strong> defined:<br />
		/// 		<strong>ImagesBaseDir</strong> = "Img/"<br />
		/// 		<strong>RowSelectorImage</strong> = "nav.gif"<br />
		/// 		<strong>complete image URL</strong> : "Img/nav.gif"</para>
		/// 	<para>Example when skin is defined:<br />
		/// 		<strong>SkinPath</strong> = "RadControls/Calendar/Skins/"<br />
		/// 		<strong>RowSelectorImage</strong> = "nav.gif"<br />
		/// 		<strong>complete image URL</strong> : "RadControls/Calendar/Skins/nav.gif"</para>
		/// </remarks>
		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06000E52 RID: 3666 RVA: 0x000358C8 File Offset: 0x00033AC8
		// (set) Token: 0x06000E53 RID: 3667 RVA: 0x000358F5 File Offset: 0x00033AF5
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[Localizable(true)]
		[NotifyParentProperty(true)]
		[Description("Gets or sets the name of the image that is displayed for the next month navigation control.")]
		[Category("Navigation Management")]
		[DefaultValue("")]
		[UrlProperty]
		public string NavigationNextImage
		{
			get
			{
				string text = (string)this.Properties["NavigationNextImage"];
				if (text != null)
				{
					return text;
				}
				return "";
			}
			set
			{
				this.Properties["NavigationNextImage"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the image that is displayed for the previous month fast
		/// navigation control.
		/// </summary>
		/// <remarks>
		/// 	<para>When using this property, the whole image URL is generated using also the
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~ImagesBaseDir.html">ImagesBaseDir</a>
		///     (if no skin is applied) or the
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~SkinsPath.html">SkinPath</a>
		///     (if skin is applied) properties values.</para>
		/// 	<para><br />
		///     Example when skin is <strong>NOT</strong> defined:<br />
		/// 		<strong>ImagesBaseDir</strong> = "Img/"<br />
		/// 		<strong>RowSelectorImage</strong> = "nav.gif"<br />
		/// 		<strong>complete image URL</strong> : "Img/nav.gif"</para>
		/// 	<para>Example when skin is defined:<br />
		/// 		<strong>SkinPath</strong> = "RadControls/Calendar/Skins/"<br />
		/// 		<strong>RowSelectorImage</strong> = "nav.gif"<br />
		/// 		<strong>complete image URL</strong> : "RadControls/Calendar/Skins/nav.gif"</para>
		/// </remarks>
		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06000E54 RID: 3668 RVA: 0x00035908 File Offset: 0x00033B08
		// (set) Token: 0x06000E55 RID: 3669 RVA: 0x00035935 File Offset: 0x00033B35
		[DefaultValue("")]
		[UrlProperty]
		[Localizable(true)]
		[NotifyParentProperty(true)]
		[Category("Navigation Management")]
		[Description("Gets or sets the name of the image that is displayed for the fast previous navigation control.")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public string FastNavigationPrevImage
		{
			get
			{
				string text = (string)this.Properties["FastNavigationPrevImage"];
				if (text != null)
				{
					return text;
				}
				return "";
			}
			set
			{
				this.Properties["FastNavigationPrevImage"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the image that is displayed for the next month fast
		/// navigation control.
		/// </summary>
		/// <remarks>
		/// 	<para>When using this property, the whole image URL is generated using also the
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~ImagesBaseDir.html">ImagesBaseDir</a>
		///     (if no skin is applied) or the
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~SkinsPath.html">SkinPath</a>
		///     (if skin is applied) properties values.</para>
		/// 	<para><br />
		///     Example when skin is <strong>NOT</strong> defined:<br />
		/// 		<strong>ImagesBaseDir</strong> = "Img/"<br />
		/// 		<strong>RowSelectorImage</strong> = "nav.gif"<br />
		/// 		<strong>complete image URL</strong> : "Img/nav.gif"</para>
		/// 	<para>Example when skin is defined:<br />
		/// 		<strong>SkinPath</strong> = "RadControls/Calendar/Skins/"<br />
		/// 		<strong>RowSelectorImage</strong> = "nav.gif"<br />
		/// 		<strong>complete image URL</strong> : "RadControls/Calendar/Skins/nav.gif"</para>
		/// </remarks>
		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06000E56 RID: 3670 RVA: 0x00035948 File Offset: 0x00033B48
		// (set) Token: 0x06000E57 RID: 3671 RVA: 0x00035975 File Offset: 0x00033B75
		[Localizable(true)]
		[Category("Navigation Management")]
		[UrlProperty]
		[NotifyParentProperty(true)]
		[DefaultValue("")]
		[Description("Gets or sets the name of the image that is displayed for the fast next navigation control.")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public string FastNavigationNextImage
		{
			get
			{
				string text = (string)this.Properties["FastNavigationNextImage"];
				if (text != null)
				{
					return text;
				}
				return "";
			}
			set
			{
				this.Properties["FastNavigationNextImage"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the text displayed as a tooltip for the previous month navigation control.
		/// </summary>
		/// <remarks>
		/// Use the <em>NavigationPrevToolTip</em> property to provide custom text for the
		/// tooltip of the previous month navigation element in the title section of
		/// <strong>RadCalendar</strong>.
		/// </remarks>
		/// <value>
		/// The tooltip text displayed for the <strong>CalendarView</strong> previous month
		/// navigation cell. The default value is <b>"&amp;lt;"</b>.
		/// </value>
		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06000E58 RID: 3672 RVA: 0x00035988 File Offset: 0x00033B88
		// (set) Token: 0x06000E59 RID: 3673 RVA: 0x000359AE File Offset: 0x00033BAE
		[NotifyParentProperty(true)]
		[DatePickerBrowsable(false)]
		[DefaultValue("<")]
		[Category("Navigation Management")]
		[Description("Gets or sets the text displayed for the previous month navigation control.")]
		public string NavigationPrevToolTip
		{
			get
			{
				return ((string)this.Properties["NavigationPrevToolTip"]) ?? this.Localization.NavigationPrevToolTip;
			}
			set
			{
				this.Properties["NavigationPrevToolTip"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the text displayed as a tooltip for the next month navigation control.
		/// </summary>
		/// <value>
		/// The tooltip text displayed for the <strong>CalendarView</strong> next month
		/// navigation cell. The default value is <b>"&amp;gt;"</b>.
		/// </value>
		/// <remarks>
		/// Use the <em>NavigationNextToolTip</em> property to provide custom text for the
		/// tooltip of the next month navigation element in the title section of
		/// <strong>RadCalendar</strong>.
		/// </remarks>
		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06000E5A RID: 3674 RVA: 0x000359C1 File Offset: 0x00033BC1
		// (set) Token: 0x06000E5B RID: 3675 RVA: 0x000359E7 File Offset: 0x00033BE7
		[DatePickerBrowsable(false)]
		[Description("Gets or sets the text displayed for the next month navigation control.")]
		[DefaultValue(">")]
		[NotifyParentProperty(true)]
		[Category("Navigation Management")]
		public string NavigationNextToolTip
		{
			get
			{
				return ((string)this.Properties["NavigationNextToolTip"]) ?? this.Localization.NavigationNextToolTip;
			}
			set
			{
				this.Properties["NavigationNextToolTip"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the text displayed as a tooltip for the fast navigation previous
		/// month control.
		/// </summary>
		/// <remarks>
		/// Use the <em>FastNavigationPrevToolTip</em> property to provide custom text for
		/// the tooltip of the fast navigation previous month element in the title section of
		/// <strong>RadCalendar</strong>.
		/// </remarks>
		/// <value>
		/// The tooltip text displayed for the <strong>CalendarView</strong> fast navigation
		/// previous month cell. The default value is <b>"&amp;lt;&amp;lt;"</b>.
		/// </value>
		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06000E5C RID: 3676 RVA: 0x000359FA File Offset: 0x00033BFA
		// (set) Token: 0x06000E5D RID: 3677 RVA: 0x00035A20 File Offset: 0x00033C20
		[Category("Navigation Management")]
		[Description("Gets or sets the text displayed for the fast previous navigation control.")]
		[DatePickerBrowsable(false)]
		[DefaultValue("<<")]
		[NotifyParentProperty(true)]
		public string FastNavigationPrevToolTip
		{
			get
			{
				return ((string)this.Properties["FastNavigationPrevToolTip"]) ?? this.Localization.FastNavigationPrevToolTip;
			}
			set
			{
				this.Properties["FastNavigationPrevToolTip"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the text displayed as a tooltip for the fast navigation next month
		/// control.
		/// </summary>
		/// <remarks>
		/// Use the <em>FastNavigationNextToolTip</em> property to provide custom text for
		/// the tooltip of the fast navigation next month element in the title section of
		/// <strong>RadCalendar</strong>.
		/// </remarks>
		/// <value>
		/// The tooltip text displayed for the <strong>CalendarView</strong> fast navigation
		/// next month cell. The default value is <b>"&amp;gt;&amp;gt;"</b>.
		/// </value>
		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06000E5E RID: 3678 RVA: 0x00035A33 File Offset: 0x00033C33
		// (set) Token: 0x06000E5F RID: 3679 RVA: 0x00035A59 File Offset: 0x00033C59
		[DefaultValue(">>")]
		[Description("Gets or sets the text displayed for the fast next navigation control.")]
		[DatePickerBrowsable(false)]
		[Category("Navigation Management")]
		[NotifyParentProperty(true)]
		public string FastNavigationNextToolTip
		{
			get
			{
				return ((string)this.Properties["FastNavigationNextToolTip"]) ?? this.Localization.FastNavigationNextToolTip;
			}
			set
			{
				this.Properties["FastNavigationNextToolTip"] = value;
			}
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06000E60 RID: 3680 RVA: 0x00035A6C File Offset: 0x00033C6C
		// (set) Token: 0x06000E61 RID: 3681 RVA: 0x00035A74 File Offset: 0x00033C74
		[Browsable(false)]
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

		/// <summary>
		/// Gets or sets the cell spacing that is applied to the title table.
		/// </summary>
		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06000E62 RID: 3682 RVA: 0x00035A80 File Offset: 0x00033C80
		// (set) Token: 0x06000E63 RID: 3683 RVA: 0x00035AA9 File Offset: 0x00033CA9
		[NotifyParentProperty(true)]
		[Description("Gets or sets the cell spacing that is applied to the title table.")]
		[DefaultValue(0)]
		[Category("Navigation Management")]
		public int NavigationCellSpacing
		{
			get
			{
				object obj = this.Properties["NavigationCellSpacing"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 0;
			}
			set
			{
				this.Properties["NavigationCellSpacing"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the cell padding that is applied to the title table.
		/// </summary>
		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06000E64 RID: 3684 RVA: 0x00035AC4 File Offset: 0x00033CC4
		// (set) Token: 0x06000E65 RID: 3685 RVA: 0x00035AED File Offset: 0x00033CED
		[DefaultValue(-1)]
		[NotifyParentProperty(true)]
		[Category("Navigation Management")]
		[Description("Gets or sets the cell padding that is applied to the title table.")]
		public int NavigationCellPadding
		{
			get
			{
				object obj = this.Properties["NavigationCellPadding"];
				if (obj != null)
				{
					return (int)obj;
				}
				return -1;
			}
			set
			{
				this.Properties["NavigationCellPadding"] = value;
			}
		}

		/// <summary>
		/// 	<para>Gets or sets the horizontal alignment of the calendar title.</para>
		/// 	<para>The HorizontalAlign enumeration is defined in
		///     <strong>System.Web.UI.WebControls</strong></para>
		/// </summary>
		/// <remarks>
		/// 	<list type="table">
		/// 		<listheader>
		/// 			<term>
		/// 				<para align="left">Member name</para>
		/// 			</term>
		/// 			<description>
		/// 				<para align="left">Description</para>
		/// 			</description>
		/// 		</listheader>
		/// 		<item>
		/// 			<term>
		/// 				<para align="left"><b>Center</b></para>
		/// 			</term>
		/// 			<description>The contents of a container are centered.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><b>Justify</b></term>
		/// 			<description>The contents of a container are uniformly spread out and
		///             aligned with both the left and right margins.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><b>Left</b></term>
		/// 			<description>The contents of a container are left justified.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><b>NotSet</b></term>
		/// 			<description>The horizontal alignment is not set.</description>
		/// 		</item>
		/// 		<item>
		/// 			<term><b>Right</b></term>
		/// 			<description>The contents of a container are right justified.</description>
		/// 		</item>
		/// 	</list>
		/// </remarks>
		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06000E66 RID: 3686 RVA: 0x00035B08 File Offset: 0x00033D08
		// (set) Token: 0x06000E67 RID: 3687 RVA: 0x00035B31 File Offset: 0x00033D31
		[Category("Title Settings")]
		[DefaultValue(HorizontalAlign.NotSet)]
		[Description("Gets or sets the horizontal alignment of the calendar title.")]
		[NotifyParentProperty(true)]
		public HorizontalAlign TitleAlign
		{
			get
			{
				object obj = this.Properties["TitleAlign"];
				if (obj != null)
				{
					return (HorizontalAlign)obj;
				}
				return HorizontalAlign.NotSet;
			}
			set
			{
				this.Properties["TitleAlign"] = value;
			}
		}

		/// <summary>Gets or sets the format string that is applied to the calendar title.</summary>
		/// <remarks>
		/// 	<para>The <i>property</i> should contain either a format specifier character or a
		///     custom format pattern. For more information, see the summary page for
		///     <strong>System.Globalization.DateTimeFormatInfo</strong>.</para>
		/// 	<para>By default this <em>property</em> uses formatting string of
		///     '<font size="2"><strong>MMMM yyyy</strong>'. Valid formats are all supported by the .NET
		///     Framework.</font></para>
		/// 	<para><font size="2">Example:</font></para>
		/// 	<ul class="noindent">
		/// 		<li>"d" is the standard short date pattern.</li>
		/// 		<li>"%d" returns the day of the month; "%d" is a custom pattern.</li>
		/// 		<li>"d " returns the day of the month followed by a white-space character; "d "
		///         is a custom pattern.</li>
		/// 	</ul>
		/// </remarks>
		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06000E68 RID: 3688 RVA: 0x00035B4C File Offset: 0x00033D4C
		// (set) Token: 0x06000E69 RID: 3689 RVA: 0x00035B79 File Offset: 0x00033D79
		[Localizable(true)]
		[ClientControlProperty]
		[NotifyParentProperty(true)]
		[Category("Title Settings")]
		[DefaultValue("MMMM yyyy")]
		[Description("Gets or sets the format string that is applied to the calendar title.")]
		public string TitleFormat
		{
			get
			{
				string text = (string)this.Properties["TitleFormat"];
				if (text != null)
				{
					return text;
				}
				return "MMMM yyyy";
			}
			set
			{
				this.Properties["TitleFormat"] = value;
			}
		}

		// Token: 0x06000E6A RID: 3690 RVA: 0x00035B8C File Offset: 0x00033D8C
		internal string ResolvedTitleFormat()
		{
			if (this.Properties["TitleFormat"] == null)
			{
				return this.CultureInfo.DateTimeFormat.YearMonthPattern;
			}
			return this.TitleFormat;
		}

		/// <summary>Gets or sets the format string that is applied to the days cells tooltip.</summary>
		/// <remarks>
		/// 	<para>The <i>property</i> should contain either a format specifier character or a
		///     custom format pattern. For more information, see the summary page for
		///     <strong>System.Globalization.DateTimeFormatInfo</strong>.</para>
		/// 	<para>By default this <em>property</em> uses formatting string of
		///     '<font size="2"><strong>dddd, MMMM dd, yyyy</strong>'. Valid formats are all supported by the .NET
		///     Framework.</font></para>
		/// 	<para><font size="2">Example:</font></para>
		/// 	<ul class="noindent">
		/// 		<li>"d" is the standard short date pattern.</li>
		/// 		<li>"%d" returns the day of the month; "%d" is a custom pattern.</li>
		/// 		<li>"d " returns the day of the month followed by a white-space character; "d "
		///         is a custom pattern.</li>
		/// 	</ul>
		/// </remarks>
		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06000E6B RID: 3691 RVA: 0x00035BB8 File Offset: 0x00033DB8
		// (set) Token: 0x06000E6C RID: 3692 RVA: 0x00035BE5 File Offset: 0x00033DE5
		[Category("Title Settings")]
		[ClientControlProperty]
		[Localizable(true)]
		[Description("Gets or sets the format string that is applied to the days cells tooltip.")]
		[DefaultValue("dddd, MMMM dd, yyyy")]
		[NotifyParentProperty(true)]
		public string DayCellToolTipFormat
		{
			get
			{
				string text = (string)this.Properties["DayCellToolTipFormat"];
				if (text != null)
				{
					return text;
				}
				return "dddd, MMMM dd, yyyy";
			}
			set
			{
				this.Properties["DayCellToolTipFormat"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the separator string that will be put between start and end months in a multi view title.
		/// </summary>
		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06000E6D RID: 3693 RVA: 0x00035BF8 File Offset: 0x00033DF8
		// (set) Token: 0x06000E6E RID: 3694 RVA: 0x00035C25 File Offset: 0x00033E25
		[ClientControlProperty]
		[Category("Title Settings")]
		[Localizable(true)]
		[NotifyParentProperty(true)]
		[DefaultValue(" - ")]
		[Description("Gets or sets the separator string that will be put between start and end months in a multi view title.")]
		public string DateRangeSeparator
		{
			get
			{
				string text = (string)this.Properties["DateRangeSeparator"];
				if (text != null)
				{
					return text;
				}
				return " - ";
			}
			set
			{
				this.Properties["DateRangeSeparator"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether the navigation control should be visible when disabled.
		/// </summary>
		/// <value>
		/// The default value is <strong>false</strong>.
		/// </value>
		/// <remarks>
		/// Setting this property to true will hide the navigation controls when they are disabled
		/// </remarks>
		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06000E6F RID: 3695 RVA: 0x00035C38 File Offset: 0x00033E38
		// (set) Token: 0x06000E70 RID: 3696 RVA: 0x00035C63 File Offset: 0x00033E63
		[DatePickerBrowsable(false)]
		[Description("Gets or sets a value indicating whether the navigation control should be visible when disabled.")]
		[ClientControlProperty]
		[DefaultValue(false)]
		[NotifyParentProperty(true)]
		[Category("Navigation Management")]
		public bool HideNavigationControls
		{
			get
			{
				return this.Properties["hideNavigationControls"] != null && (bool)this.Properties["hideNavigationControls"];
			}
			set
			{
				this.Properties["hideNavigationControls"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the file containing the CSS definition used by RadCalendar. Use "~/" (tilde) as a substitution of the web-application root directory.
		/// </summary>
		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06000E71 RID: 3697 RVA: 0x00035C7C File Offset: 0x00033E7C
		// (set) Token: 0x06000E72 RID: 3698 RVA: 0x00035CA9 File Offset: 0x00033EA9
		[Category("Behavior")]
		[Editor("System.Web.UI.Design.UrlEditor", "System.Drawing.Design.UITypeEditor")]
		[Description("Gets or sets the name of the file containing the CSS definition used by RadCalendar. Use \"~/\" (tilde) as a substitution of the web-application root directory.")]
		[DefaultValue("")]
		[NotifyParentProperty(true)]
		public string CssFile
		{
			get
			{
				string text = (string)this.Properties["CssFile"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.Properties["CssFile"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the cell padding of the table where are rendered the calendar days.
		/// </summary>
		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06000E73 RID: 3699 RVA: 0x00035CBC File Offset: 0x00033EBC
		// (set) Token: 0x06000E74 RID: 3700 RVA: 0x00035CE5 File Offset: 0x00033EE5
		[Description("Gets or sets the cell padding of the table where are rendered the calendar days.")]
		[Category("Appearance")]
		[DefaultValue(-1)]
		[NotifyParentProperty(true)]
		public int DefaultCellPadding
		{
			get
			{
				object obj = this.Properties["DefaultCellPadding"];
				if (obj != null)
				{
					return (int)obj;
				}
				return -1;
			}
			set
			{
				this.Properties["DefaultCellPadding"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the cell spacing of the table where are rendered the calendar days.
		/// </summary>
		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06000E75 RID: 3701 RVA: 0x00035D00 File Offset: 0x00033F00
		// (set) Token: 0x06000E76 RID: 3702 RVA: 0x00035D29 File Offset: 0x00033F29
		[DefaultValue(0)]
		[NotifyParentProperty(true)]
		[Category("Appearance")]
		[Description("Gets or sets the cell spacing of the table where are rendered the calendar days.")]
		public int DefaultCellSpacing
		{
			get
			{
				object obj = this.Properties["DefaultCellSpacing"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 0;
			}
			set
			{
				this.Properties["DefaultCellSpacing"] = value;
			}
		}

		/// <summary>
		/// A collection of special days in the calendar to which may be applied specific formatting.
		/// </summary>
		/// <seealso cref="!:http://www.telerik.com/demos/aspnet/Calendar/Examples/Functionality/SpecialDays/DefaultCS.aspx">SpecialDays online example</seealso>
		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06000E77 RID: 3703 RVA: 0x00035D44 File Offset: 0x00033F44
		[Category("Appearance")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("A collection of special days in the calendar to which may be applied specific formatting.")]
		[NotifyParentProperty(true)]
		[RefreshProperties(RefreshProperties.All)]
		public CalendarDayCollection SpecialDays
		{
			get
			{
				object obj = this.Properties["SpecialDays"];
				if (obj == null)
				{
					obj = (this.Properties["SpecialDays"] = new CalendarDayCollection(this));
				}
				return (CalendarDayCollection)obj;
			}
		}

		/// <summary>
		/// Gets the style properties for the days in the displayed month.
		/// </summary>
		/// <value>
		/// A TableItemStyle that contains the style properties for the days in the displayed month.
		/// </value>
		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06000E78 RID: 3704 RVA: 0x00035D85 File Offset: 0x00033F85
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The style applied to days.")]
		[NotifyParentProperty(true)]
		[RefreshProperties(RefreshProperties.All)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Category("Appearance")]
		public TableItemStyle DayStyle
		{
			get
			{
				if (this.dayStyle == null)
				{
					this.dayStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.dayStyle).TrackViewState();
					}
				}
				return this.dayStyle;
			}
		}

		/// <summary>
		/// Gets the style properties for the weekend dates on the Calendar control.
		/// </summary>
		/// <value>
		/// A TableItemStyle that contains the style properties for the weekend dates on the Calendar.
		/// </value>
		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06000E79 RID: 3705 RVA: 0x00035DB3 File Offset: 0x00033FB3
		[Description("The style applied to weekend days.")]
		[Category("Appearance")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[RefreshProperties(RefreshProperties.All)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle WeekendDayStyle
		{
			get
			{
				if (this.weekendDayStyle == null)
				{
					this.weekendDayStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.weekendDayStyle).TrackViewState();
					}
				}
				return this.weekendDayStyle;
			}
		}

		/// <summary>
		/// Gets the style properties for the Calendar table container.
		/// </summary>
		/// <value>
		/// A TableItemStyle that contains the style properties for the Calendar table container.
		/// </value>
		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06000E7A RID: 3706 RVA: 0x00035DE1 File Offset: 0x00033FE1
		[RefreshProperties(RefreshProperties.All)]
		[Description("The style applied to the Calendar table container.")]
		[Category("Appearance")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle CalendarTableStyle
		{
			get
			{
				if (this.calendarTableStyle == null)
				{
					this.calendarTableStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.calendarTableStyle).TrackViewState();
					}
				}
				return this.calendarTableStyle;
			}
		}

		/// <summary>
		/// Gets the style properties for the days on the Calendar control that are not in the displayed month.
		/// </summary>
		/// <value>
		/// A TableItemStyle that contains the style properties for the days on the Calendar control that are not in the displayed month.
		/// </value>
		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06000E7B RID: 3707 RVA: 0x00035E0F File Offset: 0x0003400F
		[RefreshProperties(RefreshProperties.All)]
		[Category("Appearance")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[Description("The style applied to days from adjacent months.")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle OtherMonthDayStyle
		{
			get
			{
				if (this.otherMonthDayStyle == null)
				{
					this.otherMonthDayStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.otherMonthDayStyle).TrackViewState();
					}
				}
				return this.otherMonthDayStyle;
			}
		}

		/// <summary>
		/// Gets the style properties for the days on the Calendar control that are out of the valid range for selection.
		/// </summary>
		/// <value>
		/// A TableItemStyle that contains the style properties for the days on the Calendar control that are out of the valid range for selection.
		/// </value>
		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06000E7C RID: 3708 RVA: 0x00035E3D File Offset: 0x0003403D
		[Description("The style applied to days that are out of the valid range for selection.")]
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[RefreshProperties(RefreshProperties.All)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Category("Appearance")]
		public TableItemStyle OutOfRangeDayStyle
		{
			get
			{
				if (this.outOfRangeDayStyle == null)
				{
					this.outOfRangeDayStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.outOfRangeDayStyle).TrackViewState();
					}
				}
				return this.outOfRangeDayStyle;
			}
		}

		/// <summary>
		/// Gets the style properties for the disabled dates.
		/// </summary>
		/// <value>
		/// A TableItemStyle that contains the style properties for the disabled dates.
		/// </value>
		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06000E7D RID: 3709 RVA: 0x00035E6B File Offset: 0x0003406B
		[NotifyParentProperty(true)]
		[RefreshProperties(RefreshProperties.All)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Category("Appearance")]
		[Description("The style of currently disabled days.")]
		public TableItemStyle DisabledDayStyle
		{
			get
			{
				if (this.disabledDayStyle == null)
				{
					this.disabledDayStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.disabledDayStyle).TrackViewState();
					}
				}
				return this.disabledDayStyle;
			}
		}

		/// <summary>
		/// Gets the style properties for the selected dates.
		/// </summary>
		/// <value>
		/// A TableItemStyle that contains the style properties for the selected dates.
		/// </value>
		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06000E7E RID: 3710 RVA: 0x00035E99 File Offset: 0x00034099
		[Category("Appearance")]
		[Description("The style of currently selected days.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[RefreshProperties(RefreshProperties.All)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle SelectedDayStyle
		{
			get
			{
				if (this.selectedDayStyle == null)
				{
					this.selectedDayStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.selectedDayStyle).TrackViewState();
					}
				}
				return this.selectedDayStyle;
			}
		}

		/// <summary>
		/// Gets the style properties applied when hovering over the Calendar days.
		/// </summary>
		/// <value>
		/// A TableItemStyle that contains the style properties applied when hovering over the Calendar days.
		/// </value>
		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06000E7F RID: 3711 RVA: 0x00035EC7 File Offset: 0x000340C7
		[NotifyParentProperty(true)]
		[Category("Appearance")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The style applied when hovering over the Calendar days.")]
		[RefreshProperties(RefreshProperties.All)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle DayOverStyle
		{
			get
			{
				if (this.dayOverStyle == null)
				{
					this.dayOverStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.dayOverStyle).TrackViewState();
					}
				}
				return this.dayOverStyle;
			}
		}

		/// <summary>
		/// Gets the style properties of the title heading for the Calendar control.
		/// </summary>
		/// <value>
		/// A TableItemStyle that contains the style properties of the title heading for the Calendar.
		/// </value>
		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06000E80 RID: 3712 RVA: 0x00035EF5 File Offset: 0x000340F5
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The style applied to the title")]
		[RefreshProperties(RefreshProperties.All)]
		[Category("Appearance")]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle TitleStyle
		{
			get
			{
				if (this.titleStyle == null)
				{
					this.titleStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.titleStyle).TrackViewState();
					}
				}
				return this.titleStyle;
			}
		}

		/// <summary>
		/// Gets the style properties for the row and column headers.
		/// </summary>
		/// <value>
		/// A TableItemStyle that contains the style properties for the row and column headers.
		/// </value>
		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06000E81 RID: 3713 RVA: 0x00035F23 File Offset: 0x00034123
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The style applied to the row and column headers.")]
		[NotifyParentProperty(true)]
		[RefreshProperties(RefreshProperties.All)]
		[Category("Appearance")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle HeaderStyle
		{
			get
			{
				if (this.headerStyle == null)
				{
					this.headerStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.headerStyle).TrackViewState();
					}
				}
				return this.headerStyle;
			}
		}

		/// <summary>Gets the style properties for the Month/Year fast navigation.</summary>
		/// <value>
		/// A TableItemStyle that contains the style properties for the the Month/Year fast
		/// navigation.
		/// </value>
		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06000E82 RID: 3714 RVA: 0x00035F51 File Offset: 0x00034151
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("Appearance")]
		[Description("The style applied to the month/year fast navigation.")]
		[NotifyParentProperty(true)]
		[RefreshProperties(RefreshProperties.All)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle FastNavigationStyle
		{
			get
			{
				if (this.fastNavigationStyle == null)
				{
					this.fastNavigationStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.fastNavigationStyle).TrackViewState();
					}
				}
				return this.fastNavigationStyle;
			}
		}

		/// <summary>
		/// Gets the style properties for the view selector cell.
		/// </summary>
		/// <value>
		/// A TableItemStyle that contains the style properties for the view selector cell.
		/// </value>
		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06000E83 RID: 3715 RVA: 0x00035F7F File Offset: 0x0003417F
		[NotifyParentProperty(true)]
		[Description("The style applied to the row and column headers.")]
		[RefreshProperties(RefreshProperties.All)]
		[Category("Appearance")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle ViewSelectorStyle
		{
			get
			{
				if (this.viewSelectorStyle == null)
				{
					this.viewSelectorStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.viewSelectorStyle).TrackViewState();
					}
				}
				return this.viewSelectorStyle;
			}
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x00035FAD File Offset: 0x000341AD
		internal void SetCalendarView(CalendarView inputView)
		{
			this._CalendarView = inputView;
		}

		/// <summary>
		/// 	<para>Exposes the top instance of <strong>CalendarView</strong> or its derived
		///     types.</para>
		/// 	<para>Every <strong>CalendarView</strong> class handles the real calculation and
		///     rendering of <strong>RadCalendar</strong>'s calendric information. The
		///     <strong>CalendarView</strong> has the
		///     <a href="RadCalendar~Telerik.Web.UI.Base.Calendar.CalendarView~ChildViews.html">
		///     ChildViews</a> collection which contains all the sub views in case of multi view
		///     setup.</para>
		/// </summary>
		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06000E85 RID: 3717 RVA: 0x00035FB6 File Offset: 0x000341B6
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public CalendarView CalendarView
		{
			get
			{
				if (this._CalendarView == null)
				{
					this._CalendarView = new MonthView(this);
					this._CalendarView.Initialize();
				}
				return this._CalendarView;
			}
		}

		/// <summary>Gets or sets whether the column headers will appear on the calendar.</summary>
		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06000E86 RID: 3718 RVA: 0x00035FE0 File Offset: 0x000341E0
		// (set) Token: 0x06000E87 RID: 3719 RVA: 0x00036009 File Offset: 0x00034209
		[Description("Determines whether the column headers will appear on the calendar.")]
		[NotifyParentProperty(true)]
		[Category("Header Settings")]
		[DefaultValue(true)]
		public bool ShowColumnHeaders
		{
			get
			{
				object obj = this.Properties["ECS"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.Properties["ECS"] = value;
			}
		}

		/// <summary>Gets or sets whether the row headers will appear on the calendar.</summary>
		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06000E88 RID: 3720 RVA: 0x00036024 File Offset: 0x00034224
		// (set) Token: 0x06000E89 RID: 3721 RVA: 0x0003604D File Offset: 0x0003424D
		[Category("Header Settings")]
		[Description("Determines whether the row headers will appear on the calendar.")]
		[NotifyParentProperty(true)]
		[DefaultValue(true)]
		public bool ShowRowHeaders
		{
			get
			{
				object obj = this.Properties["ERS"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.Properties["ERS"] = value;
			}
		}

		/// <summary>
		/// Gets or sets whether a selector for the entire <strong>CalendarView</strong> (
		/// <strong>MonthView</strong> ) will appear on the calendar.
		/// </summary>
		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06000E8A RID: 3722 RVA: 0x00036068 File Offset: 0x00034268
		// (set) Token: 0x06000E8B RID: 3723 RVA: 0x00036091 File Offset: 0x00034291
		[Description("Determines whether a selector for the entire month will appear on the calendar.")]
		[NotifyParentProperty(true)]
		[Category("Header Settings")]
		[DefaultValue(false)]
		public bool EnableViewSelector
		{
			get
			{
				object obj = this.Properties["EVS"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.Properties["EVS"] = value;
			}
		}

		/// <summary>
		/// Gets or sets whether the month matrix, when rendered will show days from other (previous or next)
		/// months or will render only blank cells.
		/// </summary>
		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06000E8C RID: 3724 RVA: 0x000360AC File Offset: 0x000342AC
		// (set) Token: 0x06000E8D RID: 3725 RVA: 0x000360D5 File Offset: 0x000342D5
		[NotifyParentProperty(true)]
		[Description("Gets or sets whether the month matrix, when rendered will show days from other (previous or next) months or will render only blank cells.")]
		[ClientControlProperty]
		[Category("MonthView Specific Settings")]
		[DefaultValue(true)]
		public bool ShowOtherMonthsDays
		{
			get
			{
				object obj = this.Properties["ShowOtherMonthsDays"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.Properties["ShowOtherMonthsDays"] = value;
			}
		}

		/// <summary>
		/// When the
		/// <a href="RadCalendar~Telerik.Web.UI.RadCalendar~ShowColumnHeaders.html">ShowColumnHeaders</a>
		/// and/or
		/// <a href="RadCalendar~Telerik.Web.UI.RadCalendar~ShowRowHeaders.html">ShowRowHeaders</a>
		/// properties are set to true, the <strong>UseColumnHeadersAsSelectors</strong> property specifies
		/// whether to use the days of the week, which overrides the used text/image header if
		/// any.
		/// </summary>
		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06000E8E RID: 3726 RVA: 0x000360F0 File Offset: 0x000342F0
		// (set) Token: 0x06000E8F RID: 3727 RVA: 0x00036119 File Offset: 0x00034319
		[ClientControlProperty]
		[NotifyParentProperty(true)]
		[Category("MonthView Specific Settings")]
		[DefaultValue(true)]
		[Description("When the ShowColumnHeaders and/or ShowRowHeaders properties are set to true, the UseColumnHeadersAsSelectors property specifies whether to use the days of the week, which overrides the used text/image header if any.")]
		public virtual bool UseColumnHeadersAsSelectors
		{
			get
			{
				object obj = this.Properties["UseColumnHeadersAsSelectors"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.Properties["UseColumnHeadersAsSelectors"] = value;
			}
		}

		/// <summary>
		/// When the
		/// <a href="RadCalendar~Telerik.Web.UI.RadCalendar~EnableColumnSelectors.html">ShowColumnHeaders</a>
		/// and/or
		/// <a href="RadCalendar~Telerik.Web.UI.RadCalendar~EnableRowSelectors.html">ShowRowHeaders</a>
		/// properties are set to true, the <strong>UseRowHeadersAsSelectors</strong> property
		/// specifies whether to use the number of the week, which overrides the used text/image
		/// selector if any.
		/// </summary>
		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06000E90 RID: 3728 RVA: 0x00036134 File Offset: 0x00034334
		// (set) Token: 0x06000E91 RID: 3729 RVA: 0x0003615D File Offset: 0x0003435D
		[Category("MonthView Specific Settings")]
		[ClientControlProperty]
		[DefaultValue(true)]
		[Description("Specifies whether to use the number of the week which overrides the used text/image header if any.")]
		[NotifyParentProperty(true)]
		public virtual bool UseRowHeadersAsSelectors
		{
			get
			{
				object obj = this.Properties["UseRowHeadersAsSelectors"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.Properties["UseRowHeadersAsSelectors"] = value;
			}
		}

		/// <remarks>
		/// 	<para>Use the <strong>RowHeaderText</strong> property to provide custom text for
		///     the <strong>CalendarView</strong> complete row header element.</para>
		/// 	<div>
		/// 		<list type="table">
		/// 			<item>
		/// 				<term><img src="images/hs-tip.gif" /></term>
		/// 				<description>
		/// 					<para>This property does not automatically encode to HTML. You need
		///                     to convert special characters to the appropriate HTML value, unless
		///                     you want the characters to be treated as HTML. For example, to
		///                     explicitly display the greater than symbol (&gt;), you must use the
		///                     value <strong>&amp;gt;</strong>.</para>
		/// 				</description>
		/// 			</item>
		/// 		</list>
		/// 	</div>
		/// 	<para>Because this property does not automatically encode to HTML, it is possible
		///     to specify an HTML tag for the <strong>RowHeaderText</strong> property. For
		///     example, if you want to display an image for the next month navigation control, you
		///     can set this property to an expression that contains an
		///     <strong>&lt;img&gt;</strong> element.</para>
		/// 	<para>This property applies only if the <strong>ShowRowsHeaders</strong>
		///     property is set to <strong>true</strong>.</para>
		/// </remarks>
		/// <value>
		/// The text displayed for the <strong>CalendarView</strong> header element. The default value is <b>""</b>.
		/// </value>
		/// <summary>
		/// Gets or sets the text displayed for the row header element.
		/// </summary>
		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06000E92 RID: 3730 RVA: 0x00036178 File Offset: 0x00034378
		// (set) Token: 0x06000E93 RID: 3731 RVA: 0x000361A5 File Offset: 0x000343A5
		[Category("Header Settings")]
		[NotifyParentProperty(true)]
		[Localizable(true)]
		[DefaultValue("")]
		[Description("Provides custom text for the row header cells.")]
		[Bindable(false)]
		public string RowHeaderText
		{
			get
			{
				object obj = this.Properties["RowHeaderText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.Properties["RowHeaderText"] = value;
			}
		}

		/// <value>
		/// The image displayed for the <strong>CalendarView</strong> row header element. The default value is <b>""</b>.
		/// </value>
		/// <summary>
		/// Gets or sets the image displayed for the row header element.
		/// </summary>
		/// <remarks>
		/// 	<para>This property applies only if the <strong>ShowRowHeaders</strong> property is
		///     set to <strong>true</strong>. If <strong>RowHeaderText</strong> is set too, its
		///     value is set as an alternative text to the image of the row header.</para>
		/// 	<para>When using this property, the whole image URL is generated using also the
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~ImagesBaseDir.html">ImagesBaseDir</a>
		///     value.</para>
		/// 	<para>Example:<br />
		/// 		<strong>ShowRowHeaders</strong> = "true"<br />
		/// 		<strong>ImagesBaseDir</strong> = "Img/"<br />
		/// 		<strong>RowHeaderImage</strong> = "selector.gif"<br />
		/// 		<strong>complete image URL</strong> : "Img/selector.gif"</para>
		/// </remarks>
		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06000E94 RID: 3732 RVA: 0x000361B8 File Offset: 0x000343B8
		// (set) Token: 0x06000E95 RID: 3733 RVA: 0x000361E5 File Offset: 0x000343E5
		[Localizable(true)]
		[Description("The image displayed for the <strong>CalendarView</strong> row header element.")]
		[UrlProperty]
		[DefaultValue("")]
		[Category("Header Settings")]
		[NotifyParentProperty(true)]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public string RowHeaderImage
		{
			get
			{
				object obj = this.Properties["RowHeaderImage"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.Properties["RowHeaderImage"] = value;
			}
		}

		/// <remarks>
		/// 	<para>Use the <strong>ColumnHeaderText</strong> property to provide custom text
		///     for the <strong>CalendarView</strong> complete column header element.</para>
		/// 	<div>
		/// 		<list type="table">
		/// 			<item>
		/// 				<term><img src="images/hs-tip.gif" /></term>
		/// 				<description>
		/// 					<para>This property does not automatically encode to HTML. You need
		///                     to convert special characters to the appropriate HTML value, unless
		///                     you want the characters to be treated as HTML. For example, to
		///                     explicitly display the greater than symbol (&gt;), you must use the
		///                     value <strong>&amp;gt;</strong>.</para>
		/// 				</description>
		/// 			</item>
		/// 		</list>
		/// 	</div>
		/// 	<para>Because this property does not automatically encode to HTML, it is possible
		///     to specify an HTML tag for the <strong>ColumnHeaderText</strong> property. For
		///     example, if you want to display an image for the next month navigation control, you
		///     can set this property to an expression that contains an
		///     <strong>&lt;img&gt;</strong> element.</para>
		/// 	<para>This property applies only if the <strong>ShowColumnHeaders</strong>
		///     property is set to <strong>true</strong>.</para>
		/// </remarks>
		/// <value>
		/// The text displayed for the <strong>CalendarView</strong> column header element. The default value is <b>""</b>.
		/// </value>
		/// <summary>
		/// Gets or sets the text displayed for the column header element.
		/// </summary>
		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06000E96 RID: 3734 RVA: 0x000361F8 File Offset: 0x000343F8
		// (set) Token: 0x06000E97 RID: 3735 RVA: 0x00036225 File Offset: 0x00034425
		[DefaultValue("")]
		[Bindable(false)]
		[Category("Header Settings")]
		[Description("Provides custom text for the column header cells.")]
		[NotifyParentProperty(true)]
		[Localizable(true)]
		public string ColumnHeaderText
		{
			get
			{
				object obj = this.Properties["ColumnHeaderText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.Properties["ColumnHeaderText"] = value;
			}
		}

		/// <value>
		/// The image displayed for the <strong>CalendarView</strong> column header element in the
		/// header cells. The default value is <b>""</b>.
		/// </value>
		/// <summary>
		/// Gets or sets the image displayed for the column header element.
		/// </summary>
		/// <remarks>
		/// 	<para>This property applies only if the <strong>ShowColumnHeaders</strong> property
		///     is set to <strong>true</strong>. If <strong>ColumnHeaderText</strong> is set too,
		///     its value is set as an alternative text to the image of the column header.</para>
		/// 	<para>When using this property, the whole image URL is generated using also the
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~ImagesBaseDir.html">ImagesBaseDir</a>
		///     value.</para>
		/// 	<para>Example:</para>
		/// 	<para><strong>ShowColumnHeaders</strong>="true"<br />
		/// 		<strong>ImagesBaseDir</strong> = "Img/"<br />
		/// 		<strong>ColumnHeaderImage</strong> = "selector.gif"<br />
		/// 		<strong>complete image URL</strong> : "Img/selector.gif"</para>
		/// </remarks>
		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06000E98 RID: 3736 RVA: 0x00036238 File Offset: 0x00034438
		// (set) Token: 0x06000E99 RID: 3737 RVA: 0x00036265 File Offset: 0x00034465
		[Bindable(false)]
		[Localizable(true)]
		[Category("Header Settings")]
		[DefaultValue("")]
		[Description("The image displayed for the column header cells.")]
		[NotifyParentProperty(true)]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		public string ColumnHeaderImage
		{
			get
			{
				object obj = this.Properties["ColumnHeaderImage"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.Properties["ColumnHeaderImage"] = value;
			}
		}

		/// <summary>
		/// 	<para>Gets or sets the text displayed for the complete
		///     <a href="RadCalendar~Telerik.Web.UI.Base.Calendar.CalendarView.html">CalendarView</a>
		///     selection element in the view selector cell.</para>
		/// </summary>
		/// <value>
		/// The text displayed for the <strong>CalendarView</strong> selection element in the
		/// selector cell. The default value is <b>""</b>.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>ViewSelectorText</strong> property to provide custom text for
		///     the <strong>CalendarView</strong> complete selection element in the selector
		///     cell.</para>
		/// 	<div>
		/// 		<list type="table">
		/// 			<item>
		/// 				<term><img src="images/hs-tip.gif" /></term>
		/// 				<description>
		/// 					<para>This property does not automatically encode to HTML. You need
		///                     to convert special characters to the appropriate HTML value, unless
		///                     you want the characters to be treated as HTML. For example, to
		///                     explicitly display the greater than symbol (&gt;), you must use the
		///                     value <strong>&amp;gt;</strong>.</para>
		/// 				</description>
		/// 			</item>
		/// 		</list>
		/// 	</div>
		/// 	<para>Because this property does not automatically encode to HTML, it is possible
		///     to specify an HTML tag for the <strong>ViewSelectorText</strong> property. For
		///     example, if you want to display an image for the next month navigation control, you
		///     can set this property to an expression that contains an
		///     <strong>&lt;img&gt;</strong> element.</para>
		/// 	<para>This property applies only if the <strong>EnableViewSelector</strong>
		///     property is set to <strong>true</strong>.</para>
		/// </remarks>
		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06000E9A RID: 3738 RVA: 0x00036278 File Offset: 0x00034478
		// (set) Token: 0x06000E9B RID: 3739 RVA: 0x000362A5 File Offset: 0x000344A5
		[NotifyParentProperty(true)]
		[Localizable(true)]
		[Bindable(false)]
		[Category("Header Settings")]
		[DefaultValue("x")]
		[Description("The text displayed in the view selector cell.")]
		public string ViewSelectorText
		{
			get
			{
				object obj = this.Properties["ViewSelectorText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "x";
			}
			set
			{
				this.Properties["ViewSelectorText"] = value;
			}
		}

		/// <summary>
		/// 	<para>Gets or sets the image displayed for the complete
		///     <a href="RadCalendar~Telerik.Web.UI.Base.Calendar.CalendarView.html">CalendarView</a>
		///     selection element in the view selector cell.</para>
		/// </summary>
		/// <value>
		/// The image displayed for the <strong>CalendarView</strong> selection element in
		/// the selector cell. The default value is <b>""</b>.
		/// </value>
		/// <remarks>
		/// 	<para>When using this property, the whole image URL is generated using also the
		///     <a href="RadCalendar~Telerik.Web.UI.RadCalendar~ImagesBaseDir.html">ImagesBaseDir</a>
		///     value.</para>
		/// 	<para>Example:<br />
		/// 		<strong>ImagesBaseDir</strong> = "Img/"<br />
		/// 		<strong>ViewSelectorImage</strong> = "selector.gif"<br />
		/// 		<strong>complete image URL</strong> : "Img/selector.gif"</para>
		/// </remarks>
		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06000E9C RID: 3740 RVA: 0x000362B8 File Offset: 0x000344B8
		// (set) Token: 0x06000E9D RID: 3741 RVA: 0x000362E5 File Offset: 0x000344E5
		[Localizable(true)]
		[Bindable(false)]
		[Category("Header Settings")]
		[DefaultValue("")]
		[Description("The image displayed in the view selector cell.")]
		[NotifyParentProperty(true)]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		public string ViewSelectorImage
		{
			get
			{
				object obj = this.Properties["ViewSelectorImage"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.Properties["ViewSelectorImage"] = value;
			}
		}

		/// <summary>
		/// Allows the selection of multiple dates. If not set, only a single date is selected, and if any dates
		/// are all ready selected, they are cleared.
		/// </summary>
		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06000E9E RID: 3742 RVA: 0x000362F8 File Offset: 0x000344F8
		// (set) Token: 0x06000E9F RID: 3743 RVA: 0x00036321 File Offset: 0x00034521
		[NotifyParentProperty(true)]
		[ClientControlProperty]
		[Bindable(false)]
		[Category("Behavior")]
		[DefaultValue(true)]
		[Description("Allows the selection of multiple dates. If not set, only a single date is selected, and if any dates are all ready selected, they are cleared.")]
		[DatePickerBrowsable(false)]
		public virtual bool EnableMultiSelect
		{
			get
			{
				object obj = this.Properties["EnableMultiSelect"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.Properties["EnableMultiSelect"] = value;
			}
		}

		/// <summary>
		/// Enables the animation shown when the calendar navigates to a different view.
		/// </summary>
		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06000EA0 RID: 3744 RVA: 0x0003633C File Offset: 0x0003453C
		// (set) Token: 0x06000EA1 RID: 3745 RVA: 0x00036365 File Offset: 0x00034565
		[NotifyParentProperty(true)]
		[ClientControlProperty]
		[Bindable(false)]
		[Category("General View Settings")]
		[DefaultValue(false)]
		[Description("Allows the selection of multiple dates. If not set, only a single date is selected, and if any dates are all ready selected, they are cleared.")]
		[DatePickerBrowsable(false)]
		public virtual bool EnableNavigationAnimation
		{
			get
			{
				object obj = this.Properties["EnableNavigationAnimation"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.Properties["EnableNavigationAnimation"] = value;
			}
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06000EA2 RID: 3746 RVA: 0x0003637D File Offset: 0x0003457D
		protected internal bool EmptySkin
		{
			get
			{
				return string.IsNullOrEmpty(base.RuntimeSkin);
			}
		}

		/// <summary>
		/// Gets or sets the name of the skin used. All skins reside in the location set by
		/// the <a href="RadCalendar~Telerik.Web.UI.RadCalendar~SkinsPath.html">SkinsPath
		/// Property</a>.
		/// </summary>
		/// <remarks>
		/// For additional information please refer to the
		/// <a href="GeneralSettings.html">Visual Settings</a> topic in this manual.
		/// </remarks>
		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06000EA3 RID: 3747 RVA: 0x0003638A File Offset: 0x0003458A
		// (set) Token: 0x06000EA4 RID: 3748 RVA: 0x00036392 File Offset: 0x00034592
		[Description("Gets or sets the name of the skin used.")]
		[NotifyParentProperty(true)]
		[Category("Appearance")]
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

		// Token: 0x06000EA5 RID: 3749 RVA: 0x0003639C File Offset: 0x0003459C
		internal string GetProperWebResourceUrl(string webResourceName)
		{
			string webResourceUrl = this.Page.ClientScript.GetWebResourceUrl(this.GetWebResourceType(), webResourceName);
			return webResourceUrl.Replace("&t", "&amp;t");
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x000363D4 File Offset: 0x000345D4
		internal Type GetWebResourceType()
		{
			Type type = base.GetType();
			while (type != typeof(RadCalendar))
			{
				type = type.BaseType;
			}
			return type;
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x00036404 File Offset: 0x00034604
		protected internal string GetImage(string fileName)
		{
			if (this.IsWebResourceUrl(fileName))
			{
				return fileName;
			}
			if (!VirtualPathUtility.IsAbsolute(fileName) && VirtualPathUtility.IsAppRelative(fileName))
			{
				if (this.IsDesignMode)
				{
					return base.ResolveClientUrl(VirtualPathUtility.ToAppRelative(fileName));
				}
				return VirtualPathUtility.ToAbsolute(fileName);
			}
			else
			{
				if (!string.IsNullOrEmpty(this.ImagesPath.Trim()) && fileName.IndexOf("/") == -1 && fileName.IndexOf("\\") == -1)
				{
					return base.ResolveUrl(Path.Combine(this.ImagesPath.Trim(), fileName));
				}
				if (!string.IsNullOrEmpty(this.ImagesPath.Trim()))
				{
					return base.ResolveUrl(fileName);
				}
				return string.Empty;
			}
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x000364AD File Offset: 0x000346AD
		private bool IsWebResourceUrl(string path)
		{
			return path != null && path.IndexOf("WebResource.axd") != -1;
		}

		/// <summary>
		/// Create controls from template, fill ContentPanes and add them to Controls collection.
		/// </summary>
		// Token: 0x06000EA9 RID: 3753 RVA: 0x000364C8 File Offset: 0x000346C8
		protected override void CreateChildControls()
		{
			this.InstantiateDayTemplates(true);
			if (this.HeaderTemplate != null)
			{
				TemplateContainer templateContainer = new TemplateContainer();
				templateContainer.ID = "HeaderTemplateContainer";
				this.HeaderTemplate.InstantiateIn(templateContainer);
				this.Controls.Add(templateContainer);
			}
			if (this.FooterTemplate != null)
			{
				TemplateContainer templateContainer2 = new TemplateContainer();
				templateContainer2.ID = "FooterTemplateContainer";
				this.FooterTemplate.InstantiateIn(templateContainer2);
				this.Controls.Add(templateContainer2);
			}
		}

		// Token: 0x06000EAA RID: 3754 RVA: 0x00036540 File Offset: 0x00034740
		private DayTemplate FindTemplateByID(string searchedID)
		{
			for (int i = 0; i < this.CalendarDayTemplates.Count; i++)
			{
				if (this.CalendarDayTemplates[i].ID == searchedID)
				{
					return this.CalendarDayTemplates[i];
				}
			}
			return null;
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x00036594 File Offset: 0x00034794
		private void InstantiateDayTemplates(bool enforceRefresh)
		{
			if (enforceRefresh)
			{
				this.Controls.Clear();
			}
			if (!this.EnableWeekends)
			{
				RadCalendarDay radCalendarDay = new RadCalendarDay(this);
				this.SpecialDays.Add(radCalendarDay);
				radCalendarDay.Date = DateTime.Parse("2011/1/1");
				radCalendarDay.Repeatable = RecurringEvents.Week;
				radCalendarDay.IsSelectable = false;
				radCalendarDay.IsDisabled = true;
				radCalendarDay = new RadCalendarDay(this);
				this.SpecialDays.Add(radCalendarDay);
				radCalendarDay.Date = DateTime.Parse("2011/1/2");
				radCalendarDay.Repeatable = RecurringEvents.Week;
				radCalendarDay.IsSelectable = false;
				radCalendarDay.IsDisabled = true;
			}
			for (int i = 0; i < this.SpecialDays.Count; i++)
			{
				if (!string.IsNullOrEmpty(this.SpecialDays[i].TemplateID))
				{
					DayTemplate dayTemplate = this.FindTemplateByID(this.SpecialDays[i].TemplateID);
					if (dayTemplate == null)
					{
						throw new Exception("Template with ID: " + this.SpecialDays[i].TemplateID + " not found.");
					}
					string text = string.Empty;
					if (this.SpecialDays[i].Repeatable != RecurringEvents.Today)
					{
						text = Utility.SetCellID("dt", this.SpecialDays[i].Date);
					}
					else
					{
						text = Utility.SetCellID("dt", DateTime.Today);
					}
					if (this.FindControl(text) == null)
					{
						TemplateContainer templateContainer = new TemplateContainer(this.SpecialDays[i]);
						dayTemplate.Content.InstantiateIn(templateContainer);
						templateContainer.ID = text;
						templateContainer.DataBind();
						this.Controls.Add(templateContainer);
					}
				}
			}
			foreach (object obj in this.Controls)
			{
				Control control = (Control)obj;
				control.Visible = false;
			}
		}

		/// <summary>
		/// 	<para>This method supports the Telerik RadCalendar infrastructure and
		///     is not intended to be used directly from your code.</para>
		/// </summary>
		// Token: 0x06000EAC RID: 3756 RVA: 0x000367A4 File Offset: 0x000349A4
		public void ResetTemplates()
		{
			this.InstantiateDayTemplates(true);
		}

		/// <summary>
		/// Recursively searches for a control with the specified id in the passed controls collection.
		/// </summary>
		/// <param name="controlID">The id of the control to look for.</param>
		/// <param name="controlsCollection">The current Controls collection to search in.</param>
		/// <returns>The found control or null if nothing was found.</returns>
		// Token: 0x06000EAD RID: 3757 RVA: 0x000367B0 File Offset: 0x000349B0
		private Control FindControlRecursive(string controlID, ControlCollection controlsCollection)
		{
			if (controlsCollection == null)
			{
				controlsCollection = this.Controls;
			}
			foreach (object obj in controlsCollection)
			{
				Control control = (Control)obj;
				if (control.ID == controlID)
				{
					return control;
				}
				if (control.Controls.Count > 0)
				{
					Control control2 = this.FindControlRecursive(controlID, control.Controls);
					if (control2 != null)
					{
						return control2;
					}
				}
			}
			return null;
		}

		/// <summary>
		/// When using templates, their content is instantiated and "lives" inside the
		///    <a href="RadCalendar~Telerik.Web.UI.RadCalendar~Controls.html">Controls
		///    collection</a> of RadCalendar class. To access the controls instantiated from the
		///    templates they must be found using this method (RadCalendar implements
		///    INamingContainer interface).
		/// </summary>
		/// <returns>Reference to the found control or null if no control was found.</returns>
		/// <param name="id">The ID of the searched control.</param>
		// Token: 0x06000EAE RID: 3758 RVA: 0x00036844 File Offset: 0x00034A44
		public override Control FindControl(string id)
		{
			this.EnsureChildControls();
			return this.FindControlRecursive(id, this.Controls);
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x00036859 File Offset: 0x00034A59
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x00036864 File Offset: 0x00034A64
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			if (eventArgument != null && eventArgument.Length > 0)
			{
				char[] array = new char[] { Convert.ToChar(":") };
				string[] array2 = eventArgument.Split(array);
				if (array2.Length > 0)
				{
					DateTime focusedDate = this.FocusedDate;
					string text = string.Empty;
					string text2 = string.Empty;
					string text3 = string.Empty;
					string text4 = array2[0];
					if (array2.Length > 1)
					{
						text = array2[1];
					}
					if (array2.Length > 2)
					{
						text2 = array2[2];
					}
					if (array2.Length > 3)
					{
						text3 = array2[3];
					}
					string text5;
					if ((text5 = text4) != null)
					{
						if (text5 == "n")
						{
							int num = int.Parse(text);
							this.NavigateWithStep(num);
							this.OnDefaultViewChanged(this.FocusedDate, focusedDate);
							return;
						}
						if (text5 == "nd")
						{
							int num2 = int.Parse(text);
							int num3 = int.Parse(text2);
							int num4 = int.Parse(text3);
							DateTime dateTime = this.DateTimeFormat.Calendar.ToDateTime(num2, num3, num4, 0, 0, 0, 0);
							CalendarView calendarView = new MonthView(this, dateTime);
							this.SetCalendarView(calendarView);
							this.FocusedDate = dateTime;
							this.CalendarView.Initialize();
							if (this.FocusedDate != focusedDate)
							{
								this.OnDefaultViewChanged(this.FocusedDate, focusedDate);
							}
							this.OnSelectionChanged();
							return;
						}
						if (text5 == "d")
						{
							this.OnSelectionChanged();
							return;
						}
					}
					throw new ApplicationException("Invalid navigation argument: [" + eventArgument + "]");
				}
			}
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x000369E4 File Offset: 0x00034BE4
		protected virtual void NavigateWithStep(int navigationStep)
		{
			CalendarView newViewFromStep = this.GetNewViewFromStep(navigationStep);
			DateTime dateTime;
			if (newViewFromStep.IsSingleView)
			{
				dateTime = ((MonthView)newViewFromStep).MonthStartDate;
			}
			else
			{
				dateTime = newViewFromStep.ViewStartDate;
			}
			this.SetCalendarView(newViewFromStep);
			this.FocusedDate = dateTime;
			this.CalendarView.Initialize();
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x00036A30 File Offset: 0x00034C30
		private CalendarView GetNewViewFromStep(int navigationStep)
		{
			bool flag = false;
			if (navigationStep < 0)
			{
				navigationStep = -navigationStep;
				flag = true;
			}
			CalendarView calendarView;
			if (flag)
			{
				calendarView = this.CalendarView.GetPreviousView(navigationStep);
			}
			else
			{
				calendarView = this.CalendarView.GetNextView(navigationStep);
			}
			return calendarView;
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x00036A6C File Offset: 0x00034C6C
		protected override bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string text = postCollection[this.ClientID + "_SD"];
			if (text != null)
			{
				this.SelectedDates.Clear();
				this.ClearSelectionFromSpecialDays();
				Utility.ConvertToServerDateTimeCollection(this.SelectedDates, text);
				this.ApplySelectionToSpecialDays();
			}
			string text2 = postCollection[this.ClientID + "_AD"];
			if (text2 != null)
			{
				DateTimeCollection dateTimeCollection = new DateTimeCollection();
				Utility.ConvertToServerDateTimeCollection(dateTimeCollection, text2);
				this.RangeMinDate = dateTimeCollection[0].Date;
				this.RangeMaxDate = dateTimeCollection[1].Date;
				this.FocusedDate = dateTimeCollection[2].Date;
			}
			string text3 = postCollection[this.ClientID + "_RS"];
			if (text3 != null)
			{
				DateTimeCollection dateTimeCollection2 = new DateTimeCollection();
				Utility.ConvertToServerDateTimeCollection(dateTimeCollection2, text3);
				if (dateTimeCollection2.Count > 0)
				{
					this.RangeSelectionStartDate = dateTimeCollection2[0].Date;
				}
				if (dateTimeCollection2.Count > 1)
				{
					this.RangeSelectionEndDate = dateTimeCollection2[1].Date;
				}
			}
			return false;
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x00036B90 File Offset: 0x00034D90
		private void ClearSelectionFromSpecialDays()
		{
			foreach (object obj in this.SpecialDays)
			{
				RadCalendarDay radCalendarDay = (RadCalendarDay)obj;
				radCalendarDay.IsSelected = false;
			}
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x00036BEC File Offset: 0x00034DEC
		private void ApplySelectionToSpecialDays()
		{
			foreach (object obj in this.SelectedDates)
			{
				RadDate radDate = (RadDate)obj;
				if (this.SpecialDays.IndexOf(radDate.Date) > -1)
				{
					this.SpecialDays[radDate.Date].IsSelected = true;
				}
			}
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x00036C74 File Offset: 0x00034E74
		internal ArrayList GetClientDateFormatInfo()
		{
			return new ArrayList
			{
				this.DateTimeFormat.DayNames,
				this.DateTimeFormat.AbbreviatedDayNames,
				this.DateTimeFormat.MonthNames,
				this.DateTimeFormat.AbbreviatedMonthNames,
				this.DateTimeFormat.FullDateTimePattern,
				this.DateTimeFormat.LongDatePattern,
				this.DateTimeFormat.LongTimePattern,
				this.DateTimeFormat.MonthDayPattern,
				this.DateTimeFormat.RFC1123Pattern,
				this.DateTimeFormat.ShortDatePattern,
				this.DateTimeFormat.ShortTimePattern,
				this.DateTimeFormat.SortableDateTimePattern,
				this.DateTimeFormat.UniversalSortableDateTimePattern,
				this.DateTimeFormat.YearMonthPattern,
				this.DateTimeFormat.AMDesignator,
				this.DateTimeFormat.PMDesignator,
				this.DateTimeFormat.DateSeparator,
				this.DateTimeFormat.TimeSeparator,
				this.DateTimeFormat.FirstDayOfWeek
			};
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x00036DE3 File Offset: 0x00034FE3
		internal ArrayList GetClientSpecialDays()
		{
			return ((IClientData)this.SpecialDays).GetClientData();
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x00036DF0 File Offset: 0x00034FF0
		internal ArrayList GetClientDayTemplates()
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < this.SpecialDays.Count; i++)
			{
				RadCalendarDay radCalendarDay = this.SpecialDays[i];
				if (!string.IsNullOrEmpty(radCalendarDay.TemplateID))
				{
					string text = Utility.SetCellID("dt", radCalendarDay.Date);
					Control control = this.FindControl(text);
					if (control != null)
					{
						arrayList.Add(control);
					}
				}
			}
			return arrayList;
		}

		// Token: 0x06000EB9 RID: 3769 RVA: 0x00036E60 File Offset: 0x00035060
		internal ArrayList GetViewsIDs()
		{
			return ((IClientData)this.CalendarView).GetClientData();
		}

		// Token: 0x06000EBA RID: 3770 RVA: 0x00036E70 File Offset: 0x00035070
		protected override void DescribeComponent(IScriptDescriptor descriptor)
		{
			if (this.Page != null && ScriptManager.GetCurrent(this.Page) != null && ScriptManager.GetCurrent(this.Page).IsInAsyncPostBack)
			{
				this.RenderDefaultView();
			}
			base.DescribeComponent(descriptor);
			this.ClientEvents.DescribeEvents(descriptor);
			this.DescribeProperties(descriptor);
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x00036EC8 File Offset: 0x000350C8
		private void DescribeProperties(IScriptDescriptor descriptor)
		{
			if (!this.EmptySkin)
			{
				descriptor.AddProperty("skin", base.RuntimeSkin);
			}
			descriptor.AddProperty("enabled", base.IsEnabled);
			descriptor.AddProperty("_firstDayOfWeek", this.FirstDayOfWeek);
			descriptor.AddProperty("_postBackCall", this.GetPostBackEventReference());
			descriptor.AddProperty("_calendarWeekRule", this.CultureInfo.DateTimeFormat.CalendarWeekRule);
			descriptor.AddProperty("_culture", this.CultureInfo.Name);
			descriptor.AddProperty("_enableViewSelector", this.EnableViewSelector);
			descriptor.AddProperty("_enableKeyboardNavigation", this.EnableKeyboardNavigation);
			base.DescribeRenderMode(descriptor);
			if (this.Overlay)
			{
				descriptor.AddProperty("_overlay", this.Overlay);
			}
			if (this.EnableKeyboardNavigation)
			{
				descriptor.AddProperty("_showRowHeaders", this.ShowRowHeaders);
			}
			if (this.EnableAriaSupport)
			{
				descriptor.AddProperty("_enableAriaSupport", this.EnableAriaSupport);
			}
			descriptor.AddScriptProperty("specialDaysArray", Utility.ConvertToClientArray1D(this.GetClientSpecialDays()));
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			descriptor.AddScriptProperty("_FormatInfoArray", javaScriptSerializer.Serialize(this.GetClientDateFormatInfo()));
			descriptor.AddScriptProperty("_rangeSelectionMode", javaScriptSerializer.Serialize(this.RangeSelectionMode));
			descriptor.AddScriptProperty("_ViewsHash", Utility.ConvertToClientHash(this.GetViewsIDs()));
			descriptor.AddScriptProperty("_DayRenderChangedDays", this.GetDayRenderChangedDays());
			descriptor.AddScriptProperty("_ViewRepeatableDays", this.GetViewRepeatableDays());
			descriptor.AddScriptProperty("stylesHash", this.GetStyles());
			descriptor.AddScriptProperty("monthYearNavigationSettings", Utility.ConvertToClientArray1D(new string[]
			{
				this.FastNavigationSettings.TodayButtonCaption,
				this.FastNavigationSettings.OkButtonCaption,
				this.FastNavigationSettings.CancelButtonCaption,
				string.IsNullOrEmpty(this.FastNavigationSettings.DateIsOutOfRangeMessage) ? " " : this.FastNavigationSettings.DateIsOutOfRangeMessage,
				this.FastNavigationSettings.EnableTodayButtonSelection.ToString(),
				this.FastNavigationSettings.EnableScreenBoundaryDetection.ToString(),
				this.FastNavigationSettings.ShowAnimation.Duration.ToString(),
				((int)this.FastNavigationSettings.ShowAnimation.Type).ToString(),
				this.FastNavigationSettings.HideAnimation.Duration.ToString(),
				((int)this.FastNavigationSettings.HideAnimation.Type).ToString(),
				this.FastNavigationSettings.DisableOutOfRangeMonths.ToString()
			}));
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x000371A8 File Offset: 0x000353A8
		private string GetStyles()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{");
			stringBuilder.Append(Utility.GetStyle("DayStyle", this.DayStyle) + ",");
			stringBuilder.Append(Utility.GetStyle("CalendarTableStyle", this.CalendarTableStyle) + ",");
			stringBuilder.Append(Utility.GetStyle("OtherMonthDayStyle", this.OtherMonthDayStyle) + ",");
			stringBuilder.Append(Utility.GetStyle("TitleStyle", this.TitleStyle) + ",");
			stringBuilder.Append(Utility.GetStyle("SelectedDayStyle", this.SelectedDayStyle) + ",");
			stringBuilder.Append(Utility.GetStyle("SelectorStyle", this.HeaderStyle) + ",");
			stringBuilder.Append(Utility.GetStyle("DisabledDayStyle", this.DisabledDayStyle) + ",");
			stringBuilder.Append(Utility.GetStyle("OutOfRangeDayStyle", this.OutOfRangeDayStyle) + ",");
			stringBuilder.Append(Utility.GetStyle("WeekendDayStyle", this.WeekendDayStyle) + ",");
			stringBuilder.Append(Utility.GetStyle("DayOverStyle", this.DayOverStyle) + ",");
			stringBuilder.Append(Utility.GetStyle("FastNavigationStyle", this.FastNavigationStyle) + ",");
			stringBuilder.Append(Utility.GetStyle("ViewSelectorStyle", this.ViewSelectorStyle));
			stringBuilder.Append("}");
			return stringBuilder.ToString().Replace("&#32;", " ");
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x0003736A File Offset: 0x0003556A
		internal virtual string GetPostBackEventReference()
		{
			return this.Page.ClientScript.GetPostBackEventReference(this, "@@");
		}

		/// <summary>
		/// Restores view-state information from a previous page request that was saved by the <see cref="M:Telerik.Web.UI.RadCalendar.SaveViewState">SaveViewState</see> method.
		/// </summary>
		/// <param name="savedState">The saved view state.</param>
		// Token: 0x06000EBE RID: 3774 RVA: 0x00037384 File Offset: 0x00035584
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
				((IStateManager)this.DayStyle).LoadViewState(array[1]);
			}
			if (array[2] != null)
			{
				((IStateManager)this.CalendarTableStyle).LoadViewState(array[2]);
			}
			if (array[3] != null)
			{
				((IStateManager)this.OtherMonthDayStyle).LoadViewState(array[3]);
			}
			if (array[4] != null)
			{
				((IStateManager)this.TitleStyle).LoadViewState(array[4]);
			}
			if (array[5] != null)
			{
				((IStateManager)this.SelectedDayStyle).LoadViewState(array[5]);
			}
			if (array[6] != null)
			{
				((IStateManager)this.HeaderStyle).LoadViewState(array[6]);
			}
			if (array[7] != null)
			{
				((IStateManager)this.DisabledDayStyle).LoadViewState(array[7]);
			}
			if (array[8] != null)
			{
				((IStateManager)this.OutOfRangeDayStyle).LoadViewState(array[8]);
			}
			if (array[9] != null)
			{
				((IStateManager)this.WeekendDayStyle).LoadViewState(array[9]);
			}
			if (array[10] != null)
			{
				((IStateManager)this.DayOverStyle).LoadViewState(array[10]);
			}
			if (array[11] != null)
			{
				((IStateManager)this.FastNavigationStyle).LoadViewState(array[11]);
			}
			if (array[12] != null)
			{
				((IStateManager)this.ViewSelectorStyle).LoadViewState(array[12]);
			}
		}

		/// <summary>
		/// Saves any server control view-state changes that have occurred since the time the page was posted back to the server.
		/// </summary>
		/// <returns>The saved view state.</returns>
		// Token: 0x06000EBF RID: 3775 RVA: 0x000374A4 File Offset: 0x000356A4
		protected override object SaveViewState()
		{
			return new object[]
			{
				base.SaveViewState(),
				(this.dayStyle != null) ? ((IStateManager)this.dayStyle).SaveViewState() : null,
				(this.calendarTableStyle != null) ? ((IStateManager)this.calendarTableStyle).SaveViewState() : null,
				(this.otherMonthDayStyle != null) ? ((IStateManager)this.otherMonthDayStyle).SaveViewState() : null,
				(this.titleStyle != null) ? ((IStateManager)this.titleStyle).SaveViewState() : null,
				(this.selectedDayStyle != null) ? ((IStateManager)this.selectedDayStyle).SaveViewState() : null,
				(this.headerStyle != null) ? ((IStateManager)this.headerStyle).SaveViewState() : null,
				(this.disabledDayStyle != null) ? ((IStateManager)this.disabledDayStyle).SaveViewState() : null,
				(this.outOfRangeDayStyle != null) ? ((IStateManager)this.outOfRangeDayStyle).SaveViewState() : null,
				(this.weekendDayStyle != null) ? ((IStateManager)this.weekendDayStyle).SaveViewState() : null,
				(this.dayOverStyle != null) ? ((IStateManager)this.dayOverStyle).SaveViewState() : null,
				(this.fastNavigationStyle != null) ? ((IStateManager)this.fastNavigationStyle).SaveViewState() : null,
				(this.viewSelectorStyle != null) ? ((IStateManager)this.viewSelectorStyle).SaveViewState() : null
			};
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x000375F4 File Offset: 0x000357F4
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this.dayStyle != null)
			{
				((IStateManager)this.dayStyle).TrackViewState();
			}
			if (this.calendarTableStyle != null)
			{
				((IStateManager)this.calendarTableStyle).TrackViewState();
			}
			if (this.otherMonthDayStyle != null)
			{
				((IStateManager)this.otherMonthDayStyle).TrackViewState();
			}
			if (this.titleStyle != null)
			{
				((IStateManager)this.titleStyle).TrackViewState();
			}
			if (this.selectedDayStyle != null)
			{
				((IStateManager)this.selectedDayStyle).TrackViewState();
			}
			if (this.headerStyle != null)
			{
				((IStateManager)this.headerStyle).TrackViewState();
			}
			if (this.disabledDayStyle != null)
			{
				((IStateManager)this.disabledDayStyle).TrackViewState();
			}
			if (this.outOfRangeDayStyle != null)
			{
				((IStateManager)this.outOfRangeDayStyle).TrackViewState();
			}
			if (this.weekendDayStyle != null)
			{
				((IStateManager)this.weekendDayStyle).TrackViewState();
			}
			if (this.dayOverStyle != null)
			{
				((IStateManager)this.dayOverStyle).TrackViewState();
			}
			if (this.fastNavigationStyle != null)
			{
				((IStateManager)this.fastNavigationStyle).TrackViewState();
			}
			if (this.viewSelectorStyle != null)
			{
				((IStateManager)this.viewSelectorStyle).TrackViewState();
			}
		}

		/// <summary>
		/// 	<em>The ChildViewRender</em> event is fired before the matrix for a child calendar view has been rendered/created.
		/// </summary>
		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06000EC1 RID: 3777 RVA: 0x000376EB File Offset: 0x000358EB
		// (remove) Token: 0x06000EC2 RID: 3778 RVA: 0x000376FE File Offset: 0x000358FE
		public event EventHandler<ChildViewRenderEventArgs> ChildViewRender
		{
			add
			{
				base.Events.AddHandler(RadCalendar.EventChildViewRender, value);
			}
			remove
			{
				base.Events.RemoveHandler(RadCalendar.EventChildViewRender, value);
			}
		}

		/// <summary>
		/// 	<em>DayRender</em> event is fired after the generation of every calendar cell
		/// object and just before it gets rendered to the client. It is the last place where
		/// changes to the already constructed calendar cells can be made.
		/// </summary>
		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06000EC3 RID: 3779 RVA: 0x00037711 File Offset: 0x00035911
		// (remove) Token: 0x06000EC4 RID: 3780 RVA: 0x00037724 File Offset: 0x00035924
		public event Telerik.Web.UI.Calendar.DayRenderEventHandler DayRender
		{
			add
			{
				base.Events.AddHandler(RadCalendar.EventDayRender, value);
			}
			remove
			{
				base.Events.RemoveHandler(RadCalendar.EventDayRender, value);
			}
		}

		/// <summary>
		/// 	<em>HeadeCellRender</em> event is fired after the generation of every calendar header cell
		/// object and just before it gets rendered to the client. It is the preferred place where
		/// changes to the constructed calendar header cells can be made.
		/// </summary>
		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06000EC5 RID: 3781 RVA: 0x00037737 File Offset: 0x00035937
		// (remove) Token: 0x06000EC6 RID: 3782 RVA: 0x0003774A File Offset: 0x0003594A
		public event HeaderCellRenderEventHandler HeaderCellRender
		{
			add
			{
				base.Events.AddHandler(RadCalendar.EventHeaderCellRender, value);
			}
			remove
			{
				base.Events.RemoveHandler(RadCalendar.EventHeaderCellRender, value);
			}
		}

		/// <summary>
		/// 	<em>SelectionChanged</em> event is fired when a new date is added or removed from
		/// the
		/// <a href="RadCalendar~Telerik.Web.UI.RadCalendar~SelectedDates.html">SelectedDates</a>
		/// collection.
		/// </summary>
		// Token: 0x1400001B RID: 27
		// (add) Token: 0x06000EC7 RID: 3783 RVA: 0x0003775D File Offset: 0x0003595D
		// (remove) Token: 0x06000EC8 RID: 3784 RVA: 0x00037770 File Offset: 0x00035970
		public event SelectedDatesEventHandler SelectionChanged
		{
			add
			{
				base.Events.AddHandler(RadCalendar.EventSelectedDates, value);
			}
			remove
			{
				base.Events.RemoveHandler(RadCalendar.EventSelectedDates, value);
			}
		}

		/// <summary>
		/// 	<em>DefaultViewChanged</em> event is fired a a navigation to a different date
		/// range occurred. Generally this is done by using the normal navigation buttons or the
		/// fast date navigation popup that allows "jumping" to a specified date.
		/// </summary>
		// Token: 0x1400001C RID: 28
		// (add) Token: 0x06000EC9 RID: 3785 RVA: 0x00037783 File Offset: 0x00035983
		// (remove) Token: 0x06000ECA RID: 3786 RVA: 0x00037796 File Offset: 0x00035996
		public event DefaultViewChangedEventHandler DefaultViewChanged
		{
			add
			{
				base.Events.AddHandler(RadCalendar.EventDefaultViewChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(RadCalendar.EventDefaultViewChanged, value);
			}
		}

		// Token: 0x06000ECB RID: 3787 RVA: 0x000377AC File Offset: 0x000359AC
		protected internal virtual void OnChildViewRender(CalendarView calView)
		{
			EventHandler<ChildViewRenderEventArgs> eventHandler = base.Events[RadCalendar.EventChildViewRender] as EventHandler<ChildViewRenderEventArgs>;
			if (eventHandler != null)
			{
				eventHandler(this, new ChildViewRenderEventArgs(calView));
			}
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x000377E0 File Offset: 0x000359E0
		protected internal virtual void OnDayRender(TableCell cell, RadCalendarDay day, MonthView currentView)
		{
			Telerik.Web.UI.Calendar.DayRenderEventHandler dayRenderEventHandler = (Telerik.Web.UI.Calendar.DayRenderEventHandler)base.Events[RadCalendar.EventDayRender];
			if (dayRenderEventHandler != null)
			{
				dayRenderEventHandler(this, new Telerik.Web.UI.Calendar.DayRenderEventArgs(cell, day, currentView));
			}
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x00037818 File Offset: 0x00035A18
		protected internal virtual void OnHeaderCellRender(TableCell cell, HeaderType type)
		{
			HeaderCellRenderEventHandler headerCellRenderEventHandler = (HeaderCellRenderEventHandler)base.Events[RadCalendar.EventHeaderCellRender];
			if (headerCellRenderEventHandler != null)
			{
				headerCellRenderEventHandler(this, new HeaderCellRenderEventArgs(cell, type));
			}
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x0003784C File Offset: 0x00035A4C
		protected virtual void OnSelectionChanged()
		{
			SelectedDatesEventHandler selectedDatesEventHandler = (SelectedDatesEventHandler)base.Events[RadCalendar.EventSelectedDates];
			if (selectedDatesEventHandler != null)
			{
				selectedDatesEventHandler(this, new SelectedDatesEventArgs(this.SelectedDates));
			}
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x00037884 File Offset: 0x00035A84
		protected virtual void OnDefaultViewChanged(DateTime newDate, DateTime previousDate)
		{
			DefaultViewChangedEventHandler defaultViewChangedEventHandler = (DefaultViewChangedEventHandler)base.Events[RadCalendar.EventDefaultViewChanged];
			if (defaultViewChangedEventHandler != null)
			{
				MonthView monthView = new MonthView(this);
				defaultViewChangedEventHandler(this, new DefaultViewChangedEventArgs(monthView.CreateViewForDate(previousDate), monthView.CreateViewForDate(newDate)));
			}
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x000378CC File Offset: 0x00035ACC
		protected override void ControlPreRender()
		{
			base.ControlPreRender();
			if (!this.EnableMultiSelect && this.SelectedDates.Count > 1)
			{
				this.SelectedDates.RemoveRange(0, this.SelectedDates.Count - 1);
			}
			if (this.Page != null)
			{
				this.GetPostBackEventReference();
				this.Page.RegisterRequiresPostBack(this);
			}
			if (!this.EmptySkin)
			{
				this.SetDefaultItemStyles();
			}
			Control control = this.FindControl("HeaderTemplateContainer");
			if (control != null)
			{
				control.Visible = false;
			}
			Control control2 = this.FindControl("FooterTemplateContainer");
			if (control2 != null)
			{
				control2.Visible = false;
			}
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x00037964 File Offset: 0x00035B64
		private void SetDefaultItemStyles()
		{
			this.CalendarTableStyle.CssClass = this.FormatCssClass("rcMainTable", this.CalendarTableStyle.CssClass);
			this.OtherMonthDayStyle.CssClass = this.FormatCssClass("rcOtherMonth", this.OtherMonthDayStyle.CssClass);
			this.SelectedDayStyle.CssClass = this.FormatCssClass("rcSelected", this.SelectedDayStyle.CssClass);
			this.DisabledDayStyle.CssClass = this.FormatCssClass("rcDisabled", this.DisabledDayStyle.CssClass);
			this.OutOfRangeDayStyle.CssClass = this.FormatCssClass("rcOutOfRange", this.OutOfRangeDayStyle.CssClass);
			this.WeekendDayStyle.CssClass = this.FormatCssClass("rcWeekend", this.WeekendDayStyle.CssClass);
			this.DayOverStyle.CssClass = this.FormatCssClass("rcHover", this.DayOverStyle.CssClass);
			this.FastNavigationStyle.CssClass = this.FormatCssClass("RadCalendarMonthView", this.FastNavigationStyle.CssClass);
			this.ViewSelectorStyle.CssClass = this.FormatCssClass("rcViewSel", this.ViewSelectorStyle.CssClass);
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x00037A9C File Offset: 0x00035C9C
		internal string FormatCssClass(string prefix, string userDefined)
		{
			string text;
			if (prefix == "RadCalendar" || prefix == "RadCalendarMonthView" || prefix == "RadCalendarMultiView")
			{
				text = (this.EmptySkin ? prefix : string.Format("{0} {0}_{1}", prefix, base.RuntimeSkin));
			}
			else
			{
				text = prefix;
			}
			if (!string.IsNullOrEmpty(prefix))
			{
				userDefined = Regex.Replace(userDefined, prefix + "_\\S+\\s?", "").Trim();
			}
			if (userDefined.IndexOf(text) >= 0)
			{
				return userDefined;
			}
			if (string.IsNullOrEmpty(userDefined) || userDefined == prefix)
			{
				return text;
			}
			return string.Format("{0} {1}", text, userDefined);
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x00037B48 File Offset: 0x00035D48
		internal WebControl GetNavControl(string navImage, string navText, string toolTip, string navIDSuffix)
		{
			string text = "#";
			HyperLink hyperLink = new HyperLink();
			hyperLink.ID = this.ClientID + navIDSuffix;
			hyperLink.NavigateUrl = text;
			string text2 = "t-button ";
			string text3 = "";
			if (string.IsNullOrEmpty(navImage) && navIDSuffix != null)
			{
				if (!(navIDSuffix == "_FNP"))
				{
					if (!(navIDSuffix == "_NP"))
					{
						if (!(navIDSuffix == "_NN"))
						{
							if (navIDSuffix == "_FNN")
							{
								hyperLink.CssClass = text2 + "rcFastNext";
								text3 = "t-i-arrow-double-60-right";
							}
						}
						else
						{
							hyperLink.CssClass = text2 + "rcNext";
							text3 = "t-i-arrow-right";
						}
					}
					else
					{
						hyperLink.CssClass = text2 + "rcPrev";
						text3 = "t-i-arrow-left";
					}
				}
				else
				{
					hyperLink.CssClass = text2 + "rcFastPrev";
					text3 = "t-i-arrow-double-60-left";
				}
			}
			if (!string.IsNullOrEmpty(navImage))
			{
				HtmlImage htmlImage = new HtmlImage();
				htmlImage.Src = this.GetImage(navImage);
				htmlImage.Attributes["alt"] = toolTip;
				htmlImage.Style["border"] = "0px";
				hyperLink.Controls.Add(htmlImage);
			}
			else if (this.ResolvedRenderMode == RenderMode.Classic)
			{
				hyperLink.Controls.Add(new LiteralControl(navText));
			}
			else
			{
				Label label = new Label();
				label.CssClass = "t-font-icon " + text3;
				hyperLink.Controls.Add(label);
			}
			hyperLink.Attributes["title"] = toolTip;
			if (this.EnableAriaSupport)
			{
				hyperLink.Attributes["aria-label"] = toolTip;
			}
			return hyperLink;
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x00037CFC File Offset: 0x00035EFC
		internal Panel GetTitlePanel()
		{
			Panel panel = new Panel();
			panel.CssClass = "rcTitlebar";
			if (!string.IsNullOrEmpty(this.ImagesPath))
			{
				if (string.IsNullOrEmpty(this.FastNavigationPrevImage))
				{
					this.FastNavigationPrevImage = "fastNavLeft.gif";
				}
				if (string.IsNullOrEmpty(this.NavigationPrevImage))
				{
					this.NavigationPrevImage = "arrowLeft.gif";
				}
				if (string.IsNullOrEmpty(this.NavigationNextImage))
				{
					this.NavigationNextImage = "arrowRight.gif";
				}
				if (string.IsNullOrEmpty(this.FastNavigationNextImage))
				{
					this.FastNavigationNextImage = "fastNavRight.gif";
				}
			}
			if (this.EnableNavigation)
			{
				if (this.ShowFastNavigationButtons)
				{
					panel.Controls.Add(this.GetNavControl(this.FastNavigationPrevImage, this.FastNavigationPrevText, this.FastNavigationPrevToolTip, "_FNP"));
				}
				if (this.ShowNavigationButtons)
				{
					panel.Controls.Add(this.GetNavControl(this.NavigationPrevImage, this.NavigationPrevText, this.NavigationPrevToolTip, "_NP"));
				}
				Panel panel2 = new Panel();
				panel2.CssClass = "rcNextButtons";
				panel.Controls.Add(panel2);
				if (this.ShowNavigationButtons)
				{
					panel2.Controls.Add(this.GetNavControl(this.NavigationNextImage, this.NavigationNextText, this.NavigationNextToolTip, "_NN"));
				}
				if (this.ShowFastNavigationButtons)
				{
					panel2.Controls.Add(this.GetNavControl(this.FastNavigationNextImage, this.FastNavigationNextText, this.FastNavigationNextToolTip, "_FNN"));
				}
			}
			Label label = new Label();
			label.CssClass = "rcTitle";
			label.ID = this.ClientID + "_Title";
			label.Text = this.CalendarView.Title;
			panel.Controls.Add(label);
			panel.ApplyStyle(this.TitleStyle);
			return panel;
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x00037EC0 File Offset: 0x000360C0
		internal Table GetTitleTable()
		{
			Table table = new RadCalendar.AccessibleTable();
			table.CellPadding = this.NavigationCellPadding;
			if (this.ResolvedRenderMode == RenderMode.Classic)
			{
				table.Attributes["cellspacing"] = this.NavigationCellSpacing.ToString();
			}
			TableHeaderRow tableHeaderRow = new TableHeaderRow();
			if (!this.IsDesignMode)
			{
				table.Rows.Add(tableHeaderRow);
			}
			tableHeaderRow.TableSection = TableRowSection.TableHeader;
			tableHeaderRow.Style[HtmlTextWriterStyle.Display] = "none";
			TableHeaderCell tableHeaderCell = new TableHeaderCell();
			tableHeaderCell.Text = this.NavigationCaption;
			tableHeaderRow.Cells.Add(tableHeaderCell);
			tableHeaderCell.Attributes["scope"] = "col";
			TableRow tableRow = new TableRow();
			tableRow.TableSection = TableRowSection.TableBody;
			table.Rows.Add(tableRow);
			TableCell tableCell = new TableCell();
			TableCell tableCell2 = new TableCell();
			TableCell tableCell3 = new TableCell();
			TableCell tableCell4 = new TableCell();
			TableCell tableCell5 = new TableCell();
			if (this.ShowFastNavigationButtons)
			{
				tableRow.Cells.Add(tableCell);
			}
			if (this.ShowNavigationButtons)
			{
				tableRow.Cells.Add(tableCell3);
			}
			tableRow.Cells.Add(tableCell5);
			if (this.ShowNavigationButtons)
			{
				tableRow.Cells.Add(tableCell4);
			}
			if (this.ShowFastNavigationButtons)
			{
				tableRow.Cells.Add(tableCell2);
			}
			if (!string.IsNullOrEmpty(this.ImagesPath))
			{
				if (string.IsNullOrEmpty(this.FastNavigationPrevImage))
				{
					this.FastNavigationPrevImage = "fastNavLeft.gif";
				}
				if (string.IsNullOrEmpty(this.NavigationPrevImage))
				{
					this.NavigationPrevImage = "arrowLeft.gif";
				}
				if (string.IsNullOrEmpty(this.NavigationNextImage))
				{
					this.NavigationNextImage = "arrowRight.gif";
				}
				if (string.IsNullOrEmpty(this.FastNavigationNextImage))
				{
					this.FastNavigationNextImage = "fastNavRight.gif";
				}
			}
			if (this.EnableNavigation)
			{
				if (this.ShowFastNavigationButtons)
				{
					tableCell.Controls.Add(this.GetNavControl(this.FastNavigationPrevImage, this.FastNavigationPrevText, this.FastNavigationPrevToolTip, "_FNP"));
				}
				if (this.ShowNavigationButtons)
				{
					tableCell3.Controls.Add(this.GetNavControl(this.NavigationPrevImage, this.NavigationPrevText, this.NavigationPrevToolTip, "_NP"));
				}
			}
			try
			{
				tableCell5.Text = this.CalendarView.Title;
				tableCell5.ID = this.ClientID + "_Title";
			}
			catch (FormatException)
			{
				throw new FormatException("TitleFormat format is invalid.");
			}
			if (this.TitleAlign != HorizontalAlign.NotSet)
			{
				tableCell5.Style["text-align"] = this.TitleAlign.ToString().ToLower();
			}
			tableCell5.CssClass = "rcTitle";
			if (this.EnableNavigation)
			{
				if (this.ShowNavigationButtons)
				{
					tableCell4.Controls.Add(this.GetNavControl(this.NavigationNextImage, this.NavigationNextText, this.NavigationNextToolTip, "_NN"));
				}
				if (this.ShowFastNavigationButtons)
				{
					tableCell2.Controls.Add(this.GetNavControl(this.FastNavigationNextImage, this.FastNavigationNextText, this.FastNavigationNextToolTip, "_FNN"));
				}
			}
			table.ApplyStyle(this.TitleStyle);
			if (!string.IsNullOrEmpty(this.NavigationSummary) && this.EnableAriaSupport)
			{
				table.Attributes["summary"] = this.NavigationSummary;
			}
			if (!string.IsNullOrEmpty(this.NavigationCaption))
			{
				table.Caption = string.Format("<span style='display:none;'>{0}</span>", this.NavigationCaption);
			}
			return table;
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x00038230 File Offset: 0x00036430
		internal void WriteLigthHtmlContent(HtmlTextWriter writer)
		{
			Panel titlePanel = this.GetTitlePanel();
			titlePanel.RenderControl(writer);
			Control control = this.FindControl("HeaderTemplateContainer");
			if (control != null)
			{
				Panel panel = new Panel
				{
					CssClass = "rcHeader"
				};
				control.Visible = true;
				panel.Controls.Add(control);
				panel.RenderControl(writer);
				control.Visible = false;
			}
			Panel panel2 = new Panel();
			panel2.CssClass = "rcMain";
			Table calendarViewStructure = this.CalendarView.GetCalendarViewStructure();
			calendarViewStructure.ID = this.CalendarView.ID;
			panel2.Controls.Add(calendarViewStructure);
			panel2.RenderControl(writer);
			Control control2 = this.FindControl("FooterTemplateContainer");
			if (control2 != null)
			{
				Panel panel3 = new Panel
				{
					CssClass = "rcFooter"
				};
				control2.Visible = true;
				panel3.Controls.Add(control2);
				panel3.RenderControl(writer);
				control2.Visible = false;
			}
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x00038324 File Offset: 0x00036524
		internal void WriteHtmlContent(HtmlTextWriter writer)
		{
			Table table = new RadCalendar.AccessibleTable();
			table.ID = this.ClientID;
			if (!string.IsNullOrEmpty(this.CalendarSummary) && this.EnableAriaSupport)
			{
				table.Attributes["summary"] = this.CalendarSummary;
			}
			if (!string.IsNullOrEmpty(this.CalendarCaption))
			{
				table.Caption = string.Format("<span style='display:none;'>{0}</span>", this.CalendarCaption);
			}
			if (this.ResolvedRenderMode == RenderMode.Classic)
			{
				table.Attributes["cellspacing"] = this.DefaultCellSpacing.ToString();
			}
			if (this.Width != Unit.Empty)
			{
				table.Style["width"] = this.Width.ToString();
			}
			if (this.Height != Unit.Empty)
			{
				table.Style["height"] = this.Height.ToString();
			}
			if (this.BackColor != Color.Empty)
			{
				table.BackColor = this.BackColor;
			}
			if (this.BorderColor != Color.Empty)
			{
				table.BorderColor = this.BorderColor;
			}
			if (this.BorderStyle != BorderStyle.NotSet)
			{
				table.Style.Add("border-style", this.BorderStyle.ToString());
			}
			if (this.BorderWidth != Unit.Empty)
			{
				table.BorderWidth = int.Parse(this.BorderWidth.Value.ToString());
			}
			if (this.ForeColor != Color.Empty)
			{
				table.Style.Add("color", ColorTranslator.ToHtml(this.ForeColor));
			}
			if (!this.CalendarView.IsSingleView)
			{
				this.CssClass = this.FormatCssClass(string.Format("RadCalendarMultiView", base.RuntimeSkin), this.CssClass);
			}
			table.Attributes["class"] = this.FormatCssClass("RadCalendar", this.CssClass);
			if (base.Style.Count > 0)
			{
				foreach (object obj in base.Style.Keys)
				{
					string text = (string)obj;
					if (!this.IsDesignMode || !(text.ToLower() == "position"))
					{
						table.Style.Add(text, base.Style[text]);
					}
				}
			}
			TableHeaderRow tableHeaderRow = new TableHeaderRow();
			tableHeaderRow.TableSection = TableRowSection.TableHeader;
			TableRow tableRow = new TableRow();
			tableRow.TableSection = TableRowSection.TableBody;
			TableRow tableRow2 = new TableRow();
			TableRow tableRow3 = new TableRow();
			tableRow3.TableSection = TableRowSection.TableFooter;
			table.Rows.Add(tableHeaderRow);
			TableCell tableCell = new TableCell();
			tableCell.CssClass = this.FormatCssClass(string.Format("rcTitlebar{0}", (!this.EnableMonthYearFastNavigation) ? " rcNoNav" : ""), this.TitleStyle.CssClass);
			tableCell.Controls.Add(this.GetTitleTable());
			tableHeaderRow.Cells.Add(tableCell);
			TableCell tableCell2 = new TableCell();
			tableCell2.CssClass = "rcHeader";
			tableCell2.ID = this.ClientID + "_Header";
			Control control = this.FindControl("HeaderTemplateContainer");
			if (control != null)
			{
				table.Rows.Add(tableRow);
				StringBuilder stringBuilder = new StringBuilder();
				control.Visible = true;
				control.RenderControl(CalendarRenderer.CreateHtmlWriter(stringBuilder));
				control.Visible = false;
				tableCell2.Text = stringBuilder.ToString();
				tableRow.Cells.Add(tableCell2);
			}
			table.Rows.Add(tableRow2);
			TableCell tableCell3 = new TableCell();
			tableCell3.CssClass = string.Format("rcMain{0}{1}", (!this.CalendarView.IsSingleView) ? " rcCalendars" : "", (this.PresentationType == PresentationType.Preview) ? " rcPreview" : "");
			this.RenderDefaultView(tableCell3);
			tableRow2.Cells.Add(tableCell3);
			TableCell tableCell4 = new TableCell();
			tableCell4.ID = this.ClientID + "_Footer";
			tableCell4.CssClass = "rcFooter";
			Control control2 = this.FindControl("FooterTemplateContainer");
			if (control2 != null)
			{
				table.Rows.Add(tableRow3);
				StringBuilder stringBuilder2 = new StringBuilder();
				control2.Visible = true;
				control2.RenderControl(CalendarRenderer.CreateHtmlWriter(stringBuilder2));
				control2.Visible = false;
				tableCell4.Text = stringBuilder2.ToString();
				tableRow3.Cells.Add(tableCell4);
			}
			table.RenderControl(writer);
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x000387F4 File Offset: 0x000369F4
		protected void RenderDefaultView(TableCell inputCell)
		{
			if (this.CalendarView != null)
			{
				inputCell.Text = this.RenderDefaultView();
			}
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x0003880C File Offset: 0x00036A0C
		internal string RenderDefaultView()
		{
			if (this.CalendarView != null)
			{
				if (string.IsNullOrEmpty(this._defaultViewContent))
				{
					StringBuilder stringBuilder = new StringBuilder();
					this.CalendarView.Render(CalendarRenderer.CreateHtmlWriter(stringBuilder));
					this._defaultViewContent = stringBuilder.ToString();
				}
				return this._defaultViewContent;
			}
			return string.Empty;
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06000EDA RID: 3802 RVA: 0x00038860 File Offset: 0x00036A60
		// (set) Token: 0x06000EDB RID: 3803 RVA: 0x0003888B File Offset: 0x00036A8B
		internal bool RenderInvisible
		{
			get
			{
				bool flag = false;
				object obj = this.Properties["RenderInvisible"];
				if (obj == null)
				{
					return flag;
				}
				return (bool)obj;
			}
			set
			{
				this.Properties["RenderInvisible"] = value;
			}
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x000388A3 File Offset: 0x00036AA3
		protected override IRenderer CreateControlRenderer()
		{
			return new CalendarRenderer(this);
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x06000EDD RID: 3805 RVA: 0x000388AB File Offset: 0x00036AAB
		public override void RenderBeginTag(HtmlTextWriter writer)
		{
			if (base.DesignMode)
			{
				writer.Write(SkinRegistrar.GetDesignTimeStyleSheet(this));
			}
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x06000EDE RID: 3806 RVA: 0x000388C1 File Offset: 0x00036AC1
		public override void RenderEndTag(HtmlTextWriter writer)
		{
			BaseClass.RenderAjaxCssReferences(this, writer);
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x000388CC File Offset: 0x00036ACC
		protected override void Render(HtmlTextWriter writer)
		{
			string text = this.ClientID;
			if (this.ResolvedRenderMode == RenderMode.Classic)
			{
				text += "_wrapper";
			}
			if (!base.DesignMode)
			{
				if (!this.Visible)
				{
					return;
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Id, text);
				if (this.RenderInvisible)
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
				}
				if (this.ResolvedRenderMode == RenderMode.Lightweight)
				{
					if (!this.CalendarView.IsSingleView)
					{
						this.CssClass = this.FormatCssClass(string.Format("RadCalendarMultiView", base.RuntimeSkin), this.CssClass);
					}
					writer.AddAttribute(HtmlTextWriterAttribute.Class, this.FormatCssClass("RadCalendar", this.CssClass));
					foreach (object obj in base.Style.Keys)
					{
						string text2 = (string)obj;
						writer.AddStyleAttribute(text2, base.Style[text2]);
					}
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				BaseClass.RenderVersionStamp(writer);
			}
			else
			{
				if (!this.EmptySkin)
				{
					this.SetDefaultItemStyles();
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID);
				writer.AddAttribute(HtmlTextWriterAttribute.Style, base.Style.Value);
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				this.EnsureChildControls();
			}
			CalendarRenderer calendarRenderer = (CalendarRenderer)this.Renderer;
			if (this.ResolvedRenderMode == RenderMode.Lightweight && !base.DesignMode)
			{
				this.WriteLigthHtmlContent(writer);
			}
			else
			{
				this.WriteHtmlContent(writer);
			}
			if (!base.DesignMode)
			{
				this.RenderSelectedDates(calendarRenderer, writer);
				this.RenderAuxiliaryDates(calendarRenderer, writer);
				if (this.RangeSelectionMode != RangeSelectionMode.None)
				{
					this.RenderRangeSelectionDates(calendarRenderer, writer);
				}
			}
			writer.RenderEndTag();
			base.Render(writer);
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x00038A8C File Offset: 0x00036C8C
		private void RenderSelectedDates(CalendarRenderer renderer, HtmlTextWriter writer)
		{
			object[] array = new object[this.SelectedDates.Count];
			this.SelectedDates.CopyTo(array, 0);
			renderer.WriteHiddenFieldRegistration(writer, "_SD", array);
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x00038AC4 File Offset: 0x00036CC4
		private void RenderAuxiliaryDates(CalendarRenderer renderer, HtmlTextWriter writer)
		{
			object[] array = new object[] { this.RangeMinDate, this.RangeMaxDate, this.FocusedDate };
			renderer.WriteHiddenFieldRegistration(writer, "_AD", array);
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x00038B14 File Offset: 0x00036D14
		private void RenderRangeSelectionDates(CalendarRenderer renderer, HtmlTextWriter writer)
		{
			if (this.SelectedDates.Count == 0)
			{
				this.RangeSelectionStartDate = new DateTime(1980, 1, 1);
				this.RangeSelectionEndDate = new DateTime(2099, 12, 30);
			}
			object[] array = new object[] { this.RangeSelectionStartDate, this.RangeSelectionEndDate };
			renderer.WriteHiddenFieldRegistration(writer, "_RS", array);
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x00038B86 File Offset: 0x00036D86
		private static DateTime TruncateTimeComponent(DateTime value)
		{
			return value.Subtract(value.TimeOfDay);
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x00038B96 File Offset: 0x00036D96
		internal void AddDayRenderChangedDay(string dateKey, string styleValue)
		{
			this.dayRenderChangedDays[dateKey] = styleValue;
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x00038BA5 File Offset: 0x00036DA5
		private string GetDayRenderChangedDays()
		{
			return Utility.GetClientSideHash(this.dayRenderChangedDays);
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x00038BB2 File Offset: 0x00036DB2
		internal void AddViewRepeatableDay(string dateKey, string specialDayID)
		{
			this.viewRepeatableDays[dateKey] = "\"" + specialDayID + "\"";
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x00038BD0 File Offset: 0x00036DD0
		private string GetViewRepeatableDays()
		{
			return Utility.GetClientSideHash(this.viewRepeatableDays);
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x00038BE0 File Offset: 0x00036DE0
		protected internal override void DescribeClientProperties(IScriptDescriptor descriptor)
		{
			base.DescribeProperty<bool>(descriptor, "autoPostBack", this.AutoPostBack, false);
			base.DescribeProperty<string>(descriptor, "cellDayFormat", this.CellDayFormat, "%d");
			base.DescribeProperty<string>(descriptor, "dateRangeSeparator", this.DateRangeSeparator, " - ");
			base.DescribeProperty<string>(descriptor, "dayCellToolTipFormat", this.DayCellToolTipFormat, "dddd, MMMM dd, yyyy");
			base.DescribeProperty<bool>(descriptor, "calendarEnableMonthYearFastNavigation", this.EnableMonthYearFastNavigation, true);
			base.DescribeProperty<bool>(descriptor, "enableMultiSelect", this.EnableMultiSelect, true);
			base.DescribeProperty<bool>(descriptor, "calendarEnableNavigation", this.EnableNavigation, true);
			base.DescribeProperty<bool>(descriptor, "enableNavigationAnimation", this.EnableNavigationAnimation, false);
			base.DescribeProperty<bool>(descriptor, "enableRepeatableDaysOnClient", this.EnableRepeatableDaysOnClient, true);
			base.DescribeProperty<bool>(descriptor, "_enableShadows", this.EnableShadows, true);
			base.DescribeProperty<int>(descriptor, "fastNavigationStep", this.FastNavigationStep, 3);
			base.DescribeProperty<int>(descriptor, "multiViewColumns", this.MultiViewColumns, 1);
			base.DescribeProperty<int>(descriptor, "multiViewRows", this.MultiViewRows, 1);
			base.DescribeProperty<Telerik.Web.UI.Calendar.Orientation>(descriptor, "orientation", this.Orientation, Telerik.Web.UI.Calendar.Orientation.RenderInRows);
			base.DescribeProperty<PresentationType>(descriptor, "presentationType", this.PresentationType, PresentationType.Interactive);
			base.DescribeProperty<bool>(descriptor, "showDayCellToolTips", this.ShowDayCellToolTips, true);
			base.DescribeProperty<bool>(descriptor, "showOtherMonthsDays", this.ShowOtherMonthsDays, true);
			base.DescribeProperty<int>(descriptor, "singleViewColumns", this.SingleViewColumns, 7);
			base.DescribeProperty<int>(descriptor, "singleViewRows", this.SingleViewRows, 6);
			base.DescribeProperty<string>(descriptor, "titleFormat", this.ResolvedTitleFormat(), "MMMM yyyy");
			base.DescribeProperty<bool>(descriptor, "useColumnHeadersAsSelectors", this.UseColumnHeadersAsSelectors, true);
			base.DescribeProperty<bool>(descriptor, "useRowHeadersAsSelectors", this.UseRowHeadersAsSelectors, true);
			base.DescribeProperty<bool>(descriptor, "hideNavigationControls", this.HideNavigationControls, false);
			base.DescribeClientProperties(descriptor);
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x00038DB9 File Offset: 0x00036FB9
		protected internal override void DescribeClientEvents(IScriptDescriptor descriptor)
		{
			base.DescribeClientEvents(descriptor);
		}

		// Token: 0x040003F6 RID: 1014
		internal const string RangeMaxDateID = "MaxD";

		// Token: 0x040003F7 RID: 1015
		internal const string RangeMinDateID = "MinD";

		// Token: 0x040003F8 RID: 1016
		internal const string FocusedDateID = "FocD";

		// Token: 0x040003F9 RID: 1017
		private DateTimeCollection _SelectedDates = new DateTimeCollection();

		// Token: 0x040003FA RID: 1018
		private Hashtable dayRenderChangedDays = new Hashtable();

		// Token: 0x040003FB RID: 1019
		private Hashtable viewRepeatableDays = new Hashtable();

		// Token: 0x040003FC RID: 1020
		private MonthYearFastNavigationSettings _fastNavigaionSettings;

		// Token: 0x040003FD RID: 1021
		internal CalendarDayTemplateCollection _CalendarDayTemplates;

		// Token: 0x040003FE RID: 1022
		private CalendarStrings _localization;

		// Token: 0x040003FF RID: 1023
		private ITemplate _headerTemplate;

		// Token: 0x04000400 RID: 1024
		private ITemplate _footerTemplate;

		// Token: 0x04000401 RID: 1025
		private TableItemStyle dayStyle;

		// Token: 0x04000402 RID: 1026
		private TableItemStyle weekendDayStyle;

		// Token: 0x04000403 RID: 1027
		private TableItemStyle calendarTableStyle;

		// Token: 0x04000404 RID: 1028
		private TableItemStyle otherMonthDayStyle;

		// Token: 0x04000405 RID: 1029
		private TableItemStyle outOfRangeDayStyle;

		// Token: 0x04000406 RID: 1030
		private TableItemStyle disabledDayStyle;

		// Token: 0x04000407 RID: 1031
		private TableItemStyle selectedDayStyle;

		// Token: 0x04000408 RID: 1032
		private TableItemStyle dayOverStyle;

		// Token: 0x04000409 RID: 1033
		private TableItemStyle titleStyle;

		// Token: 0x0400040A RID: 1034
		private TableItemStyle headerStyle;

		// Token: 0x0400040B RID: 1035
		private TableItemStyle fastNavigationStyle;

		// Token: 0x0400040C RID: 1036
		private TableItemStyle viewSelectorStyle;

		// Token: 0x0400040D RID: 1037
		private CalendarView _CalendarView;

		// Token: 0x0400040E RID: 1038
		private static readonly object EventDayRender = new object();

		// Token: 0x0400040F RID: 1039
		private static readonly object EventHeaderCellRender = new object();

		// Token: 0x04000410 RID: 1040
		private static readonly object EventSelectedDates = new object();

		// Token: 0x04000411 RID: 1041
		private static readonly object EventDefaultViewChanged = new object();

		// Token: 0x04000412 RID: 1042
		private static readonly object EventChildViewRender = new object();

		// Token: 0x04000413 RID: 1043
		private string _defaultViewContent = string.Empty;

		// Token: 0x0200019A RID: 410
		internal class AccessibleTable : Table
		{
			// Token: 0x06000EEA RID: 3818 RVA: 0x00038DC4 File Offset: 0x00036FC4
			protected virtual bool HasRowSections()
			{
				bool flag = false;
				foreach (object obj in this.Rows)
				{
					TableRow tableRow = (TableRow)obj;
					if (tableRow.TableSection != TableRowSection.TableBody)
					{
						flag = true;
						break;
					}
				}
				return flag;
			}

			// Token: 0x06000EEB RID: 3819 RVA: 0x00038E28 File Offset: 0x00037028
			protected override void RenderContents(HtmlTextWriter writer)
			{
				HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter());
				TableRowCollection rows = this.Rows;
				if (rows.Count > 0)
				{
					if (this.HasRowSections())
					{
						TableRowSection tableRowSection = TableRowSection.TableHeader;
						bool flag = false;
						foreach (object obj in rows)
						{
							TableRow tableRow = (TableRow)obj;
							if (tableRowSection < tableRow.TableSection || (tableRow.TableSection == TableRowSection.TableHeader && !flag))
							{
								if (flag)
								{
									if (tableRowSection != TableRowSection.TableBody)
									{
										writer.RenderEndTag();
									}
									else
									{
										htmlTextWriter.RenderEndTag();
									}
								}
								tableRowSection = tableRow.TableSection;
								flag = true;
								switch (tableRowSection)
								{
								case TableRowSection.TableHeader:
									writer.RenderBeginTag(HtmlTextWriterTag.Thead);
									break;
								case TableRowSection.TableBody:
									htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Tbody);
									break;
								case TableRowSection.TableFooter:
									writer.RenderBeginTag(HtmlTextWriterTag.Tfoot);
									break;
								}
							}
							if (tableRowSection != TableRowSection.TableBody)
							{
								tableRow.RenderControl(writer);
							}
							else
							{
								tableRow.RenderControl(htmlTextWriter);
							}
						}
						if (tableRowSection != TableRowSection.TableBody)
						{
							writer.RenderEndTag();
						}
						else
						{
							htmlTextWriter.RenderEndTag();
						}
						writer.Write(htmlTextWriter.InnerWriter.ToString());
						return;
					}
					foreach (object obj2 in rows)
					{
						TableRow tableRow2 = (TableRow)obj2;
						tableRow2.RenderControl(writer);
					}
				}
			}
		}
	}
}
