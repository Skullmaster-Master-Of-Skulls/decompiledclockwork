using System;
using a;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Contains the event data for <see cref="E:MailBee.SmtpMail.Smtp.FinishingJob" /> event.
	/// </summary>
	// Token: 0x02000156 RID: 342
	public class SmtpFinishingJobEventArgs : CommonEventArgs
	{
		// Token: 0x06000BEA RID: 3050 RVA: 0x00031615 File Offset: 0x00030615
		internal SmtpFinishingJobEventArgs(SendMailJob A_0, bc A_1)
			: base(A_1)
		{
			this.a = A_0;
			this.b = A_0.KeepProducedJobs;
		}

		/// <summary>
		/// Gets the job which is about to be finished.
		/// </summary>
		/// <value>A reference to the <see cref="T:MailBee.SmtpMail.SendMailJob" /> object representing the finished job of sending an individual e-mail or mail merge series.</value>
		/// <remarks>
		/// <para>The finished job may be successful or failed. Use <see cref="P:MailBee.SmtpMail.SmtpFinishingJobEventArgs.IsSuccessful" /> property to check this.</para>
		/// <para>At the moment of this event, <see cref="P:MailBee.SmtpMail.SmtpFinishingJobEventArgs.Job" /> object has not yet been moved into <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" /> or <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> collections and
		/// retains in <see cref="P:MailBee.SmtpMail.Smtp.JobsRunning" />. Use <see cref="P:MailBee.SmtpMail.SmtpFinishingJobEventArgs.KeepIt" /> property to let MailBee know what to do with this job
		/// upon completion.</para>
		/// </remarks>
		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000BEB RID: 3051 RVA: 0x00031631 File Offset: 0x00030631
		public SendMailJob Job
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets if the job was completed successfully.
		/// </summary>
		/// <value><b>true</b> if the job succeeded; otherwise, <b>false</b>.</value>
		/// <remarks>
		/// <para>This property just returns <b>true</b> when <see cref="P:MailBee.SmtpMail.SendMailJob.ErrorReason" />
		/// of the <see cref="P:MailBee.SmtpMail.SmtpFinishingJobEventArgs.Job" /> object is not set.</para>
		/// <para>You can use this property to decide whether to destroy the job after this event completes.
		/// For instance, keep failed jobs for later reuse with <see cref="M:MailBee.SmtpMail.Smtp.RetryFailedJobs" /> method
		/// and remove successful jobs so that they wouldn't occupy memory. See <see cref="P:MailBee.SmtpMail.SmtpFinishingJobEventArgs.KeepIt" /> property
		/// for details.</para>
		/// </remarks>
		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000BEC RID: 3052 RVA: 0x00031639 File Offset: 0x00030639
		public bool IsSuccessful
		{
			get
			{
				return this.a.ErrorReason == null;
			}
		}

		/// <summary>
		/// Gets or sets whether to put this job in the collections of finished jobs.
		/// </summary>
		/// <value>Set to <b>true</b> to add the <see cref="P:MailBee.SmtpMail.SmtpFinishingJobEventArgs.Job" /> object to <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" />
		/// or <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> collections (depending on whether it's successful or failed job).
		/// Set to <b>false</b> to destroy the <see cref="P:MailBee.SmtpMail.SmtpFinishingJobEventArgs.Job" />
		/// object instead of adding it to any of these collections after this event handler completes.</value>
		/// <remarks>
		/// <para>This property is mainly for jobs of sending individual e-mails rather than for mail merge jobs.
		/// With a mail merge job, you can control what happens with the sub-jobs produced during the mail merge process,
		/// using <see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable,System.Object,System.Boolean,System.Boolean)" /> method
		/// and its <i>keepProducedJobs</i> parameter.</para>
		/// <para>Still, this property can be used with mail merge too although it's not as required. By default,
		/// MailBee retains all the sub-jobs in the mail merge series but you will still not end up with 1000 e-mail messages in
		/// memory because for 999 sub-jobs only their index in mail merge table will be preserved. The generated e-mail will
		/// be retained only for the last sub-job in the series.</para>
		/// <para>However, if you send millions of e-mails, even that small footprint of a single sub-job
		/// (which contains only the index in mail merge table and a few other small fields) may become too
		/// large when multiplied by millions. Although you could set <i>keepProducedJobs</i> to <b>false</b>, you won't get
		/// any results in <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> and <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" /> collections until the entire
		/// mail merge operation finishes. To overcome this, you can selective set <see cref="P:MailBee.SmtpMail.SmtpFinishingJobEventArgs.KeepIt" /> to <b>true</b> for every, let's say,
		/// 100-th data row</para> to decrease the number of data in <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> and <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" />
		/// collections by 100 times but still get the picture how the sending goes on.
		/// <para>Or, you can simply use <b>false</b> value for <i>keepProducedJobs</i>, do not use
		/// <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> and <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" /> collections at all and monitor
		/// the progress only with events (like <see cref="E:MailBee.SmtpMail.Smtp.FinishingJob" />, <see cref="E:MailBee.SmtpMail.Smtp.MessageSent" /> or <see cref="E:MailBee.SmtpMail.Smtp.MessageNotSent" />).</para>
		/// </remarks>
		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000BED RID: 3053 RVA: 0x00031649 File Offset: 0x00030649
		// (set) Token: 0x06000BEE RID: 3054 RVA: 0x00031651 File Offset: 0x00030651
		public bool KeepIt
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

		// Token: 0x04000878 RID: 2168
		private SendMailJob a;

		// Token: 0x04000879 RID: 2169
		private bool b;
	}
}
