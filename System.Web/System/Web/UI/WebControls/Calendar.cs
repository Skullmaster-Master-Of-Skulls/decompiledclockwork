using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Displays a single-month calendar that enables the user to select dates and move to the next or previous month.</summary>
	// Token: 0x0200038C RID: 908
	[ControlValueProperty("SelectedDate", typeof(DateTime), "1/1/0001")]
	[DataBindingHandler("System.Web.UI.Design.WebControls.CalendarDataBindingHandler, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultEvent("SelectionChanged")]
	[DefaultProperty("SelectedDate")]
	[Designer("System.Web.UI.Design.WebControls.CalendarDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SupportsEventValidation]
	public class Calendar : WebControl, IPostBackEventHandler
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.Calendar" /> class.</summary>
		// Token: 0x06002A3A RID: 10810 RVA: 0x000889F6 File Offset: 0x00086BF6
		public Calendar()
			: base(HtmlTextWriterTag.Table)
		{
		}

		/// <summary>Gets or sets a text value that is rendered as a caption for the calendar.</summary>
		/// <returns>The table caption.</returns>
		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x06002A3B RID: 10811 RVA: 0x00088A00 File Offset: 0x00086C00
		// (set) Token: 0x06002A3C RID: 10812 RVA: 0x000852C9 File Offset: 0x000834C9
		[Localizable(true)]
		[DefaultValue("")]
		[WebCategory("Accessibility")]
		[WebSysDescription("Calendar_Caption")]
		public virtual string Caption
		{
			get
			{
				string text = (string)this.ViewState["Caption"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["Caption"] = value;
			}
		}

		/// <summary>Gets or sets the alignment of the text that is rendered as a caption for the calendar.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableCaptionAlign" /> value that indicates the alignment of the caption. </returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified is not one of the <see cref="T:System.Web.UI.WebControls.TableCaptionAlign" /> values.</exception>
		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x06002A3D RID: 10813 RVA: 0x00088A30 File Offset: 0x00086C30
		// (set) Token: 0x06002A3E RID: 10814 RVA: 0x00085305 File Offset: 0x00083505
		[DefaultValue(TableCaptionAlign.NotSet)]
		[WebCategory("Accessibility")]
		[WebSysDescription("WebControl_CaptionAlign")]
		public virtual TableCaptionAlign CaptionAlign
		{
			get
			{
				object obj = this.ViewState["CaptionAlign"];
				if (obj == null)
				{
					return TableCaptionAlign.NotSet;
				}
				return (TableCaptionAlign)obj;
			}
			set
			{
				if (value < TableCaptionAlign.NotSet || value > TableCaptionAlign.Right)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["CaptionAlign"] = value;
			}
		}

		/// <summary>Gets or sets the amount of space between the contents of a cell and the cell's border.</summary>
		/// <returns>The amount of space (in pixels) between the contents of a cell and the cell's border. The default value is <see langword="2" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified cell padding is less than -1. </exception>
		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x06002A3F RID: 10815 RVA: 0x00088A5C File Offset: 0x00086C5C
		// (set) Token: 0x06002A40 RID: 10816 RVA: 0x00088A85 File Offset: 0x00086C85
		[WebCategory("Layout")]
		[DefaultValue(2)]
		[WebSysDescription("Calendar_CellPadding")]
		public int CellPadding
		{
			get
			{
				object obj = this.ViewState["CellPadding"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 2;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["CellPadding"] = value;
			}
		}

		/// <summary>Gets or sets the amount of space between cells.</summary>
		/// <returns>The amount of space (in pixels) between cells. The default value is <see langword="0" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified cell spacing is less than -1. </exception>
		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x06002A41 RID: 10817 RVA: 0x00088AAC File Offset: 0x00086CAC
		// (set) Token: 0x06002A42 RID: 10818 RVA: 0x00088AD5 File Offset: 0x00086CD5
		[WebCategory("Layout")]
		[DefaultValue(0)]
		[WebSysDescription("Calendar_CellSpacing")]
		public int CellSpacing
		{
			get
			{
				object obj = this.ViewState["CellSpacing"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 0;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["CellSpacing"] = value;
			}
		}

		/// <summary>Gets the style properties for the section that displays the day of the week.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that contains the style properties for the section that displays the day of the week. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" />.</returns>
		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x06002A43 RID: 10819 RVA: 0x00088AFC File Offset: 0x00086CFC
		[WebCategory("Styles")]
		[WebSysDescription("Calendar_DayHeaderStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle DayHeaderStyle
		{
			get
			{
				if (this.dayHeaderStyle == null)
				{
					this.dayHeaderStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.dayHeaderStyle).TrackViewState();
					}
				}
				return this.dayHeaderStyle;
			}
		}

		/// <summary>Gets or sets the name format for days of the week.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.DayNameFormat" /> values. The default value is <see langword="Short" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified day name format is not one of the <see cref="T:System.Web.UI.WebControls.DayNameFormat" /> values. </exception>
		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x06002A44 RID: 10820 RVA: 0x00088B2C File Offset: 0x00086D2C
		// (set) Token: 0x06002A45 RID: 10821 RVA: 0x00088B55 File Offset: 0x00086D55
		[WebCategory("Appearance")]
		[DefaultValue(DayNameFormat.Short)]
		[WebSysDescription("Calendar_DayNameFormat")]
		public DayNameFormat DayNameFormat
		{
			get
			{
				object obj = this.ViewState["DayNameFormat"];
				if (obj != null)
				{
					return (DayNameFormat)obj;
				}
				return DayNameFormat.Short;
			}
			set
			{
				if (value < DayNameFormat.Full || value > DayNameFormat.Shortest)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["DayNameFormat"] = value;
			}
		}

		/// <summary>Gets the style properties for the days in the displayed month.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that contains the style properties for the days in the displayed month. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" />.</returns>
		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x06002A46 RID: 10822 RVA: 0x00088B80 File Offset: 0x00086D80
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[WebSysDescription("Calendar_DayStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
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

		/// <summary>Gets or sets the day of the week to display in the first day column of the <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.FirstDayOfWeek" /> values. The default is <see langword="Default" />, which indicates that the day specified in the system setting is used.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The date specified is not one of the <see cref="T:System.Web.UI.WebControls.FirstDayOfWeek" /> values. </exception>
		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x06002A47 RID: 10823 RVA: 0x00088BB0 File Offset: 0x00086DB0
		// (set) Token: 0x06002A48 RID: 10824 RVA: 0x00088BD9 File Offset: 0x00086DD9
		[WebCategory("Appearance")]
		[DefaultValue(FirstDayOfWeek.Default)]
		[WebSysDescription("Calendar_FirstDayOfWeek")]
		public FirstDayOfWeek FirstDayOfWeek
		{
			get
			{
				object obj = this.ViewState["FirstDayOfWeek"];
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
				this.ViewState["FirstDayOfWeek"] = value;
			}
		}

		/// <summary>Gets or sets the text displayed for the next month navigation control.</summary>
		/// <returns>The caption text for the next month navigation control. The default value is <see langword="&quot;&amp;gt;&quot;" />, which is rendered as the greater than sign (&gt;).</returns>
		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x06002A49 RID: 10825 RVA: 0x00088C04 File Offset: 0x00086E04
		// (set) Token: 0x06002A4A RID: 10826 RVA: 0x00088C31 File Offset: 0x00086E31
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("&gt;")]
		[WebSysDescription("Calendar_NextMonthText")]
		public string NextMonthText
		{
			get
			{
				object obj = this.ViewState["NextMonthText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "&gt;";
			}
			set
			{
				this.ViewState["NextMonthText"] = value;
			}
		}

		/// <summary>Gets or sets the format of the next and previous month navigation elements in the title section of the <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.NextPrevFormat" /> values. The default value is <see langword="CustomText" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified format is not one of the <see cref="T:System.Web.UI.WebControls.NextPrevFormat" /> values. </exception>
		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x06002A4B RID: 10827 RVA: 0x00088C44 File Offset: 0x00086E44
		// (set) Token: 0x06002A4C RID: 10828 RVA: 0x00088C6D File Offset: 0x00086E6D
		[WebCategory("Appearance")]
		[DefaultValue(NextPrevFormat.CustomText)]
		[WebSysDescription("Calendar_NextPrevFormat")]
		public NextPrevFormat NextPrevFormat
		{
			get
			{
				object obj = this.ViewState["NextPrevFormat"];
				if (obj != null)
				{
					return (NextPrevFormat)obj;
				}
				return NextPrevFormat.CustomText;
			}
			set
			{
				if (value < NextPrevFormat.CustomText || value > NextPrevFormat.FullMonth)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["NextPrevFormat"] = value;
			}
		}

		/// <summary>Gets the style properties for the next and previous month navigation elements.</summary>
		/// <returns>The style properties for the next and previous month navigation elements. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" />.</returns>
		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x06002A4D RID: 10829 RVA: 0x00088C98 File Offset: 0x00086E98
		[WebCategory("Styles")]
		[WebSysDescription("Calendar_NextPrevStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle NextPrevStyle
		{
			get
			{
				if (this.nextPrevStyle == null)
				{
					this.nextPrevStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.nextPrevStyle).TrackViewState();
					}
				}
				return this.nextPrevStyle;
			}
		}

		/// <summary>Gets the style properties for the days on the <see cref="T:System.Web.UI.WebControls.Calendar" /> control that are not in the displayed month.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that contains the style properties for the days on the <see cref="T:System.Web.UI.WebControls.Calendar" /> control that are not in the displayed month. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" />.</returns>
		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x06002A4E RID: 10830 RVA: 0x00088CC6 File Offset: 0x00086EC6
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[WebSysDescription("Calendar_OtherMonthDayStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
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

		/// <summary>Gets or sets the text displayed for the previous month navigation control.</summary>
		/// <returns>The caption text for the previous month navigation control. The default value is <see langword="&quot;&amp;lt;&quot;" />, which is rendered as the less than sign (&lt;).</returns>
		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x06002A4F RID: 10831 RVA: 0x00088CF4 File Offset: 0x00086EF4
		// (set) Token: 0x06002A50 RID: 10832 RVA: 0x00088D21 File Offset: 0x00086F21
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("&lt;")]
		[WebSysDescription("Calendar_PrevMonthText")]
		public string PrevMonthText
		{
			get
			{
				object obj = this.ViewState["PrevMonthText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "&lt;";
			}
			set
			{
				this.ViewState["PrevMonthText"] = value;
			}
		}

		/// <summary>Gets a value that indicates whether the control should set the <see langword="disabled" /> attribute of the rendered HTML element to "disabled" when the control's <see cref="P:System.Web.UI.WebControls.WebControl.IsEnabled" /> property is <see langword="false" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="P:System.Web.UI.Control.RenderingCompatibility" /> property indicates an ASP.NET version lower than 4.0; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x06002A51 RID: 10833 RVA: 0x00085070 File Offset: 0x00083270
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		/// <summary>Gets or sets the selected date.</summary>
		/// <returns>A <see cref="T:System.DateTime" /> that represents the selected date. The default value is <see cref="F:System.DateTime.MinValue" />.</returns>
		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x06002A52 RID: 10834 RVA: 0x00088D34 File Offset: 0x00086F34
		// (set) Token: 0x06002A53 RID: 10835 RVA: 0x00088D55 File Offset: 0x00086F55
		[Bindable(true, BindingDirection.TwoWay)]
		[DefaultValue(typeof(DateTime), "1/1/0001")]
		[WebSysDescription("Calendar_SelectedDate")]
		public DateTime SelectedDate
		{
			get
			{
				if (this.SelectedDates.Count == 0)
				{
					return DateTime.MinValue;
				}
				return this.SelectedDates[0];
			}
			set
			{
				if (value == DateTime.MinValue)
				{
					this.SelectedDates.Clear();
					return;
				}
				this.SelectedDates.SelectRange(value, value);
			}
		}

		/// <summary>Gets a collection of <see cref="T:System.DateTime" /> objects that represent the selected dates on the <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.SelectedDatesCollection" /> that contains a collection of <see cref="T:System.DateTime" /> objects representing the selected dates on the <see cref="T:System.Web.UI.WebControls.Calendar" />. The default value is an empty <see cref="T:System.Web.UI.WebControls.SelectedDatesCollection" />.</returns>
		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x06002A54 RID: 10836 RVA: 0x00088D7D File Offset: 0x00086F7D
		[Browsable(false)]
		[WebSysDescription("Calendar_SelectedDates")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public SelectedDatesCollection SelectedDates
		{
			get
			{
				if (this.selectedDates == null)
				{
					if (this.dateList == null)
					{
						this.dateList = new ArrayList();
					}
					this.selectedDates = new SelectedDatesCollection(this.dateList);
				}
				return this.selectedDates;
			}
		}

		/// <summary>Gets the style properties for the selected dates.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that contains the style properties for the selected dates. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" />.</returns>
		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x06002A55 RID: 10837 RVA: 0x00088DB1 File Offset: 0x00086FB1
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[WebSysDescription("Calendar_SelectedDayStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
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

		/// <summary>Gets or sets the date selection mode on the <see cref="T:System.Web.UI.WebControls.Calendar" /> control that specifies whether the user can select a single day, a week, or an entire month.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.CalendarSelectionMode" /> values. The default value is <see langword="Day" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified selection mode is not one of the <see cref="T:System.Web.UI.WebControls.CalendarSelectionMode" /> values. </exception>
		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x06002A56 RID: 10838 RVA: 0x00088DE0 File Offset: 0x00086FE0
		// (set) Token: 0x06002A57 RID: 10839 RVA: 0x00088E09 File Offset: 0x00087009
		[WebCategory("Behavior")]
		[DefaultValue(CalendarSelectionMode.Day)]
		[WebSysDescription("Calendar_SelectionMode")]
		public CalendarSelectionMode SelectionMode
		{
			get
			{
				object obj = this.ViewState["SelectionMode"];
				if (obj != null)
				{
					return (CalendarSelectionMode)obj;
				}
				return CalendarSelectionMode.Day;
			}
			set
			{
				if (value < CalendarSelectionMode.None || value > CalendarSelectionMode.DayWeekMonth)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["SelectionMode"] = value;
			}
		}

		/// <summary>Gets or sets the text displayed for the month selection element in the selector column.</summary>
		/// <returns>The text displayed for the month selection element in the selector column. The default value is <see langword="&quot;&amp;gt;&amp;gt;&quot;" />, which is rendered as two greater than signs (&gt;&gt;).</returns>
		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x06002A58 RID: 10840 RVA: 0x00088E34 File Offset: 0x00087034
		// (set) Token: 0x06002A59 RID: 10841 RVA: 0x00088E61 File Offset: 0x00087061
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("&gt;&gt;")]
		[WebSysDescription("Calendar_SelectMonthText")]
		public string SelectMonthText
		{
			get
			{
				object obj = this.ViewState["SelectMonthText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "&gt;&gt;";
			}
			set
			{
				this.ViewState["SelectMonthText"] = value;
			}
		}

		/// <summary>Gets the style properties for the week and month selector column.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that contains the style properties for the week and month selector column. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" />.</returns>
		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x06002A5A RID: 10842 RVA: 0x00088E74 File Offset: 0x00087074
		[WebCategory("Styles")]
		[WebSysDescription("Calendar_SelectorStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle SelectorStyle
		{
			get
			{
				if (this.selectorStyle == null)
				{
					this.selectorStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.selectorStyle).TrackViewState();
					}
				}
				return this.selectorStyle;
			}
		}

		/// <summary>Gets or sets the text displayed for the week selection element in the selector column.</summary>
		/// <returns>The text displayed for the week selection element in the selector column. The default value is <see langword="&quot;&amp;gt;&quot;" />, which is rendered as a greater than sign (&gt;).</returns>
		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x06002A5B RID: 10843 RVA: 0x00088EA4 File Offset: 0x000870A4
		// (set) Token: 0x06002A5C RID: 10844 RVA: 0x00088ED1 File Offset: 0x000870D1
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("&gt;")]
		[WebSysDescription("Calendar_SelectWeekText")]
		public string SelectWeekText
		{
			get
			{
				object obj = this.ViewState["SelectWeekText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "&gt;";
			}
			set
			{
				this.ViewState["SelectWeekText"] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the heading for the days of the week is displayed.</summary>
		/// <returns>
		///     <see langword="true" /> if the heading for the days of the week is displayed; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x06002A5D RID: 10845 RVA: 0x00088EE4 File Offset: 0x000870E4
		// (set) Token: 0x06002A5E RID: 10846 RVA: 0x00088F0D File Offset: 0x0008710D
		[WebCategory("Appearance")]
		[DefaultValue(true)]
		[WebSysDescription("Calendar_ShowDayHeader")]
		public bool ShowDayHeader
		{
			get
			{
				object obj = this.ViewState["ShowDayHeader"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["ShowDayHeader"] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the days on the <see cref="T:System.Web.UI.WebControls.Calendar" /> control are separated with gridlines.</summary>
		/// <returns>
		///     <see langword="true" /> if the days on the <see cref="T:System.Web.UI.WebControls.Calendar" /> control are separated with gridlines; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x06002A5F RID: 10847 RVA: 0x00088F28 File Offset: 0x00087128
		// (set) Token: 0x06002A60 RID: 10848 RVA: 0x00088F51 File Offset: 0x00087151
		[WebCategory("Appearance")]
		[DefaultValue(false)]
		[WebSysDescription("Calendar_ShowGridLines")]
		public bool ShowGridLines
		{
			get
			{
				object obj = this.ViewState["ShowGridLines"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["ShowGridLines"] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.UI.WebControls.Calendar" /> control displays the next and previous month navigation elements in the title section.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.Calendar" /> displays the next and previous month navigation elements in the title section; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x06002A61 RID: 10849 RVA: 0x00088F6C File Offset: 0x0008716C
		// (set) Token: 0x06002A62 RID: 10850 RVA: 0x00088F95 File Offset: 0x00087195
		[WebCategory("Appearance")]
		[DefaultValue(true)]
		[WebSysDescription("Calendar_ShowNextPrevMonth")]
		public bool ShowNextPrevMonth
		{
			get
			{
				object obj = this.ViewState["ShowNextPrevMonth"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["ShowNextPrevMonth"] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the title section is displayed.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.Calendar" /> displays the title section; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x06002A63 RID: 10851 RVA: 0x00088FB0 File Offset: 0x000871B0
		// (set) Token: 0x06002A64 RID: 10852 RVA: 0x00088FD9 File Offset: 0x000871D9
		[WebCategory("Appearance")]
		[DefaultValue(true)]
		[WebSysDescription("Calendar_ShowTitle")]
		public bool ShowTitle
		{
			get
			{
				object obj = this.ViewState["ShowTitle"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["ShowTitle"] = value;
			}
		}

		/// <summary>Gets or sets the format for the title section.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.TitleFormat" /> values. The default value is <see langword="MonthYear" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified title format is not one of the <see cref="T:System.Web.UI.WebControls.TitleFormat" /> values. </exception>
		// Token: 0x17000BD9 RID: 3033
		// (get) Token: 0x06002A65 RID: 10853 RVA: 0x00088FF4 File Offset: 0x000871F4
		// (set) Token: 0x06002A66 RID: 10854 RVA: 0x0008901D File Offset: 0x0008721D
		[WebCategory("Appearance")]
		[DefaultValue(TitleFormat.MonthYear)]
		[WebSysDescription("Calendar_TitleFormat")]
		public TitleFormat TitleFormat
		{
			get
			{
				object obj = this.ViewState["TitleFormat"];
				if (obj != null)
				{
					return (TitleFormat)obj;
				}
				return TitleFormat.MonthYear;
			}
			set
			{
				if (value < TitleFormat.Month || value > TitleFormat.MonthYear)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["TitleFormat"] = value;
			}
		}

		/// <summary>Gets the style properties of the title heading for the <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that contains the style properties of the title heading for the <see cref="T:System.Web.UI.WebControls.Calendar" />. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" />.</returns>
		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x06002A67 RID: 10855 RVA: 0x00089048 File Offset: 0x00087248
		[WebCategory("Styles")]
		[WebSysDescription("Calendar_TitleStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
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

		/// <summary>Gets the style properties for today's date on the <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that contains the style properties for today's date on the <see cref="T:System.Web.UI.WebControls.Calendar" /> control. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" />.</returns>
		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x06002A68 RID: 10856 RVA: 0x00089076 File Offset: 0x00087276
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[WebSysDescription("Calendar_TodayDayStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle TodayDayStyle
		{
			get
			{
				if (this.todayDayStyle == null)
				{
					this.todayDayStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.todayDayStyle).TrackViewState();
					}
				}
				return this.todayDayStyle;
			}
		}

		/// <summary>Gets or sets the value for today's date.</summary>
		/// <returns>A <see cref="T:System.DateTime" /> that contains the value that the <see cref="T:System.Web.UI.WebControls.Calendar" /> considers to be today's date. If this property is not explicitly set, this date will be the date on the server.</returns>
		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x06002A69 RID: 10857 RVA: 0x000890A4 File Offset: 0x000872A4
		// (set) Token: 0x06002A6A RID: 10858 RVA: 0x000890D1 File Offset: 0x000872D1
		[Browsable(false)]
		[WebSysDescription("Calendar_TodaysDate")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public DateTime TodaysDate
		{
			get
			{
				object obj = this.ViewState["TodaysDate"];
				if (obj != null)
				{
					return (DateTime)obj;
				}
				return DateTime.Today;
			}
			set
			{
				this.ViewState["TodaysDate"] = value.Date;
			}
		}

		/// <summary>Gets or sets a value that indicates whether to render the table header <see langword="&lt;th&gt;" /> HTML element for the day headers instead of the table data <see langword="&lt;td&gt;" /> HTML element.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see langword="&lt;th&gt;" /> element is used for day header cells; <see langword="false" /> if the <see langword="&lt;td&gt;" /> element is used for day headers.</returns>
		// Token: 0x17000BDD RID: 3037
		// (get) Token: 0x06002A6B RID: 10859 RVA: 0x000890F0 File Offset: 0x000872F0
		// (set) Token: 0x06002A6C RID: 10860 RVA: 0x000855F1 File Offset: 0x000837F1
		[DefaultValue(true)]
		[WebCategory("Accessibility")]
		[WebSysDescription("Table_UseAccessibleHeader")]
		public virtual bool UseAccessibleHeader
		{
			get
			{
				object obj = this.ViewState["UseAccessibleHeader"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["UseAccessibleHeader"] = value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.DateTime" /> value that specifies the month to display on the <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
		/// <returns>A <see cref="T:System.DateTime" /> that specifies the month to display on the <see cref="T:System.Web.UI.WebControls.Calendar" />. The default value is <see cref="F:System.DateTime.MinValue" />, which displays the month that contains the date specified by <see cref="P:System.Web.UI.WebControls.Calendar.TodaysDate" />.</returns>
		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x06002A6D RID: 10861 RVA: 0x0008911C File Offset: 0x0008731C
		// (set) Token: 0x06002A6E RID: 10862 RVA: 0x00089149 File Offset: 0x00087349
		[Bindable(true)]
		[DefaultValue(typeof(DateTime), "1/1/0001")]
		[WebSysDescription("Calendar_VisibleDate")]
		public DateTime VisibleDate
		{
			get
			{
				object obj = this.ViewState["VisibleDate"];
				if (obj != null)
				{
					return (DateTime)obj;
				}
				return DateTime.MinValue;
			}
			set
			{
				this.ViewState["VisibleDate"] = value.Date;
			}
		}

		/// <summary>Gets the style properties for the weekend dates on the <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that contains the style properties for the weekend dates on the <see cref="T:System.Web.UI.WebControls.Calendar" />. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" />.</returns>
		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x06002A6F RID: 10863 RVA: 0x00089167 File Offset: 0x00087367
		[WebCategory("Styles")]
		[WebSysDescription("Calendar_WeekendDayStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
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

		/// <summary>Occurs when each day is created in the control hierarchy for the <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
		// Token: 0x14000050 RID: 80
		// (add) Token: 0x06002A70 RID: 10864 RVA: 0x00089195 File Offset: 0x00087395
		// (remove) Token: 0x06002A71 RID: 10865 RVA: 0x000891A8 File Offset: 0x000873A8
		[WebCategory("Action")]
		[WebSysDescription("Calendar_OnDayRender")]
		public event DayRenderEventHandler DayRender
		{
			add
			{
				base.Events.AddHandler(Calendar.EventDayRender, value);
			}
			remove
			{
				base.Events.RemoveHandler(Calendar.EventDayRender, value);
			}
		}

		/// <summary>Occurs when the user selects a day, a week, or an entire month by clicking the date selector controls.</summary>
		// Token: 0x14000051 RID: 81
		// (add) Token: 0x06002A72 RID: 10866 RVA: 0x000891BB File Offset: 0x000873BB
		// (remove) Token: 0x06002A73 RID: 10867 RVA: 0x000891CE File Offset: 0x000873CE
		[WebCategory("Action")]
		[WebSysDescription("Calendar_OnSelectionChanged")]
		public event EventHandler SelectionChanged
		{
			add
			{
				base.Events.AddHandler(Calendar.EventSelectionChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Calendar.EventSelectionChanged, value);
			}
		}

		/// <summary>Occurs when the user clicks the next or previous month navigation controls on the title heading.</summary>
		// Token: 0x14000052 RID: 82
		// (add) Token: 0x06002A74 RID: 10868 RVA: 0x000891E1 File Offset: 0x000873E1
		// (remove) Token: 0x06002A75 RID: 10869 RVA: 0x000891F4 File Offset: 0x000873F4
		[WebCategory("Action")]
		[WebSysDescription("Calendar_OnVisibleMonthChanged")]
		public event MonthChangedEventHandler VisibleMonthChanged
		{
			add
			{
				base.Events.AddHandler(Calendar.EventVisibleMonthChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(Calendar.EventVisibleMonthChanged, value);
			}
		}

		// Token: 0x06002A76 RID: 10870 RVA: 0x00089208 File Offset: 0x00087408
		private void ApplyTitleStyle(TableCell titleCell, Table titleTable, TableItemStyle titleStyle)
		{
			if (titleStyle.BackColor != Color.Empty)
			{
				titleCell.BackColor = titleStyle.BackColor;
			}
			if (titleStyle.BorderColor != Color.Empty)
			{
				titleCell.BorderColor = titleStyle.BorderColor;
			}
			if (titleStyle.BorderWidth != Unit.Empty)
			{
				titleCell.BorderWidth = titleStyle.BorderWidth;
			}
			if (titleStyle.BorderStyle != BorderStyle.NotSet)
			{
				titleCell.BorderStyle = titleStyle.BorderStyle;
			}
			if (titleStyle.Height != Unit.Empty)
			{
				titleCell.Height = titleStyle.Height;
			}
			if (titleStyle.VerticalAlign != VerticalAlign.NotSet)
			{
				titleCell.VerticalAlign = titleStyle.VerticalAlign;
			}
			if (titleStyle.CssClass.Length > 0)
			{
				titleTable.CssClass = titleStyle.CssClass;
			}
			else if (this.CssClass.Length > 0)
			{
				titleTable.CssClass = this.CssClass;
			}
			if (titleStyle.ForeColor != Color.Empty)
			{
				titleTable.ForeColor = titleStyle.ForeColor;
			}
			else if (this.ForeColor != Color.Empty)
			{
				titleTable.ForeColor = this.ForeColor;
			}
			titleTable.Font.CopyFrom(titleStyle.Font);
			titleTable.Font.MergeWith(this.Font);
		}

		/// <summary>Creates a collection to store child controls.</summary>
		/// <returns>Always returns an <see langword="InternalControlCollection" /> object.</returns>
		// Token: 0x06002A77 RID: 10871 RVA: 0x0008934B File Offset: 0x0008754B
		protected override ControlCollection CreateControlCollection()
		{
			return new InternalControlCollection(this);
		}

		// Token: 0x06002A78 RID: 10872 RVA: 0x00089354 File Offset: 0x00087554
		private DateTime EffectiveVisibleDate()
		{
			DateTime dateTime = this.VisibleDate;
			if (dateTime.Equals(DateTime.MinValue))
			{
				dateTime = this.TodaysDate;
			}
			if (this.IsMinSupportedYearMonth(dateTime))
			{
				return this.minSupportedDate;
			}
			return this.threadCalendar.AddDays(dateTime, -(this.threadCalendar.GetDayOfMonth(dateTime) - 1));
		}

		// Token: 0x06002A79 RID: 10873 RVA: 0x000893A8 File Offset: 0x000875A8
		private DateTime FirstCalendarDay(DateTime visibleDate)
		{
			if (this.IsMinSupportedYearMonth(visibleDate))
			{
				return visibleDate;
			}
			int num = this.threadCalendar.GetDayOfWeek(visibleDate) - (DayOfWeek)this.NumericFirstDayOfWeek();
			if (num <= 0)
			{
				num += 7;
			}
			return this.threadCalendar.AddDays(visibleDate, -num);
		}

		// Token: 0x06002A7A RID: 10874 RVA: 0x000893EC File Offset: 0x000875EC
		private string GetCalendarButtonText(string eventArgument, string buttonText, string title, bool showLink, Color foreColor)
		{
			if (showLink)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<a href=\"");
				stringBuilder.Append(this.Page.ClientScript.GetPostBackClientHyperlink(this, eventArgument, true));
				stringBuilder.Append("\" style=\"color:");
				stringBuilder.Append(foreColor.IsEmpty ? this.defaultButtonColorText : ColorTranslator.ToHtml(foreColor));
				if (!string.IsNullOrEmpty(title))
				{
					stringBuilder.Append("\" title=\"");
					stringBuilder.Append(title);
				}
				stringBuilder.Append("\">");
				stringBuilder.Append(buttonText);
				stringBuilder.Append("</a>");
				return stringBuilder.ToString();
			}
			return buttonText;
		}

		// Token: 0x06002A7B RID: 10875 RVA: 0x0008949C File Offset: 0x0008769C
		private int GetDefinedStyleMask()
		{
			int num = 8;
			if (this.dayStyle != null && !this.dayStyle.IsEmpty)
			{
				num |= 16;
			}
			if (this.todayDayStyle != null && !this.todayDayStyle.IsEmpty)
			{
				num |= 4;
			}
			if (this.otherMonthDayStyle != null && !this.otherMonthDayStyle.IsEmpty)
			{
				num |= 2;
			}
			if (this.weekendDayStyle != null && !this.weekendDayStyle.IsEmpty)
			{
				num |= 1;
			}
			return num;
		}

		// Token: 0x06002A7C RID: 10876 RVA: 0x00089511 File Offset: 0x00087711
		private string GetMonthName(int m, bool bFull)
		{
			if (bFull)
			{
				return DateTimeFormatInfo.CurrentInfo.GetMonthName(m);
			}
			return DateTimeFormatInfo.CurrentInfo.GetAbbreviatedMonthName(m);
		}

		/// <summary>Determines whether a <see cref="T:System.Web.UI.WebControls.CalendarSelectionMode" /> object contains week selectors.</summary>
		/// <param name="selectionMode">One of the <see cref="T:System.Web.UI.WebControls.CalendarSelectionMode" /> values. </param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.CalendarSelectionMode" /> contains week selectors; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002A7D RID: 10877 RVA: 0x0008952D File Offset: 0x0008772D
		protected bool HasWeekSelectors(CalendarSelectionMode selectionMode)
		{
			return selectionMode == CalendarSelectionMode.DayWeek || selectionMode == CalendarSelectionMode.DayWeekMonth;
		}

		// Token: 0x06002A7E RID: 10878 RVA: 0x0008953C File Offset: 0x0008773C
		private bool IsTheSameYearMonth(DateTime date1, DateTime date2)
		{
			return this.threadCalendar.GetEra(date1) == this.threadCalendar.GetEra(date2) && this.threadCalendar.GetYear(date1) == this.threadCalendar.GetYear(date2) && this.threadCalendar.GetMonth(date1) == this.threadCalendar.GetMonth(date2);
		}

		// Token: 0x06002A7F RID: 10879 RVA: 0x00089599 File Offset: 0x00087799
		private bool IsMinSupportedYearMonth(DateTime date)
		{
			return this.IsTheSameYearMonth(this.minSupportedDate, date);
		}

		// Token: 0x06002A80 RID: 10880 RVA: 0x000895A8 File Offset: 0x000877A8
		private bool IsMaxSupportedYearMonth(DateTime date)
		{
			return this.IsTheSameYearMonth(this.maxSupportedDate, date);
		}

		/// <summary>Loads a saved state of the <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
		/// <param name="savedState">A <see cref="T:System.Object" /> that contains the saved condition of the <see cref="T:System.Web.UI.WebControls.Calendar" />. </param>
		// Token: 0x06002A81 RID: 10881 RVA: 0x000895B8 File Offset: 0x000877B8
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				object[] array = (object[])savedState;
				if (array[0] != null)
				{
					base.LoadViewState(array[0]);
				}
				if (array[1] != null)
				{
					((IStateManager)this.TitleStyle).LoadViewState(array[1]);
				}
				if (array[2] != null)
				{
					((IStateManager)this.NextPrevStyle).LoadViewState(array[2]);
				}
				if (array[3] != null)
				{
					((IStateManager)this.DayStyle).LoadViewState(array[3]);
				}
				if (array[4] != null)
				{
					((IStateManager)this.DayHeaderStyle).LoadViewState(array[4]);
				}
				if (array[5] != null)
				{
					((IStateManager)this.TodayDayStyle).LoadViewState(array[5]);
				}
				if (array[6] != null)
				{
					((IStateManager)this.WeekendDayStyle).LoadViewState(array[6]);
				}
				if (array[7] != null)
				{
					((IStateManager)this.OtherMonthDayStyle).LoadViewState(array[7]);
				}
				if (array[8] != null)
				{
					((IStateManager)this.SelectedDayStyle).LoadViewState(array[8]);
				}
				if (array[9] != null)
				{
					((IStateManager)this.SelectorStyle).LoadViewState(array[9]);
				}
				ArrayList arrayList = (ArrayList)this.ViewState["SD"];
				if (arrayList != null)
				{
					this.dateList = arrayList;
					this.selectedDates = null;
				}
			}
		}

		/// <summary>Marks the starting point to begin tracking and saving changes to the control as part of the control view state.</summary>
		// Token: 0x06002A82 RID: 10882 RVA: 0x000896B4 File Offset: 0x000878B4
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this.titleStyle != null)
			{
				((IStateManager)this.titleStyle).TrackViewState();
			}
			if (this.nextPrevStyle != null)
			{
				((IStateManager)this.nextPrevStyle).TrackViewState();
			}
			if (this.dayStyle != null)
			{
				((IStateManager)this.dayStyle).TrackViewState();
			}
			if (this.dayHeaderStyle != null)
			{
				((IStateManager)this.dayHeaderStyle).TrackViewState();
			}
			if (this.todayDayStyle != null)
			{
				((IStateManager)this.todayDayStyle).TrackViewState();
			}
			if (this.weekendDayStyle != null)
			{
				((IStateManager)this.weekendDayStyle).TrackViewState();
			}
			if (this.otherMonthDayStyle != null)
			{
				((IStateManager)this.otherMonthDayStyle).TrackViewState();
			}
			if (this.selectedDayStyle != null)
			{
				((IStateManager)this.selectedDayStyle).TrackViewState();
			}
			if (this.selectorStyle != null)
			{
				((IStateManager)this.selectorStyle).TrackViewState();
			}
		}

		// Token: 0x06002A83 RID: 10883 RVA: 0x00089772 File Offset: 0x00087972
		private int NumericFirstDayOfWeek()
		{
			if (this.FirstDayOfWeek != FirstDayOfWeek.Default)
			{
				return (int)this.FirstDayOfWeek;
			}
			return (int)DateTimeFormatInfo.CurrentInfo.FirstDayOfWeek;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.Calendar.DayRender" /> event of the <see cref="T:System.Web.UI.WebControls.Calendar" /> control and allows you to provide a custom handler for the <see cref="E:System.Web.UI.WebControls.Calendar.DayRender" /> event.</summary>
		/// <param name="cell">A <see cref="T:System.Web.UI.WebControls.TableCell" /> that contains information about the cell to render. </param>
		/// <param name="day">A <see cref="T:System.Web.UI.WebControls.CalendarDay" /> that contains information about the day to render. </param>
		// Token: 0x06002A84 RID: 10884 RVA: 0x00089790 File Offset: 0x00087990
		protected virtual void OnDayRender(TableCell cell, CalendarDay day)
		{
			DayRenderEventHandler dayRenderEventHandler = (DayRenderEventHandler)base.Events[Calendar.EventDayRender];
			if (dayRenderEventHandler != null)
			{
				int days = day.Date.Subtract(Calendar.baseDate).Days;
				string text = null;
				Page page = this.Page;
				if (page != null)
				{
					string text2 = days.ToString(CultureInfo.InvariantCulture);
					text = this.Page.ClientScript.GetPostBackClientHyperlink(this, text2, true);
				}
				dayRenderEventHandler(this, new DayRenderEventArgs(cell, day, text));
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.Calendar.SelectionChanged" /> event of the <see cref="T:System.Web.UI.WebControls.Calendar" /> control and allows you to provide a custom handler for the <see cref="E:System.Web.UI.WebControls.Calendar.SelectionChanged" /> event.</summary>
		// Token: 0x06002A85 RID: 10885 RVA: 0x00089814 File Offset: 0x00087A14
		protected virtual void OnSelectionChanged()
		{
			EventHandler eventHandler = (EventHandler)base.Events[Calendar.EventSelectionChanged];
			if (eventHandler != null)
			{
				eventHandler(this, EventArgs.Empty);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.Calendar.VisibleMonthChanged" /> event of the <see cref="T:System.Web.UI.WebControls.Calendar" /> control and allows you to provide a custom handler for the <see cref="E:System.Web.UI.WebControls.Calendar.VisibleMonthChanged" /> event.</summary>
		/// <param name="newDate">A <see cref="T:System.DateTime" /> that represents the month currently displayed in the <see cref="T:System.Web.UI.WebControls.Calendar" />. </param>
		/// <param name="previousDate">A <see cref="T:System.DateTime" /> that represents the previous month displayed by the <see cref="T:System.Web.UI.WebControls.Calendar" />. </param>
		// Token: 0x06002A86 RID: 10886 RVA: 0x00089848 File Offset: 0x00087A48
		protected virtual void OnVisibleMonthChanged(DateTime newDate, DateTime previousDate)
		{
			MonthChangedEventHandler monthChangedEventHandler = (MonthChangedEventHandler)base.Events[Calendar.EventVisibleMonthChanged];
			if (monthChangedEventHandler != null)
			{
				monthChangedEventHandler(this, new MonthChangedEventArgs(newDate, previousDate));
			}
		}

		/// <summary>Raises an event for the <see cref="T:System.Web.UI.WebControls.Calendar" /> control when it posts back to the server.</summary>
		/// <param name="eventArgument">A <see cref="T:System.String" /> that represents the event argument passed to the event handler. </param>
		// Token: 0x06002A87 RID: 10887 RVA: 0x0008987C File Offset: 0x00087A7C
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			base.ValidateEvent(this.UniqueID, eventArgument);
			if (base.AdapterInternal != null)
			{
				IPostBackEventHandler postBackEventHandler = base.AdapterInternal as IPostBackEventHandler;
				if (postBackEventHandler != null)
				{
					postBackEventHandler.RaisePostBackEvent(eventArgument);
					return;
				}
			}
			else
			{
				if (string.Compare(eventArgument, 0, "V", 0, "V".Length, StringComparison.Ordinal) == 0)
				{
					DateTime dateTime = this.VisibleDate;
					if (dateTime.Equals(DateTime.MinValue))
					{
						dateTime = this.TodaysDate;
					}
					int num = int.Parse(eventArgument.Substring("V".Length), CultureInfo.InvariantCulture);
					this.VisibleDate = Calendar.baseDate.AddDays((double)num);
					if (this.VisibleDate == DateTime.MinValue)
					{
						this.VisibleDate = DateTimeFormatInfo.CurrentInfo.Calendar.AddDays(this.VisibleDate, 1);
					}
					this.OnVisibleMonthChanged(this.VisibleDate, dateTime);
					return;
				}
				if (string.Compare(eventArgument, 0, "R", 0, "R".Length, StringComparison.Ordinal) == 0)
				{
					int num2 = int.Parse(eventArgument.Substring("R".Length), CultureInfo.InvariantCulture);
					int num3 = num2 / 100;
					int num4 = num2 % 100;
					if (num4 < 1)
					{
						num4 = 100 + num4;
						num3--;
					}
					DateTime dateTime2 = Calendar.baseDate.AddDays((double)num3);
					this.SelectRange(dateTime2, dateTime2.AddDays((double)(num4 - 1)));
					return;
				}
				int num5 = int.Parse(eventArgument, CultureInfo.InvariantCulture);
				DateTime dateTime3 = Calendar.baseDate.AddDays((double)num5);
				this.SelectRange(dateTime3, dateTime3);
			}
		}

		/// <summary>Raises events on postback for the <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
		/// <param name="eventArgument">The argument for the event. </param>
		// Token: 0x06002A88 RID: 10888 RVA: 0x000899F7 File Offset: 0x00087BF7
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains event data.</param>
		// Token: 0x06002A89 RID: 10889 RVA: 0x00089A00 File Offset: 0x00087C00
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null)
			{
				this.Page.RegisterPostBackScript();
			}
		}

		/// <summary>Displays the <see cref="T:System.Web.UI.WebControls.Calendar" /> control on the client.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that contains the output stream for rendering on the client. </param>
		// Token: 0x06002A8A RID: 10890 RVA: 0x00089A1C File Offset: 0x00087C1C
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.threadCalendar = DateTimeFormatInfo.CurrentInfo.Calendar;
			this.minSupportedDate = this.threadCalendar.MinSupportedDateTime;
			this.maxSupportedDate = this.threadCalendar.MaxSupportedDateTime;
			DateTime dateTime = this.EffectiveVisibleDate();
			DateTime dateTime2 = this.FirstCalendarDay(dateTime);
			CalendarSelectionMode selectionMode = this.SelectionMode;
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			Page page = this.Page;
			bool flag = page != null && !base.DesignMode && base.IsEnabled;
			this.defaultForeColor = this.ForeColor;
			if (this.defaultForeColor == Color.Empty)
			{
				this.defaultForeColor = Calendar.DefaultForeColor;
			}
			this.defaultButtonColorText = ColorTranslator.ToHtml(this.defaultForeColor);
			Table table = new Table();
			if (this.ID != null)
			{
				table.ID = this.ClientID;
			}
			table.CopyBaseAttributes(this);
			if (base.ControlStyleCreated)
			{
				table.ApplyStyle(base.ControlStyle);
			}
			table.Width = this.Width;
			table.Height = this.Height;
			table.CellPadding = this.CellPadding;
			table.CellSpacing = this.CellSpacing;
			if (!base.ControlStyleCreated || !base.ControlStyle.IsSet(32) || this.BorderWidth.Equals(Unit.Empty))
			{
				table.BorderWidth = Unit.Pixel(1);
			}
			if (this.ShowGridLines)
			{
				table.GridLines = GridLines.Both;
			}
			else
			{
				table.GridLines = GridLines.None;
			}
			bool useAccessibleHeader = this.UseAccessibleHeader;
			if (useAccessibleHeader && table.Attributes["title"] == null)
			{
				table.Attributes["title"] = SR.GetString("Calendar_TitleText");
			}
			string caption = this.Caption;
			if (caption.Length > 0)
			{
				table.Caption = caption;
				table.CaptionAlign = this.CaptionAlign;
			}
			table.RenderBeginTag(writer);
			if (this.ShowTitle)
			{
				this.RenderTitle(writer, dateTime, selectionMode, flag, useAccessibleHeader);
			}
			if (this.ShowDayHeader)
			{
				this.RenderDayHeader(writer, dateTime, selectionMode, flag, useAccessibleHeader);
			}
			this.RenderDays(writer, dateTime2, dateTime, selectionMode, flag, useAccessibleHeader);
			table.RenderEndTag(writer);
		}

		// Token: 0x06002A8B RID: 10891 RVA: 0x00089C54 File Offset: 0x00087E54
		private void RenderCalendarCell(HtmlTextWriter writer, TableItemStyle style, string text, string title, bool hasButton, string eventArgument)
		{
			style.AddAttributesToRender(writer, this);
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			if (hasButton)
			{
				Color foreColor = style.ForeColor;
				writer.Write("<a href=\"");
				writer.Write(this.Page.ClientScript.GetPostBackClientHyperlink(this, eventArgument, true));
				writer.Write("\" style=\"color:");
				writer.Write(foreColor.IsEmpty ? this.defaultButtonColorText : ColorTranslator.ToHtml(foreColor));
				if (!string.IsNullOrEmpty(title))
				{
					writer.Write("\" title=\"");
					writer.Write(title);
				}
				writer.Write("\">");
				writer.Write(text);
				writer.Write("</a>");
			}
			else
			{
				writer.Write(text);
			}
			writer.RenderEndTag();
		}

		// Token: 0x06002A8C RID: 10892 RVA: 0x00089D14 File Offset: 0x00087F14
		private void RenderCalendarHeaderCell(HtmlTextWriter writer, TableItemStyle style, string text, string abbrText)
		{
			style.AddAttributesToRender(writer, this);
			writer.AddAttribute("abbr", abbrText);
			writer.AddAttribute("scope", "col");
			writer.RenderBeginTag(HtmlTextWriterTag.Th);
			writer.Write(text);
			writer.RenderEndTag();
		}

		// Token: 0x06002A8D RID: 10893 RVA: 0x00089D50 File Offset: 0x00087F50
		private void RenderDayHeader(HtmlTextWriter writer, DateTime visibleDate, CalendarSelectionMode selectionMode, bool buttonsActive, bool useAccessibleHeader)
		{
			writer.Write("<tr>");
			DateTimeFormatInfo currentInfo = DateTimeFormatInfo.CurrentInfo;
			if (this.HasWeekSelectors(selectionMode))
			{
				TableItemStyle tableItemStyle = new TableItemStyle();
				tableItemStyle.HorizontalAlign = HorizontalAlign.Center;
				if (selectionMode == CalendarSelectionMode.DayWeekMonth)
				{
					int days = visibleDate.Subtract(Calendar.baseDate).Days;
					int num = this.threadCalendar.GetDaysInMonth(this.threadCalendar.GetYear(visibleDate), this.threadCalendar.GetMonth(visibleDate), this.threadCalendar.GetEra(visibleDate));
					if (this.IsMinSupportedYearMonth(visibleDate))
					{
						num = num - this.threadCalendar.GetDayOfMonth(visibleDate) + 1;
					}
					else if (this.IsMaxSupportedYearMonth(visibleDate))
					{
						num = this.threadCalendar.GetDayOfMonth(this.maxSupportedDate);
					}
					string text = "R" + (days * 100 + num).ToString(CultureInfo.InvariantCulture);
					tableItemStyle.CopyFrom(this.SelectorStyle);
					string text2 = null;
					if (useAccessibleHeader)
					{
						text2 = SR.GetString("Calendar_SelectMonthTitle");
					}
					this.RenderCalendarCell(writer, tableItemStyle, this.SelectMonthText, text2, buttonsActive, text);
				}
				else
				{
					tableItemStyle.CopyFrom(this.DayHeaderStyle);
					this.RenderCalendarCell(writer, tableItemStyle, string.Empty, null, false, null);
				}
			}
			TableItemStyle tableItemStyle2 = new TableItemStyle();
			tableItemStyle2.HorizontalAlign = HorizontalAlign.Center;
			tableItemStyle2.CopyFrom(this.DayHeaderStyle);
			DayNameFormat dayNameFormat = this.DayNameFormat;
			int num2 = this.NumericFirstDayOfWeek();
			int i = num2;
			while (i < num2 + 7)
			{
				int num3 = i % 7;
				string text3;
				switch (dayNameFormat)
				{
				case DayNameFormat.Full:
					text3 = currentInfo.GetDayName((DayOfWeek)num3);
					break;
				case DayNameFormat.Short:
					goto IL_01AF;
				case DayNameFormat.FirstLetter:
					text3 = currentInfo.GetDayName((DayOfWeek)num3).Substring(0, 1);
					break;
				case DayNameFormat.FirstTwoLetters:
					text3 = currentInfo.GetDayName((DayOfWeek)num3).Substring(0, 2);
					break;
				case DayNameFormat.Shortest:
					text3 = currentInfo.GetShortestDayName((DayOfWeek)num3);
					break;
				default:
					goto IL_01AF;
				}
				IL_01C5:
				if (useAccessibleHeader)
				{
					string dayName = currentInfo.GetDayName((DayOfWeek)num3);
					this.RenderCalendarHeaderCell(writer, tableItemStyle2, text3, dayName);
				}
				else
				{
					this.RenderCalendarCell(writer, tableItemStyle2, text3, null, false, null);
				}
				i++;
				continue;
				IL_01AF:
				text3 = currentInfo.GetAbbreviatedDayName((DayOfWeek)num3);
				goto IL_01C5;
			}
			writer.Write("</tr>");
		}

		// Token: 0x06002A8E RID: 10894 RVA: 0x00089F68 File Offset: 0x00088168
		private void RenderDays(HtmlTextWriter writer, DateTime firstDay, DateTime visibleDate, CalendarSelectionMode selectionMode, bool buttonsActive, bool useAccessibleHeader)
		{
			DateTime dateTime = firstDay;
			TableItemStyle tableItemStyle = null;
			bool flag = this.HasWeekSelectors(selectionMode);
			Unit unit;
			if (flag)
			{
				tableItemStyle = new TableItemStyle();
				tableItemStyle.Width = Unit.Percentage(12.0);
				tableItemStyle.HorizontalAlign = HorizontalAlign.Center;
				tableItemStyle.CopyFrom(this.SelectorStyle);
				unit = Unit.Percentage(12.0);
			}
			else
			{
				unit = Unit.Percentage(14.0);
			}
			bool flag2 = !(this.threadCalendar is HebrewCalendar);
			bool flag3 = base.GetType() != typeof(Calendar) || base.Events[Calendar.EventDayRender] != null;
			TableItemStyle[] array = new TableItemStyle[16];
			int definedStyleMask = this.GetDefinedStyleMask();
			DateTime todaysDate = this.TodaysDate;
			string selectWeekText = this.SelectWeekText;
			bool flag4 = buttonsActive && selectionMode > CalendarSelectionMode.None;
			int month = this.threadCalendar.GetMonth(visibleDate);
			int num = firstDay.Subtract(Calendar.baseDate).Days;
			bool flag5 = base.DesignMode && this.SelectionMode > CalendarSelectionMode.None;
			int i = 0;
			if (this.IsMinSupportedYearMonth(visibleDate))
			{
				i = this.threadCalendar.GetDayOfWeek(firstDay) - (DayOfWeek)this.NumericFirstDayOfWeek();
				if (i < 0)
				{
					i += 7;
				}
			}
			bool flag6 = false;
			DateTime dateTime2 = this.threadCalendar.AddMonths(this.maxSupportedDate, -1);
			bool flag7 = this.IsMaxSupportedYearMonth(visibleDate) || this.IsTheSameYearMonth(dateTime2, visibleDate);
			int num2 = 0;
			while (num2 < 6 && !flag6)
			{
				writer.Write("<tr>");
				if (flag)
				{
					int num3 = num * 100 + 7;
					if (i > 0)
					{
						num3 -= i;
					}
					else if (flag7)
					{
						int days = this.maxSupportedDate.Subtract(dateTime).Days;
						if (days < 6)
						{
							num3 -= 6 - days;
						}
					}
					string text = "R" + num3.ToString(CultureInfo.InvariantCulture);
					string text2 = null;
					if (useAccessibleHeader)
					{
						text2 = SR.GetString("Calendar_SelectWeekTitle", new object[] { (num2 + 1).ToString(CultureInfo.InvariantCulture) });
					}
					this.RenderCalendarCell(writer, tableItemStyle, selectWeekText, text2, buttonsActive, text);
				}
				for (int j = 0; j < 7; j++)
				{
					if (i > 0)
					{
						j += i;
						while (i > 0)
						{
							writer.RenderBeginTag(HtmlTextWriterTag.Td);
							writer.RenderEndTag();
							i--;
						}
					}
					else if (flag6)
					{
						while (j < 7)
						{
							writer.RenderBeginTag(HtmlTextWriterTag.Td);
							writer.RenderEndTag();
							j++;
						}
						break;
					}
					int dayOfWeek = (int)this.threadCalendar.GetDayOfWeek(dateTime);
					int dayOfMonth = this.threadCalendar.GetDayOfMonth(dateTime);
					string text3;
					if (dayOfMonth <= 31 && flag2)
					{
						text3 = Calendar.cachedNumbers[dayOfMonth];
					}
					else
					{
						text3 = dateTime.ToString("dd", CultureInfo.CurrentCulture);
					}
					CalendarDay calendarDay = new CalendarDay(dateTime, dayOfWeek == 0 || dayOfWeek == 6, dateTime.Equals(todaysDate), this.selectedDates != null && this.selectedDates.Contains(dateTime), this.threadCalendar.GetMonth(dateTime) != month, text3);
					int num4 = 16;
					if (calendarDay.IsSelected)
					{
						num4 |= 8;
					}
					if (calendarDay.IsOtherMonth)
					{
						num4 |= 2;
					}
					if (calendarDay.IsToday)
					{
						num4 |= 4;
					}
					if (calendarDay.IsWeekend)
					{
						num4 |= 1;
					}
					int num5 = definedStyleMask & num4;
					int num6 = num5 & 15;
					TableItemStyle tableItemStyle2 = array[num6];
					if (tableItemStyle2 == null)
					{
						tableItemStyle2 = new TableItemStyle();
						this.SetDayStyles(tableItemStyle2, num5, unit);
						array[num6] = tableItemStyle2;
					}
					string text4 = null;
					if (useAccessibleHeader)
					{
						text4 = dateTime.ToString("m", CultureInfo.CurrentCulture);
					}
					if (flag3)
					{
						TableCell tableCell = new TableCell();
						tableCell.ApplyStyle(tableItemStyle2);
						LiteralControl literalControl = new LiteralControl(text3);
						tableCell.Controls.Add(literalControl);
						calendarDay.IsSelectable = flag4;
						this.OnDayRender(tableCell, calendarDay);
						literalControl.Text = this.GetCalendarButtonText(num.ToString(CultureInfo.InvariantCulture), text3, text4, buttonsActive && calendarDay.IsSelectable, tableCell.ForeColor);
						tableCell.RenderControl(writer);
					}
					else
					{
						if (flag5 && tableItemStyle2.ForeColor.IsEmpty)
						{
							tableItemStyle2.ForeColor = this.defaultForeColor;
						}
						this.RenderCalendarCell(writer, tableItemStyle2, text3, text4, flag4, num.ToString(CultureInfo.InvariantCulture));
					}
					if (flag7 && dateTime.Month == this.maxSupportedDate.Month && dateTime.Day == this.maxSupportedDate.Day)
					{
						flag6 = true;
					}
					else
					{
						dateTime = this.threadCalendar.AddDays(dateTime, 1);
						num++;
					}
				}
				writer.Write("</tr>");
				num2++;
			}
		}

		// Token: 0x06002A8F RID: 10895 RVA: 0x0008A428 File Offset: 0x00088628
		private void RenderTitle(HtmlTextWriter writer, DateTime visibleDate, CalendarSelectionMode selectionMode, bool buttonsActive, bool useAccessibleHeader)
		{
			writer.Write("<tr>");
			TableCell tableCell = new TableCell();
			Table table = new Table();
			tableCell.ColumnSpan = (this.HasWeekSelectors(selectionMode) ? 8 : 7);
			tableCell.BackColor = Color.Silver;
			table.GridLines = GridLines.None;
			table.Width = Unit.Percentage(100.0);
			table.CellSpacing = 0;
			TableItemStyle tableItemStyle = this.TitleStyle;
			this.ApplyTitleStyle(tableCell, table, tableItemStyle);
			tableCell.RenderBeginTag(writer);
			table.RenderBeginTag(writer);
			writer.Write("<tr>");
			NextPrevFormat nextPrevFormat = this.NextPrevFormat;
			TableItemStyle tableItemStyle2 = new TableItemStyle();
			tableItemStyle2.Width = Unit.Percentage(15.0);
			tableItemStyle2.CopyFrom(this.NextPrevStyle);
			if (this.ShowNextPrevMonth)
			{
				if (this.IsMinSupportedYearMonth(visibleDate))
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					writer.RenderEndTag();
				}
				else
				{
					string text;
					if (nextPrevFormat == NextPrevFormat.ShortMonth || nextPrevFormat == NextPrevFormat.FullMonth)
					{
						int month = this.threadCalendar.GetMonth(this.threadCalendar.AddMonths(visibleDate, -1));
						text = this.GetMonthName(month, nextPrevFormat == NextPrevFormat.FullMonth);
					}
					else
					{
						text = this.PrevMonthText;
					}
					DateTime dateTime = this.threadCalendar.AddMonths(this.minSupportedDate, 1);
					DateTime dateTime2;
					if (this.IsTheSameYearMonth(dateTime, visibleDate))
					{
						dateTime2 = this.minSupportedDate;
					}
					else
					{
						dateTime2 = this.threadCalendar.AddMonths(visibleDate, -1);
					}
					string text2 = "V" + dateTime2.Subtract(Calendar.baseDate).Days.ToString(CultureInfo.InvariantCulture);
					string text3 = null;
					if (useAccessibleHeader)
					{
						text3 = SR.GetString("Calendar_PreviousMonthTitle");
					}
					this.RenderCalendarCell(writer, tableItemStyle2, text, text3, buttonsActive, text2);
				}
			}
			TableItemStyle tableItemStyle3 = new TableItemStyle();
			if (tableItemStyle.HorizontalAlign != HorizontalAlign.NotSet)
			{
				tableItemStyle3.HorizontalAlign = tableItemStyle.HorizontalAlign;
			}
			else
			{
				tableItemStyle3.HorizontalAlign = HorizontalAlign.Center;
			}
			tableItemStyle3.Wrap = tableItemStyle.Wrap;
			tableItemStyle3.Width = Unit.Percentage(70.0);
			TitleFormat titleFormat = this.TitleFormat;
			string text5;
			if (titleFormat != TitleFormat.Month)
			{
				if (titleFormat != TitleFormat.MonthYear)
				{
				}
				string text4 = DateTimeFormatInfo.CurrentInfo.YearMonthPattern;
				if (text4.IndexOf(',') >= 0)
				{
					text4 = "MMMM yyyy";
				}
				text5 = visibleDate.ToString(text4, CultureInfo.CurrentCulture);
			}
			else
			{
				text5 = visibleDate.ToString("MMMM", CultureInfo.CurrentCulture);
			}
			this.RenderCalendarCell(writer, tableItemStyle3, text5, null, false, null);
			if (this.ShowNextPrevMonth)
			{
				if (this.IsMaxSupportedYearMonth(visibleDate))
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					writer.RenderEndTag();
				}
				else
				{
					tableItemStyle2.HorizontalAlign = HorizontalAlign.Right;
					string text6;
					if (nextPrevFormat == NextPrevFormat.ShortMonth || nextPrevFormat == NextPrevFormat.FullMonth)
					{
						int month2 = this.threadCalendar.GetMonth(this.threadCalendar.AddMonths(visibleDate, 1));
						text6 = this.GetMonthName(month2, nextPrevFormat == NextPrevFormat.FullMonth);
					}
					else
					{
						text6 = this.NextMonthText;
					}
					string text7 = "V" + this.threadCalendar.AddMonths(visibleDate, 1).Subtract(Calendar.baseDate).Days.ToString(CultureInfo.InvariantCulture);
					string text8 = null;
					if (useAccessibleHeader)
					{
						text8 = SR.GetString("Calendar_NextMonthTitle");
					}
					this.RenderCalendarCell(writer, tableItemStyle2, text6, text8, buttonsActive, text7);
				}
			}
			writer.Write("</tr>");
			table.RenderEndTag(writer);
			tableCell.RenderEndTag(writer);
			writer.Write("</tr>");
		}

		/// <summary>Stores the state of the <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
		/// <returns>An object that contains the saved state of the <see cref="T:System.Web.UI.WebControls.Calendar" />.</returns>
		// Token: 0x06002A90 RID: 10896 RVA: 0x0008A770 File Offset: 0x00088970
		protected override object SaveViewState()
		{
			if (this.SelectedDates.Count > 0)
			{
				this.ViewState["SD"] = this.dateList;
			}
			object[] array = new object[]
			{
				base.SaveViewState(),
				(this.titleStyle != null) ? ((IStateManager)this.titleStyle).SaveViewState() : null,
				(this.nextPrevStyle != null) ? ((IStateManager)this.nextPrevStyle).SaveViewState() : null,
				(this.dayStyle != null) ? ((IStateManager)this.dayStyle).SaveViewState() : null,
				(this.dayHeaderStyle != null) ? ((IStateManager)this.dayHeaderStyle).SaveViewState() : null,
				(this.todayDayStyle != null) ? ((IStateManager)this.todayDayStyle).SaveViewState() : null,
				(this.weekendDayStyle != null) ? ((IStateManager)this.weekendDayStyle).SaveViewState() : null,
				(this.otherMonthDayStyle != null) ? ((IStateManager)this.otherMonthDayStyle).SaveViewState() : null,
				(this.selectedDayStyle != null) ? ((IStateManager)this.selectedDayStyle).SaveViewState() : null,
				(this.selectorStyle != null) ? ((IStateManager)this.selectorStyle).SaveViewState() : null
			};
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != null)
				{
					return array;
				}
			}
			return null;
		}

		// Token: 0x06002A91 RID: 10897 RVA: 0x0008A8AC File Offset: 0x00088AAC
		private void SelectRange(DateTime dateFrom, DateTime dateTo)
		{
			TimeSpan timeSpan = dateTo - dateFrom;
			if (this.SelectedDates.Count != timeSpan.Days + 1 || this.SelectedDates[0] != dateFrom || this.SelectedDates[this.SelectedDates.Count - 1] != dateTo)
			{
				this.SelectedDates.SelectRange(dateFrom, dateTo);
				this.OnSelectionChanged();
			}
		}

		// Token: 0x06002A92 RID: 10898 RVA: 0x0008A920 File Offset: 0x00088B20
		private void SetDayStyles(TableItemStyle style, int styleMask, Unit defaultWidth)
		{
			style.Width = defaultWidth;
			style.HorizontalAlign = HorizontalAlign.Center;
			if ((styleMask & 16) != 0)
			{
				style.CopyFrom(this.DayStyle);
			}
			if ((styleMask & 1) != 0)
			{
				style.CopyFrom(this.WeekendDayStyle);
			}
			if ((styleMask & 2) != 0)
			{
				style.CopyFrom(this.OtherMonthDayStyle);
			}
			if ((styleMask & 4) != 0)
			{
				style.CopyFrom(this.TodayDayStyle);
			}
			if ((styleMask & 8) != 0)
			{
				style.ForeColor = Color.White;
				style.BackColor = Color.Silver;
				style.CopyFrom(this.SelectedDayStyle);
			}
		}

		// Token: 0x04001E9A RID: 7834
		private static readonly object EventDayRender = new object();

		// Token: 0x04001E9B RID: 7835
		private static readonly object EventSelectionChanged = new object();

		// Token: 0x04001E9C RID: 7836
		private static readonly object EventVisibleMonthChanged = new object();

		// Token: 0x04001E9D RID: 7837
		private TableItemStyle titleStyle;

		// Token: 0x04001E9E RID: 7838
		private TableItemStyle nextPrevStyle;

		// Token: 0x04001E9F RID: 7839
		private TableItemStyle dayHeaderStyle;

		// Token: 0x04001EA0 RID: 7840
		private TableItemStyle selectorStyle;

		// Token: 0x04001EA1 RID: 7841
		private TableItemStyle dayStyle;

		// Token: 0x04001EA2 RID: 7842
		private TableItemStyle otherMonthDayStyle;

		// Token: 0x04001EA3 RID: 7843
		private TableItemStyle todayDayStyle;

		// Token: 0x04001EA4 RID: 7844
		private TableItemStyle selectedDayStyle;

		// Token: 0x04001EA5 RID: 7845
		private TableItemStyle weekendDayStyle;

		// Token: 0x04001EA6 RID: 7846
		private string defaultButtonColorText;

		// Token: 0x04001EA7 RID: 7847
		private static readonly Color DefaultForeColor = Color.Black;

		// Token: 0x04001EA8 RID: 7848
		private Color defaultForeColor;

		// Token: 0x04001EA9 RID: 7849
		private ArrayList dateList;

		// Token: 0x04001EAA RID: 7850
		private SelectedDatesCollection selectedDates;

		// Token: 0x04001EAB RID: 7851
		private Calendar threadCalendar;

		// Token: 0x04001EAC RID: 7852
		private DateTime minSupportedDate;

		// Token: 0x04001EAD RID: 7853
		private DateTime maxSupportedDate;

		// Token: 0x04001EAE RID: 7854
		private const string SELECT_RANGE_COMMAND = "R";

		// Token: 0x04001EAF RID: 7855
		private const string NAVIGATE_MONTH_COMMAND = "V";

		// Token: 0x04001EB0 RID: 7856
		private static DateTime baseDate = new DateTime(2000, 1, 1);

		// Token: 0x04001EB1 RID: 7857
		private const int STYLEMASK_DAY = 16;

		// Token: 0x04001EB2 RID: 7858
		private const int STYLEMASK_UNIQUE = 15;

		// Token: 0x04001EB3 RID: 7859
		private const int STYLEMASK_SELECTED = 8;

		// Token: 0x04001EB4 RID: 7860
		private const int STYLEMASK_TODAY = 4;

		// Token: 0x04001EB5 RID: 7861
		private const int STYLEMASK_OTHERMONTH = 2;

		// Token: 0x04001EB6 RID: 7862
		private const int STYLEMASK_WEEKEND = 1;

		// Token: 0x04001EB7 RID: 7863
		private const string ROWBEGINTAG = "<tr>";

		// Token: 0x04001EB8 RID: 7864
		private const string ROWENDTAG = "</tr>";

		// Token: 0x04001EB9 RID: 7865
		private const int cachedNumberMax = 31;

		// Token: 0x04001EBA RID: 7866
		private static readonly string[] cachedNumbers = new string[]
		{
			"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
			"20", "21", "22", "23", "24", "25", "26", "27", "28", "29",
			"30", "31"
		};
	}
}
