using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using ClockWorkLogger;
using TechnoPro.Common.Core.Adapters;
using TechnoPro.Common.Core.DynamicForms;
using TechnoPro.Common.Core.People;
using TechnoPro.Common.Core.Reports;
using TechnoPro.Common.Core.Settings;
using TechnoPro.Common.DAO.DataSync;
using TechnoPro.Common.DAO.Impl.DataSync;
using TechnoPro.Common.ICore.DataSync;
using TechnoPro.Common.ICore.DynamicForms;
using TechnoPro.Common.ICore.People;
using TechnoPro.Common.ICore.Reports;
using TechnoPro.Common.ICore.Settings;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.DataSync;
using TechnoPro.Common.Public.Entities.DataSync.DataSyncData;
using TechnoPro.Common.Public.Entities.DynamicForms;
using TechnoPro.Common.Public.Entities.DynamicForms.DynamicDataItem;
using TechnoPro.Common.Public.Entities.DynamicForms.DynamicDataItem.DynamicDataItemImplementation;
using TechnoPro.Common.Public.Entities.OperationContexts;
using TechnoPro.Common.Public.Entities.People;
using TechnoPro.Common.Public.Entities.Reports;
using TechnoPro.Common.Public.Entities.Reports.RunReportResults;
using TechnoPro.Common.Public.Entities.Settings;
using TechnoPro.Common.Public.Exceptions.InvalidParameters;
using TechnoPro.Common.TextFormat.Adapters;

