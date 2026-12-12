using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClockWorkLogger;
using TechnoPro.Common.Core.MailMerging;
using TechnoPro.Common.ICore;
using TechnoPro.Common.ICore.MailMerging;
using TechnoPro.Common.Public.Adapters;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.AlternativeFormat;
using TechnoPro.Common.Public.Entities.MailMergeEntities;
using TechnoPro.Common.Public.Entities.People;
using TechnoPro.Common.Public.Entities.Settings;
using TechnoPro.Common.Public.Entities.TPMailMan;

namespace TechnoPro.Common.Core.AlternativeFormat.Adapters
{
	// Token: 0x02000164 RID: 356
	public static class MediaContentRequestedExtensions
	{
		// Token: 0x0600100E RID: 4110 RVA: 0x0007571C File Offset: 0x0007391C
		public static async Task NotifyStudentsAsync(this IEnumerable<MediaContentRequestedInfo> studentRequestList, Setting emailSetting, OperationContext opContext)
		{
			List<Task<TPMailResult>> mailTaskList = new List<Task<TPMailResult>>();
			try
			{
				IMailMergingEmailManager mem = new MailMergingEmailManager(opContext);
				IEmailManager em = new EmailManager(opContext);
				foreach (MediaContentRequestedInfo contentRequestedInfo in studentRequestList)
				{
					MailMergeContextWithCustomDictionary mailMergeContextWithCustomDictionary = new MailMergeContextWithCustomDictionary();
					MailMergeContext mailMergeContext = new MailMergeContext();
					PersonBase requestMadeFromStudent = contentRequestedInfo.RequestMadeFromStudent;
					mailMergeContext.PersonId = ((requestMadeFromStudent != null) ? requestMadeFromStudent.PersonId : 0);
					mailMergeContext.AlternateFormatRequestId = contentRequestedInfo.MediaContentRequestedInfoID;
					mailMergeContext.AlternateFormatMediaContentId = contentRequestedInfo.ContentDetailRequested.MediaContent.MediaContentUniqueId;
					mailMergeContextWithCustomDictionary.Context = mailMergeContext;
					mailMergeContextWithCustomDictionary.CustomDictionary = new MailMergeCustomDictionary();
					MailMergeContextWithCustomDictionary ccd = mailMergeContextWithCustomDictionary;
					TPMailMessage mailMessage = mem.MailMerge(ccd, emailSetting);
					bool flag;
					if (mailMessage.IsActive)
					{
						flag = mailMessage.To.Any<TPMailAddress>((TPMailAddress m) => !string.IsNullOrEmpty(m.EmailAddress));
					}
					else
					{
						flag = false;
					}
					bool flag2 = flag;
					if (flag2)
					{
						string defaultFrom = em.GetDefaultFromAddress();
						string fromEmail = mailMessage.From.EmailAddress;
						bool flag3 = !string.IsNullOrEmpty(fromEmail);
						if (flag3)
						{
							IList<string> emails = fromEmail.SplitValues();
							mailMessage.From.EmailAddress = ((emails.Count > 0) ? emails.First<string>() : defaultFrom);
							emails = null;
						}
						else
						{
							mailMessage.From.EmailAddress = defaultFrom;
						}
						mailTaskList.Add(em.SendEmailAsync(mailMessage));
						defaultFrom = null;
						fromEmail = null;
					}
					else
					{
						CWLogger.Logger.Warn(string.Format("StudentMediaRequestManager::NotifyStudentsAsync:: Email template {0} is not active", emailSetting));
					}
					ccd = null;
					mailMessage = null;
					contentRequestedInfo = null;
				}
				IEnumerator<MediaContentRequestedInfo> enumerator = null;
				await Task.WhenAll<TPMailResult>(mailTaskList);
				mem = null;
				em = null;
			}
			catch (Exception ex)
			{
				CWLogger.Logger.ErrorException(string.Format("StudentMediaRequestManager::NotifyStudentsAboutCompletedRequestsAsync:: {0}", ex.ToString()), ex);
			}
		}

		// Token: 0x0600100F RID: 4111 RVA: 0x00075770 File Offset: 0x00073970
		public static async Task NotifyStudentsAsync(this MediaContentRequestedInfo contentRequestedInfo, Setting emailSetting, OperationContext opContext)
		{
			List<Task<TPMailResult>> mailTaskList = new List<Task<TPMailResult>>();
			try
			{
				IMailMergingEmailManager mem = new MailMergingEmailManager(opContext);
				IEmailManager em = new EmailManager(opContext);
				MailMergeContextWithCustomDictionary mailMergeContextWithCustomDictionary = new MailMergeContextWithCustomDictionary();
				MailMergeContext mailMergeContext = new MailMergeContext();
				PersonBase requestMadeFromStudent = contentRequestedInfo.RequestMadeFromStudent;
				mailMergeContext.PersonId = ((requestMadeFromStudent != null) ? requestMadeFromStudent.PersonId : 0);
				mailMergeContext.AlternateFormatRequestId = contentRequestedInfo.MediaContentRequestedInfoID;
				mailMergeContext.AlternateFormatMediaContentId = contentRequestedInfo.ContentDetailRequested.MediaContent.MediaContentUniqueId;
				mailMergeContextWithCustomDictionary.Context = mailMergeContext;
				mailMergeContextWithCustomDictionary.CustomDictionary = new MailMergeCustomDictionary();
				MailMergeContextWithCustomDictionary ccd = mailMergeContextWithCustomDictionary;
				TPMailMessage mailMessage = mem.MailMerge(ccd, emailSetting);
				bool flag;
				if (mailMessage.IsActive)
				{
					flag = mailMessage.To.Any<TPMailAddress>((TPMailAddress m) => !string.IsNullOrEmpty(m.EmailAddress));
				}
				else
				{
					flag = false;
				}
				bool flag2 = flag;
				if (flag2)
				{
					string defaultFrom = em.GetDefaultFromAddress();
					string fromEmail = mailMessage.From.EmailAddress;
					bool flag3 = !string.IsNullOrEmpty(fromEmail);
					if (flag3)
					{
						IList<string> emails = fromEmail.SplitValues();
						mailMessage.From.EmailAddress = ((emails.Count > 0) ? emails.First<string>() : defaultFrom);
						emails = null;
					}
					else
					{
						mailMessage.From.EmailAddress = defaultFrom;
					}
					mailTaskList.Add(em.SendEmailAsync(mailMessage));
					defaultFrom = null;
					fromEmail = null;
				}
				else
				{
					CWLogger.Logger.Warn(string.Format("StudentMediaRequestManager::NotifyStudentsAsync:: Email template {0} is not active", emailSetting));
				}
				await Task.WhenAll<TPMailResult>(mailTaskList);
				mem = null;
				em = null;
				ccd = null;
				mailMessage = null;
			}
			catch (Exception ex)
			{
				CWLogger.Logger.ErrorException(string.Format("StudentMediaRequestManager::NotifyStudentsAboutCompletedRequestsAsync:: {0}", ex.ToString()), ex);
			}
		}
	}
}
