using System;
using System.Collections.Generic;
using System.Linq;
using TechnoPro.Common.Public.Entities.Adapters;
using TechnoPro.Common.Public.Entities.AlertTrigger;
using TechnoPro.Common.Public.Entities.AlertTrigger.AlertTriggerDefinitions;
using TechnoPro.Common.Public.Entities.RequiredSessionForm;
using TechnoPro.Common.Public.Entities.Settings;

namespace TechnoPro.Common.Core.AlertTrigger.AlertTriggerFunctions
{
	// Token: 0x0200016A RID: 362
	public class AlertTriggerFunctionRequiredSessionForm : IAlertTriggerFunction
	{
		// Token: 0x0600102C RID: 4140 RVA: 0x00076AE9 File Offset: 0x00074CE9
		public AlertTriggerFunctionRequiredSessionForm(AlertTriggerHelperManagers managers)
		{
			this._managers = managers;
		}

		// Token: 0x0600102D RID: 4141 RVA: 0x00076AFC File Offset: 0x00074CFC
		public IAlertTriggerDefinition ConvertAlertTriggerDefBaseToAlertTriggerDef(IAlertTriggerDefinitionBase baseTrigger)
		{
			AlertTriggerDefinitionRequiredSessionFormBase alertTriggerDefinitionRequiredSessionFormBase = baseTrigger as AlertTriggerDefinitionRequiredSessionFormBase;
			bool flag = alertTriggerDefinitionRequiredSessionFormBase == null;
			IAlertTriggerDefinition alertTriggerDefinition;
			if (flag)
			{
				alertTriggerDefinition = null;
			}
			else
			{
				string requiredSessionFormName = (alertTriggerDefinitionRequiredSessionFormBase.RequiredSessionFormRuleName ?? "").Trim();
				bool flag2 = requiredSessionFormName.Length < 1;
				if (flag2)
				{
					alertTriggerDefinition = null;
				}
				else
				{
					string settingValue = this._managers.WebSettingManager.GetSettingValue<string>(Setting.REQUIREDSESSIONFORM_RequiredFormInfos);
					List<RequiredSessionFormItem> list = (settingValue.RequiredSessionsFormItemFromXml() ?? new RequiredSessionFormItem[0]).Where<RequiredSessionFormItem>((RequiredSessionFormItem g) => !g.Disabled).ToList<RequiredSessionFormItem>();
					RequiredSessionFormItem requiredSessionFormItem = list.FirstOrDefault<RequiredSessionFormItem>((RequiredSessionFormItem g) => (g.Name ?? "").Equals(requiredSessionFormName, StringComparison.OrdinalIgnoreCase));
					bool flag3 = requiredSessionFormItem == null;
					if (flag3)
					{
						alertTriggerDefinition = null;
					}
					else
					{
						AlertTriggerDefinitionRequiredSessionForm alertTriggerDefinitionRequiredSessionForm = baseTrigger.Clone<AlertTriggerDefinitionRequiredSessionForm>();
						alertTriggerDefinitionRequiredSessionForm.RequiredSessionFormRule = requiredSessionFormItem;
						alertTriggerDefinition = alertTriggerDefinitionRequiredSessionForm;
					}
				}
			}
			return alertTriggerDefinition;
		}

		// Token: 0x0600102E RID: 4142 RVA: 0x00076BF0 File Offset: 0x00074DF0
		public AlertTriggerForUser[] CheckForTriggerAlerts(IAlertTriggerDefinition[] triggers, int studentPersonId)
		{
			List<AlertTriggerDefinitionRequiredSessionForm> list = (from g in triggers
				select g as AlertTriggerDefinitionRequiredSessionForm into h
				where ((h != null) ? h.RequiredSessionFormRule : null) != null && h.RequiredSessionFormRule.ScreenNum > 0
				select h).ToList<AlertTriggerDefinitionRequiredSessionForm>();
			bool flag = list.Count < 1;
			AlertTriggerForUser[] array;
			if (flag)
			{
				array = null;
			}
			else
			{
				Dictionary<AlertTriggerDefinitionRequiredSessionForm, int> dictionary = list.ToDictionary<AlertTriggerDefinitionRequiredSessionForm, AlertTriggerDefinitionRequiredSessionForm, int>((AlertTriggerDefinitionRequiredSessionForm g) => g, (AlertTriggerDefinitionRequiredSessionForm g) => this._managers.RequiredSessionFormManager.LoadInfoPmIdForCurrentSession(studentPersonId, g.RequiredSessionFormRule.ScreenNum));
				array = dictionary.Where<KeyValuePair<AlertTriggerDefinitionRequiredSessionForm, int>>(delegate(KeyValuePair<AlertTriggerDefinitionRequiredSessionForm, int> item)
				{
					KeyValuePair<AlertTriggerDefinitionRequiredSessionForm, int> keyValuePair = item;
					return keyValuePair.Value <= 0;
				}).Select<KeyValuePair<AlertTriggerDefinitionRequiredSessionForm, int>, AlertTriggerForUser>(delegate(KeyValuePair<AlertTriggerDefinitionRequiredSessionForm, int> item)
				{
					AlertTriggerForUser alertTriggerForUser = new AlertTriggerForUser();
					KeyValuePair<AlertTriggerDefinitionRequiredSessionForm, int> keyValuePair2 = item;
					alertTriggerForUser.MessageToUser = keyValuePair2.Key.RequiredSessionFormRuleName + " not filled in for this session";
					Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
					string text = "screennum";
					keyValuePair2 = item;
					dictionary2.Add(text, keyValuePair2.Key.RequiredSessionFormRule.ScreenNum.ToString());
					string text2 = "title";
					keyValuePair2 = item;
					dictionary2.Add(text2, keyValuePair2.Key.RequiredSessionFormRule.Title ?? "");
					alertTriggerForUser.Args = dictionary2;
					keyValuePair2 = item;
					alertTriggerForUser.DontAllowAppointmentBooking = keyValuePair2.Key.DontAllowAppointmentBooking;
					return alertTriggerForUser;
				}).ToArray<AlertTriggerForUser>();
			}
			return array;
		}

		// Token: 0x040002E5 RID: 741
		private readonly AlertTriggerHelperManagers _managers;
	}
}