namespace TechnoPro.Common.Core.DataSync
{
	// Token: 0x0200010F RID: 271
	public class DataSyncDataManager : IDataSyncDataManager, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x06000B1C RID: 2844 RVA: 0x00048FD0 File Offset: 0x000471D0
		public DataSyncDataManager(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000B1D RID: 2845 RVA: 0x00048FE2 File Offset: 0x000471E2
		// (set) Token: 0x06000B1E RID: 2846 RVA: 0x00048FEA File Offset: 0x000471EA
		public OperationContext OpContext { get; set; }

		// Token: 0x06000B1F RID: 2847 RVA: 0x00048FF4 File Offset: 0x000471F4
		private bool SaveClockWorkData(int pid, DataSyncDataItemBase item, DataSyncMapperItemBase mapper, DataSyncDataWorkingData workingData)
		{
			IDynamicFieldManager dynamicFieldManager = new DynamicFieldManager(this.OpContext);
			DynamicField dynamicField = dynamicFieldManager.LoadFieldByControlId(mapper.ControlId);
			object obj = null;
			bool flag = true;
			eControlCode controlCode = dynamicField.ControlCode;
			bool flag2 = controlCode == eControlCode.DropList && dynamicField.Setting3 != 0;
			if (flag2)
			{
			}
			eControlCode controlCode2 = dynamicField.ControlCode;
			eControlCode eControlCode = controlCode2;
			if (eControlCode <= eControlCode.RadioGroup)
			{
				switch (eControlCode)
				{
				case eControlCode.TextBox:
				{
					DataSyncDataItemString dataSyncDataItemString = item.ConvertTo<DataSyncDataItemString>();
					bool flag3 = string.IsNullOrEmpty(dataSyncDataItemString.Text);
					if (flag3)
					{
						flag = false;
					}
					else
					{
						obj = dataSyncDataItemString.Text;
					}
					goto IL_0399;
				}
				case eControlCode.CheckBox:
				{
					DataSyncDataItemBool dataSyncDataItemBool = item.ConvertTo<DataSyncDataItemBool>();
					bool flag4 = dataSyncDataItemBool.Checked == null || !dataSyncDataItemBool.Checked.Value;
					if (flag4)
					{
						flag = false;
					}
					else
					{
						obj = dataSyncDataItemBool.Checked.Value;
					}
					goto IL_0399;
				}
				case eControlCode.DropList:
				{
					DataSyncDataItemString dataSyncDataItemString2 = item.ConvertTo<DataSyncDataItemString>();
					string dropListText = (dataSyncDataItemString2.Text ?? "").Trim();
					bool flag5 = dropListText.Length < 1;
					if (flag5)
					{
						flag = false;
					}
					else
					{
						List<DynamicListItem> list = (workingData.LookupLists.ContainsKey(dynamicField.Setting1) ? workingData.LookupLists[dynamicField.Setting1] : null);
						bool flag6 = list != null;
						if (flag6)
						{
							DynamicListItem dynamicListItem = list.FirstOrDefault<DynamicListItem>((DynamicListItem g) => (g.LookupText ?? "").Equals(dropListText, StringComparison.OrdinalIgnoreCase));
							bool flag7 = dynamicListItem != null;
							if (flag7)
							{
								obj = dynamicListItem.LookupListId;
							}
							else
							{
								flag = false;
							}
						}
						else
						{
							flag = false;
						}
					}
					goto IL_0399;
				}
				case eControlCode.RadioButton:
				case eControlCode.Label:
					break;
				case eControlCode.Date:
				{
					DataSyncDataItemDateTime dataSyncDataItemDateTime = item.ConvertTo<DataSyncDataItemDateTime>();
					bool flag8 = dataSyncDataItemDateTime.DateTimeValue == null || dataSyncDataItemDateTime.DateTimeValue.Value == DateTime.MinValue;
					if (flag8)
					{
						flag = false;
					}
					else
					{
						obj = dataSyncDataItemDateTime.DateTimeValue.Value;
					}
					goto IL_0399;
				}
				default:
					if (eControlCode == eControlCode.RadioGroup)
					{
						DataSyncDataItemString dataSyncDataItemString3 = item.ConvertTo<DataSyncDataItemString>();
						string itemRadioText = (dataSyncDataItemString3.Text ?? "").Trim();
						bool flag9 = itemRadioText.Length < 1;
						if (flag9)
						{
							flag = false;
						}
						else
						{
							List<DynamicListItem> list2 = (workingData.LookupLists.ContainsKey(dynamicField.Setting1) ? workingData.LookupLists[dynamicField.Setting1] : null);
							bool flag10 = list2 != null;
							if (flag10)
							{
								DynamicListItem dynamicListItem2 = list2.FirstOrDefault<DynamicListItem>((DynamicListItem g) => (g.LookupText ?? "").Equals(itemRadioText, StringComparison.OrdinalIgnoreCase));
								bool flag11 = dynamicListItem2 != null;
								if (flag11)
								{
									obj = dynamicListItem2.LookupListId;
								}
								else
								{
									flag = false;
								}
							}
							else
							{
								flag = false;
							}
						}
						goto IL_0399;
					}
					break;
				}
			}
			else
			{
				if (eControlCode == eControlCode.Picture)
				{
					DataSyncDataItemBinaryData dataSyncDataItemBinaryData = item.ConvertTo<DataSyncDataItemBinaryData>();
					bool flag12 = dataSyncDataItemBinaryData.BinaryData == null;
					if (flag12)
					{
						flag = false;
					}
					else
					{
						obj = dataSyncDataItemBinaryData.BinaryData;
					}
					goto IL_0399;
				}
				if (eControlCode == eControlCode.TableControl)
				{
					DataSyncDataItemString dataSyncDataItemString4 = item.ConvertTo<DataSyncDataItemString>();
					string text = (dataSyncDataItemString4.Text ?? "").Trim();
					bool flag13 = text.Length < 1;
					if (flag13)
					{
						flag = false;
					}
					else
					{
						obj = text;
					}
					goto IL_0399;
				}
				if (eControlCode == eControlCode.RtfTextBox)
				{
					DataSyncDataItemString dataSyncDataItemString5 = item.ConvertTo<DataSyncDataItemString>();
					string text2 = (dataSyncDataItemString5.Text ?? "").Trim();
					bool flag14 = text2.Length < 1;
					if (flag14)
					{
						flag = false;
					}
					else
					{
						obj = text2.ConvertPlainTextToRtf();
					}
					goto IL_0399;
				}
			}
			throw new NotImplementedException();
			IL_0399:
			bool flag15 = !flag;
			bool flag16;
			if (flag15)
			{
				flag16 = false;
			}
			else
			{
				DynamicData dynamicData = new DynamicData
				{
					Field = dynamicField,
					Value = obj
				};
				IDynamicDataManager dynamicDataManager = new DynamicDataManager(this.OpContext);
				dynamicDataManager.SaveData(new DynamicDataContext
				{
					PrimaryId = pid
				}, new List<DynamicData> { dynamicData }, eDynamicFormType.PerStudent);
				flag16 = true;
			}
			return flag16;
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x000493F8 File Offset: 0x000475F8
		private IList<DataSyncMapperItemBase> LoadMappings(IList<DataSyncDataMappingBasic> basicMappings)
		{
			bool flag = basicMappings == null;
			IList<DataSyncMapperItemBase> list;
			if (flag)
			{
				list = new List<DataSyncMapperItemBase>();
			}
			else
			{
				List<int> list2 = basicMappings.Select<DataSyncDataMappingBasic, int>((DataSyncDataMappingBasic g) => g.ControlId).ToList<int>();
				IDynamicFieldManager dynamicFieldManager = new DynamicFieldManager(this.OpContext);
				List<DynamicField> list3 = dynamicFieldManager.LoadFieldsByControlIds(list2);
				List<DataSyncMapperItemBase> list4 = new List<DataSyncMapperItemBase>();
				using (IEnumerator<DataSyncDataMappingBasic> enumerator = basicMappings.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						DataSyncDataMappingBasic basicMapping = enumerator.Current;
						DynamicField dynamicField = list3.FirstOrDefault<DynamicField>((DynamicField g) => g.ControlId == basicMapping.ControlId);
						bool flag2 = dynamicField == null;
						if (!flag2)
						{
							bool flag3 = dynamicField.ControlCode == eControlCode.TableControl;
							if (flag3)
							{
								List<DataSyncMapperItemBase> list5 = list4;
								DataSyncMapperItemList dataSyncMapperItemList = new DataSyncMapperItemList();
								dataSyncMapperItemList.ControlId = basicMapping.ControlId;
								dataSyncMapperItemList.ControlCaption = dynamicField.ControlCaption;
								dataSyncMapperItemList.ControlCode = dynamicField.ControlCode;
								dataSyncMapperItemList.ExternalFieldNames = (from g in basicMapping.ExternalColumnNames.Trim().Split(new char[] { ',' })
									select g.Trim() into h
									where h.Length > 0
									select h).ToArray<string>();
								list5.Add(dataSyncMapperItemList);
							}
							else
							{
								list4.Add(new DataSyncMapperItemStandard
								{
									ControlId = basicMapping.ControlId,
									ControlCaption = dynamicField.ControlCaption,
									ControlCode = dynamicField.ControlCode,
									ExternalFieldName = basicMapping.ExternalColumnNames.Trim()
								});
							}
						}
					}
				}
				DynamicField dynamicField2 = dynamicFieldManager.LoadFieldByName("LastDataSync") ?? dynamicFieldManager.LoadFieldByName("Last Data Sync");
				bool flag4 = dynamicField2 != null;
				if (flag4)
				{
					list4.Add(new DataSyncMapperItemStandard
					{
						ControlId = dynamicField2.ControlId,
						ControlCaption = dynamicField2.ControlCaption,
						ControlCode = dynamicField2.ControlCode,
						ExternalFieldName = "now"
					});
				}
				list = list4;
			}
			return list;
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x00049674 File Offset: 0x00047874
		private bool CheckForNameChange(BasicPerson clockworkStudent, BasicPerson externalStudent)
		{
			string text = (clockworkStudent.FirstName ?? "").Trim();
			string text2 = (clockworkStudent.LastName ?? "").Trim();
			string text3 = (clockworkStudent.MiddleName ?? "").Trim();
			string text4 = (externalStudent.FirstName ?? "").Trim();
			string text5 = (externalStudent.LastName ?? "").Trim();
			string text6 = (externalStudent.MiddleName ?? "").Trim();
			bool flag = !string.IsNullOrEmpty(text4) && text != text4;
			bool flag2 = !string.IsNullOrEmpty(text5) && text2 != text5;
			bool flag3 = text3 != text6;
			int personId = clockworkStudent.PersonId;
			return flag || flag2 || flag3;
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x0004974C File Offset: 0x0004794C
		private IList<DataSyncDataItemJob> MakeAJobPlan(IList<DataSyncDataLoadedItem> externalDataItems, IList<DataSyncDataLoadedItem> clockWorkDataItems)
		{
			List<DataSyncDataItemJob> list = new List<DataSyncDataItemJob>();
			using (IEnumerator<DataSyncDataLoadedItem> enumerator = externalDataItems.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					DataSyncDataLoadedItem externalDataItem = enumerator.Current;
					DataSyncDataItemJob dataSyncDataItemJob = new DataSyncDataItemJob
					{
						DataItem = externalDataItem.DataItem,
						MapperItem = externalDataItem.MapperItem
					};
					bool flag = !externalDataItem.DataItem.HasValue;
					if (flag)
					{
						dataSyncDataItemJob.ChangeAction = eDataSyncDataItemChangeStatus.DoNothing;
						list.Add(dataSyncDataItemJob);
					}
					else
					{
						DataSyncDataLoadedItem dataSyncDataLoadedItem = clockWorkDataItems.FirstOrDefault<DataSyncDataLoadedItem>((DataSyncDataLoadedItem g) => g.MapperItem.ControlId == externalDataItem.MapperItem.ControlId);
						bool flag2 = dataSyncDataLoadedItem == null;
						if (flag2)
						{
							dataSyncDataItemJob.ChangeAction = eDataSyncDataItemChangeStatus.Add;
						}
						else
						{
							dataSyncDataItemJob.ChangeAction = (dataSyncDataLoadedItem.DataItem.Equals(externalDataItem.DataItem) ? eDataSyncDataItemChangeStatus.DoNothing : eDataSyncDataItemChangeStatus.Update);
						}
						list.Add(dataSyncDataItemJob);
					}
				}
			}
			return list;
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x0004985C File Offset: 0x00047A5C
		private IList<DataSyncDataItemResult> RunDataSyncActions(int pid, IList<DataSyncDataItemJob> jobs, DataSyncDataWorkingData workingData)
		{
			List<DataSyncDataItemResult> list = new List<DataSyncDataItemResult>();
			foreach (DataSyncDataItemJob dataSyncDataItemJob in jobs)
			{
				switch (dataSyncDataItemJob.ChangeAction)
				{
				case eDataSyncDataItemChangeStatus.DoNothing:
					break;
				case eDataSyncDataItemChangeStatus.Update:
					this.SaveClockWorkData(pid, dataSyncDataItemJob.DataItem, dataSyncDataItemJob.MapperItem, workingData);
					list.Add(new DataSyncDataItemResult
					{
						ResultStatus = eDataSyncDataItemStatus.Successful,
						ChangeStatus = dataSyncDataItemJob.ChangeAction,
						ExternalData = dataSyncDataItemJob.DataItem
					});
					break;
				case eDataSyncDataItemChangeStatus.Delete:
					goto IL_00D3;
				case eDataSyncDataItemChangeStatus.Add:
					this.SaveClockWorkData(pid, dataSyncDataItemJob.DataItem, dataSyncDataItemJob.MapperItem, workingData);
					list.Add(new DataSyncDataItemResult
					{
						ResultStatus = eDataSyncDataItemStatus.Successful,
						ChangeStatus = dataSyncDataItemJob.ChangeAction,
						ExternalData = dataSyncDataItemJob.DataItem
					});
					break;
				default:
					goto IL_00D3;
				}
				continue;
				IL_00D3:
				list.Add(new DataSyncDataItemResult
				{
					ResultStatus = eDataSyncDataItemStatus.Failed,
					ChangeStatus = dataSyncDataItemJob.ChangeAction,
					ExternalData = dataSyncDataItemJob.DataItem,
					ResultMessage = "Not supported"
				});
			}
			return list;
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x000499B4 File Offset: 0x00047BB4
		private DataSyncDataManager.DataSyncDataLoadedItemResult GetClockWorkDataValue(DataSyncMapperItemBase mapping, IDynamicDataSerializableItem dataItem)
		{
			eControlCode? eControlCode;
			if (dataItem == null)
			{
				eControlCode = null;
			}
			else
			{
				DynamicField field = dataItem.Field;
				eControlCode = ((field != null) ? new eControlCode?(field.ControlCode) : null);
			}
			eControlCode? eControlCode2 = eControlCode;
			eControlCode valueOrDefault = eControlCode2.GetValueOrDefault();
			eControlCode eControlCode3 = valueOrDefault;
			eControlCode eControlCode4 = eControlCode3;
			if (eControlCode4 <= eControlCode.RadioGroup)
			{
				switch (eControlCode4)
				{
				case eControlCode.TextBox:
				{
					DynamicDataItemTextbox dynamicDataItemTextbox = dataItem as DynamicDataItemTextbox;
					DataSyncDataManager.DataSyncDataLoadedItemResult dataSyncDataLoadedItemResult;
					if (dynamicDataItemTextbox != null)
					{
						bool flag = true;
						DataSyncDataLoadedItem dataSyncDataLoadedItem;
						if ((dynamicDataItemTextbox.Value ?? "").Trim().Length <= 0)
						{
							dataSyncDataLoadedItem = null;
						}
						else
						{
							DataSyncDataLoadedItem dataSyncDataLoadedItem2 = new DataSyncDataLoadedItem();
							dataSyncDataLoadedItem2.MapperItem = mapping;
							dataSyncDataLoadedItem = dataSyncDataLoadedItem2;
							dataSyncDataLoadedItem2.DataItem = new DataSyncDataItemString(dynamicDataItemTextbox.Value);
						}
						dataSyncDataLoadedItemResult = new DataSyncDataManager.DataSyncDataLoadedItemResult(flag, dataSyncDataLoadedItem);
					}
					else
					{
						dataSyncDataLoadedItemResult = new DataSyncDataManager.DataSyncDataLoadedItemResult("Expected type is DynamicDataItemTextbox;Actual type is " + dataItem.GetType().ToString());
					}
					return dataSyncDataLoadedItemResult;
				}
				case eControlCode.CheckBox:
				{
					DynamicDataItemCheckbox dynamicDataItemCheckbox = dataItem as DynamicDataItemCheckbox;
					DataSyncDataManager.DataSyncDataLoadedItemResult dataSyncDataLoadedItemResult2;
					if (dynamicDataItemCheckbox != null)
					{
						bool flag2 = true;
						DynamicDataItemBool value = dynamicDataItemCheckbox.Value;
						DataSyncDataLoadedItem dataSyncDataLoadedItem3;
						if (value == null || !value.IsChecked)
						{
							dataSyncDataLoadedItem3 = null;
						}
						else
						{
							DataSyncDataLoadedItem dataSyncDataLoadedItem4 = new DataSyncDataLoadedItem();
							dataSyncDataLoadedItem4.MapperItem = mapping;
							dataSyncDataLoadedItem3 = dataSyncDataLoadedItem4;
							dataSyncDataLoadedItem4.DataItem = new DataSyncDataItemBool(new bool?(dynamicDataItemCheckbox.Value.IsChecked));
						}
						dataSyncDataLoadedItemResult2 = new DataSyncDataManager.DataSyncDataLoadedItemResult(flag2, dataSyncDataLoadedItem3);
					}
					else
					{
						dataSyncDataLoadedItemResult2 = new DataSyncDataManager.DataSyncDataLoadedItemResult("Expected type is DynamicDataItemCheckbox;Actual type is " + dataItem.GetType().ToString());
					}
					return dataSyncDataLoadedItemResult2;
				}
				case eControlCode.DropList:
				{
					bool flag3 = dataItem.Field.Setting3 == 0;
					if (flag3)
					{
						DynamicDataItemDropListGeneral dynamicDataItemDropListGeneral = dataItem as DynamicDataItemDropListGeneral;
						DataSyncDataManager.DataSyncDataLoadedItemResult dataSyncDataLoadedItemResult3;
						if (dynamicDataItemDropListGeneral != null)
						{
							bool flag4 = true;
							DynamicDataItemListItem value2 = dynamicDataItemDropListGeneral.Value;
							DataSyncDataLoadedItem dataSyncDataLoadedItem5;
							if ((((value2 != null) ? value2.Title : null) ?? "").Trim().Length <= 0)
							{
								dataSyncDataLoadedItem5 = null;
							}
							else
							{
								DataSyncDataLoadedItem dataSyncDataLoadedItem6 = new DataSyncDataLoadedItem();
								dataSyncDataLoadedItem6.MapperItem = mapping;
								dataSyncDataLoadedItem5 = dataSyncDataLoadedItem6;
								dataSyncDataLoadedItem6.DataItem = new DataSyncDataItemString(dynamicDataItemDropListGeneral.Value.Title);
							}
							dataSyncDataLoadedItemResult3 = new DataSyncDataManager.DataSyncDataLoadedItemResult(flag4, dataSyncDataLoadedItem5);
						}
						else
						{
							dataSyncDataLoadedItemResult3 = new DataSyncDataManager.DataSyncDataLoadedItemResult("Expected type is DynamicDataItemDropListGeneral;Actual type is " + dataItem.GetType().ToString());
						}
						return dataSyncDataLoadedItemResult3;
					}
					DynamicDataItemTextbox dynamicDataItemTextbox2 = dataItem as DynamicDataItemTextbox;
					DataSyncDataManager.DataSyncDataLoadedItemResult dataSyncDataLoadedItemResult4;
					if (dynamicDataItemTextbox2 != null)
					{
						bool flag5 = true;
						DataSyncDataLoadedItem dataSyncDataLoadedItem7;
						if ((dynamicDataItemTextbox2.Value ?? "").Trim().Length <= 0)
						{
							dataSyncDataLoadedItem7 = null;
						}
						else
						{
							DataSyncDataLoadedItem dataSyncDataLoadedItem8 = new DataSyncDataLoadedItem();
							dataSyncDataLoadedItem8.MapperItem = mapping;
							dataSyncDataLoadedItem7 = dataSyncDataLoadedItem8;
							dataSyncDataLoadedItem8.DataItem = new DataSyncDataItemString(dynamicDataItemTextbox2.Value);
						}
						dataSyncDataLoadedItemResult4 = new DataSyncDataManager.DataSyncDataLoadedItemResult(flag5, dataSyncDataLoadedItem7);
					}
					else
					{
						dataSyncDataLoadedItemResult4 = new DataSyncDataManager.DataSyncDataLoadedItemResult("Expected type is DynamicDataItemTextbox;Actual type is " + dataItem.GetType().ToString());
					}
					return dataSyncDataLoadedItemResult4;
				}
				case eControlCode.RadioButton:
				case eControlCode.Label:
					break;
				case eControlCode.Date:
				{
					DynamicDataItemDateValue dynamicDataItemDateValue = dataItem as DynamicDataItemDateValue;
					DataSyncDataManager.DataSyncDataLoadedItemResult dataSyncDataLoadedItemResult5;
					if (dynamicDataItemDateValue != null)
					{
						bool flag6 = true;
						DataSyncDataLoadedItem dataSyncDataLoadedItem9;
						if (dynamicDataItemDateValue.Value == null)
						{
							dataSyncDataLoadedItem9 = null;
						}
						else
						{
							DataSyncDataLoadedItem dataSyncDataLoadedItem10 = new DataSyncDataLoadedItem();
							dataSyncDataLoadedItem10.MapperItem = mapping;
							dataSyncDataLoadedItem9 = dataSyncDataLoadedItem10;
							dataSyncDataLoadedItem10.DataItem = new DataSyncDataItemDateTime(new DateTime?(dynamicDataItemDateValue.Value.Value));
						}
						dataSyncDataLoadedItemResult5 = new DataSyncDataManager.DataSyncDataLoadedItemResult(flag6, dataSyncDataLoadedItem9);
					}
					else
					{
						dataSyncDataLoadedItemResult5 = new DataSyncDataManager.DataSyncDataLoadedItemResult("Expected type is DynamicDataItemDateValue;Actual type is " + dataItem.GetType().ToString());
					}
					return dataSyncDataLoadedItemResult5;
				}
				default:
					if (eControlCode4 == eControlCode.RadioGroup)
					{
						DynamicDataItemRadioButtonGroup dynamicDataItemRadioButtonGroup = dataItem as DynamicDataItemRadioButtonGroup;
						DataSyncDataManager.DataSyncDataLoadedItemResult dataSyncDataLoadedItemResult6;
						if (dynamicDataItemRadioButtonGroup != null)
						{
							bool flag7 = true;
							DynamicDataItemListItem value3 = dynamicDataItemRadioButtonGroup.Value;
							DataSyncDataLoadedItem dataSyncDataLoadedItem11;
							if ((((value3 != null) ? value3.Title : null) ?? "").Trim().Length <= 0)
							{
								dataSyncDataLoadedItem11 = null;
							}
							else
							{
								DataSyncDataLoadedItem dataSyncDataLoadedItem12 = new DataSyncDataLoadedItem();
								dataSyncDataLoadedItem12.MapperItem = mapping;
								dataSyncDataLoadedItem11 = dataSyncDataLoadedItem12;
								dataSyncDataLoadedItem12.DataItem = new DataSyncDataItemString(dynamicDataItemRadioButtonGroup.Value.Title);
							}
							dataSyncDataLoadedItemResult6 = new DataSyncDataManager.DataSyncDataLoadedItemResult(flag7, dataSyncDataLoadedItem11);
						}
						else
						{
							dataSyncDataLoadedItemResult6 = new DataSyncDataManager.DataSyncDataLoadedItemResult("Expected type is DynamicDataItemRadioButtonGroup;Actual type is " + dataItem.GetType().ToString());
						}
						return dataSyncDataLoadedItemResult6;
					}
					break;
				}
			}
			else
			{
				if (eControlCode4 == eControlCode.Picture)
				{
					DynamicDataItemPicture dynamicDataItemPicture = dataItem as DynamicDataItemPicture;
					DataSyncDataManager.DataSyncDataLoadedItemResult dataSyncDataLoadedItemResult7;
					if (dynamicDataItemPicture != null)
					{
						bool flag8 = true;
						DataSyncDataLoadedItem dataSyncDataLoadedItem13;
						if (dynamicDataItemPicture.Value != null && dynamicDataItemPicture.Value.Length >= 1)
						{
							dataSyncDataLoadedItem13 = null;
						}
						else
						{
							DataSyncDataLoadedItem dataSyncDataLoadedItem14 = new DataSyncDataLoadedItem();
							dataSyncDataLoadedItem14.MapperItem = mapping;
							dataSyncDataLoadedItem13 = dataSyncDataLoadedItem14;
							dataSyncDataLoadedItem14.DataItem = new DataSyncDataItemBinaryData(dynamicDataItemPicture.Value);
						}
						dataSyncDataLoadedItemResult7 = new DataSyncDataManager.DataSyncDataLoadedItemResult(flag8, dataSyncDataLoadedItem13);
					}
					else
					{
						dataSyncDataLoadedItemResult7 = new DataSyncDataManager.DataSyncDataLoadedItemResult("Expected type is DynamicDataItemPicture;Actual type is " + dataItem.GetType().ToString());
					}
					return dataSyncDataLoadedItemResult7;
				}
				if (eControlCode4 != eControlCode.TableControl)
				{
					if (eControlCode4 == eControlCode.RtfTextBox)
					{
						DynamicDataItemRichTextbox dynamicDataItemRichTextbox = dataItem as DynamicDataItemRichTextbox;
						string text = (((dynamicDataItemRichTextbox != null) ? dynamicDataItemRichTextbox.Value : null) ?? "").Trim();
						DataSyncDataManager.DataSyncDataLoadedItemResult dataSyncDataLoadedItemResult8;
						if (dynamicDataItemRichTextbox != null)
						{
							bool flag9 = true;
							DataSyncDataLoadedItem dataSyncDataLoadedItem15;
							if (text.Length <= 0)
							{
								dataSyncDataLoadedItem15 = null;
							}
							else
							{
								DataSyncDataLoadedItem dataSyncDataLoadedItem16 = new DataSyncDataLoadedItem();
								dataSyncDataLoadedItem16.MapperItem = mapping;
								dataSyncDataLoadedItem15 = dataSyncDataLoadedItem16;
								dataSyncDataLoadedItem16.DataItem = new DataSyncDataItemString(text.ConvertRtfToPlainText());
							}
							dataSyncDataLoadedItemResult8 = new DataSyncDataManager.DataSyncDataLoadedItemResult(flag9, dataSyncDataLoadedItem15);
						}
						else
						{
							dataSyncDataLoadedItemResult8 = new DataSyncDataManager.DataSyncDataLoadedItemResult("Expected type is DynamicDataItemRichTextbox;Actual type is " + dataItem.GetType().ToString());
						}
						return dataSyncDataLoadedItemResult8;
					}
				}
				else
				{
					DynamicDataItemListView dynamicDataItemListView = dataItem as DynamicDataItemListView;
					bool flag10 = dynamicDataItemListView == null;
					if (flag10)
					{
						return new DataSyncDataManager.DataSyncDataLoadedItemResult("Expected type is DynamicDataItemListView;Actual type is " + dataItem.GetType().ToString());
					}
					IList<DynamicDataItemListRow> list = dynamicDataItemListView.Value ?? new List<DynamicDataItemListRow>();
					throw new NotImplementedException();
				}
			}
			return new DataSyncDataManager.DataSyncDataLoadedItemResult("ControlCode not supported: " + valueOrDefault.ToString());
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x00049EA8 File Offset: 0x000480A8
		private IList<DataSyncDataLoadedItem> LoadClockWorkItems(int pid, IList<DataSyncMapperItemBase> mappings)
		{
			IDynamicDataManager dynamicDataManager = new DynamicDataManager(this.OpContext);
			IDynamicDataManager dynamicDataManager2 = dynamicDataManager;
			DynamicDataContext dynamicDataContext = new DynamicDataContext();
			dynamicDataContext.PrimaryId = pid;
			IList<IDynamicDataSerializableItem> list = dynamicDataManager2.LoadDynamicDataItemsByControlIds(dynamicDataContext, mappings.Select<DataSyncMapperItemBase, int>((DataSyncMapperItemBase g) => g.ControlId).Distinct<int>().ToList<int>(), eDynamicFormType.PerStudent);
			List<DataSyncDataLoadedItem> list2 = new List<DataSyncDataLoadedItem>();
			using (IEnumerator<DataSyncMapperItemBase> enumerator = mappings.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					DataSyncMapperItemBase mapping = enumerator.Current;
					IDynamicDataSerializableItem dynamicDataSerializableItem = list.FirstOrDefault<IDynamicDataSerializableItem>((IDynamicDataSerializableItem g) => g.Field.ControlId == mapping.ControlId);
					bool flag = dynamicDataSerializableItem == null;
					if (!flag)
					{
						DataSyncDataManager.DataSyncDataLoadedItemResult clockWorkDataValue = this.GetClockWorkDataValue(mapping, dynamicDataSerializableItem);
						bool flag2 = !clockWorkDataValue.WasSuccessful;
						if (!flag2)
						{
							bool flag3 = clockWorkDataValue.DataSyncItem != null;
							if (flag3)
							{
								list2.Add(clockWorkDataValue.DataSyncItem);
							}
						}
					}
				}
			}
			return list2;
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x00049FC0 File Offset: 0x000481C0
		private BasicPerson LookupStudent(string snum)
		{
			IPeopleManager peopleManager = new PeopleManager(this.OpContext);
			PersonBase personBase = peopleManager.LoadPersonByStudentNumber(snum);
			bool flag = personBase == null;
			BasicPerson basicPerson;
			if (flag)
			{
				basicPerson = null;
			}
			else
			{
				basicPerson = new BasicPerson
				{
					FirstName = personBase.FirstName,
					MiddleName = personBase.MiddleName,
					LastName = personBase.LastName,
					PersonId = personBase.PersonId,
					StudentNumber = personBase.Student_no
				};
			}
			return basicPerson;
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x0004A038 File Offset: 0x00048238
		private BasicPerson ExtractStudent(DataColumnCollection columns, DataRow dr)
		{
			bool flag = !columns.Contains("student_no") || !columns.Contains("firstname") || !columns.Contains("lastname");
			BasicPerson basicPerson;
			if (flag)
			{
				basicPerson = null;
			}
			else
			{
				basicPerson = new BasicPerson
				{
					StudentNumber = dr["student_no"].ToString().ToUpper().Trim(),
					FirstName = dr["firstname"].ToString().Trim(),
					MiddleName = (columns.Contains("middlename") ? dr["middlename"].ToString().Trim() : string.Empty),
					LastName = dr["lastname"].ToString().Trim()
				};
			}
			return basicPerson;
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x0004A110 File Offset: 0x00048310
		private IList<DataSyncDataLoadedItem> ExtractExternalData(IList<DataSyncMapperItemBase> mappings, DataColumnCollection columns, IList<DataRow> drs)
		{
			List<DataSyncDataLoadedItem> list = new List<DataSyncDataLoadedItem>();
			DataRow dataRow = drs[0];
			foreach (DataSyncMapperItemBase dataSyncMapperItemBase in mappings)
			{
				bool flag = dataSyncMapperItemBase is DataSyncMapperItemStandard;
				if (flag)
				{
					DataSyncMapperItemStandard dataSyncMapperItemStandard = (DataSyncMapperItemStandard)dataSyncMapperItemBase;
					int num = columns.IndexOf(dataSyncMapperItemStandard.ExternalFieldName ?? "");
					bool flag2 = num >= 0;
					if (flag2)
					{
						Type type = columns[num].DataType;
						object obj = dataRow[num];
						bool flag3 = type != typeof(byte[]);
						if (flag3)
						{
							type = typeof(string);
							obj = ((obj is DBNull) ? null : obj.ToString().Trim());
						}
						DataSyncDataItemBase dataSyncDataItemBase = DataSyncDataItemFactory.CreateDataSyncDataItem(type, obj);
						list.Add(new DataSyncDataLoadedItem
						{
							DataItem = dataSyncDataItemBase,
							MapperItem = dataSyncMapperItemBase
						});
					}
				}
				else
				{
					bool flag4 = dataSyncMapperItemBase is DataSyncMapperItemList;
					if (flag4)
					{
						DataSyncMapperItemList dataSyncMapperItemList = (DataSyncMapperItemList)dataSyncMapperItemBase;
					}
				}
			}
			return list;
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x0004A254 File Offset: 0x00048454
		private DataSyncDataWorkingData LoadDataSyncWorkingData()
		{
			IDataSyncInfoManager dataSyncInfoManager = new DataSyncInfoManager(this.OpContext);
			DataSyncInfo dataSyncInfo = dataSyncInfoManager.LoadDataSyncInfo();
			IReportManager reportManager = new ReportManager(this.OpContext);
			Report report = reportManager.LoadReport(dataSyncInfo.ImportStudentDataReportId);
			ReportFunction reportFunction;
			if (report == null)
			{
				reportFunction = null;
			}
			else
			{
				List<ReportFunction> functions = report.Functions;
				if (functions == null)
				{
					reportFunction = null;
				}
				else
				{
					reportFunction = functions.FirstOrDefault<ReportFunction>((ReportFunction g) => g.FunctionCode == eFunctionType.Import_User_Data);
				}
			}
			ReportFunction reportFunction2 = reportFunction;
			string text = ((reportFunction2 != null) ? reportFunction2.GetDefaultFunctionParameter() : null) ?? "";
			List<DataSyncDataMappingBasic> list = new List<DataSyncDataMappingBasic>();
			bool flag = text.Length > 0;
			if (flag)
			{
				using (StringReader stringReader = new StringReader(text))
				{
					string text2;
					while ((text2 = stringReader.ReadLine()) != null)
					{
						int num = text2.IndexOf('=');
						bool flag2 = num > 0 && num < text2.Length - 1;
						if (flag2)
						{
							string text3 = text2.Substring(0, num).Trim();
							string text4 = text2.Substring(num + 1).Trim();
							int num2;
							bool flag3 = !int.TryParse(text3, out num2);
							if (flag3)
							{
								num2 = 0;
							}
							bool flag4 = num2 > 0 && text4.Length > 0;
							if (flag4)
							{
								list.Add(new DataSyncDataMappingBasic
								{
									ControlId = num2,
									ExternalColumnNames = text4
								});
							}
						}
					}
				}
			}
			IList<DataSyncMapperItemBase> list2 = this.LoadMappings(list);
			List<int> list3 = list2.Select<DataSyncMapperItemBase, int>((DataSyncMapperItemBase g) => g.ControlId).Distinct<int>().ToList<int>();
			IDynamicFieldManager dynamicFieldManager = new DynamicFieldManager(this.OpContext);
			List<DynamicField> list4 = dynamicFieldManager.LoadFieldsByControlIds(list3);
			List<DynamicField> list5 = list4.Where<DynamicField>((DynamicField g) => g.ControlCode == eControlCode.DropList && g.Setting3 == 0).ToList<DynamicField>();
			List<int> list6 = list5.Select<DynamicField, int>((DynamicField g) => g.Setting1).Distinct<int>().ToList<int>();
			IEnumerable<DynamicField> enumerable = list4.Where<DynamicField>((DynamicField g) => g.ControlCode == eControlCode.RadioGroup);
			List<int> list7 = enumerable.Select<DynamicField, int>((DynamicField g) => g.Setting1).Distinct<int>().ToList<int>();
			List<int> list8 = list6.Concat<int>(list7).Distinct<int>().ToList<int>();
			Dictionary<int, List<DynamicListItem>> dictionary = new Dictionary<int, List<DynamicListItem>>();
			foreach (int num3 in list8)
			{
				bool flag5 = num3 < 1 || dictionary.ContainsKey(num3);
				if (!flag5)
				{
					List<DynamicListItem> list9 = dynamicFieldManager.LoadListItems(num3);
					bool flag6 = list9 == null;
					if (!flag6)
					{
						dictionary.Add(num3, list9);
					}
				}
			}
			return new DataSyncDataWorkingData
			{
				ImportUserDataReportId = dataSyncInfo.ImportStudentDataReportId,
				Mappings = list2,
				Fields = list4,
				LookupLists = dictionary
			};
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x0004A5B0 File Offset: 0x000487B0
		private DataSyncDataResult DataSyncData(string studentNumber, DataTable t, DataSyncDataWorkingData workingData)
		{
			IList<DataSyncMapperItemBase> mappings = workingData.Mappings;
			string snum = (studentNumber ?? "").Trim().ToUpper();
			bool flag = snum.Length < 1;
			if (flag)
			{
				throw new InvalidParameterIdException("Empty student number");
			}
			List<DataRow> list = (from DataRow dr in t.Rows
				where dr["student_no"].ToString().Trim().ToUpper() == snum
				select dr).ToList<DataRow>();
			bool flag2 = list.Count < 1;
			DataSyncDataResult dataSyncDataResult;
			if (flag2)
			{
				dataSyncDataResult = new DataSyncDataResult
				{
					ResultStatus = eDataSyncDataStatus.SuccessfulNoData
				};
			}
			else
			{
				DataColumnCollection columns = t.Columns;
				BasicPerson basicPerson = this.ExtractStudent(columns, list[0]);
				bool flag3 = basicPerson == null;
				if (flag3)
				{
					dataSyncDataResult = new DataSyncDataResult
					{
						ResultStatus = eDataSyncDataStatus.Failed,
						ResultMessage = "Failed to extract student name and number"
					};
				}
				else
				{
					BasicPerson basicPerson2 = this.LookupStudent(snum);
					bool flag4 = basicPerson2 == null || basicPerson2.PersonId < 1;
					if (flag4)
					{
						dataSyncDataResult = new DataSyncDataResult
						{
							ResultStatus = eDataSyncDataStatus.FailedStudentNotInClockWork
						};
					}
					else
					{
						int personId = basicPerson2.PersonId;
						bool flag5 = this.CheckForNameChange(basicPerson2, basicPerson);
						bool flag6 = !t.Columns.Contains("now");
						if (flag6)
						{
							t.Columns.Add("now", typeof(DateTime));
							DateTime now = DateTime.Now;
							foreach (object obj in t.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								dataRow["now"] = now;
							}
						}
						IList<DataSyncDataLoadedItem> list2 = this.ExtractExternalData(mappings, columns, list);
						IList<DataSyncDataLoadedItem> list3 = this.LoadClockWorkItems(personId, mappings);
						IList<DataSyncDataItemJob> list4 = this.MakeAJobPlan(list2, list3);
						IList<DataSyncDataItemResult> list5 = this.RunDataSyncActions(personId, list4, workingData);
						dataSyncDataResult = new DataSyncDataResult
						{
							ResultStatus = eDataSyncDataStatus.Successful,
							ExternalStudentInfo = basicPerson,
							UpdatedName = flag5,
							ItemResults = list5
						};
					}
				}
			}
			return dataSyncDataResult;
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x0004A7D8 File Offset: 0x000489D8
		public void DataSyncDataLegacy(string studentNumber)
		{
			this.DataSyncIntakeData(studentNumber, true);
			IDataSyncInfoManager dataSyncInfoManager = new DataSyncInfoManager(this.OpContext);
			DataSyncInfo dataSyncInfo = dataSyncInfoManager.LoadDataSyncInfo();
			int importStudentDataReportId = dataSyncInfo.ImportStudentDataReportId;
			bool flag = importStudentDataReportId < 1;
			if (!flag)
			{
				IReportManager reportManager = new ReportManager(this.OpContext);
				ReportParameter[] array = new ReportParameter[]
				{
					new ReportParameter
					{
						Name = "studentno",
						Value = studentNumber
					},
					new ReportParameter
					{
						Name = "student_no",
						Value = studentNumber
					}
				}.ToArray<ReportParameter>();
				reportManager.ExecuteReport2(importStudentDataReportId, array);
			}
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x0004A870 File Offset: 0x00048A70
		public void DataSyncIntakeData(string studentNumber, bool deleteIntakeEntry = true)
		{
			IWebSettingManager webSettingManager = new WebSettingManager(new SettingsOperationContext(this.OpContext));
			int settingValue = webSettingManager.GetSettingValue<int>(Setting.INTAKE_FormNum);
			bool flag = settingValue > 0;
			if (flag)
			{
				CWLogger.Logger.Info("DataSyncDataManager.DataSyncIntakeData:Executing import-intake-data");
				try
				{
					IPeopleManager peopleManager = new PeopleManager(this.OpContext);
					PersonBase personBase = ((studentNumber.Length > 0) ? peopleManager.LoadPersonByStudentNumber(studentNumber) : null);
					bool flag2 = personBase != null && personBase.PersonId > 0;
					if (flag2)
					{
						IDataSyncInfoDAO dataSyncInfoDAO = new DataSyncInfoDAO(this.OpContext);
						dataSyncInfoDAO.DataSyncIntakeData(personBase.PersonId, personBase.Student_no, settingValue, deleteIntakeEntry);
					}
				}
				catch (Exception ex)
				{
					CWLogger.Logger.Error("DataSyncDataManager.DataSyncIntakeData:ImportIntakeData:Error={0}", ex.ToString());
				}
			}
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x0004A948 File Offset: 0x00048B48
		public DataSyncDataResult DataSyncData(string studentNumber, DataTable t)
		{
			DataSyncDataWorkingData dataSyncDataWorkingData = this.LoadDataSyncWorkingData();
			return this.DataSyncData(studentNumber, t, dataSyncDataWorkingData);
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x0004A96C File Offset: 0x00048B6C
		public BatchDataSyncDataResult DataSyncBatchDataAndCourses(IList<string> studentNumbers)
		{
			DataSyncDataWorkingData dataSyncDataWorkingData = this.LoadDataSyncWorkingData();
			Dictionary<string, eDataSyncDataItemStatus> dictionary = new Dictionary<string, eDataSyncDataItemStatus>();
			IReportManager reportManager = new ReportManager(this.OpContext);
			foreach (string text in studentNumbers)
			{
				ReportParameter[] array = new ReportParameter[]
				{
					new ReportParameter
					{
						Name = "studentno",
						Value = text
					},
					new ReportParameter
					{
						Name = "student_no",
						Value = text
					}
				}.ToArray<ReportParameter>();
				RunReportResult runReportResult = reportManager.ExecuteReport2(dataSyncDataWorkingData.ImportUserDataReportId, new eFunctionType[] { eFunctionType.Import_User_Data }.ToList<eFunctionType>(), array);
				RunFunctionData primaryData = runReportResult.PrimaryData;
				DataTable dataTable = ((primaryData != null) ? primaryData.Table : null);
				DataSyncDataResult dataSyncDataResult = this.DataSyncData(text, dataTable);
				bool flag = dataSyncDataResult.ResultStatus == eDataSyncDataStatus.Successful || dataSyncDataResult.ResultStatus == eDataSyncDataStatus.SuccessfulNoData;
				if (flag)
				{
					dictionary.Add(text, eDataSyncDataItemStatus.Successful);
				}
				else
				{
					dictionary.Add(text, eDataSyncDataItemStatus.Failed);
				}
			}
			return new BatchDataSyncDataResult
			{
				BatchResults = dictionary
			};
		}

		// Token: 0x02000331 RID: 817
		internal class DataSyncDataLoadedItemResult
		{
			// Token: 0x060016AF RID: 5807 RVA: 0x0000672B File Offset: 0x0000492B
			public DataSyncDataLoadedItemResult()
			{
			}

			// Token: 0x060016B0 RID: 5808 RVA: 0x00089855 File Offset: 0x00087A55
			public DataSyncDataLoadedItemResult(bool wasSuccessful, DataSyncDataLoadedItem dataItem)
			{
				this.DataSyncItem = dataItem;
				this.WasSuccessful = true;
			}

			// Token: 0x060016B1 RID: 5809 RVA: 0x0008986F File Offset: 0x00087A6F
			public DataSyncDataLoadedItemResult(string errorMessage)
			{
				this.WasSuccessful = false;
				this.ErrorMessage = errorMessage;
			}

			// Token: 0x1700028A RID: 650
			// (get) Token: 0x060016B2 RID: 5810 RVA: 0x00089889 File Offset: 0x00087A89
			// (set) Token: 0x060016B3 RID: 5811 RVA: 0x00089891 File Offset: 0x00087A91
			public DataSyncDataLoadedItem DataSyncItem { get; set; }

			// Token: 0x1700028B RID: 651
			// (get) Token: 0x060016B4 RID: 5812 RVA: 0x0008989A File Offset: 0x00087A9A
			// (set) Token: 0x060016B5 RID: 5813 RVA: 0x000898A2 File Offset: 0x00087AA2
			public bool WasSuccessful { get; set; }

			// Token: 0x1700028C RID: 652
			// (get) Token: 0x060016B6 RID: 5814 RVA: 0x000898AB File Offset: 0x00087AAB
			// (set) Token: 0x060016B7 RID: 5815 RVA: 0x000898B3 File Offset: 0x00087AB3
			public string ErrorMessage { get; set; }
		}
	}
}
