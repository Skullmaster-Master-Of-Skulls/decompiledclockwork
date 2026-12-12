using System;
using System.Collections.Generic;
using System.Linq;
using ClockWorkLogger;
using TechnoPro.Common.Converter.AlertTriggers;
using TechnoPro.Common.Core.AlertTrigger.AlertTriggerFunctions;
using TechnoPro.Common.Core.UserSettingsPermissions;
using TechnoPro.Common.ICore.AlertTrigger;
using TechnoPro.Common.ICore.UserSettingsPermissions;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Adapters;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.Adapters;
using TechnoPro.Common.Public.Entities.AlertTrigger;
using TechnoPro.Common.Public.Entities.AlertTrigger.AlertTriggerDefinitions;
using TechnoPro.Common.Public.Entities.RequiredSessionForm;
using TechnoPro.Common.Public.Entities.Settings;
using TechnoPro.Common.Public.Entities.UserSettingsPermissions.OldUserSettings;

namespace TechnoPro.Common.Core.AlertTrigger
{
	// Token: 0x02000166 RID: 358
	public class AlertTriggerManager : IAlertTriggerManager, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x06001018 RID: 4120 RVA: 0x0007590C File Offset: 0x00073B0C
		public void ClearAlertTriggersForCurrentUser()
		{
			UserDatabaseCacheStorageManager userDatabaseCacheStorageManager = new UserDatabaseCacheStorageManager(this.OpContext.TenantId);
			userDatabaseCacheStorageManager.Remove(this.OpContext.WhoAmI, "AlertTriggers");
		}

