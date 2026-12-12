using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using ClockWorkLogger;
using TechnoPro.Common.Core.Institution;
using TechnoPro.Common.Core.MailMerging;
using TechnoPro.Common.Core.Settings;
using TechnoPro.Common.DAO.Impl.Updates;
using TechnoPro.Common.ICore;
using TechnoPro.Common.ICore.MailMerging;
using TechnoPro.Common.ICore.Updates;
using TechnoPro.Common.Public.Adapters;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.InstanceInfo;
using TechnoPro.Common.Public.Entities.MailMergeEntities;
using TechnoPro.Common.Public.Entities.OperationContexts;
using TechnoPro.Common.Public.Entities.Settings;
using TechnoPro.Common.Public.Entities.TPMailMan;
using TechnoPro.Common.Public.Entities.Updates;
using TechnoPro.Common.Public.Entities.Updates.Adapters;

namespace TechnoPro.Common.Core.Updates
{
	// Token: 0x02000006 RID: 6
	public class ExecuteUpdateManager : IExecuteUpdateManager
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000019 RID: 25 RVA: 0x000024B2 File Offset: 0x000006B2
		// (set) Token: 0x0600001A RID: 26 RVA: 0x000024BA File Offset: 0x000006BA
		public ServerInstanceInfo ServerInstance { get; set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001B RID: 27 RVA: 0x000024C3 File Offset: 0x000006C3
		// (set) Token: 0x0600001C RID: 28 RVA: 0x000024CB File Offset: 0x000006CB
		public IExternalLogManager ExternalLogManager { get; set; }

		// Token: 0x0600001D RID: 29 RVA: 0x000024D4 File Offset: 0x000006D4
		public ExecuteUpdateManager(ServerInstanceInfo serverInstance)
		{
			this.ServerInstance = serverInstance;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000024E8 File Offset: 0x000006E8
		public void ExecuteUpdates()
		{
			IList<ExecuteUpdatesResp> list = this.ExecUpdates();
			CWLogger.Logger.Info("ExecuteUpdateManager::ExecuteUpdates:: {0} updates were executed, success={1}, errors={2}", list.Count, list.Count<ExecuteUpdatesResp>((ExecuteUpdatesResp r) => r.ExecuteUpdatesStatus != eExecuteUpdateStatus.Error), list.Count<ExecuteUpdatesResp>((ExecuteUpdatesResp r) => r.ExecuteUpdatesStatus == eExecuteUpdateStatus.Error));
			bool flag = list != null && list.Count > 0;
			if (flag)
			{
				this.SendNotificationEmailsAsync(list);
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002588 File Offset: 0x00000788
		private static string GetUpdatingSystemPath()
		{
			return Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000025AC File Offset: 0x000007AC
		private async Task SendNotificationEmailsAsync(IEnumerable<ExecuteUpdatesResp> execUpdatesResps)
		{
			try
			{
				List<Task<TPMailResult>> mailTaskList = new List<Task<TPMailResult>>();
				OperationContext opContext = new OperationContext
				{
					WhoAmI = 0,
					AppContext = new ApplicationContext
					{
						ExecutingPath = ExecuteUpdateManager.GetUpdatingSystemPath()
					}
				};
				IMailMergingEmailManager mem = new MailMergingEmailManager(opContext);
				IEmailManager em = new EmailManager
				{
					OpContext = opContext
				};
				WebSettingManager settingManager = new WebSettingManager(new SettingsOperationContext(opContext));
				MailMergeContext context = new MailMergeContext();
				bool emailNotificationActive = settingManager.GetSettingValue<bool>(Setting.AUTOMATICUPDATING_EnableEmailNotification);
				IInstitutionManager institutionManager = new InstitutionManager();
				institutionManager.OpContext = opContext;
				string institutionName = institutionManager.GetInstitutionName();
				foreach (ExecuteUpdatesResp result in execUpdatesResps)
				{
					string filenames = ((result.Filenames != null && result.Filenames.Count > 0) ? string.Join(", ", result.Filenames.ToArray<string>()) : "''");
					bool isHotFix = filenames.IsHotFix();
					switch (result.ExecuteUpdatesStatus)
					{
					case eExecuteUpdateStatus.Updated:
					{
						bool flag = emailNotificationActive;
						if (flag)
						{
							try
							{
								bool flag2 = !isHotFix;
								if (flag2)
								{
									Dictionary<string, string> updateCustomDictionary = new Dictionary<string, string>
									{
										{ "updatefilename", filenames },
										{
											"updatetype",
											result.GetUpdateType()
										},
										{
											"executiondatetime",
											DateTime.Now.ToString("MMM dd, yyyy hh:mm:ss tt")
										},
										{ "institutionname", institutionName }
									};
									MailMergeContextWithCustomDictionary ccd = new MailMergeContextWithCustomDictionary
									{
										Context = context,
										CustomDictionary = new MailMergeCustomDictionary
										{
											Args = updateCustomDictionary
										}
									};
									TPMailMessage updMailMessage = mem.MailMerge(ccd, Setting.AUTOMATICUPDATING_Email_UpdateSuccessNotification);
									string defaultFrom = em.GetDefaultFromAddress();
									string fromEmail = updMailMessage.From.EmailAddress;
									bool flag3 = !string.IsNullOrEmpty(fromEmail);
									if (flag3)
									{
										string[] emails = fromEmail.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);
										updMailMessage.From.EmailAddress = ((emails != null && emails.Length != 0) ? emails[0].Trim() : defaultFrom);
										emails = null;
									}
									else
									{
										updMailMessage.From.EmailAddress = defaultFrom;
									}
									mailTaskList.Add(em.SendEmailAsync(updMailMessage));
									updateCustomDictionary = null;
									ccd = null;
									updMailMessage = null;
									defaultFrom = null;
									fromEmail = null;
								}
							}
							catch (Exception ex4)
							{
								Exception ex = ex4;
								CWLogger.Logger.ErrorException(string.Format("ExecuteUpdateManager::ExecuteUpdates::Sending email for update {0} failed:: {1}", filenames, ex.ToString()), ex);
							}
						}
						break;
					}
					case eExecuteUpdateStatus.UpToDate:
						continue;
					case eExecuteUpdateStatus.Error:
					{
						bool flag4 = emailNotificationActive;
						if (flag4)
						{
							try
							{
								bool flag5 = !isHotFix;
								if (flag5)
								{
									Dictionary<string, string> errorCustomDictionary = new Dictionary<string, string>
									{
										{ "updatefilename", filenames },
										{
											"errormessage",
											string.IsNullOrEmpty(result.LastError) ? string.Empty : result.LastError
										},
										{
											"updatetype",
											result.GetUpdateType()
										},
										{
											"executiondatetime",
											DateTime.Now.ToString("MMM dd, yyyy hh:mm:ss tt")
										},
										{ "institutionname", institutionName }
									};
									MailMergeContextWithCustomDictionary ccd2 = new MailMergeContextWithCustomDictionary
									{
										Context = context,
										CustomDictionary = new MailMergeCustomDictionary
										{
											Args = errorCustomDictionary
										}
									};
									TPMailMessage errorMailMessage = mem.MailMerge(ccd2, Setting.AUTOMATICUPDATING_Email_UpdateWithErrorNotification);
									errorMailMessage.Priority = eTPMessagePriority.High;
									string defaultFrom2 = "support@tpro.ca";
									string fromEmail2 = errorMailMessage.From.EmailAddress;
									bool flag6 = !string.IsNullOrEmpty(fromEmail2);
									if (flag6)
									{
										string[] emails2 = fromEmail2.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);
										errorMailMessage.From.EmailAddress = ((emails2 != null && emails2.Length != 0) ? emails2[0].Trim() : defaultFrom2);
										emails2 = null;
									}
									else
									{
										errorMailMessage.From.EmailAddress = defaultFrom2;
									}
									mailTaskList.Add(em.SendEmailAsync(errorMailMessage));
									errorCustomDictionary = null;
									ccd2 = null;
									errorMailMessage = null;
									defaultFrom2 = null;
									fromEmail2 = null;
								}
							}
							catch (Exception ex4)
							{
								Exception ex2 = ex4;
								CWLogger.Logger.ErrorException(string.Format("ExecuteUpdateManager::ExecuteUpdates::Sending email for update {0} failed:: {1}", filenames, ex2.ToString()), ex2);
							}
						}
						break;
					}
					}
					filenames = null;
					result = null;
				}
				IEnumerator<ExecuteUpdatesResp> enumerator = null;
				await Task.WhenAll<TPMailResult>(mailTaskList);
				mailTaskList = null;
				opContext = null;
				mem = null;
				em = null;
				settingManager = null;
				context = null;
				institutionManager = null;
				institutionName = null;
			}
			catch (Exception ex4)
			{
				Exception ex3 = ex4;
				CWLogger.Logger.ErrorException(string.Format("ExecuteUpdateManager::SendNotificationEmails:: {0}", ex3.ToString()), ex3);
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000025F8 File Offset: 0x000007F8
		private IDictionary<string, Type> GetUpdateExecuters()
		{
			Type iType = typeof(IUpdateExecuter);
			IEnumerable<Type> enumerable = from p in Assembly.GetExecutingAssembly().GetTypes()
				where iType.IsAssignableFrom(p) && p.IsClass
				select p;
			Dictionary<string, Type> dictionary = new Dictionary<string, Type>();
			foreach (Type type in enumerable)
			{
				List<ExecuterFileTypeAttribute> list = ((ExecuterFileTypeAttribute[])type.GetCustomAttributes(typeof(ExecuterFileTypeAttribute), false)).Select<ExecuterFileTypeAttribute, ExecuterFileTypeAttribute>((ExecuterFileTypeAttribute att) => att).ToList<ExecuterFileTypeAttribute>();
				foreach (ExecuterFileTypeAttribute executerFileTypeAttribute in list)
				{
					dictionary.Add(executerFileTypeAttribute.FileType, type);
				}
			}
			return dictionary;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002714 File Offset: 0x00000914
		private IList<ExecuteUpdatesResp> ExecUpdates()
		{
			List<ExecuteUpdatesResp> list = new List<ExecuteUpdatesResp>();
			UpdateDAO updateDAO = new UpdateDAO();
			IList<UpdateStatus> executionStatus = updateDAO.GetExecutionStatus();
			IDictionary<string, Type> updateExecuters = this.GetUpdateExecuters();
			SortedList<int, IUpdateExecuter> sortedList = new SortedList<int, IUpdateExecuter>();
			foreach (UpdateStatus updateStatus in executionStatus.Where<UpdateStatus>((UpdateStatus u) => u.Status == eUpdateStatus.OnSchedule.ToString()))
			{
				Type type = updateExecuters[updateStatus.FileType];
				bool flag = type != null;
				if (flag)
				{
					IUpdateExecuter updateExecuter = (IUpdateExecuter)Activator.CreateInstance(type);
					updateExecuter.ServerInstance = this.ServerInstance;
					updateExecuter.ExternalLogManager = this.ExternalLogManager;
					bool flag2 = !sortedList.ContainsKey(updateExecuter.ExecutionOrder);
					if (flag2)
					{
						sortedList.Add(updateExecuter.ExecutionOrder, updateExecuter);
					}
				}
			}
			foreach (IUpdateExecuter updateExecuter2 in sortedList.Values)
			{
				bool flag3 = updateExecuter2 != null;
				if (flag3)
				{
					ExecuteUpdatesResp executeUpdatesResp = updateExecuter2.ExecuteUpdate();
					list.Add(executeUpdatesResp);
					bool flag4 = executeUpdatesResp.ExecuteUpdatesStatus == eExecuteUpdateStatus.Error;
					if (flag4)
					{
						CWLogger.Logger.Info("ExecuteUpdateManager::ExecUpdates: File(s) '{0}' failed to update: {1}", executeUpdatesResp.Filenames.CommaSeparatedValues<string>(), executeUpdatesResp.LastError ?? "");
						return list;
					}
					CWLogger.Logger.Info("ExecuteUpdateManager::ExecUpdates: File(s) '{0}' were successfully updated", executeUpdatesResp.Filenames.CommaSeparatedValues<string>());
				}
			}
			return list;
		}
	}
}
