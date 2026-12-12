using System;
using System.Collections;
using a.b;
using MailBee.Mime;

namespace MailBee.Outlook
{
	/// <summary>
	/// Represents a Task item.
	/// </summary>
	/// <remarks>Use <see cref="T:MailBee.Outlook.PstReader" /> class to parse .PST files and extract data from them.</remarks>
	// Token: 0x020005BA RID: 1466
	public class PstTask : PstItem
	{
		// Token: 0x0600312F RID: 12591 RVA: 0x000E6B54 File Offset: 0x000E5B54
		internal PstTask(cv A_0)
			: base(A_0)
		{
			this.c = "X-Task-";
			this.b["MessageDeliveryTime"] = A_0.c6();
			this.b["ClientSubmitTime"] = A_0.eu();
			this.b["TaskStatus"] = A_0.d();
			this.b["PercentComplete"] = A_0.n();
			this.b["Importance"] = A_0.e4();
			this.b["TeamTask"] = A_0.g();
			this.b["TaskDateCompleted"] = A_0.c();
			this.b["TaskActualEffort"] = A_0.b();
			this.b["TaskEstimatedEffort"] = A_0.f();
			this.b["TaskVersion"] = A_0.a();
			this.b["TaskComplete"] = A_0.e();
			this.b["TaskOwner"] = A_0.k();
			this.b["TaskAssigner"] = A_0.m();
			this.b["TaskLastUser"] = A_0.h();
			this.b["TaskOrdinal"] = A_0.l();
			this.b["TaskFRecurring"] = A_0.i();
			this.b["TaskRole"] = A_0.p();
			this.b["TaskOwnership"] = A_0.j();
			this.b["AcceptanceState"] = A_0.o();
			this.b["TaskSubject"] = A_0.dz();
			this.b["TaskBody"] = A_0.d6();
			this.b["TaskStartDate"] = A_0.co();
			this.b["TaskDueDate"] = A_0.da();
			string[] array = A_0.g9();
			if (array.Length != 0)
			{
				string text = string.Empty;
				foreach (string text2 in array)
				{
					text += ((text != string.Empty) ? (";" + text2) : text2);
				}
				this.b["Categories"] = text;
			}
		}

		/// <summary>
		/// Gets the PST type of this object.
		/// </summary>
		/// <value>Returns <see cref="F:MailBee.Outlook.PstItemType.Task" />.</value>
		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06003130 RID: 12592 RVA: 0x000E6E1D File Offset: 0x000E5E1D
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
		/// <para>The below are PST fields keys for Task items. Each key represents a particular property of this PST item. Most values
		/// are optional so that you need to check if the particular key exists with <see cref="M:System.Collections.Hashtable.ContainsKey(System.Object)" /> method (<c>Hashtable.ContainsKey</c>).</para>
		/// <para><list type="table">
		/// <listheader><term>Name</term><term>Type</term></listheader>
		/// <item><description>TaskStatus</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>PercentComplete</description><description><see cref="T:System.Double" /></description></item>
		/// <item><description>TeamTask</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>TaskDateCompleted</description><description><see cref="T:System.DateTime" /></description></item>
		/// <item><description>TaskActualEffort</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>TaskEstimatedEffort</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>TaskVersion</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>TaskComplete</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>TaskOwner</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>TaskAssigner</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>TaskLastUser</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>TaskOrdinal</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>TaskFRecurring</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>TaskRole</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>TaskOwnership</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>AcceptanceState</description><description><see cref="T:System.Int32" /></description></item>
		/// </list></para>
		/// <para>When you get this PST object as <see cref="T:MailBee.Mime.MailMessage" /> using <see cref="M:MailBee.Outlook.PstTask.GetAsMailMessage" /> method,
		/// these fields will be added to the resulting message as "X-Task-" + PstFieldName headers. Example is "X-Task-TaskStatus".
		/// Each field value will be converted into a string.</para>
		/// </remarks>
		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06003131 RID: 12593 RVA: 0x000E6E25 File Offset: 0x000E5E25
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
		/// <returns>A <see cref="T:MailBee.Mime.MailMessage" /> object with "X-Task" headers set.</returns>
		/// <remarks>This method is useful if you want to work with this Task item as a <see cref="T:MailBee.Mime.MailMessage" /> object
		/// (for instance, if you want to save it into an .EML file). This method produces an empty mail message and adds all the
		/// <see cref="P:MailBee.Outlook.PstTask.PstFields" /> as the message headers.</remarks>
		// Token: 0x06003132 RID: 12594 RVA: 0x000E6E30 File Offset: 0x000E5E30
		public override MailMessage GetAsMailMessage()
		{
			MailMessage mailMessage = new MailMessage();
			return base.a(mailMessage);
		}

		/// <summary>
		/// Gets the PST ID of this item.
		/// </summary>
		/// <value>The integer value which uniquely identifies this item in the .PST file.</value>
		/// <remarks>You can use <see cref="M:MailBee.Outlook.PstReader.GetItemByID(System.Int32)" /> method to directly access this item via ID.</remarks>
		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06003133 RID: 12595 RVA: 0x000E6E4A File Offset: 0x000E5E4A
		public override int PstID
		{
			get
			{
				return base.PstID;
			}
		}
	}
}