		// Token: 0x06001019 RID: 4121 RVA: 0x00075942 File Offset: 0x00073B42
		public AlertTriggerManager(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x0600101A RID: 4122 RVA: 0x00075954 File Offset: 0x00073B54
		// (set) Token: 0x0600101B RID: 4123 RVA: 0x0007595C File Offset: 0x00073B5C
		public OperationContext OpContext { get; set; }

		// Token: 0x0600101C RID: 4124 RVA: 0x00075968 File Offset: 0x00073B68
		private static IDictionary<eAlertTriggerType, IAlertTriggerFunction> GetTriggerFunctions(AlertTriggerHelperManagers managers, IAlertTriggerDefinition[] triggerDefs)
		{
			bool flag = triggerDefs == null || triggerDefs.Length < 1;
			IDictionary<eAlertTriggerType, IAlertTriggerFunction> dictionary;
			if (flag)
			{
				dictionary = new Dictionary<eAlertTriggerType, IAlertTriggerFunction>();
			}
			else
			{
				Dictionary<eAlertTriggerType, IAlertTriggerFunction> dictionary2 = new Dictionary<eAlertTriggerType, IAlertTriggerFunction>();
				foreach (IAlertTriggerDefinition alertTriggerDefinition in triggerDefs)
				{
					eAlertTriggerType alertTriggerType = alertTriggerDefinition.GetAlertTriggerType();
					bool flag2 = dictionary2.ContainsKey(alertTriggerType);
					if (!flag2)
					{
						AlertDefAttribute alertTriggerAttribute = alertTriggerDefinition.GetType().GetAlertTriggerAttribute();
						string text = ((alertTriggerAttribute != null) ? alertTriggerAttribute.AlertTriggerFunctionClassName : null);
						try
						{
							Type type = Type.GetType("TechnoPro.Common.Core.AlertTrigger.AlertTriggerFunctions." + text);
							IAlertTriggerFunction alertTriggerFunction = (IAlertTriggerFunction)Activator.CreateInstance(type, new object[] { managers });
							dictionary2.Add(alertTriggerType, alertTriggerFunction);
						}
						catch (Exception ex)
						{
							CWLogger.Logger.Error("AlertTriggerManager:GetTriggerFunctions:Can'tGetAlertTriggerFunction:type={0}:ealerttriggertype={1}", (alertTriggerDefinition != null) ? alertTriggerDefinition.GetType().ToString() : null, alertTriggerType.ToString());
						}
					}
				}
				dictionary = dictionary2;
			}
			return dictionary;
		}

		// Token: 0x0600101D RID: 4125 RVA: 0x00075A7C File Offset: 0x00073C7C
		private static IDictionary<eAlertTriggerType, IAlertTriggerFunction> GetTriggerFunctions(AlertTriggerHelperManagers managers, IAlertTriggerDefinitionBase[] triggerDefs)
		{
			bool flag = triggerDefs == null || triggerDefs.Length < 1;
			IDictionary<eAlertTriggerType, IAlertTriggerFunction> dictionary;
			if (flag)
			{
				dictionary = new Dictionary<eAlertTriggerType, IAlertTriggerFunction>();
			}
			else
			{
				Dictionary<eAlertTriggerType, IAlertTriggerFunction> dictionary2 = new Dictionary<eAlertTriggerType, IAlertTriggerFunction>();
				int i = 0;
				while (i < triggerDefs.Length)
				{
					IAlertTriggerDefinitionBase alertTriggerDefinitionBase = triggerDefs[i];
					eAlertTriggerType eAlertTriggerType = eAlertTriggerType.Unknown;
					try
					{
						eAlertTriggerType = alertTriggerDefinitionBase.GetAlertTriggerType();
						bool flag2 = dictionary2.ContainsKey(eAlertTriggerType);
						if (!flag2)
						{
							AlertDefAttribute alertTriggerAttribute = alertTriggerDefinitionBase.GetType().GetAlertTriggerAttribute();
							string text = ((alertTriggerAttribute != null) ? alertTriggerAttribute.AlertTriggerFunctionClassName : null);
							Type type = Type.GetType("TechnoPro.Common.Core.AlertTrigger.AlertTriggerFunctions." + text);
							IAlertTriggerFunction alertTriggerFunction = (IAlertTriggerFunction)Activator.CreateInstance(type, new object[] { managers });
							dictionary2.Add(eAlertTriggerType, alertTriggerFunction);
						}
					}
					catch (Exception ex)
					{
						CWLogger.Logger.Error("AlertTriggerManager:GetTriggerFunctions:Can'tGetAlertTriggerFunction:type={0}:ealerttriggertype={1}:err={2}", (alertTriggerDefinitionBase != null) ? alertTriggerDefinitionBase.GetType().ToString() : null, eAlertTriggerType.ToString(), ex.ToString());
					}
					IL_00E9:
					i++;
					continue;
					goto IL_00E9;
				}
				dictionary = dictionary2;
			}
			return dictionary;
		}

		// Token: 0x0600101E RID: 4126 RVA: 0x00075B98 File Offset: 0x00073D98
		public IAlertTriggerDefinition[] GetAlertTriggersForCurrentUser()
		{
			AlertTriggerManager.<>c__DisplayClass8_0 CS$<>8__locals1 = new AlertTriggerManager.<>c__DisplayClass8_0();
			IOldUserSettingManager oldUserSettingManager = new OldUserSettingManager(this.OpContext);
			bool settingValue_Bool = oldUserSettingManager.GetSettingValue_Bool(this.OpContext.WhoAmI, eSettingCode.SETTING_AlertsDisabled, false);
			bool flag = settingValue_Bool;
			IAlertTriggerDefinition[] array;
			if (flag)
			{
				array = null;
			}
			else
			{
				UserDatabaseCacheStorageManager userDatabaseCacheStorageManager = new UserDatabaseCacheStorageManager(this.OpContext.TenantId);
				IAlertTriggerDefinition[] array2 = userDatabaseCacheStorageManager[this.OpContext.WhoAmI, "AlertTriggers"] as IAlertTriggerDefinition[];
				bool flag2 = array2 != null;
				if (flag2)
				{
					array = array2;
				}
				else
				{
					string text = (oldUserSettingManager.GetSettingValue_String(this.OpContext.WhoAmI, eSettingCode.SETTING_AlertsCode, false) ?? "").Trim();
					AlertTriggerDefinitionBase[] array3 = text.DeSerializeAlertTriggers();
					AlertTriggerHelperManagers alertTriggerHelperManagers = new AlertTriggerHelperManagers(this.OpContext);
					AlertTriggerManager.<>c__DisplayClass8_0 CS$<>8__locals2 = CS$<>8__locals1;
					AlertTriggerHelperManagers alertTriggerHelperManagers2 = alertTriggerHelperManagers;
					IAlertTriggerDefinitionBase[] array4 = array3;
					CS$<>8__locals2.functions = AlertTriggerManager.GetTriggerFunctions(alertTriggerHelperManagers2, array4 ?? new IAlertTriggerDefinitionBase[0]);
					List<IAlertTriggerDefinition> list = (from baseTrigger in array3
						let baseTriggerType = baseTrigger.GetAlertTriggerType()
						where CS$<>8__locals1.functions.ContainsKey(baseTriggerType)
						select CS$<>8__locals1.functions[baseTriggerType].ConvertAlertTriggerDefBaseToAlertTriggerDef(baseTrigger)).ToList<IAlertTriggerDefinition>();
					bool settingValue = alertTriggerHelperManagers.WebSettingManager.GetSettingValue<bool>(Setting.REQUIREDSESSIONFORM_RequiredFormsEnabled);
					bool flag3 = settingValue;
					if (flag3)
					{
						string settingValue2 = alertTriggerHelperManagers.WebSettingManager.GetSettingValue<string>(Setting.REQUIREDSESSIONFORM_RequiredFormInfos);
						RequiredSessionFormItem[] array5 = settingValue2.RequiredSessionsFormItemFromXml() ?? new RequiredSessionFormItem[0];
						List<RequiredSessionFormItem> list2 = array5.Where<RequiredSessionFormItem>((RequiredSessionFormItem g) => !g.Disabled).ToList<RequiredSessionFormItem>();
						bool flag4 = list2.Count > 0;
						if (flag4)
						{
							List<AlertTriggerDefinitionRequiredSessionForm> list3 = list2.Select<RequiredSessionFormItem, AlertTriggerDefinitionRequiredSessionForm>((RequiredSessionFormItem g) => new AlertTriggerDefinitionRequiredSessionForm
							{
								OrderNum = 99999999,
								IsDisabled = false,
								RequiredSessionFormRule = g
							}).ToList<AlertTriggerDefinitionRequiredSessionForm>();
							list.AddRange(list3);
							array2 = list.ToArray();
						}
					}
					userDatabaseCacheStorageManager.Insert(this.OpContext.WhoAmI, "AlertTriggers", array2 ?? list.ToArray());
					list.Sort(delegate(IAlertTriggerDefinition g1, IAlertTriggerDefinition g2)
					{
						int num = g1.GetAlertTriggerType().CompareTo(g2.GetAlertTriggerType());
						return (num != 0) ? num : g1.OrderNum.CompareTo(g2.OrderNum);
					});
					array = list.ToArray();
				}
			}
			return array;
		}

		// Token: 0x0600101F RID: 4127 RVA: 0x00075DE8 File Offset: 0x00073FE8
		public AlertTriggerForUserSet CheckForTriggerAlerts(int studentPersonId)
		{
			bool flag = studentPersonId < 1;
			AlertTriggerForUserSet alertTriggerForUserSet;
			if (flag)
			{
				alertTriggerForUserSet = null;
			}
			else
			{
				IAlertTriggerDefinition[] alertTriggersForCurrentUser = this.GetAlertTriggersForCurrentUser();
				bool flag2 = alertTriggersForCurrentUser == null || alertTriggersForCurrentUser.Length < 1;
				if (flag2)
				{
					alertTriggerForUserSet = null;
				}
				else
				{
					AlertTriggerHelperManagers alertTriggerHelperManagers = new AlertTriggerHelperManagers(this.OpContext);
					IDictionary<eAlertTriggerType, IAlertTriggerFunction> triggerFunctions = AlertTriggerManager.GetTriggerFunctions(alertTriggerHelperManagers, alertTriggersForCurrentUser ?? new IAlertTriggerDefinition[0]);
					List<AlertTriggerForUserGroup> list = new List<AlertTriggerForUserGroup>();
					int i = 0;
					while (i < alertTriggersForCurrentUser.Length)
					{
						IAlertTriggerDefinition alertTriggerDefinition = alertTriggersForCurrentUser[i];
						eAlertTriggerType alertTriggerType = alertTriggerDefinition.GetAlertTriggerType();
						bool flag3 = !triggerFunctions.ContainsKey(alertTriggerType);
						if (!flag3)
						{
							IAlertTriggerFunction alertTriggerFunction = triggerFunctions[alertTriggerType];
							int j;
							for (j = i + 1; j < alertTriggersForCurrentUser.Length; j++)
							{
								IAlertTriggerDefinition alertTriggerDefinition2 = alertTriggersForCurrentUser[j];
								eAlertTriggerType alertTriggerType2 = alertTriggerDefinition2.GetAlertTriggerType();
								bool flag4 = alertTriggerType2 != alertTriggerType;
								if (flag4)
								{
									break;
								}
							}
							AlertTriggerForUser[] array = alertTriggerFunction.CheckForTriggerAlerts(alertTriggersForCurrentUser.GetRangeByIndices<IAlertTriggerDefinition>(i, j - 1), studentPersonId);
							i = j;
							bool flag5 = array == null || array.Length < 1;
							if (!flag5)
							{
								list.Add(new AlertTriggerForUserGroup
								{
									TriggerType = alertTriggerType,
									Triggers = array
								});
							}
						}
					}
					alertTriggerForUserSet = new AlertTriggerForUserSet
					{
						StudentPersonId = studentPersonId,
						AlertTriggerGroups = list.ToArray()
					};
				}
			}
			return alertTriggerForUserSet;
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x00075F44 File Offset: 0x00074144
		public bool AllowedToBookAppointmentForStudent(int studentPersonId)
		{
			AlertTriggerForUserSet alertTriggerForUserSet = this.CheckForTriggerAlerts(studentPersonId);
			return alertTriggerForUserSet != null && !alertTriggerForUserSet.GetDontAllowAppointmentBooking();
		}
	}
}
