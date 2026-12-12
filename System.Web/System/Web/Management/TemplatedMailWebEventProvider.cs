using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Net.Mail;
using System.Runtime.Remoting.Messaging;
using System.Threading;
using System.Web.Util;

namespace System.Web.Management
{
	/// <summary>Implements an event provider that uses templates to define and format e-mails it sends for event notifications.</summary>
	// Token: 0x0200017B RID: 379
	public sealed class TemplatedMailWebEventProvider : MailWebEventProvider, IInternalWebEventProvider
	{
		// Token: 0x060014DD RID: 5341 RVA: 0x0003FA18 File Offset: 0x0003DC18
		internal TemplatedMailWebEventProvider()
		{
		}

		/// <summary>Sets the initial values for this object.</summary>
		/// <param name="name">The name of this event provider.</param>
		/// <param name="config">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> object that specifies configuration settings for this event provider.</param>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">
		///         <paramref name="config" /> does not include an attribute with the name "template".- or -The template attribute supplied by <paramref name="config" /> has a <see cref="P:System.String.Length" /> of <see langword="0" />.- or -The URL specified by the template attribute is not an application-relative URL.- or -The specified template URL is outside the App Domain Path.</exception>
		// Token: 0x060014DE RID: 5342 RVA: 0x0003FA20 File Offset: 0x0003DC20
		public override void Initialize(string name, NameValueCollection config)
		{
			ProviderUtil.GetAndRemoveStringAttribute(config, "template", name, ref this._templateUrl);
			if (this._templateUrl == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("Provider_missing_attribute", new object[] { "template", name }));
			}
			this._templateUrl = this._templateUrl.Trim();
			if (this._templateUrl.Length == 0)
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_provider_attribute", new object[] { "template", name, this._templateUrl }));
			}
			if (!UrlPath.IsRelativeUrl(this._templateUrl))
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_mail_template_provider_attribute", new object[] { "template", name, this._templateUrl }));
			}
			this._templateUrl = UrlPath.Combine(HttpRuntime.AppDomainAppVirtualPathString, this._templateUrl);
			if (!HttpRuntime.IsPathWithinAppRoot(this._templateUrl))
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_mail_template_provider_attribute", new object[] { "template", name, this._templateUrl }));
			}
			ProviderUtil.GetAndRemoveBooleanAttribute(config, "detailedTemplateErrors", name, ref this._detailedTemplateErrors);
			base.Initialize(name, config);
		}

		// Token: 0x060014DF RID: 5343 RVA: 0x0003FB54 File Offset: 0x0003DD54
		private void GenerateMessageBody(MailMessage msg, WebBaseEventCollection events, DateTime lastNotificationUtc, int discardedSinceLastNotification, int eventsInBuffer, int notificationSequence, EventNotificationType notificationType, int eventsInNotification, int eventsRemaining, int messagesInNotification, int eventsLostDueToMessageLimit, int messageSequence, out bool fatalError)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InstalledUICulture);
			MailEventNotificationInfo mailEventNotificationInfo = new MailEventNotificationInfo(msg, events, lastNotificationUtc, discardedSinceLastNotification, eventsInBuffer, notificationSequence, notificationType, eventsInNotification, eventsRemaining, messagesInNotification, eventsLostDueToMessageLimit, messageSequence);
			CallContext.SetData("_TWCurEvt", mailEventNotificationInfo);
			try
			{
				TemplatedMailWebEventProvider.TemplatedMailErrorFormatterGenerator templatedMailErrorFormatterGenerator = new TemplatedMailWebEventProvider.TemplatedMailErrorFormatterGenerator(events.Count + eventsRemaining, this._detailedTemplateErrors);
				HttpServerUtility.ExecuteLocalRequestAndCaptureResponse(this._templateUrl, stringWriter, templatedMailErrorFormatterGenerator);
				fatalError = templatedMailErrorFormatterGenerator.ErrorFormatterCalled;
				if (fatalError)
				{
					msg.Subject = HttpUtility.HtmlEncode(SR.GetString("WebEvent_event_email_subject_template_error", new object[]
					{
						notificationSequence.ToString(CultureInfo.InstalledUICulture),
						messageSequence.ToString(CultureInfo.InstalledUICulture),
						base.SubjectPrefix
					}));
				}
				msg.Body = stringWriter.ToString();
				msg.IsBodyHtml = true;
			}
			finally
			{
				CallContext.FreeNamedDataSlot("_TWCurEvt");
			}
		}

		// Token: 0x060014E0 RID: 5344 RVA: 0x0003FC34 File Offset: 0x0003DE34
		internal override void SendMessage(WebBaseEvent eventRaised)
		{
			WebBaseEventCollection webBaseEventCollection = new WebBaseEventCollection(eventRaised);
			bool flag;
			this.SendMessageInternal(webBaseEventCollection, DateTime.MinValue, 0, 0, Interlocked.Increment(ref this._nonBufferNotificationSequence), EventNotificationType.Unbuffered, 1, 0, 1, 0, 1, out flag);
		}

		// Token: 0x060014E1 RID: 5345 RVA: 0x0003FC6C File Offset: 0x0003DE6C
		internal override void SendMessage(WebBaseEventCollection events, WebEventBufferFlushInfo flushInfo, int eventsInNotification, int eventsRemaining, int messagesInNotification, int eventsLostDueToMessageLimit, int messageSequence, int eventsSent, out bool fatalError)
		{
			this.SendMessageInternal(events, flushInfo.LastNotificationUtc, flushInfo.EventsDiscardedSinceLastNotification, flushInfo.EventsInBuffer, flushInfo.NotificationSequence, flushInfo.NotificationType, eventsInNotification, eventsRemaining, messagesInNotification, eventsLostDueToMessageLimit, messageSequence, out fatalError);
		}

		// Token: 0x060014E2 RID: 5346 RVA: 0x0003FCAC File Offset: 0x0003DEAC
		private void SendMessageInternal(WebBaseEventCollection events, DateTime lastNotificationUtc, int discardedSinceLastNotification, int eventsInBuffer, int notificationSequence, EventNotificationType notificationType, int eventsInNotification, int eventsRemaining, int messagesInNotification, int eventsLostDueToMessageLimit, int messageSequence, out bool fatalError)
		{
			using (MailMessage message = base.GetMessage())
			{
				message.Subject = base.GenerateSubject(notificationSequence, messageSequence, events, events.Count);
				this.GenerateMessageBody(message, events, lastNotificationUtc, discardedSinceLastNotification, eventsInBuffer, notificationSequence, notificationType, eventsInNotification, eventsRemaining, messagesInNotification, eventsLostDueToMessageLimit, messageSequence, out fatalError);
				base.SendMail(message);
			}
		}

		/// <summary>Gets the event notification object that provides the event information used by the e-mail template.</summary>
		/// <returns>The <see cref="T:System.Web.Management.MailEventNotificationInfo" /> object currently being processed.</returns>
		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x060014E3 RID: 5347 RVA: 0x0003FD18 File Offset: 0x0003DF18
		public static MailEventNotificationInfo CurrentNotification
		{
			get
			{
				return (MailEventNotificationInfo)CallContext.GetData("_TWCurEvt");
			}
		}

		// Token: 0x04001591 RID: 5521
		private int _nonBufferNotificationSequence;

		// Token: 0x04001592 RID: 5522
		private string _templateUrl;

		// Token: 0x04001593 RID: 5523
		private bool _detailedTemplateErrors;

		// Token: 0x04001594 RID: 5524
		internal const string CurrentEventsName = "_TWCurEvt";

		// Token: 0x0200090E RID: 2318
		private class TemplatedMailErrorFormatterGenerator : ErrorFormatterGenerator
		{
			// Token: 0x060068ED RID: 26861 RVA: 0x00175A51 File Offset: 0x00173C51
			internal TemplatedMailErrorFormatterGenerator(int eventsRemaining, bool showDetails)
			{
				this._eventsRemaining = eventsRemaining;
				this._showDetails = showDetails;
			}

			// Token: 0x17001D1D RID: 7453
			// (get) Token: 0x060068EE RID: 26862 RVA: 0x00175A67 File Offset: 0x00173C67
			internal bool ErrorFormatterCalled
			{
				get
				{
					return this._errorFormatterCalled;
				}
			}

			// Token: 0x060068EF RID: 26863 RVA: 0x00175A70 File Offset: 0x00173C70
			internal override ErrorFormatter GetErrorFormatter(Exception e)
			{
				Exception ex = e.InnerException;
				this._errorFormatterCalled = true;
				while (ex != null)
				{
					if (ex is HttpCompileException)
					{
						return new TemplatedMailCompileErrorFormatter((HttpCompileException)ex, this._eventsRemaining, this._showDetails);
					}
					ex = ex.InnerException;
				}
				return new TemplatedMailRuntimeErrorFormatter(e, this._eventsRemaining, this._showDetails);
			}

			// Token: 0x0400371A RID: 14106
			private int _eventsRemaining;

			// Token: 0x0400371B RID: 14107
			private bool _showDetails;

			// Token: 0x0400371C RID: 14108
			private bool _errorFormatterCalled;
		}
	}
}
