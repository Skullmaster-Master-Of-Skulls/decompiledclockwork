using System;
using System.Text;
using a;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Provides properties and methods which control how and when ESMTP
	/// Delivery Status Notifications (DSN) are sent.
	/// </summary>
	/// <remarks>
	/// <para>To access <see cref="T:MailBee.SmtpMail.DeliveryNotificationOptions" /> object,
	/// use <see cref="P:MailBee.SmtpMail.Smtp.DeliveryNotification">Smtp.DeliveryNotification</see> property.</para>
	/// <note>If the SMTP server does not support DSN, the values of all the properties
	/// of this class are ignored.</note>
	/// </remarks>
	/// <example>This sample checks whether the server supports DSN's, submits a message
	/// to the server, and tells the server to send DSN on any outcome (sent successfully,
	/// failed, or delayed). The DSN message will include the header of the original message.
	/// <code lang="C#">
	/// // To use the code below, import these namespaces at the top of your code
	/// using System;
	/// using MailBee;
	/// using MailBee.SmtpMail;
	///
	/// // The actual code (put it into a method of your class)
	///
	/// Smtp mailer = new Smtp();
	///
	/// // Set Delivery Status Notification settings:
	///
	/// // Notify always.
	/// mailer.DeliveryNotification.NotifyCondition = DsnNotifyCondition.Always;
	///
	/// // Notification message will include the message header of the original messsage.
	/// mailer.DeliveryNotification.ReturnPortion = DsnReturnPortion.Header;
	///
	/// // Specify some unique string which will be added to notification messages.
	/// // It can then be used to match notification message with the original message.
	/// mailer.DeliveryNotification.TrackingID = "UNQIUE_STRING_q8sdf74d";
	///
	/// // Set the message fields.
	/// mailer.From.AsString = "John Doe &lt;jdoe@domain1.com&gt;";
	/// mailer.To.AsString = "Bill Smith &lt;b.smith@domain2.com&gt;";
	/// mailer.Subject = "Test message";
	///
	/// // Specify SMTP server to use. If your server does not require authentication,
	/// // just remove last 2 parameters.
	/// mailer.SmtpServers.Add("smtp.domain1.com", "jdoe", "secret");
	///
	/// // Connect to the server and say hello. We need this in order to learn the server
	/// // capabilities (such as DSN support).
	/// // Alternatively, we could not call Hello() and move DSN status check after Send(),
	/// // since Send() method would automatically call Hello() if needed.
	/// mailer.Connect();
	/// mailer.Hello();
	///
	/// // Learn if delivery status notifications are supported by the server.
	/// if (mailer.GetExtension("DSN") != null)
	/// {
	/// 	Console.WriteLine("The message will be submitted with DSN support");
	/// }
	/// else
	/// {
	/// 	Console.WriteLine("The message will be submitted without DSN support");
	/// }
	///
	/// // Send the message.
	/// mailer.Send();
	///
	/// Console.WriteLine("The message was successfully submitted to the server.");
	///
	/// // Close the connection.
	/// mailer.Disconnect();
	/// </code>
	/// <code lang="VB">
	/// ' To use the code below, import MailBee namespaces at the top of your code
	/// Imports MailBee
	/// Imports MailBee.SmtpMail
	///
	/// ' The actual code (put it into a method of your class)
	///
	/// Dim mailer As New Smtp
	///
	/// ' Set Delivery Status Notification settings:
	///
	/// ' Notify always.
	/// mailer.DeliveryNotification.NotifyCondition = DsnNotifyCondition.Always
	///
	/// ' Notification message will include the message header of the original messsage.
	/// mailer.DeliveryNotification.ReturnPortion = DsnReturnPortion.Header
	///
	/// ' Specify some unique string which will be added to notification messages.
	/// ' It can then be used to match notification message with the original message.
	/// mailer.DeliveryNotification.TrackingID = "UNQIUE_STRING_q8sdf74d"
	///
	/// ' Set the message fields.
	/// mailer.From.AsString = "John Doe &lt;jdoe@domain1.com&gt;;"
	/// mailer.To.AsString = "Bill Smith &lt;b.smith@domain2.com&gt;"
	/// mailer.Subject = "Test message"
	///
	/// ' Specify SMTP server to use. If your server does not require authentication,
	/// ' just remove last 2 parameters.
	/// mailer.SmtpServers.Add("smtp.domain1.com", "jdoe", "secret")
	///
	/// ' Connect to the server and say hello. We need this in order to learn the server
	/// ' capabilities (such as DSN support).
	/// ' Alternatively, we could not call Hello() and move DSN status check after Send(),
	/// ' since Send() method would automatically call Hello() if needed.
	/// mailer.Connect()
	/// mailer.Hello()
	///
	/// ' Learn if delivery status notifications are supported by the server.
	/// If Not mailer.GetExtension("DSN") Is Nothing Then
	/// 	Console.WriteLine("The message will be submitted with DSN support")
	/// Else
	/// 	Console.WriteLine("The message will be submitted without DSN support")
	/// End If
	///
	/// ' Send the message.
	/// mailer.Send()
	///
	/// Console.WriteLine("The message was successfully submitted to the server.")
	///
	/// ' Close the connection.
	/// mailer.Disconnect()
	/// </code>
	/// </example>
	// Token: 0x02000138 RID: 312
	public class DeliveryNotificationOptions
	{
		// Token: 0x060009D4 RID: 2516 RVA: 0x0002E108 File Offset: 0x0002D108
		internal DeliveryNotificationOptions()
		{
			this.Reset();
		}

		/// <summary>
		/// Gets or sets the unique string (called <i>message transmission envelope</i>)
		/// which will be returned with delivery status notification messages.
		/// </summary>
		/// <value>The string which will be returned with delivery status notification messages.
		/// The default value is <see cref="F:System.String.Empty" />.</value>
		/// <remarks>The developer can set this property in order to be able to match
		/// notification messages with original messages. This is useful if many messages
		/// being sent and many delivery notifications being returned, and often used in
		/// bounced mail processing. For instance,
		/// this value will be available through <see cref="P:MailBee.BounceMail.DsnAttachment.OriginalEnvelopeID" /> property
		/// of the delivery status notification message which will be sent by the destination
		/// mail server upon delivery (or not delivery) of your e-mail message.
		/// <note>In .NET Core and UWP apps, BounceMail component is not supported yet.</note>
		/// </remarks>
		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x060009D5 RID: 2517 RVA: 0x0002E116 File Offset: 0x0002D116
		// (set) Token: 0x060009D6 RID: 2518 RVA: 0x0002E11E File Offset: 0x0002D11E
		public string TrackingID
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		/// <summary>
		/// Gets or sets the events that trigger ESMTP server to send
		/// delivery status notification back to the sender of the message.
		/// </summary>
		/// <value>A set of flags specifying the events that trigger the server to send
		/// delivery status notification (the server must support DSN extension). The default
		/// value is <see cref="F:MailBee.SmtpMail.DsnNotifyCondition.Default" />.</value>
		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x060009D7 RID: 2519 RVA: 0x0002E127 File Offset: 0x0002D127
		// (set) Token: 0x060009D8 RID: 2520 RVA: 0x0002E12F File Offset: 0x0002D12F
		public DsnNotifyCondition NotifyCondition
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		/// <summary>
		/// Gets or sets how much of the original message is returned with
		/// the delivery status notification when the message delivery fails.
		/// </summary>
		/// <value>A <see cref="T:MailBee.SmtpMail.DsnReturnPortion" /> value which specifies how much
		/// of the original message is returned with the delivery status notification
		/// when the message delivery fails (the server must support DSN extension). The default
		/// value is <see cref="F:MailBee.SmtpMail.DsnReturnPortion.Default" />.</value>
		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x060009D9 RID: 2521 RVA: 0x0002E138 File Offset: 0x0002D138
		// (set) Token: 0x060009DA RID: 2522 RVA: 0x0002E140 File Offset: 0x0002D140
		public DsnReturnPortion ReturnPortion
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		/// <summary>
		/// Resets all Delivery Status Notification settings back to defaults.
		/// </summary>
		// Token: 0x060009DB RID: 2523 RVA: 0x0002E149 File Offset: 0x0002D149
		public void Reset()
		{
			this.a = string.Empty;
			this.b = DsnNotifyCondition.Default;
			this.c = DsnReturnPortion.Default;
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x0002E164 File Offset: 0x0002D164
		internal string a(Encoding A_0)
		{
			string text = string.Empty;
			switch (this.c)
			{
			case DsnReturnPortion.Header:
				text += " RET=HDRS";
				break;
			case DsnReturnPortion.FullMessage:
				text += " RET=FULL";
				break;
			}
			if (this.a != null && this.a != string.Empty)
			{
				text += " ENVID=";
				text += bb.a(this.a, A_0);
			}
			return text;
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x0002E1E8 File Offset: 0x0002D1E8
		internal string a(string A_0, Encoding A_1)
		{
			if (this.b == DsnNotifyCondition.Default)
			{
				return string.Empty;
			}
			if (this.b == DsnNotifyCondition.Never)
			{
				return " NOTIFY=NEVER";
			}
			string text = " NOTIFY=";
			bool flag = false;
			if ((this.b & DsnNotifyCondition.Success) > DsnNotifyCondition.Default)
			{
				text += "SUCCESS";
				flag = true;
			}
			if ((this.b & DsnNotifyCondition.Failure) > DsnNotifyCondition.Default)
			{
				if (flag)
				{
					text += ",";
				}
				text += "FAILURE";
				flag = true;
			}
			if ((this.b & DsnNotifyCondition.Delay) > DsnNotifyCondition.Default)
			{
				if (flag)
				{
					text += ",";
				}
				text += "DELAY";
			}
			return text + " ORCPT=rfc822;" + bb.a(A_0, A_1);
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x0002E297 File Offset: 0x0002D297
		internal DeliveryNotificationOptions a()
		{
			return new DeliveryNotificationOptions
			{
				NotifyCondition = this.b,
				ReturnPortion = this.c,
				TrackingID = this.a
			};
		}

		// Token: 0x040007CF RID: 1999
		private string a;

		// Token: 0x040007D0 RID: 2000
		private DsnNotifyCondition b;

		// Token: 0x040007D1 RID: 2001
		private DsnReturnPortion c;
	}
}
