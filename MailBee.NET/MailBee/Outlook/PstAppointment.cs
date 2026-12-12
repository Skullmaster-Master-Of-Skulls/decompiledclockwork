using System;
using System.Collections;
using a.b;
using MailBee.Mime;

namespace MailBee.Outlook
{
	/// <summary>
	/// Represents an Appointment item.
	/// </summary>
	/// <remarks>Use <see cref="T:MailBee.Outlook.PstReader" /> class to parse .PST files and extract data from them.</remarks>
	// Token: 0x020005AD RID: 1453
	public class PstAppointment : PstMessage
	{
		// Token: 0x060030E2 RID: 12514 RVA: 0x000E4520 File Offset: 0x000E3520
		internal PstAppointment(by A_0)
			: base(A_0)
		{
			this.c = "X-Appointment-";
			this.b["SendAsIcal"] = A_0.ai();
			this.b["ShowAsBusy"] = A_0.y();
			this.b["Location"] = A_0.i();
			this.b["StartTime"] = A_0.c();
			this.b["EndTime"] = A_0.n();
			this.b["Duration"] = A_0.l();
			this.b["Color"] = A_0.ak();
			this.b["SubType"] = A_0.f();
			this.b["MeetingStatus"] = A_0.q();
			this.b["ResponseStatus"] = A_0.al();
			this.b["RecurrenceBase"] = A_0.r();
			this.b["RecurrenceType"] = A_0.t();
			this.b["RecurrencePattern"] = A_0.v();
			this.b["Timezone"] = A_0.m();
			this.b["AllAttendees"] = A_0.ah();
			this.b["ToAttendees"] = A_0.k();
			this.b["CCAttendees"] = A_0.af();
			this.b["OnlineMeeting"] = A_0.o();
			this.b["NetMeetingType"] = A_0.h();
			this.b["NetMeetingServer"] = A_0.an();
			this.b["NetMeetingOrganizerAlias"] = A_0.u();
			this.b["NetMeetingAutostart"] = A_0.s();
			this.b["ConferenceServerAllowExternal"] = A_0.j();
			this.b["NetMeetingDocumentPathName"] = A_0.p();
			this.b["NetShowURL"] = A_0.w();
			this.b["ConferenceServerPassword"] = A_0.am();
			this.b["AppointmentCounterProposal"] = A_0.ag();
		}

		/// <summary>
		/// Gets the PST type of this object.
		/// </summary>
		/// <value>Returns <see cref="F:MailBee.Outlook.PstItemType.Appointment" />.</value>
		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x060030E3 RID: 12515 RVA: 0x000E47E1 File Offset: 0x000E37E1
		public override PstItemType PstType
		{
			get
			{
				return base.PstType;
			}
		}

		/// <summary>
		/// Gets PST object fields collection.
		/// </summary>
		/// <remarks>
		/// <para>The below are PST fields keys for Appointment items. Each key represents a particular property of this PST item. Most values
		/// are optional so that you need to check if the particular key exists with <see cref="M:System.Collections.Hashtable.ContainsKey(System.Object)" /> method (<c>Hashtable.ContainsKey</c>).</para>
		/// <para><list type="table">
		/// <listheader><term>Name</term><term>Type</term></listheader>
		/// <item><description>SendAsIcal</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>ShowAsBusy</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>Location</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>StartTime</description><description><see cref="T:System.DateTime" /></description></item>
		/// <item><description>EndTime</description><description><see cref="T:System.DateTime" /></description></item>
		/// <item><description>Duration</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>Color</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>SubType</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>MeetingStatus</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>ResponseStatus</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>RecurrenceBase</description><description><see cref="T:System.DateTime" /></description></item>
		/// <item><description>RecurrenceType</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>RecurrencePattern</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Timezone</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>AllAttendees</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>ToAttendees</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>CCAttendees</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>OnlineMeeting</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>NetMeetingType</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>NetMeetingServer</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>NetMeetingOrganizerAlias</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>NetMeetingAutostart</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>ConferenceServerAllowExternal</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>NetMeetingDocumentPathName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>NetShowURL</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>ConferenceServerPassword</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>AppointmentCounterProposal</description><description><see cref="T:System.Boolean" /></description></item>
		/// </list></para>
		/// <para>When you get this PST object as <see cref="T:MailBee.Mime.MailMessage" /> using <see cref="M:MailBee.Outlook.PstAppointment.GetAsMailMessage" /> method,
		/// these fields will be added to the resulting message as "X-Appointment-" + PstFieldName headers. Example is "X-Appointment-StartTime".
		/// Each field value will be converted into a string.</para>
		/// </remarks>
		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x060030E4 RID: 12516 RVA: 0x000E47E9 File Offset: 0x000E37E9
		public override Hashtable PstFields
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets this PST object as <see cref="T:MailBee.Mime.MailMessage" /> object.
		/// </summary>
		/// <returns>A <see cref="T:MailBee.Mime.MailMessage" /> object with "X-Appointment" headers set.</returns>
		/// <remarks>This method is useful if you want to work with this Appointment item as a <see cref="T:MailBee.Mime.MailMessage" /> object
		/// (for instance, if you want to save it into an .EML file). This method produces an empty mail message and adds all the
		/// <see cref="P:MailBee.Outlook.PstAppointment.PstFields" /> as the message headers.</remarks>
		// Token: 0x060030E5 RID: 12517 RVA: 0x000E47F4 File Offset: 0x000E37F4
		public override MailMessage GetAsMailMessage()
		{
			MailMessage mailMessage = base.a((co)this.a, true);
			return base.a(mailMessage);
		}

		/// <summary>
		/// Gets the PST ID of this item.
		/// </summary>
		/// <value>The integer value which uniquely identifies this item in the .PST file.</value>
		/// <remarks>You can use <see cref="M:MailBee.Outlook.PstReader.GetItemByID(System.Int32)" /> method to directly access this item via ID.</remarks>
		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x060030E6 RID: 12518 RVA: 0x000E481B File Offset: 0x000E381B
		public override int PstID
		{
			get
			{
				return base.PstID;
			}
		}
	}
}
