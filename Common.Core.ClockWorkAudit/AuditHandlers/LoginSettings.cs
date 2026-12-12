using System;
using System.Collections.Generic;
using System.Linq;
using TechnoPro.Common.Core.Settings;
using TechnoPro.Common.ICore.ClockWorkAudit;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.Adapters;
using TechnoPro.Common.Public.Entities.Authentication.Authentication;
using TechnoPro.Common.Public.Entities.Authentication.Authorization;
using TechnoPro.Common.Public.Entities.ClockWorkAudit;
using TechnoPro.Common.Public.Entities.Settings;

namespace TechnoPro.Common.Core.ClockWorkAudit.AuditHandlers
{
	// Token: 0x02000009 RID: 9
	public class LoginSettings : IClockWorkAuditHandler, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x0600002C RID: 44 RVA: 0x00002050 File Offset: 0x00000250
		public LoginSettings()
		{
		}

		// Token: 0x0600002D RID: 45 RVA: 0x0000390A File Offset: 0x00001B0A
		public LoginSettings(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600002E RID: 46 RVA: 0x0000391C File Offset: 0x00001B1C
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00003924 File Offset: 0x00001B24
		public OperationContext OpContext { get; set; }

		// Token: 0x06000030 RID: 48 RVA: 0x00003930 File Offset: 0x00001B30
		public AuditResult ExecuteAudit()
		{
			string settingValue = SettingManager.CurrentInstance.GetSettingValue<string>(Setting.LOGIN_AuthenticationContext);
			AuthenticationContext authenticationContext = (string.IsNullOrEmpty(settingValue) ? null : settingValue.GetAuthenticationContextFromXml());
			string settingValue2 = SettingManager.CurrentInstance.GetSettingValue<string>(Setting.LOGIN_AuthorizationContext);
			AuthorizationContext authorizationContext = (string.IsNullOrEmpty(settingValue2) ? null : settingValue2.GetAuthorizationContextFromXml());
			AuditResult auditResult = new AuditResult();
			AuditResult auditResult2 = auditResult;
			List<AuditCheck> list = new List<AuditCheck>();
			List<AuditCheck> list2 = list;
			string text = "Does authentication context (non-default) setting exist?";
			eAuditStatus eAuditStatus;
			if (authenticationContext != null && authenticationContext.ContextItems != null)
			{
				if (!authenticationContext.ContextItems.All<AuthenticationContextItem>((AuthenticationContextItem g) => g.IsDisabled))
				{
					eAuditStatus = eAuditStatus.CompletedSuccessful;
					goto IL_0097;
				}
			}
			eAuditStatus = eAuditStatus.Failed;
			IL_0097:
			string[] array = new string[2];
			array[0] = "AuthenticationContext={0}";
			int num = 1;
			string text2;
			if (authenticationContext != null)
			{
				text2 = string.Join(", ", (authenticationContext.ContextItems ?? new List<AuthenticationContextItem>()).Select<AuthenticationContextItem, string>((AuthenticationContextItem g) => g.ContextItemType.ToString()).ToArray<string>());
			}
			else
			{
				text2 = "-";
			}
			array[num] = text2;
			list2.Add(new AuditCheck(text, eAuditStatus, array));
			List<AuditCheck> list3 = list;
			string text3 = "Does authorization context (non-default) setting exist?";
			eAuditStatus eAuditStatus2;
			if (authorizationContext != null && authorizationContext.ContextItems != null)
			{
				if (!authorizationContext.ContextItems.All<AuthorizationContextItem>((AuthorizationContextItem g) => g.IsDisabled))
				{
					eAuditStatus2 = eAuditStatus.CompletedSuccessful;
					goto IL_0141;
				}
			}
			eAuditStatus2 = eAuditStatus.Failed;
			IL_0141:
			string[] array2 = new string[2];
			array2[0] = "AuthorizationContext={0}";
			int num2 = 1;
			string text4;
			if (authorizationContext != null)
			{
				text4 = string.Join(", ", (authorizationContext.ContextItems ?? new List<AuthorizationContextItem>()).Select<AuthorizationContextItem, string>((AuthorizationContextItem g) => g.ContextItemType.ToString()).ToArray<string>());
			}
			else
			{
				text4 = "-";
			}
			array2[num2] = text4;
			list3.Add(new AuditCheck(text3, eAuditStatus2, array2));
			auditResult2.Checks = list;
			return auditResult;
		}
	}
}
