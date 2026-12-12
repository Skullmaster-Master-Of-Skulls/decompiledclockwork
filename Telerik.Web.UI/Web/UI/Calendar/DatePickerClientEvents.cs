using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing.Design;
using System.Text.RegularExpressions;
using System.Web.UI;

namespace Telerik.Web.UI.Calendar
{
	/// <summary>
	/// Summary description for DatePickerClientEvents.
	/// See <a href="http://docs.telerik.com/devtools/aspnet-ajax/controls/datepicker/client-side-programming/events/overview.html">Client Events</a> for more information.
	/// </summary>
	// Token: 0x02000FF8 RID: 4088
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class DatePickerClientEvents : ObjectWithState
	{
		// Token: 0x06009FF3 RID: 40947 RVA: 0x0023A1BB File Offset: 0x002383BB
		internal static string ToLower(Match m)
		{
			return m.ToString().ToLower();
		}

		/// <summary>
		/// DatePickerClientEvents constructor. See <a href="http://docs.telerik.com/devtools/aspnet-ajax/controls/datepicker/client-side-programming/events/overview.html">Client Events</a> for more information.
		/// </summary>
		/// <param name="OwnerStateBag">Owner StateBag object</param>
		/// <param name="owner">Owner RadDatePicker control</param>
		// Token: 0x06009FF4 RID: 40948 RVA: 0x0023A1C8 File Offset: 0x002383C8
		public DatePickerClientEvents(StateBag OwnerStateBag, RadDatePicker owner)
			: base("dpce_", OwnerStateBag)
		{
			this.owner = owner;
		}

		// Token: 0x06009FF5 RID: 40949 RVA: 0x0023A1E0 File Offset: 0x002383E0
		internal void DescribeEvents(IScriptDescriptor descriptor)
		{
			string[] array = new string[] { "DateSelected", "PopupOpening", "PopupClosing" };
			foreach (string text in array)
			{
				string text2 = (string)DataBinder.GetPropertyValue(this, string.Format("On{0}", text));
				if (!string.IsNullOrEmpty(text2))
				{
					descriptor.AddEvent(Regex.Replace(text, "^[A-Z]", new MatchEvaluator(DatePickerClientEvents.ToLower)), text2);
				}
			}
		}

		/// <summary>
		///     Gets or sets the name of the client-side event handler that is executed whenever
		///     the selected date of the datepicker is changed.
		/// </summary>
		/// <example>
		/// 	<pre>
		/// [ASPX/ASCX]
		/// </pre>
		/// 	<pre>
		/// &lt;script type="text/javascript" &gt;<br />function DatePicker_OnDateSelected(pickerInstance, args)<br />{<br />    alert("The picker date has been changed from " + args.OldDate + " to " + args.NewDate);<br />}     <br />&lt;/script&gt;<br />&lt;radCln:RadDatePicker ID="RadDatePicker1" runat="server" &gt;<br />    &lt;ClientEvents OnDateSelected="DatePicker_OnDateSelected" /&gt;<br />&lt;/radCln:RadDatePicker&gt;   
		/// </pre>
		/// </example>
		/// <exclude />
		// Token: 0x1700328C RID: 12940
		// (get) Token: 0x06009FF6 RID: 40950 RVA: 0x0023A267 File Offset: 0x00238467
		// (set) Token: 0x06009FF7 RID: 40951 RVA: 0x0023A287 File Offset: 0x00238487
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[NotifyParentProperty(true)]
		[Description("The name of the client-side event handler that is executed whenever the selected date of the datepicker is changed.")]
		[DefaultValue("")]
		[Category("Client-side events")]
		public string OnDateSelected
		{
			get
			{
				return (base.ViewState["OnDateSelected"] as string) ?? string.Empty;
			}
			set
			{
				base.ViewState["OnDateSelected"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the client-side event handler that is executed prior to
		/// opening the calendar popup and its synchronizing with the DateInput value.
		/// </summary>
		/// <remarks>
		/// 	<para>There can be some conditions you do want not to open the calendar popup on
		///     click of the popup button. Then you should cancel the event either by <em>return
		///     false;</em> or set its argument <em>args.CancelOpen = true;</em></para>
		/// 	<pre>
		/// &lt;script type="text/javascript"&gt;<br />function Opening(sender, args)<br />{<br />    args.CancelOpen = true;<br />    //or<br />    return false;<br />}<br />&lt;/script&gt;<br />&lt;radCln:RadDatePicker ID="RadDatePicker1" runat="server"&gt;<br />    &lt;ClientEvents OnPopupOpening="Opening"/&gt;<br />&lt;/radCln:RadDatePicker&gt;
		///     </pre>
		/// 	<para>Set the <em>args.CancelSynchronize = true;</em> to override the default
		///     DatePicker behavior of synchronizing the date in the DateInput and Calendar
		///     controls. This is useful for focusing the Calendar control on a date different from
		///     the DateInput one.</para>
		/// 	<pre>
		/// &lt;script type="text/javascript"&gt;<br />function Opening(sender, args)<br />{<br />    args.CancelCalendarSynchronize = true;<br />    sender.Calendar.NavigateToDate([2006,12,19]);<br />}<br />&lt;/script&gt;<br />&lt;radCln:RadDatePicker ID="RadDatePicker1" runat="server" &gt;<br />    &lt;ClientEvents OnPopupOpening="Opening"/&gt;<br />&lt;/radCln:RadDatePicker&gt;
		/// </pre>
		/// </remarks>
		/// <example>
		/// 	<pre>
		/// [ASPX/ASCX]        
		/// </pre>
		/// 	<pre>
		/// &lt;script type="text/javascript"&gt;<br />function OnPopupOpening(datepickerInstance, args)<br />{<br />   ......<br />}<br />&lt;/script&gt;<br /><br />&lt;radcln:RadDatePicker ID="RadDatePicker1" runat="server"&gt;<br />   &lt;ClientEvents OnPopupOpening="OnPopupOpening" /&gt;<br />&lt;/radcln:RadDatePicker&gt;
		/// </pre>
		/// </example>
		// Token: 0x1700328D RID: 12941
		// (get) Token: 0x06009FF8 RID: 40952 RVA: 0x0023A29A File Offset: 0x0023849A
		// (set) Token: 0x06009FF9 RID: 40953 RVA: 0x0023A2BA File Offset: 0x002384BA
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[DefaultValue("")]
		[NotifyParentProperty(true)]
		[Category("Client-side events")]
		[Description("")]
		public string OnPopupOpening
		{
			get
			{
				return (base.ViewState["OnPopupOpening"] as string) ?? string.Empty;
			}
			set
			{
				base.ViewState["OnPopupOpening"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the client-side event handler that is executed prior to
		/// closing the calendar popup.
		/// </summary>
		/// <example>
		/// 	<pre>
		/// [ASPX/ASCX]        
		/// </pre>
		/// 	<pre>
		/// &lt;script type="text/javascript"&gt;<br />function OnPopupClosing(datepickerInstance, args)<br />{<br />   ......<br />}<br />&lt;/script&gt;<br /><br />&lt;radcln:RadDatePicker ID="RadDatePicker1" runat="server"&gt;<br />   &lt;ClientEvents OnPopupClosing="OnPopupClosing" /&gt;<br />&lt;/radcln:RadDatePicker&gt;
		/// </pre>
		/// </example>
		/// <remarks>
		/// 	<para>There can be some conditions you do want not to close the calendar popup on
		///     click over it. Then you should cancel the event either by <em>return false;</em> or
		///     set its argument <em>args.CancelClose = true;</em></para>
		/// 	<pre>
		/// &lt;script type="text/javascript"&gt;<br />function Closing(sender, args)<br />{<br />    args.CancelClose = true;<br />    //or<br />    return false;<br />}<br />&lt;/script&gt;<br />&lt;radCln:RadDatePicker ID="RadDatePicker1" runat="server"&gt;<br />    &lt;ClientEvents OnPopupClosing="Closing"/&gt;<br />&lt;/radCln:RadDatePicker&gt;   
		/// </pre>
		/// </remarks>
		// Token: 0x1700328E RID: 12942
		// (get) Token: 0x06009FFA RID: 40954 RVA: 0x0023A2CD File Offset: 0x002384CD
		// (set) Token: 0x06009FFB RID: 40955 RVA: 0x0023A2ED File Offset: 0x002384ED
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[Category("Client-side events")]
		[Description("")]
		[NotifyParentProperty(true)]
		[DefaultValue("")]
		public string OnPopupClosing
		{
			get
			{
				return (base.ViewState["OnPopupClosing"] as string) ?? string.Empty;
			}
			set
			{
				base.ViewState["OnPopupClosing"] = value;
			}
		}

		/// <summary>
		/// Owner RadDatePicker control
		/// </summary>
		// Token: 0x04002CCE RID: 11470
		[SuppressMessage("Microsoft.Design", "CA1051:DoNotDeclareVisibleInstanceFields")]
		public RadDatePicker owner;
	}
}
