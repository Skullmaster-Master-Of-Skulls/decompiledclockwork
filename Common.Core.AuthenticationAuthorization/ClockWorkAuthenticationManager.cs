using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using ClockWorkLogger;
using TechnoPro.Common.Core.Authentication;
using TechnoPro.Common.Core.AuthenticationADFS;
using TechnoPro.Common.Core.AuthenticationCAS;
using TechnoPro.Common.Core.DynamicForms;
using TechnoPro.Common.Core.Ldap;
using TechnoPro.Common.Core.LookupCourses;
using TechnoPro.Common.Core.Notetaking;
using TechnoPro.Common.Core.People;
using TechnoPro.Common.Core.Reports;
using TechnoPro.Common.Core.Settings;
using TechnoPro.Common.ICore.Authentication;
using TechnoPro.Common.ICore.DynamicForms;
using TechnoPro.Common.ICore.LookupCourses;
using TechnoPro.Common.ICore.Membership;
using TechnoPro.Common.ICore.Notetaking;
using TechnoPro.Common.ICore.People;
using TechnoPro.Common.ICore.Reports;
using TechnoPro.Common.ICore.Settings;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.Adapters;
using TechnoPro.Common.Public.Entities.Authentication;
using TechnoPro.Common.Public.Entities.Authentication.ADFS;
using TechnoPro.Common.Public.Entities.Authentication.Authentication;
using TechnoPro.Common.Public.Entities.Authentication.Authentication.AuthenticationParameter;
using TechnoPro.Common.Public.Entities.Authentication.Authorization;
using TechnoPro.Common.Public.Entities.Caching;
using TechnoPro.Common.Public.Entities.DynamicForms;
using TechnoPro.Common.Public.Entities.LookupCourses;
using TechnoPro.Common.Public.Entities.Membership;
using TechnoPro.Common.Public.Entities.Notetaking;
using TechnoPro.Common.Public.Entities.OperationContexts;
using TechnoPro.Common.Public.Entities.People;
using TechnoPro.Common.Public.Entities.Reports;
using TechnoPro.Common.Public.Entities.Reports.RunReportResults;
using TechnoPro.Common.Public.Entities.Settings;
using TechnoPro.Common.Security.Hashing;
using TechnoPro.Common.Security.Saml;
using TechnoPro.Common.Security.Saml.Adapters;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.Common.Core.AuthenticationAuthorization
{
	// Token: 0x02000002 RID: 2
	public class ClockWorkAuthenticationManager : IClockWorkAuthenticationManager, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public ClockWorkAuthenticationManager(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002062 File Offset: 0x00000262
		// (set) Token: 0x06000003 RID: 3 RVA: 0x0000206A File Offset: 0x0000026A
		public OperationContext OpContext { get; set; }

		// Token: 0x06000004 RID: 4 RVA: 0x00002074 File Offset: 0x00000274
		private string UserToString(ClockWorkUser user)
		{
			bool flag = user == null;
			string text;
			if (flag)
			{
				text = "NULL";
			}
			else
			{
				text = string.Format("Username={0}:pid={1}:nid={2}:iid={3}:alt={4}:snum={5}", new object[]
				{
					user.Username ?? "NULL",
					user.ClockWorkPid.ToString(),
					user.ClockWorkNid.ToString(),
					user.ClockWorkIid.ToString(),
					user.ClockWorkAltContactId.ToString(),
					user.StudentNumber ?? "NULL"
				});
			}
			return text;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002110 File Offset: 0x00000310
		private AlternateContact LookupAuthenticatedAltContactInClockWork(AuthorizationContextItem AltContactContext, ExternalUserInfo externalUserInfo, bool VerboseLogging, string usernameToCheckWith)
		{
			bool flag = AltContactContext.IsDisabled || externalUserInfo.IsExternalUserInfoEmpty();
			AlternateContact alternateContact;
			if (flag)
			{
				alternateContact = null;
			}
			else
			{
				string text = (externalUserInfo.UserName ?? "").Trim();
				string text2 = (externalUserInfo.Email ?? "").Trim();
				string text3 = (externalUserInfo.StudentNumber ?? "").Trim();
				IAlternateContactManager alternateContactManager = new AlternateContactManager(this.OpContext);
				eLookupMethod lookupMethod = AltContactContext.LookupMethod;
				eLookupMethod eLookupMethod = lookupMethod;
				if (eLookupMethod != eLookupMethod.ByStudentNumberOrEmployeeId)
				{
					if (eLookupMethod != eLookupMethod.ByEmail)
					{
						if (eLookupMethod != eLookupMethod.ByCustomField)
						{
							bool flag2 = text.Length > 0;
							if (flag2)
							{
								return alternateContactManager.LoadAlternateContactByUsername(text);
							}
						}
						else
						{
							CWLogger.Logger.Error("ClockWorkAuthenticationManager:LookupAuthenticatedAltContactInClockWork:LookupMethod=ByCustomField is not supported for alt contact");
						}
					}
					else
					{
						AlternateContact alternateContact2 = ((text2.Length > 0) ? alternateContactManager.LoadAlternateContactByEmail(text2) : null);
						bool flag3 = alternateContact2 != null;
						if (flag3)
						{
							return alternateContact2;
						}
						bool flag4 = text.Length > 0;
						if (flag4)
						{
							return alternateContactManager.LoadAlternateContactByEmail(text);
						}
					}
				}
				else
				{
					AlternateContact alternateContact3 = ((text3.Length > 0) ? alternateContactManager.LoadAlternateContactByEmployeeId(text3) : null);
					bool flag5 = alternateContact3 != null;
					if (flag5)
					{
						return alternateContact3;
					}
					bool flag6 = text.Length > 0;
					if (flag6)
					{
						return alternateContactManager.LoadAlternateContactByEmployeeId(text);
					}
				}
				alternateContact = null;
			}
			return alternateContact;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002268 File Offset: 0x00000468
		private LookupInstructor LookupAuthenticatedInstructorInClockWork(AuthorizationContextItem InstructorContext, ExternalUserInfo externalUserInfo, bool VerboseLogging, string usernameToCheckWith)
		{
			bool flag = InstructorContext.IsDisabled || externalUserInfo.IsExternalUserInfoEmpty();
			LookupInstructor lookupInstructor;
			if (flag)
			{
				lookupInstructor = null;
			}
			else
			{
				string text = (externalUserInfo.Email ?? "").Trim();
				string text2 = (externalUserInfo.StudentNumber ?? "").Trim();
				ILookupInstructorManager lookupInstructorManager = new LookupInstructorManager(this.OpContext);
				eLookupMethod lookupMethod = InstructorContext.LookupMethod;
				eLookupMethod eLookupMethod = lookupMethod;
				if (eLookupMethod != eLookupMethod.ByStudentNumberOrEmployeeId)
				{
					if (eLookupMethod != eLookupMethod.ByEmail)
					{
						if (eLookupMethod != eLookupMethod.ByCustomField)
						{
							bool flag2 = usernameToCheckWith.Length > 0;
							if (flag2)
							{
								return lookupInstructorManager.LoadInstructorByUsername(usernameToCheckWith);
							}
						}
						else
						{
							CWLogger.Logger.Error("ClockWorkAuthenticationManager:LookupAuthenticatedInstructorInClockWork:LookupMethod=ByCustomField is not supported for instructors");
						}
					}
					else
					{
						LookupInstructor lookupInstructor2 = ((text.Length > 0) ? lookupInstructorManager.LoadInstructorByEmail(text) : null);
						bool flag3 = lookupInstructor2 != null;
						if (flag3)
						{
							return lookupInstructor2;
						}
						bool flag4 = usernameToCheckWith.Length > 0;
						if (flag4)
						{
							return lookupInstructorManager.LoadInstructorByEmail(usernameToCheckWith);
						}
					}
				}
				else
				{
					LookupInstructor lookupInstructor3 = ((text2.Length > 0) ? lookupInstructorManager.LoadInstructorByEmployeeId(text2) : null);
					bool flag5 = lookupInstructor3 != null;
					if (flag5)
					{
						return lookupInstructor3;
					}
					bool flag6 = usernameToCheckWith.Length > 0;
					if (flag6)
					{
						return lookupInstructorManager.LoadInstructorByEmployeeId(usernameToCheckWith);
					}
				}
				lookupInstructor = null;
			}
			return lookupInstructor;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000023B4 File Offset: 0x000005B4
		private NotetakerBase LookupAuthenticatedNotetakerInClockWork(AuthorizationContextItem NotetakerContext, ExternalUserInfo externalUserInfo, bool VerboseLogging, string usernameToCheckWith)
		{
			bool flag = NotetakerContext.IsDisabled || externalUserInfo.IsExternalUserInfoEmpty();
			NotetakerBase notetakerBase;
			if (flag)
			{
				notetakerBase = null;
			}
			else
			{
				string text = (externalUserInfo.Email ?? "").Trim();
				string text2 = (externalUserInfo.StudentNumber ?? "").Trim();
				if (VerboseLogging)
				{
					CWLogger.Logger.Trace("Common.Core.AuthenticationAuthorization.ClockWorkAuthenticationManager.LookupAuthenticatedNotetakerInClockWork:Start:username={0}:snum={1}:email={2}:lookupmethod={3}", new object[]
					{
						text2,
						usernameToCheckWith,
						text,
						NotetakerContext.LookupMethod.ToString()
					});
				}
				INotetakingManager notetakingManager = new NotetakingManager(this.OpContext);
				eLookupMethod lookupMethod = NotetakerContext.LookupMethod;
				eLookupMethod eLookupMethod = lookupMethod;
				if (eLookupMethod != eLookupMethod.ByStudentNumberOrEmployeeId)
				{
					if (eLookupMethod != eLookupMethod.ByEmail)
					{
						if (eLookupMethod != eLookupMethod.ByCustomField)
						{
							NotetakerBase notetakerBase2 = ((usernameToCheckWith.Length > 0) ? notetakingManager.LoadNotetakerBaseByUsername(usernameToCheckWith) : null);
							if (VerboseLogging)
							{
								CWLogger.Logger.Trace("Common.Core.AuthenticationAuthorization.ClockWorkAuthenticationManager.LookupAuthenticatedNotetakerInClockWork:ByUsername:username={0}:res={1}", usernameToCheckWith, (notetakerBase2 == null) ? "NULL" : notetakerBase2.ServiceProviderId.ToString());
							}
							bool flag2 = notetakerBase2 != null;
							if (flag2)
							{
								return notetakerBase2;
							}
						}
						else
						{
							CWLogger.Logger.Error("ClockWorkAuthenticationManager:LoadAuthenticatedNotetakerInClockWork:LookupMethod=ByCustomField is not supported for notetakers");
						}
					}
					else
					{
						NotetakerBase notetakerBase3 = ((text.Length > 0) ? notetakingManager.LoadNotetakerBaseByEmail(text) : null);
						bool flag3 = notetakerBase3 != null;
						if (flag3)
						{
							return notetakerBase3;
						}
						bool flag4 = usernameToCheckWith.Length > 0;
						if (flag4)
						{
							return notetakingManager.LoadNotetakerBaseByEmail(usernameToCheckWith);
						}
					}
				}
				else
				{
					NotetakerBase notetakerBase4 = ((text2.Length > 0) ? notetakingManager.LoadNotetakerBaseByStudentNumber(text2) : null);
					if (VerboseLogging)
					{
						CWLogger.Logger.Trace("Common.Core.AuthenticationAuthorization.ClockWorkAuthenticationManager.LookupAuthenticatedNotetakerInClockWork:BySnum:snum={0}:res={1}", text2, ((notetakerBase4 != null) ? notetakerBase4.ServiceProviderId.ToString() : null) ?? "NULL");
					}
					bool flag5 = notetakerBase4 != null;
					if (flag5)
					{
						return notetakerBase4;
					}
					bool flag6 = usernameToCheckWith.Length > 0;
					if (flag6)
					{
						return notetakingManager.LoadNotetakerBaseByStudentNumber(usernameToCheckWith);
					}
				}
				notetakerBase = null;
			}
			return notetakerBase;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000025C8 File Offset: 0x000007C8
		private PersonBase LookupAuthenticatedStudentInClockWork(AuthorizationContextItem StudentContext, ExternalUserInfo externalUserInfo, bool VerboseLogging, string usernameToCheckWith)
		{
			bool flag = StudentContext.IsDisabled || externalUserInfo.IsExternalUserInfoEmpty();
			PersonBase personBase;
			if (flag)
			{
				personBase = null;
			}
			else
			{
				string text = (externalUserInfo.Email ?? "").Trim();
				string text2 = (externalUserInfo.StudentNumber ?? "").Trim();
				eLookupMethod lookupMethod = StudentContext.LookupMethod;
				eLookupMethod eLookupMethod = lookupMethod;
				if (eLookupMethod != eLookupMethod.ByUsername)
				{
					if (eLookupMethod != eLookupMethod.ByEmail)
					{
						if (eLookupMethod != eLookupMethod.ByCustomField)
						{
							IPeopleManager peopleManager = new PeopleManager(this.OpContext);
							PersonBase personBase2 = ((text2.Length < 1) ? null : peopleManager.LoadPersonByStudentNumber(text2));
							CWLogger.Logger.Debug("ClockWorkAuthenticationManager:LookupAuthenticatedStudentInClockWork:Snum={0}:usernameToCheckWith={1}:resPid={2}", text2, usernameToCheckWith, ((personBase2 != null) ? personBase2.PersonId.ToString() : null) ?? "NULL");
							bool flag2 = personBase2 != null;
							if (flag2)
							{
								return personBase2;
							}
							bool flag3 = usernameToCheckWith.Length > 0;
							if (flag3)
							{
								return peopleManager.LoadPersonByStudentNumber(usernameToCheckWith);
							}
							goto IL_0281;
						}
					}
					else
					{
						IStudentCommonInfoManager studentCommonInfoManager = new StudentCommonInfoManager(this.OpContext);
						PersonBase personBase3 = ((text.Length < 1) ? null : studentCommonInfoManager.LoadStudentByEmailAddress(text));
						bool flag4 = personBase3 != null;
						if (flag4)
						{
							return personBase3;
						}
						bool flag5 = usernameToCheckWith.Length > 0;
						if (flag5)
						{
							return studentCommonInfoManager.LoadStudentByEmailAddress(usernameToCheckWith);
						}
						goto IL_0281;
					}
				}
				bool flag6 = usernameToCheckWith.Length < 1;
				if (flag6)
				{
					CWLogger.Logger.Error("ClockWorkAuthenticationManager:LookupAuthenticatedStudentInClockWork:LookupMethod={0}:Missing username", StudentContext.LookupMethod.ToString());
				}
				else
				{
					bool flag7 = StudentContext.LookupMethodCid > 0;
					if (flag7)
					{
						ICacheStorageManager cacheStorageManager = ObjectFactory.Resolve<ICacheStorageManager>();
						DynamicField dynamicField = (DynamicField)cacheStorageManager[eServerCacheItemType.uWebAuthenticationCustomFieldStudent];
						bool flag8 = dynamicField == null;
						if (flag8)
						{
							IDynamicFieldManager dynamicFieldManager = new DynamicFieldManager(this.OpContext);
							dynamicField = dynamicFieldManager.LoadFieldByControlId(StudentContext.LookupMethodCid);
							cacheStorageManager.Insert(eServerCacheItemType.uWebAuthenticationCustomFieldStudent, dynamicField, TimeSpan.FromMinutes(60.0));
						}
						bool flag9 = dynamicField != null;
						if (flag9)
						{
							IDynamicDataManager dynamicDataManager = new DynamicDataManager(this.OpContext);
							IList<PersonBase> list = dynamicDataManager.LoadStudentByDataItem(eDynamicFormType.PerStudent, dynamicField, usernameToCheckWith);
							bool flag10 = list == null || list.Count < 1;
							if (flag10)
							{
								return null;
							}
							return list[0];
						}
					}
					else
					{
						CWLogger.Logger.Error("ClockWorkAuthenticationManager:LookupAuthenticatedStudentInClockWork:LookupMethod={0}:MissingLookupMethodCid", StudentContext.LookupMethod.ToString());
					}
				}
				IL_0281:
				personBase = null;
			}
			return personBase;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000285C File Offset: 0x00000A5C
		private PersonBase LookupAuthenticatedStaffInClockWork(AuthorizationContextItem StaffContext, ExternalUserInfo externalUserInfo, bool VerboseLogging, string usernameToCheckWith)
		{
			bool flag = StaffContext.IsDisabled || externalUserInfo.IsExternalUserInfoEmpty();
			PersonBase personBase;
			if (flag)
			{
				personBase = null;
			}
			else
			{
				string text = (externalUserInfo.Email ?? "").Trim();
				string text2 = (externalUserInfo.StudentNumber ?? "").Trim();
				eLookupMethod lookupMethod = StaffContext.LookupMethod;
				eLookupMethod eLookupMethod = lookupMethod;
				if (eLookupMethod != eLookupMethod.ByUsername)
				{
					if (eLookupMethod != eLookupMethod.ByEmail)
					{
						if (eLookupMethod != eLookupMethod.ByCustomField)
						{
							IPeopleManager peopleManager = new PeopleManager(this.OpContext);
							PersonBase personBase2 = ((text2.Length > 0) ? peopleManager.LoadPersonByStudentNumber(text2) : null);
							bool flag2 = personBase2 != null;
							if (flag2)
							{
								return personBase2;
							}
							bool flag3 = usernameToCheckWith.Length > 0;
							if (flag3)
							{
								personBase2 = peopleManager.LoadPersonByStudentNumber(usernameToCheckWith);
							}
							bool flag4 = personBase2 != null;
							if (flag4)
							{
								return personBase2;
							}
							CWLogger.Logger.Trace("ClockWorkAuthenticationManager:LookupAuthenticatedStaffInClockWork:FailedToLookupStaffByEmployeeId:LookupMethod={0}:username={1}", StaffContext.LookupMethod.ToString(), usernameToCheckWith ?? "NULL");
							goto IL_02EC;
						}
					}
					else
					{
						IStaffCommonInfoManager staffCommonInfoManager = new StaffCommonInfoManager(this.OpContext);
						PersonBase personBase3 = ((text.Length > 0) ? staffCommonInfoManager.LoadStaffByEmail(text) : null);
						bool flag5 = personBase3 != null;
						if (flag5)
						{
							return personBase3;
						}
						bool flag6 = usernameToCheckWith.Length > 0;
						if (flag6)
						{
							return staffCommonInfoManager.LoadStaffByEmail(usernameToCheckWith);
						}
						goto IL_02EC;
					}
				}
				bool flag7 = usernameToCheckWith.Length < 1;
				if (flag7)
				{
					CWLogger.Logger.Error("ClockWorkAuthenticationManager:LookupAuthenticatedStaffInClockWork:LookupMethod={0}:Missing username", StaffContext.LookupMethod.ToString());
				}
				else
				{
					bool flag8 = StaffContext.LookupMethodCid > 0;
					if (flag8)
					{
						ICacheStorageManager cacheStorageManager = ObjectFactory.Resolve<ICacheStorageManager>();
						DynamicField dynamicField = (DynamicField)cacheStorageManager[eServerCacheItemType.uWebAuthenticationCustomFieldStaff];
						bool flag9 = dynamicField == null;
						if (flag9)
						{
							IDynamicFieldManager dynamicFieldManager = new DynamicFieldManager(this.OpContext);
							dynamicField = dynamicFieldManager.LoadFieldByControlId(StaffContext.LookupMethodCid);
							cacheStorageManager.Insert(eServerCacheItemType.uWebAuthenticationCustomFieldStaff, dynamicField, TimeSpan.FromMinutes(60.0));
						}
						bool flag10 = dynamicField != null;
						if (flag10)
						{
							IDynamicDataManager dynamicDataManager = new DynamicDataManager(this.OpContext);
							IList<PersonBase> list = dynamicDataManager.LoadStudentByDataItem(eDynamicFormType.PerStudent, dynamicField, usernameToCheckWith);
							bool flag11 = list != null && list.Count >= 1;
							if (flag11)
							{
								return list[0];
							}
							CWLogger.Logger.Trace("Common.Core.AuthenticationAuthorization.ClockWorkAuthenticationManager.LookupAuthenticatedStaffInClockWork:Failed to locate username for staff:cid1={0}:cid2={1}:username={2}", StaffContext.LookupMethodCid.ToString(), dynamicField.ControlId.ToString(), usernameToCheckWith ?? "NULL");
							return null;
						}
						else
						{
							CWLogger.Logger.Warn("Common.Core.AuthenticationAuthorization.ClockWorkAuthenticationManager.LookupAuthenticatedStaffInClockWork:Failed to load username field:cid={0}", StaffContext.LookupMethodCid.ToString());
						}
					}
					else
					{
						CWLogger.Logger.Error("ClockWorkAuthenticationManager:LookupAuthenticatedStudentInClockWork:LookupMethod={0}:MissingLookupMethodCid", StaffContext.LookupMethod.ToString());
					}
				}
				IL_02EC:
				personBase = null;
			}
			return personBase;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002B5C File Offset: 0x00000D5C
		private string ContextToString(AuthorizationContext context)
		{
			bool flag = context == null;
			string text;
			if (flag)
			{
				text = "NULL";
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("AuthorizationContext");
				foreach (AuthorizationContextItem authorizationContextItem in context.ContextItems)
				{
					stringBuilder.AppendLine(this.AuthContextItemToString(authorizationContextItem));
				}
				text = stringBuilder.ToString();
			}
			return text;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002BE4 File Offset: 0x00000DE4
		private string AuthContextItemToString(AuthorizationContextItem item)
		{
			bool flag = item == null;
			string text;
			if (flag)
			{
				text = "NULL";
			}
			else
			{
				text = string.Concat(new string[]
				{
					"Item=",
					item.GetAuthorizationContextDisplayString(),
					";LookupMethod=",
					item.LookupMethod.ToString(),
					";LookupMethodCid=",
					item.LookupMethodCid.ToString(),
					";OrderNum=",
					item.OrderId.ToString(),
					";isDisabled=",
					item.IsDisabled.ToString()
				});
			}
			return text;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002C94 File Offset: 0x00000E94
		public PersonBase FindStudentByUserName(int Cid, string UserName)
		{
			IDynamicDataManager dynamicDataManager = new DynamicDataManager(this.OpContext);
			IDynamicFieldManager dynamicFieldManager = new DynamicFieldManager(this.OpContext);
			IList<PersonBase> list = dynamicDataManager.LoadStudentByDataItem(eDynamicFormType.PerStudent, dynamicFieldManager.LoadFieldByControlId(Cid), UserName);
			return (list == null || list.Count < 1) ? null : list[0];
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002CE4 File Offset: 0x00000EE4
		public PersonBase LoadStudentByStudentNumber(string StudentNumber)
		{
			IPeopleManager peopleManager = new PeopleManager(this.OpContext);
			return peopleManager.LoadPersonByStudentNumber(StudentNumber);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002D0C File Offset: 0x00000F0C
		public LookupInstructor LoadInstructorByUsername(string username)
		{
			ILookupInstructorManager lookupInstructorManager = new LookupInstructorManager(this.OpContext);
			return lookupInstructorManager.LoadInstructorByUsername(username);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002D34 File Offset: 0x00000F34
		public LookupInstructor LoadInstructorByEmail(string email)
		{
			ILookupInstructorManager lookupInstructorManager = new LookupInstructorManager(this.OpContext);
			return lookupInstructorManager.LoadInstructorByEmail(email);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002D5C File Offset: 0x00000F5C
		public LookupInstructor LoadInstructorByEmployeeId(string employeeId)
		{
			ILookupInstructorManager lookupInstructorManager = new LookupInstructorManager(this.OpContext);
			return lookupInstructorManager.LoadInstructorByEmployeeId(employeeId);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002D84 File Offset: 0x00000F84
		public AlternateContact LoadAlternateContactById(int AlternateContactId)
		{
			IAlternateContactManager alternateContactManager = new AlternateContactManager(this.OpContext);
			return alternateContactManager.LoadAlternateContactById(AlternateContactId);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002DAC File Offset: 0x00000FAC
		public AlternateContact LoadAlternateContactByEmployeeId(string EmployeeId)
		{
			IAlternateContactManager alternateContactManager = new AlternateContactManager(this.OpContext);
			return alternateContactManager.LoadAlternateContactByEmployeeId(EmployeeId);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002DD4 File Offset: 0x00000FD4
		public AlternateContact LoadAlternateContactByUsername(string Username)
		{
			IAlternateContactManager alternateContactManager = new AlternateContactManager(this.OpContext);
			return alternateContactManager.LoadAlternateContactByUsername(Username);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002DFC File Offset: 0x00000FFC
		public ClockWorkUser LookupAuthenticatedUserInClockWork(AuthorizationContext Context, ExternalUserInfo externalUserInfo, bool verboseLogging)
		{
			if (verboseLogging)
			{
				CWLogger.Logger.Debug("LookupAuthenticatedUserInClockWork:BeginAuthorization:Context={0}:ExternalUserInfo={1}", this.ContextToString(Context), externalUserInfo.GetExternalUserInfoDisplayString());
			}
			bool flag = Context == null || externalUserInfo.IsExternalUserInfoEmpty();
			ClockWorkUser clockWorkUser;
			if (flag)
			{
				CWLogger.Logger.Warn("LookupAuthenticatedUserInClockWork:Context is null or external user info is empty");
				clockWorkUser = null;
			}
			else
			{
				bool flag2 = Context.ContextItems == null;
				if (flag2)
				{
					Context.ContextItems = new List<AuthorizationContextItem>();
				}
				ClockWorkUser clockWorkUser2 = null;
				string text = (externalUserInfo.UserName ?? "").Trim();
				foreach (AuthorizationContextItem authorizationContextItem in Context.ContextItems)
				{
					bool flag3 = !authorizationContextItem.IsDisabled;
					if (flag3)
					{
						string text2 = (string.IsNullOrEmpty(authorizationContextItem.UsernamePostfix) ? text : (text + authorizationContextItem.UsernamePostfix.Trim()));
						eAuthorizationContextItemType contextItemType = authorizationContextItem.ContextItemType;
						eAuthorizationContextItemType eAuthorizationContextItemType = contextItemType;
						switch (eAuthorizationContextItemType)
						{
						case eAuthorizationContextItemType.Staff:
						{
							PersonBase personBase = this.LookupAuthenticatedStaffInClockWork(authorizationContextItem, externalUserInfo, verboseLogging, text2);
							bool flag4 = personBase != null;
							if (flag4)
							{
								personBase.Student_no = "";
								bool flag5 = clockWorkUser2 == null;
								if (flag5)
								{
									clockWorkUser2 = new ClockWorkUser
									{
										Username = externalUserInfo.UserName,
										StudentNumber = externalUserInfo.StudentNumber
									};
								}
								bool flag6 = clockWorkUser2.ClockWorkPid < 1;
								if (flag6)
								{
									clockWorkUser2.ClockWorkPid = personBase.PersonId;
									clockWorkUser2.StudentNumber = externalUserInfo.StudentNumber;
								}
								else
								{
									CWLogger.Logger.Warn("LookupAuthenticatedUserInClockWork:LookupStaff:ClockWorkPid={0}:StaffPid={1}:Can'tUseBoth_ChoseStudentPid", clockWorkUser2.ClockWorkPid.ToString(), personBase.PersonId.ToString());
								}
								if (verboseLogging)
								{
									CWLogger.Logger.Debug("LookupAuthenticatedUserInClockWork:staff:Found:Pid={0}", personBase.PersonId.ToString());
								}
							}
							else if (verboseLogging)
							{
								CWLogger.Logger.Debug("LookupAuthenticatedUserInClockWork:staff:FailedToLocate");
							}
							break;
						}
						case eAuthorizationContextItemType.Student:
						{
							PersonBase personBase2 = this.LookupAuthenticatedStudentInClockWork(authorizationContextItem, externalUserInfo, verboseLogging, text2);
							bool flag7 = personBase2 != null;
							if (flag7)
							{
								bool flag8 = clockWorkUser2 == null;
								if (flag8)
								{
									clockWorkUser2 = new ClockWorkUser
									{
										Username = externalUserInfo.UserName,
										StudentNumber = externalUserInfo.StudentNumber
									};
								}
								clockWorkUser2.ClockWorkPid = personBase2.PersonId;
								clockWorkUser2.StudentNumber = personBase2.Student_no;
								if (verboseLogging)
								{
									CWLogger.Logger.Debug("LookupAuthenticatedUserInClockWork:Student:Found:Pid={0}", personBase2.PersonId.ToString());
								}
							}
							else if (verboseLogging)
							{
								CWLogger.Logger.Debug("LookupAuthenticatedUserInClockWork:Student:FailedToLocate");
							}
							break;
						}
						case (eAuthorizationContextItemType)3:
							goto IL_0507;
						case eAuthorizationContextItemType.Notetaking:
						{
							NotetakerBase notetakerBase = this.LookupAuthenticatedNotetakerInClockWork(authorizationContextItem, externalUserInfo, verboseLogging, text2);
							bool flag9 = notetakerBase != null;
							if (flag9)
							{
								bool flag10 = clockWorkUser2 == null;
								if (flag10)
								{
									clockWorkUser2 = new ClockWorkUser
									{
										Username = externalUserInfo.UserName,
										StudentNumber = externalUserInfo.StudentNumber
									};
								}
								clockWorkUser2.ClockWorkNid = notetakerBase.ServiceProviderId;
								clockWorkUser2.StudentNumber = ((!string.IsNullOrEmpty(notetakerBase.Student_no)) ? notetakerBase.Student_no : externalUserInfo.StudentNumber);
								if (verboseLogging)
								{
									CWLogger.Logger.Debug("LookupAuthenticatedUserInClockWork:notetaker:Found:Nid={0}", notetakerBase.ServiceProviderId.ToString());
								}
							}
							else if (verboseLogging)
							{
								CWLogger.Logger.Debug("LookupAuthenticatedUserInClockWork:notetaker:FailedToLocate");
							}
							break;
						}
						default:
							if (eAuthorizationContextItemType != eAuthorizationContextItemType.Instructor)
							{
								if (eAuthorizationContextItemType != eAuthorizationContextItemType.AlternateContact)
								{
									goto IL_0507;
								}
								AlternateContact alternateContact = this.LookupAuthenticatedAltContactInClockWork(authorizationContextItem, externalUserInfo, verboseLogging, text2);
								bool flag11 = alternateContact != null;
								if (flag11)
								{
									bool flag12 = clockWorkUser2 == null;
									if (flag12)
									{
										clockWorkUser2 = new ClockWorkUser
										{
											Username = externalUserInfo.UserName,
											StudentNumber = externalUserInfo.StudentNumber
										};
									}
									clockWorkUser2.ClockWorkAltContactId = alternateContact.AlternateContactId;
									clockWorkUser2.StudentNumber = ((!string.IsNullOrEmpty(alternateContact.EmployeeId)) ? alternateContact.EmployeeId : externalUserInfo.StudentNumber);
									if (verboseLogging)
									{
										CWLogger.Logger.Debug("LookupAuthenticatedUserInClockWork:AltContact:Found:Pid={0}", alternateContact.AlternateContactId.ToString());
									}
								}
								else if (verboseLogging)
								{
									CWLogger.Logger.Debug("LookupAuthenticatedUserInClockWork:AltContact:FailedToLocate");
								}
							}
							else
							{
								LookupInstructor lookupInstructor = this.LookupAuthenticatedInstructorInClockWork(authorizationContextItem, externalUserInfo, verboseLogging, text2);
								bool flag13 = lookupInstructor != null;
								if (flag13)
								{
									bool flag14 = clockWorkUser2 == null;
									if (flag14)
									{
										clockWorkUser2 = new ClockWorkUser
										{
											Username = externalUserInfo.UserName,
											StudentNumber = externalUserInfo.StudentNumber
										};
									}
									clockWorkUser2.ClockWorkIid = lookupInstructor.InstructorId;
									clockWorkUser2.StudentNumber = ((!string.IsNullOrEmpty(lookupInstructor.EmployeeId)) ? lookupInstructor.EmployeeId : externalUserInfo.StudentNumber);
									if (verboseLogging)
									{
										CWLogger.Logger.Debug("LookupAuthenticatedUserInClockWork:instructor:Found:Iid={0}", lookupInstructor.InstructorId.ToString());
									}
								}
								else if (verboseLogging)
								{
									CWLogger.Logger.Debug("LookupAuthenticatedUserInClockWork:instructor:FailedToLocate:usernameToCheckWith={0}", "\"" + (text2 ?? "NULL") + "\"");
								}
							}
							break;
						}
						continue;
						IL_0507:
						CWLogger.Logger.Error("ClockWorkAuthenticationManager:Unrecognized context item type: {0}", authorizationContextItem.ContextItemType.ToString());
					}
					else if (verboseLogging)
					{
						CWLogger.Logger.Debug("Skipped {0} because it is marked as disabled.", authorizationContextItem.GetAuthorizationContextDisplayString());
					}
				}
				if (verboseLogging)
				{
					bool flag15 = clockWorkUser2 == null;
					if (flag15)
					{
						CWLogger.Logger.Trace("LookupAuthenticatedUserInClockWork:LoginFail:externalUserInfo={0}", externalUserInfo.GetExternalUserInfoDisplayString());
					}
					else
					{
						CWLogger.Logger.Trace("LookupAuthenticatedUserInClockWork:LoginSuccess:externalUserInfo={0}:User={1}", externalUserInfo.GetExternalUserInfoDisplayString(), this.UserToString(clockWorkUser2));
					}
				}
				clockWorkUser = clockWorkUser2;
			}
			return clockWorkUser;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000033E0 File Offset: 0x000015E0
		private List<ClockWorkAuthenticationManager.AuthenticationToDoItem> SetupAuthenticationToDoList(IEnumerable<AuthenticationContextItem> contextItems, string binPath, bool verboseLoggingEnabled)
		{
			List<ClockWorkAuthenticationManager.AuthenticationToDoItem> list = new List<ClockWorkAuthenticationManager.AuthenticationToDoItem>();
			IOrderedEnumerable<AuthenticationContextItem> orderedEnumerable = from g in contextItems
				where !g.IsDisabled
				orderby g.OrderId
				select g;
			foreach (AuthenticationContextItem authenticationContextItem in orderedEnumerable)
			{
				switch (authenticationContextItem.ContextItemType)
				{
				case eAuthenticationContextItemType.ClockWork:
				{
					bool flag = authenticationContextItem.Args == null;
					if (flag)
					{
						authenticationContextItem.Args = new Dictionary<string, string>();
					}
					IDictionary<string, string> args = authenticationContextItem.Args;
					bool flag2 = !args.ContainsKey("binPath");
					if (flag2)
					{
						args.Add("binPath", binPath);
					}
					list.Add(new ClockWorkAuthenticationManager.AuthenticationToDoItem(new Func<AuthenticationRequestParameters, AuthenticationResultParameters>(this.TryToAuthenticateClockWork), authenticationContextItem));
					break;
				}
				case eAuthenticationContextItemType.Ldap:
					list.Add(new ClockWorkAuthenticationManager.AuthenticationToDoItem(new Func<AuthenticationRequestParameters, AuthenticationResultParameters>(this.TryToAuthenticateLdap), authenticationContextItem));
					break;
				case eAuthenticationContextItemType.ActiveDirectory:
					list.Add(new ClockWorkAuthenticationManager.AuthenticationToDoItem(new Func<AuthenticationRequestParameters, AuthenticationResultParameters>(this.TryToAuthenticateActiveDirectory), authenticationContextItem));
					break;
				case eAuthenticationContextItemType.CAS:
					list.Add(new ClockWorkAuthenticationManager.AuthenticationToDoItem(new Func<AuthenticationRequestParameters, AuthenticationResultParameters>(this.TryToAuthenticationCAS), authenticationContextItem));
					break;
				case eAuthenticationContextItemType.Shibboleth:
					list.Add(new ClockWorkAuthenticationManager.AuthenticationToDoItem(new Func<AuthenticationRequestParameters, AuthenticationResultParameters>(this.TryToAuthenticateShibboleth), authenticationContextItem));
					break;
				case eAuthenticationContextItemType.Portal:
					list.Add(new ClockWorkAuthenticationManager.AuthenticationToDoItem(new Func<AuthenticationRequestParameters, AuthenticationResultParameters>(this.TryToAuthenticationPortalHashing), authenticationContextItem));
					break;
				case eAuthenticationContextItemType.Custom:
					goto IL_01CE;
				case eAuthenticationContextItemType.PortalGuard:
					list.Add(new ClockWorkAuthenticationManager.AuthenticationToDoItem(new Func<AuthenticationRequestParameters, AuthenticationResultParameters>(this.TryToAuthenticatePortalGuard), authenticationContextItem));
					break;
				case eAuthenticationContextItemType.Adfs:
					list.Add(new ClockWorkAuthenticationManager.AuthenticationToDoItem(new Func<AuthenticationRequestParameters, AuthenticationResultParameters>(this.TryToAuthenticateAdfs), authenticationContextItem));
					break;
				default:
					goto IL_01CE;
				}
				continue;
				IL_01CE:
				CWLogger.Logger.Warn("Common.Core.Authentication.ClockWorkAuthenticationManager:Uknown ContextitemType={0}", authenticationContextItem.ContextItemType.ToString());
			}
			return list;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00003620 File Offset: 0x00001820
		private ClockWorkAuthenticationManager.AuthenticationTodoListResult ExecuteAuthenticationTodoList(List<ClockWorkAuthenticationManager.AuthenticationToDoItem> authenticationToDoList, string username, string password, AuthenticationArgs AuthenticationArgs, bool verboseLoggingEnabled)
		{
			AuthenticationRequestParameters authenticationRequestParameters = new AuthenticationRequestParameters(username, password, AuthenticationArgs, verboseLoggingEnabled);
			foreach (ClockWorkAuthenticationManager.AuthenticationToDoItem authenticationToDoItem in authenticationToDoList)
			{
				CWLogger logger = CWLogger.Logger;
				string text = "Common.Core.AuthenticationAuthorization.ClockWorkAuthenticationManager:AuthenticateAndAuthorizeUser:Starting attemp:Username={0}:AttemptFor={1}";
				object obj = username ?? "NULL";
				object obj2;
				if (authenticationToDoItem == null)
				{
					obj2 = null;
				}
				else
				{
					AuthenticationContextItem contextItem = authenticationToDoItem.ContextItem;
					obj2 = ((contextItem != null) ? contextItem.ContextItemType.ToString() : null);
				}
				logger.Trace(text, obj, obj2 ?? ((authenticationToDoItem == null) ? "F is null - attempt is aborted" : "f.ContextItem is null - attempt is aborted"));
				bool flag = ((authenticationToDoItem != null) ? authenticationToDoItem.ContextItem : null) == null;
				if (!flag)
				{
					authenticationRequestParameters.ContextItem = authenticationToDoItem.ContextItem;
					AuthenticationResultParameters authenticationResultParameters = authenticationToDoItem.Func(authenticationRequestParameters);
					bool isSuccess = authenticationResultParameters.IsSuccess;
					if (isSuccess)
					{
						CWLogger logger2 = CWLogger.Logger;
						string text2 = "Common.Core.AuthenticationAuthorization.ClockWorkAuthenticationManager:AuthenticateAndAuthorizeUser:SuccessfulAttempt:Username={0}:ExternalUserInfo={1}:AttemptFor={2}";
						object obj3 = username ?? "NULL";
						object externalUserInfoDisplayString = authenticationResultParameters.ExternalUserInfo.GetExternalUserInfoDisplayString();
						AuthenticationContextItem contextItem2 = authenticationToDoItem.ContextItem;
						logger2.Info(text2, obj3, externalUserInfoDisplayString, ((contextItem2 != null) ? contextItem2.ContextItemType.ToString() : null) ?? "NULL");
						return new ClockWorkAuthenticationManager.AuthenticationTodoListResult
						{
							Res = authenticationResultParameters,
							Req = authenticationRequestParameters
						};
					}
					CWLogger.Logger.Warn("Common.Core.AuthenticationAuthorization.ClockWorkAuthenticationManager:AuthenticateAndAuthorizeUser:FailedAttempt:Username={0}:AttemptFor={1}:Message={2}", username ?? "NULL", (authenticationToDoItem.ContextItem == null) ? "NULL" : authenticationToDoItem.ContextItem.ContextItemType.ToString(), authenticationResultParameters.LoggingMessage ?? "NULL");
				}
			}
			return new ClockWorkAuthenticationManager.AuthenticationTodoListResult
			{
				Req = authenticationRequestParameters
			};
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000037F0 File Offset: 0x000019F0
		private ClockWorkAuthenticationManager.PostAuthenticationReportResult TryToRunPostAuthenticationReport(AuthenticationRequestParameters req, AuthenticationResultParameters res, string binPath)
		{
			try
			{
				int settingValue = SettingManager.CurrentInstance.GetSettingValue<int>(Setting.LOGIN_PostAuthenticationReport);
				bool flag = settingValue <= 0;
				if (flag)
				{
					return null;
				}
				List<ReportParameter> reportParameters = this.GetReportParameters(req);
				this.AddOrUpdateParameterValue(ref reportParameters, "contextitemtype", (req != null && req.ContextItem != null) ? ((int)req.ContextItem.ContextItemType).ToString() : "");
				this.AddOrUpdateParameterValue(ref reportParameters, "authenticated", (res != null && res.IsSuccess) ? "1" : "0");
				ExternalUserInfo externalUserInfo = ((res != null) ? res.ExternalUserInfo : null);
				bool flag2 = externalUserInfo != null;
				if (flag2)
				{
					this.AddOrUpdateParameterValue(ref reportParameters, "resusername", externalUserInfo.UserName ?? "");
					this.AddOrUpdateParameterValue(ref reportParameters, "resstudent_no", externalUserInfo.StudentNumber ?? "");
					this.AddOrUpdateParameterValue(ref reportParameters, "resemail", externalUserInfo.Email ?? "");
				}
				RunReportResult runReportResult = this.RunReport(settingValue, reportParameters, binPath);
				bool flag3 = runReportResult == null || runReportResult.ReportStatus == null || runReportResult.ReportStatus.LastStatusStep != eRunStatusStep.CompletedSuccessfully || runReportResult.PrimaryData == null || runReportResult.PrimaryData.Table == null || runReportResult.PrimaryData.Table.Rows.Count <= 0;
				if (flag3)
				{
					CWLogger.Logger.Error("Common.Core.AuthenticationAuthorization.ClockWorkAuthenticationManager:TryToRunPostAuthenticationReport:ReportFailed:errmsg={0}", (runReportResult == null || runReportResult.ReportStatus == null || runReportResult.ReportStatus.ErrorMessage == null) ? "NULL" : runReportResult.ReportStatus.ErrorMessage);
					return null;
				}
				DataTable table = runReportResult.PrimaryData.Table;
				bool flag4 = table == null || table.Rows.Count < 1;
				if (flag4)
				{
					return null;
				}
				DataRow dataRow = table.Rows[0];
				return new ClockWorkAuthenticationManager.PostAuthenticationReportResult
				{
					OverrideIsAuthenticated = ((table.Columns.Contains("authenticated") && !(dataRow["authenticated"] is DBNull)) ? new bool?((bool)dataRow["authenticated"]) : null),
					OverrideStudentNumber = (table.Columns.Contains("student_no") ? dataRow["student_no"].ToString().Trim() : null),
					OverrideUsername = (table.Columns.Contains("username") ? dataRow["username"].ToString().Trim() : null),
					OverrideEmail = (table.Columns.Contains("email") ? dataRow["email"].ToString().Trim() : null)
				};
			}
			catch (Exception ex)
			{
				CWLogger.Logger.Error("Common.Core.AuthenticationAuthorization.ClockWorkAuthenticationManager:TryToRunPostAuthenticationReport:Failed:ex={0}", ex.ToString());
			}
			return null;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00003B10 File Offset: 0x00001D10
		public AuthenticationAndAuthorizationResult AuthenticateAndAuthorizeUser(AuthenticationContext AuthenticationContext, AuthorizationContext AuthorizationContext, string UserName, string Password, AuthenticationArgs AuthenticationArgs, string BinPath, bool VerboseLogging = false)
		{
			IWebSettingManager webSettingManager = new WebSettingManager(new SettingsOperationContext(this.OpContext));
			bool flag = AuthenticationContext == null;
			if (flag)
			{
				AuthenticationContext = webSettingManager.GetSettingValue<string>(Setting.LOGIN_AuthenticationContext).GetAuthenticationContextFromXml();
			}
			bool flag2 = AuthenticationContext == null;
			if (flag2)
			{
				AuthenticationContext = new AuthenticationContext();
			}
			bool flag3 = AuthenticationContext.ContextItems == null;
			if (flag3)
			{
				AuthenticationContext.ContextItems = new List<AuthenticationContextItem>();
			}
			bool flag4 = AuthenticationContext.ContextItems.Count < 1;
			if (flag4)
			{
				AuthenticationContext.ContextItems.Add(new AuthenticationContextItem
				{
					ContextItemType = eAuthenticationContextItemType.ClockWork,
					Args = new Dictionary<string, string> { { "all", "1" } }
				});
			}
			bool flag5 = AuthorizationContext == null;
			if (flag5)
			{
				AuthorizationContext = webSettingManager.GetSettingValue<string>(Setting.LOGIN_AuthorizationContext).GetAuthorizationContextFromXml();
			}
			List<ClockWorkAuthenticationManager.AuthenticationToDoItem> list = this.SetupAuthenticationToDoList(AuthenticationContext.ContextItems, BinPath, VerboseLogging);
			ClockWorkAuthenticationManager.AuthenticationTodoListResult authenticationTodoListResult = this.ExecuteAuthenticationTodoList(list, UserName, Password, AuthenticationArgs, VerboseLogging);
			AuthenticationResultParameters authenticationResultParameters = authenticationTodoListResult.Res;
			ClockWorkAuthenticationManager.PostAuthenticationReportResult postAuthenticationReportResult = this.TryToRunPostAuthenticationReport(authenticationTodoListResult.Req, authenticationResultParameters, BinPath);
			CWLogger.Logger.Debug("ClockWorkAuthenticationManager:AuthenticateAndAuthorizeUser:postAuthReportRes={0}", ((postAuthenticationReportResult != null) ? postAuthenticationReportResult.ToString() : null) ?? "NULL");
			string text = ((authenticationResultParameters != null && authenticationResultParameters.ExternalUserInfo != null && authenticationResultParameters.ExternalUserInfo.UserName != null) ? authenticationResultParameters.ExternalUserInfo.UserName.Trim() : "");
			string text2 = ((authenticationResultParameters != null && authenticationResultParameters.ExternalUserInfo != null && authenticationResultParameters.ExternalUserInfo.StudentNumber != null) ? authenticationResultParameters.ExternalUserInfo.StudentNumber.Trim() : "");
			bool flag6 = postAuthenticationReportResult != null;
			if (flag6)
			{
				bool flag7 = postAuthenticationReportResult.OverrideIsAuthenticated != null;
				if (flag7)
				{
					bool flag8 = authenticationResultParameters == null;
					if (flag8)
					{
						authenticationResultParameters = new AuthenticationResultParameters();
					}
					authenticationResultParameters.IsSuccess = postAuthenticationReportResult.OverrideIsAuthenticated.Value;
				}
				bool flag9 = !string.IsNullOrEmpty(postAuthenticationReportResult.OverrideStudentNumber);
				if (flag9)
				{
					text2 = postAuthenticationReportResult.OverrideStudentNumber;
					bool flag10 = text2 != null && authenticationResultParameters != null;
					if (flag10)
					{
						bool flag11 = authenticationResultParameters.ExternalUserInfo == null;
						if (flag11)
						{
							authenticationResultParameters.ExternalUserInfo = new ExternalUserInfo();
						}
						authenticationResultParameters.ExternalUserInfo.StudentNumber = text2;
					}
				}
				bool flag12 = !string.IsNullOrEmpty(postAuthenticationReportResult.OverrideUsername);
				if (flag12)
				{
					text = postAuthenticationReportResult.OverrideUsername;
					bool flag13 = text != null && authenticationResultParameters != null;
					if (flag13)
					{
						bool flag14 = authenticationResultParameters.ExternalUserInfo == null;
						if (flag14)
						{
							authenticationResultParameters.ExternalUserInfo = new ExternalUserInfo();
						}
						authenticationResultParameters.ExternalUserInfo.UserName = text;
					}
				}
			}
			bool flag15 = authenticationResultParameters == null || !authenticationResultParameters.IsSuccess;
			AuthenticationAndAuthorizationResult authenticationAndAuthorizationResult;
			if (flag15)
			{
				authenticationAndAuthorizationResult = new AuthenticationAndAuthorizationResult
				{
					PassedAuthentication = false
				};
			}
			else
			{
				AuthenticationAndAuthorizationResult authenticationAndAuthorizationResult2 = new AuthenticationAndAuthorizationResult();
				authenticationAndAuthorizationResult2.PassedAuthentication = true;
				ClockWorkUser clockWorkUser;
				if ((clockWorkUser = this.LookupAuthenticatedUserInClockWork(AuthorizationContext, authenticationResultParameters.ExternalUserInfo, VerboseLogging)) == null)
				{
					ClockWorkUser clockWorkUser2 = new ClockWorkUser();
					clockWorkUser2.Username = text;
					clockWorkUser = clockWorkUser2;
					clockWorkUser2.StudentNumber = text2;
				}
				authenticationAndAuthorizationResult2.ClockWorkUser = clockWorkUser;
				authenticationAndAuthorizationResult = authenticationAndAuthorizationResult2;
			}
			return authenticationAndAuthorizationResult;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00003E14 File Offset: 0x00002014
		private string GetAssemblyLocation(Assembly assembly)
		{
			string text2;
			try
			{
				string codeBase = assembly.CodeBase;
				UriBuilder uriBuilder = new UriBuilder(codeBase);
				string text = Uri.UnescapeDataString(uriBuilder.Path);
				text = Path.GetDirectoryName(text);
				text = text + "\\" + Path.GetFileName(assembly.Location);
				text2 = text;
			}
			catch
			{
				text2 = "";
			}
			return text2;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00003E7C File Offset: 0x0000207C
		private string GetSecureValueFromArgs(AuthenticationArgs args, string keyNotCaseSensitive)
		{
			return this.GetValueFromArgs(args.SecureArgs, keyNotCaseSensitive);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00003E9C File Offset: 0x0000209C
		private string GetInSecureValueFromArgs(AuthenticationArgs args, string keyNotCaseSensitive)
		{
			return this.GetValueFromArgs(args.InsecureArgs, keyNotCaseSensitive);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00003EBC File Offset: 0x000020BC
		private string GetInSecureOrSecureValueFromArgs(AuthenticationArgs args, string keyNotCaseSensitive)
		{
			return this.GetSecureValueFromArgs(args, keyNotCaseSensitive) ?? this.GetInSecureValueFromArgs(args, keyNotCaseSensitive);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00003EE4 File Offset: 0x000020E4
		private string GetValueFromArgs(IDictionary<string, string> args, string keyNotCaseSensitive)
		{
			bool flag = args.ContainsKey(keyNotCaseSensitive);
			string text;
			if (flag)
			{
				text = args[keyNotCaseSensitive];
			}
			else
			{
				string text2 = args.Keys.FirstOrDefault<string>((string g) => g.Equals(keyNotCaseSensitive, StringComparison.OrdinalIgnoreCase));
				text = ((text2 == null) ? null : args[text2]);
			}
			return text;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00003F48 File Offset: 0x00002148
		private AuthenticationResultParameters TryToAuthenticationPortalHashing(AuthenticationRequestParameters Request)
		{
			string text = (Request.ContextItem.Args.ContainsKey("username_field") ? (Request.ContextItem.Args["username_field"] ?? "username") : "username");
			string text2 = (Request.ContextItem.Args.ContainsKey("date_field") ? (Request.ContextItem.Args["date_field"] ?? "date") : "date");
			string text3 = (Request.ContextItem.Args.ContainsKey("token_field") ? (Request.ContextItem.Args["token_field"] ?? "token") : "token");
			string text4 = (Request.ContextItem.Args.ContainsKey("extra_field") ? (Request.ContextItem.Args["extra_field"] ?? "extra") : "extra");
			string text5 = (Request.ContextItem.Args.ContainsKey("student_no_field") ? (Request.ContextItem.Args["student_no_field"] ?? "").Trim() : "");
			string text6 = (Request.ContextItem.Args.ContainsKey("email_field") ? (Request.ContextItem.Args["email_field"] ?? "").Trim() : "");
			string text7 = (Request.ContextItem.Args.ContainsKey("hash_type") ? (Request.ContextItem.Args["hash_type"] ?? "").Trim() : "");
			eHashingType eHashingType = ((text7.Length > 0 && Enum.IsDefined(typeof(eHashingType), text7)) ? ((eHashingType)Enum.Parse(typeof(eHashingType), text7)) : eHashingType.ClockWorkDefault);
			bool flag = Request.ContextItem.Args.ContainsKey("hashing_uses_hex_encoding") && (Request.ContextItem.Args["hashing_uses_hex_encoding"] ?? "").Trim() == "1";
			bool flag2 = Request.ContextItem.Args.ContainsKey("whole_token_is_base64_encoded") && (Request.ContextItem.Args["whole_token_is_base64_encoded"] ?? "").Trim() == "1";
			string text8 = (Request.ContextItem.Args.ContainsKey("override_token_timeout") ? (Request.ContextItem.Args["override_token_timeout"] ?? "") : "");
			int num;
			bool flag3 = text8.Length < 1 || !int.TryParse(text8, out num);
			if (flag3)
			{
				num = 0;
			}
			string text9;
			AuthenticationResultParameters authenticationResultParameters = this.GetInSecureOrSecureContextValue(Request.AuthenticationArgs, text, out text9);
			bool flag4 = authenticationResultParameters != null;
			AuthenticationResultParameters authenticationResultParameters2;
			if (flag4)
			{
				authenticationResultParameters2 = authenticationResultParameters;
			}
			else
			{
				string text10;
				authenticationResultParameters = this.GetInSecureOrSecureContextValue(Request.AuthenticationArgs, text2, out text10);
				bool flag5 = authenticationResultParameters != null;
				if (flag5)
				{
					authenticationResultParameters2 = authenticationResultParameters;
				}
				else
				{
					string text11;
					authenticationResultParameters = this.GetInSecureOrSecureContextValue(Request.AuthenticationArgs, text3, out text11);
					text11 = (text11 ?? "").Trim().Replace(" ", "+");
					bool flag6 = authenticationResultParameters != null;
					if (flag6)
					{
						authenticationResultParameters2 = authenticationResultParameters;
					}
					else
					{
						string text12;
						this.GetInSecureOrSecureContextValue(Request.AuthenticationArgs, text4, out text12);
						text12 = (text12 ?? "").Trim();
						bool flag7 = text12.Length > 0;
						if (flag7)
						{
							text12 = string.Join(",", (from g in text12.Split(new char[] { ',' })
								select g.Trim() into h
								where h.Length > 0
								select h).Select<string, string>(delegate(string m)
							{
								string text16;
								this.GetInSecureOrSecureContextValue(Request.AuthenticationArgs, m, out text16);
								return (text16 ?? "").Trim();
							}).ToArray<string>());
						}
						string settingValue = SettingManager.CurrentInstance.GetSettingValue<string>(Setting.LOGIN_Hashing_Authentication_key);
						bool flag8 = string.IsNullOrEmpty(settingValue);
						if (flag8)
						{
							authenticationResultParameters2 = new AuthenticationResultParameters
							{
								IsSuccess = false,
								LoggingMessage = "Login hashing authentication key is empty. Check settings."
							};
						}
						else
						{
							string text13 = SettingManager.CurrentInstance.GetSettingValue<string>(Setting.LOGIN_Hashing_Authentication_salt);
							bool flag9 = string.IsNullOrEmpty(text13);
							if (flag9)
							{
								text13 = settingValue;
							}
							bool flag10 = text5.Length > 0;
							string text14;
							if (flag10)
							{
								this.GetInSecureOrSecureContextValue(Request.AuthenticationArgs, text5, out text14);
							}
							else
							{
								text14 = "";
							}
							bool flag11 = text6.Length > 0;
							string text15;
							if (flag11)
							{
								this.GetInSecureOrSecureContextValue(Request.AuthenticationArgs, text6, out text15);
							}
							else
							{
								text15 = "";
							}
							bool flag12 = flag2 && !string.IsNullOrEmpty(text11);
							if (flag12)
							{
								try
								{
									text11 = Encoding.UTF8.GetString(Convert.FromBase64String(text11));
								}
								catch (Exception ex)
								{
									CWLogger.Logger.Error("ClockWorkAuthenticationManager:TryToAuthenticationPortalHashing:entireTokenIsBase64Encoded:{0}", ex.ToString());
								}
							}
							bool flag13 = flag && !string.IsNullOrEmpty(text11);
							if (flag13)
							{
								try
								{
									string[] array = text11.Split(new char[] { ':' });
									bool flag14 = array.Length > 1;
									if (flag14)
									{
										string[] array2 = new string[array.Length];
										array2[0] = array[0];
										for (int i = 1; i < array.Length; i++)
										{
											array2[i] = this.ConvertHexStringToBase64String(array[i]);
										}
										text11 = string.Join(":", array2);
									}
								}
								catch (Exception ex2)
								{
									CWLogger.Logger.Error("ClockWorkAuthenticationManager:TryToAuthenticationPortalHashing:hashingUsesHexEncodingEx:{0}", ex2.ToString());
								}
							}
							IHashingAuthenticationManager hashingAuthenticationManager = new HashingAuthenticationManager(new HashingOperationContext
							{
								HashingKey = settingValue,
								TokenLifetimeInMinutes = num,
								WhoAmI = this.OpContext.WhoAmI
							});
							CWLogger.Logger.Trace("TryToAuthenticationPortalHashing:StampTime={0}:Seed={1}:SecretKey={2}:overrideTokenTimeoutMinutes={3}", new object[]
							{
								text10 ?? "NULL",
								text12 ?? "NULL",
								text13 ?? "NULL",
								num.ToString()
							});
							HashAuthentication hashAuthentication = new HashAuthentication
							{
								Username = text9,
								HashValue = text11,
								StampTime = text10,
								Seed = text12,
								SecretKey = text13
							};
							bool flag15 = hashingAuthenticationManager.ValidateHash(eHashingType, hashAuthentication);
							bool flag16 = !flag15;
							if (flag16)
							{
								authenticationResultParameters2 = new AuthenticationResultParameters
								{
									IsSuccess = false,
									LoggingMessage = "Failed ValidateClockWorkHash"
								};
							}
							else
							{
								authenticationResultParameters2 = new AuthenticationResultParameters
								{
									IsSuccess = true,
									ExternalUserInfo = new ExternalUserInfo
									{
										UserName = text9,
										StudentNumber = (text14 ?? ""),
										Email = (text15 ?? "")
									},
									Args = new Dictionary<string, string>()
								};
							}
						}
					}
				}
			}
			return authenticationResultParameters2;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00004718 File Offset: 0x00002918
		private string ConvertHexStringToBase64String(string hexString)
		{
			bool flag = hexString.Length % 2 > 0;
			if (flag)
			{
				throw new FormatException("Input string was not in a correct format.");
			}
			bool success = Regex.Match(hexString, "[^a-fA-F0-9]").Success;
			if (success)
			{
				throw new FormatException("Input string was not in a correct format.");
			}
			byte[] array = new byte[hexString.Length / 2];
			for (int i = 0; i < hexString.Length; i += 2)
			{
				array[i / 2] = byte.Parse(hexString.Substring(i, 2), NumberStyles.HexNumber);
			}
			return Convert.ToBase64String(array);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000047AC File Offset: 0x000029AC
		private AuthenticationResultParameters GetSecureContextValue(AuthenticationArgs args, string fieldName, out string val)
		{
			return this.GetContextValue(args.SecureArgs, fieldName, out val);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000047CC File Offset: 0x000029CC
		private AuthenticationResultParameters GetInSecureContextValue(AuthenticationArgs args, string fieldName, out string val)
		{
			return this.GetContextValue(args.InsecureArgs, fieldName, out val);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000047EC File Offset: 0x000029EC
		private AuthenticationResultParameters GetInSecureOrSecureContextValue(AuthenticationArgs args, string fieldName, out string val)
		{
			AuthenticationResultParameters secureContextValue = this.GetSecureContextValue(args, fieldName, out val);
			bool flag = secureContextValue == null || secureContextValue.IsSuccess;
			AuthenticationResultParameters authenticationResultParameters;
			if (flag)
			{
				authenticationResultParameters = secureContextValue;
			}
			else
			{
				authenticationResultParameters = this.GetInSecureContextValue(args, fieldName, out val);
			}
			return authenticationResultParameters;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00004828 File Offset: 0x00002A28
		private AuthenticationResultParameters GetContextValue(IDictionary<string, string> args, string fieldName, out string val)
		{
			bool flag = !args.ContainsKey(fieldName);
			AuthenticationResultParameters authenticationResultParameters;
			if (flag)
			{
				val = null;
				authenticationResultParameters = new AuthenticationResultParameters
				{
					IsSuccess = false,
					LoggingMessage = "Failed to find field: " + fieldName
				};
			}
			else
			{
				val = args[fieldName] ?? "";
				authenticationResultParameters = null;
			}
			return authenticationResultParameters;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00004884 File Offset: 0x00002A84
		private void AddOrUpdateParameterValue(ref List<ReportParameter> parameters, string name, string val)
		{
			string text = val ?? "";
			ReportParameter reportParameter = parameters.FirstOrDefault<ReportParameter>((ReportParameter g) => g.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
			bool flag = reportParameter != null;
			if (flag)
			{
				reportParameter.Value = text;
			}
			else
			{
				parameters.Add(new ReportParameter
				{
					Name = name,
					Value = text
				});
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000048F4 File Offset: 0x00002AF4
		private List<ReportParameter> GetReportParameters(AuthenticationRequestParameters Request)
		{
			string text = (Request.UserName ?? "").ToUpper().Trim();
			IDictionary<string, string> args = Request.ContextItem.Args;
			string text2 = (args.ContainsKey("reportArgs") ? args["reportArgs"] : null);
			List<string> list;
			if (!string.IsNullOrEmpty(text2))
			{
				list = (from g in text2.Split(new char[] { ',' })
					select g.Trim() into h
					where h.Length > 0
					select h).Distinct<string>().ToList<string>();
			}
			else
			{
				list = new List<string>();
			}
			List<string> list2 = list;
			string text3 = (args.ContainsKey("reportArgsInsecure") ? args["reportArgsInsecure"] : null);
			List<string> list3;
			if (!string.IsNullOrEmpty(text3))
			{
				list3 = (from g in text3.Split(new char[] { ',' })
					select g.Trim() into h
					where h.Length > 0
					select h).Distinct<string>().ToList<string>();
			}
			else
			{
				list3 = new List<string>();
			}
			List<string> list4 = list3;
			List<ReportParameter> reportParameters = list2.Select<string, ReportParameter>((string q) => new ReportParameter
			{
				Name = q,
				Value = ((Request.AuthenticationArgs != null && Request.AuthenticationArgs != null) ? (this.GetSecureValueFromArgs(Request.AuthenticationArgs, q) ?? "") : "")
			}).ToList<ReportParameter>();
			bool flag = list4.Count > 0;
			if (flag)
			{
				list4 = list4.Where<string>((string g) => reportParameters.FirstOrDefault<ReportParameter>((ReportParameter h) => h.Name.Equals(g, StringComparison.OrdinalIgnoreCase)) == null).ToList<string>();
				bool flag2 = list4.Count > 0;
				if (flag2)
				{
					reportParameters.AddRange(list4.Select<string, ReportParameter>((string q) => new ReportParameter
					{
						Name = q,
						Value = ((Request.AuthenticationArgs != null && Request.AuthenticationArgs != null) ? (this.GetInSecureOrSecureValueFromArgs(Request.AuthenticationArgs, q) ?? "") : "")
					}));
				}
			}
			this.AddOrUpdateParameterValue(ref reportParameters, "username", text);
			this.AddOrUpdateParameterValue(ref reportParameters, "password", Request.Password ?? "");
			return reportParameters;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00004B28 File Offset: 0x00002D28
		private RunReportResult RunReport(int rid, IList<ReportParameter> reportParameters, string binPath)
		{
			IReportManager reportManager = new ReportManager(this.OpContext);
			return reportManager.ExecuteReport2(rid, reportParameters.ToArray<ReportParameter>());
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00004B54 File Offset: 0x00002D54
		private AuthenticationResultParameters TryToAuthenticateClockWorkReport(AuthenticationRequestParameters Request)
		{
			string text = (Request.UserName ?? "").ToUpper().Trim();
			IDictionary<string, string> args = Request.ContextItem.Args;
			ExternalUserInfo externalUserInfo = new ExternalUserInfo
			{
				UserName = text
			};
			string text2 = string.Empty;
			try
			{
				string text3 = args["ReportId"];
				int num;
				int.TryParse(text3, out num);
				string text4 = (args.ContainsKey("binPath") ? args["binPath"] : null);
				bool flag = string.IsNullOrEmpty(text4);
				if (flag)
				{
					text4 = this.GetAssemblyLocation(Assembly.GetExecutingAssembly());
				}
				string text5 = this.GetValueFromArgs(Request.ContextItem.Args, "student_no_field") ?? "";
				string text6 = this.GetValueFromArgs(Request.ContextItem.Args, "username_field") ?? "";
				string text7 = this.GetValueFromArgs(Request.ContextItem.Args, "email_field") ?? "";
				bool flag2 = text6.Length < 1;
				if (flag2)
				{
					text6 = "username";
				}
				bool flag3 = text5.Length < 1;
				if (flag3)
				{
					text5 = "student_no";
				}
				List<ReportParameter> reportParameters = this.GetReportParameters(Request);
				RunReportResult repRes = this.RunReport(num, reportParameters, text4);
				RunReportResult repRes5 = repRes;
				bool flag4;
				if (((repRes5 != null) ? repRes5.ReportStatus : null) != null && repRes.ReportStatus.LastStatusStep == eRunStatusStep.CompletedSuccessfully)
				{
					RunFunctionData primaryData = repRes.PrimaryData;
					if (((primaryData != null) ? primaryData.Table : null) != null && repRes.PrimaryData.Table.Columns.Contains("authenticated"))
					{
						flag4 = repRes.PrimaryData.Table.Rows.Count > 0;
						goto IL_01C4;
					}
				}
				flag4 = false;
				IL_01C4:
				bool flag5 = flag4;
				if (flag5)
				{
					DataRow row = repRes.PrimaryData.Table.Rows[0];
					bool flag6 = !(row["authenticated"] is DBNull) && Convert.ToBoolean(row["authenticated"]);
					bool flag7 = flag6;
					if (flag7)
					{
						Dictionary<string, string> dictionary = (from DataColumn dc in repRes.PrimaryData.Table.Columns
							select dc.ColumnName).ToDictionary<string, string, string>((string g) => g, (string g) => row[g].ToString());
						string text8 = ((text5.Length > 0) ? (this.GetValueFromArgs(dictionary, text5) ?? "").Trim() : "");
						string text9 = ((text6.Length > 0) ? (this.GetValueFromArgs(dictionary, text6) ?? "").Trim() : "");
						string text10 = ((text7.Length > 0) ? (this.GetValueFromArgs(dictionary, text7) ?? "").Trim() : "");
						bool flag8 = text8.Length > 0;
						if (flag8)
						{
							externalUserInfo.StudentNumber = text8;
						}
						bool flag9 = text9.Length > 0;
						if (flag9)
						{
							externalUserInfo.UserName = text9;
						}
						bool flag10 = text10.Length > 0;
						if (flag10)
						{
							externalUserInfo.Email = text10;
						}
						return new AuthenticationResultParameters
						{
							ExternalUserInfo = externalUserInfo,
							IsSuccess = true,
							Args = dictionary
						};
					}
				}
				else
				{
					string[] array = new string[6];
					array[0] = "ClockWorkAuthenticationManager:TryToAuthenticateClockWorkReport:ReportStatus=";
					int num2 = 1;
					RunReportResult repRes2 = repRes;
					string text11;
					if (repRes2 == null)
					{
						text11 = null;
					}
					else
					{
						RunStatus reportStatus = repRes2.ReportStatus;
						text11 = ((reportStatus != null) ? reportStatus.LastStatusStep.ToString() : null);
					}
					array[num2] = text11 ?? "NULL";
					array[2] = ":cols=";
					int num3 = 3;
					RunReportResult repRes3 = repRes;
					bool flag11;
					if (repRes3 == null)
					{
						flag11 = null != null;
					}
					else
					{
						RunFunctionData primaryData2 = repRes3.PrimaryData;
						flag11 = ((primaryData2 != null) ? primaryData2.Table : null) != null;
					}
					string text12;
					if (flag11)
					{
						text12 = string.Join(",", (from DataColumn dc in repRes.PrimaryData.Table.Columns
							select dc.ColumnName).ToArray<string>());
					}
					else
					{
						text12 = "NULL";
					}
					array[num3] = text12;
					array[4] = ":rows=";
					int num4 = 5;
					RunReportResult repRes4 = repRes;
					bool flag12;
					if (repRes4 == null)
					{
						flag12 = null != null;
					}
					else
					{
						RunFunctionData primaryData3 = repRes4.PrimaryData;
						flag12 = ((primaryData3 != null) ? primaryData3.Table : null) != null;
					}
					array[num4] = ((!flag12 || repRes.PrimaryData.Table.Rows.Count < 1) ? "NULL" : string.Join(",", (from DataColumn dc in repRes.PrimaryData.Table.Columns
						select repRes.PrimaryData.Table.Rows[0][dc.ColumnName].ToString()).ToArray<string>()));
					text2 = string.Concat(array);
				}
			}
			catch (Exception ex)
			{
				text2 = "Common.Core.Authentication.ClockWorkAuthenticationManager.TryToAuthenticateClockWorkReport:Step Error:username=" + text + ":ex=" + ex.ToString();
				CWLogger.Logger.Error(text2);
			}
			return new AuthenticationResultParameters
			{
				ExternalUserInfo = externalUserInfo,
				IsSuccess = false,
				LoggingMessage = text2
			};
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000050CC File Offset: 0x000032CC
		private AuthenticationResultParameters TryToAuthenticateClockWorkBuiltInAuthentication(AuthenticationRequestParameters Request)
		{
			string text = (Request.UserName ?? "").ToUpper().Trim();
			ExternalUserInfo externalUserInfo = new ExternalUserInfo
			{
				UserName = text
			};
			string text2 = string.Empty;
			IDictionary<string, string> args = Request.ContextItem.Args;
			try
			{
				IUserManager userManager = ObjectFactory.Resolve<IUserManager>();
				userManager.OpContext = this.OpContext;
				bool flag = userManager.ValidateUserPassword(text, Request.Password);
				if (flag)
				{
					bool flag2 = args == null || !args.ContainsKey("all");
					if (!flag2)
					{
						return new AuthenticationResultParameters
						{
							ExternalUserInfo = externalUserInfo,
							IsSuccess = true,
							Args = new Dictionary<string, string>(),
							LoggingMessage = text2
						};
					}
					User user = userManager.GetUser(text);
					IPeopleGroupManager peopleGroupManager = new PeopleGroupManager(this.OpContext);
					IList<int> groupIdsByPersonId = peopleGroupManager.GetGroupIdsByPersonId((user != null) ? user.UserId : 0);
					bool flag3 = groupIdsByPersonId.Contains(2);
					if (flag3)
					{
						return new AuthenticationResultParameters
						{
							ExternalUserInfo = externalUserInfo,
							IsSuccess = true,
							Args = new Dictionary<string, string>()
						};
					}
				}
			}
			catch (Exception ex)
			{
				text2 = "Common.Core.Authentication.TryToAuthenticateClockWorkBuiltInAuthentication.TryToAuthenticateClockWork:Step Error:username=" + text + ":ex=" + ex.ToString();
				CWLogger.Logger.Error(text2);
			}
			return new AuthenticationResultParameters
			{
				ExternalUserInfo = externalUserInfo,
				IsSuccess = false,
				LoggingMessage = text2
			};
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00005250 File Offset: 0x00003450
		private AuthenticationResultParameters TryToAuthenticateClockWork(AuthenticationRequestParameters Request)
		{
			IDictionary<string, string> args = Request.ContextItem.Args;
			return (args != null && args.ContainsKey("ReportId")) ? this.TryToAuthenticateClockWorkReport(Request) : this.TryToAuthenticateClockWorkBuiltInAuthentication(Request);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00005290 File Offset: 0x00003490
		private AuthenticationResultParameters TryToAuthenticateActiveDirectory(AuthenticationRequestParameters Request)
		{
			IDictionary<string, string> args = Request.ContextItem.Args;
			bool flag = !args.ContainsKey("activedirectory");
			if (flag)
			{
				args.Add("activedirectory", "1");
			}
			string text = (args.GetArgSafe("ldaplookupattribute") ?? "").Trim();
			bool flag2 = text.Length > 0;
			bool flag3 = flag2 && !args.ContainsKey("activedirectoryuselookupattribute");
			if (flag3)
			{
				args.Add("activedirectoryuselookupattribute", "1");
			}
			return this.TryToAuthenticateLdap(Request);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0000532C File Offset: 0x0000352C
		private AuthenticationResultParameters TryToAuthenticateLdap(AuthenticationRequestParameters Request)
		{
			string text = string.Empty;
			try
			{
				LdapConnectionInfo connectionInfoFromArgs = Request.ContextItem.Args.GetConnectionInfoFromArgs();
				ILdapManager ldapManager = new LdapManager(this.OpContext);
				LdapAuthenticationResult ldapAuthenticationResult = ldapManager.LdapLogin(connectionInfoFromArgs, Request.UserName, Request.Password);
				bool isAuthenticated = ldapAuthenticationResult.IsAuthenticated;
				if (isAuthenticated)
				{
					bool flag = Request.ContextItem.Args == null;
					if (flag)
					{
						Request.ContextItem.Args = new Dictionary<string, string>();
					}
					string snumField = (Request.ContextItem.Args.ContainsKey("student_no_field") ? (Request.ContextItem.Args["student_no_field"] ?? "") : "");
					string text2 = (Request.ContextItem.Args.ContainsKey("email_field") ? (Request.ContextItem.Args["email_field"] ?? "") : "");
					Dictionary<string, string> dictionary = ldapAuthenticationResult.ReturnAttributes ?? new Dictionary<string, string>();
					string text3 = ((snumField.Length > 0 && dictionary.ContainsKey(snumField)) ? dictionary[snumField] : "");
					string text4 = ((text2.Length > 0 && dictionary.ContainsKey(text2)) ? dictionary[text2] : "");
					bool flag2 = snumField.Length > 0 && text3.Length < 1;
					if (flag2)
					{
						string text5 = dictionary.Keys.FirstOrDefault<string>((string g) => g != null && g.Equals(snumField, StringComparison.OrdinalIgnoreCase));
						bool flag3 = !string.IsNullOrWhiteSpace(text5);
						if (flag3)
						{
							text3 = (dictionary.ContainsKey(text5) ? dictionary[text5] : string.Empty);
						}
						bool flag4 = snumField.Length > 0 && text3.Length < 1;
						if (flag4)
						{
							CWLogger logger = CWLogger.Logger;
							string text6 = "Common.Core.Authentication.ClockWorkAuthenticationManager.TryToAuthenticationLdap:Can't find snum:SnumField={0}:returnAttributes={1}";
							object snumField2 = snumField;
							object obj;
							if (dictionary != null)
							{
								obj = string.Join(", ", dictionary.Select<KeyValuePair<string, string>, string>((KeyValuePair<string, string> g) => g.Key + "=" + (g.Value ?? "NULL")).ToArray<string>());
							}
							else
							{
								obj = "NULL";
							}
							logger.Debug(text6, snumField2, obj);
						}
					}
					return new AuthenticationResultParameters
					{
						ExternalUserInfo = new ExternalUserInfo
						{
							UserName = Request.UserName,
							StudentNumber = text3,
							Email = text4
						},
						IsSuccess = true,
						Args = ldapAuthenticationResult.ReturnAttributes
					};
				}
				text = ldapAuthenticationResult.ErrorMessage ?? "";
			}
			catch (Exception ex)
			{
				text = "Common.Core.Authentication.ClockWorkAuthenticationManager.TryToAuthenticationLdap:Step Error:ex=" + ex.ToString();
			}
			return new AuthenticationResultParameters
			{
				IsSuccess = false,
				LoggingMessage = text
			};
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00005634 File Offset: 0x00003834
		private AuthenticationResultParameters TryToAuthenticateShibboleth(AuthenticationRequestParameters Request)
		{
			bool flag = Request.ContextItem.Args == null;
			if (flag)
			{
				Request.ContextItem.Args = new Dictionary<string, string>();
			}
			bool flag2 = Request.AuthenticationArgs == null;
			if (flag2)
			{
				Request.AuthenticationArgs = new AuthenticationArgs();
			}
			string text = (Request.ContextItem.Args.ContainsKey("student_no_field") ? (Request.ContextItem.Args["student_no_field"] ?? "") : "");
			string text2 = (Request.ContextItem.Args.ContainsKey("username_field") ? (Request.ContextItem.Args["username_field"] ?? "") : "");
			string text3 = (Request.ContextItem.Args.ContainsKey("email_field") ? (Request.ContextItem.Args["email_field"] ?? "") : "");
			string text4 = string.Empty;
			Exception ex = null;
			IDictionary<string, string> dictionary;
			if (Request.AuthenticationArgs != null && Request.AuthenticationArgs.SecureArgs != null)
			{
				dictionary = Request.AuthenticationArgs.SecureArgs;
			}
			else
			{
				IDictionary<string, string> dictionary2 = new Dictionary<string, string>();
				dictionary = dictionary2;
			}
			IDictionary<string, string> dictionary3 = dictionary;
			try
			{
				string text5 = ((text.Length > 0 && dictionary3.ContainsKey(text)) ? (dictionary3[text] ?? "").Trim() : "");
				string text6 = ((text2.Length > 0 && dictionary3.ContainsKey(text2)) ? (dictionary3[text2] ?? "").Trim() : "");
				string text7 = ((text3.Length > 0 && dictionary3.ContainsKey(text3)) ? (dictionary3[text3] ?? "").Trim() : "");
				bool flag3 = text.Length > 0 && text5.Length < 1;
				if (flag3)
				{
					CWLogger.Logger.Warn("Common.Core.AuthenticationAuthorization.ClockWorkAuthenticationManager.TryToAuthenticateShibboleth:Can't find snum:snumField={0}:Request.AuthenticationArgs={1}", text, string.Join(", ", dictionary3.Select<KeyValuePair<string, string>, string>((KeyValuePair<string, string> g) => g.Key + "=" + (g.Value ?? "NULL")).ToArray<string>()));
				}
				bool flag4 = text5.Length > 0 || text6.Length > 0;
				if (flag4)
				{
					return new AuthenticationResultParameters
					{
						ExternalUserInfo = new ExternalUserInfo
						{
							StudentNumber = text5,
							UserName = ((text6.Length > 0) ? text6 : text5),
							Email = text7
						},
						IsSuccess = true,
						Args = new Dictionary<string, string> { { "email", text7 } }
					};
				}
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			string[] array = new string[6];
			array[0] = "Common.Core.Authentication.ClockWorkAuthenticationManager.TryToAuthenticationShibboleth:Step Error:authenticationArgs=";
			array[1] = string.Join(", ", dictionary3.Select<KeyValuePair<string, string>, string>((KeyValuePair<string, string> g) => g.Key + "=" + (g.Value ?? "NULL")).ToArray<string>());
			array[2] = ":contextArgs=";
			array[3] = string.Join(", ", Request.ContextItem.Args.Select<KeyValuePair<string, string>, string>((KeyValuePair<string, string> g) => g.Key + "=" + (g.Value ?? "NULL")).ToArray<string>());
			array[4] = ":ex=";
			array[5] = ((ex != null) ? ex.ToString() : null) ?? "NULL";
			text4 = string.Concat(array);
			return new AuthenticationResultParameters
			{
				IsSuccess = false,
				LoggingMessage = text4
			};
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000059E8 File Offset: 0x00003BE8
		private static string Base64Decode(string base64EncodedData)
		{
			byte[] array = Convert.FromBase64String(base64EncodedData);
			return Encoding.UTF8.GetString(array);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00005A0C File Offset: 0x00003C0C
		private static T ParseEnum<T>(string s, T defaultEnum) where T : struct
		{
			bool flag = string.IsNullOrEmpty(s);
			T t;
			if (flag)
			{
				t = defaultEnum;
			}
			else
			{
				T t2;
				t = ((!Enum.TryParse<T>(s, out t2)) ? defaultEnum : t2);
			}
			return t;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00005A3C File Offset: 0x00003C3C
		private AuthenticationResultParameters TryToAuthenticatePortalGuard(AuthenticationRequestParameters Request)
		{
			string text = string.Empty;
			try
			{
				string inSecureOrSecureValueFromArgs = this.GetInSecureOrSecureValueFromArgs(Request.AuthenticationArgs, "samlresponse");
				string text2 = ClockWorkAuthenticationManager.Base64Decode(inSecureOrSecureValueFromArgs);
				bool verboseLoggingEnabled = Request.VerboseLoggingEnabled;
				if (verboseLoggingEnabled)
				{
					CWLogger.Logger.Trace("TryToAuthenticatePortalGuard:samlResponseXml={0}", text2 ?? "NULL");
				}
				string text3 = (Request.ContextItem.Args.ContainsKey("token_issuer") ? (Request.ContextItem.Args["token_issuer"] ?? "") : "");
				TokenIssuerAuthParameter tokenIssuerFromXml = text3.GetTokenIssuerFromXml();
				SecurityTokenElement securityTokenElement2;
				if (tokenIssuerFromXml != null)
				{
					SecurityTokenElement securityTokenElement = new SecurityTokenElement();
					securityTokenElement.Name = tokenIssuerFromXml.Name ?? "";
					securityTokenElement.UriToken = new Uri(tokenIssuerFromXml.UriToken ?? "");
					securityTokenElement.StoreLocation = ClockWorkAuthenticationManager.ParseEnum<StoreLocation>(tokenIssuerFromXml.StoreLocation ?? "", StoreLocation.LocalMachine);
					securityTokenElement.StoreName = ClockWorkAuthenticationManager.ParseEnum<StoreName>(tokenIssuerFromXml.StoreName ?? "", StoreName.TrustedPeople);
					securityTokenElement.FindType = ClockWorkAuthenticationManager.ParseEnum<X509FindType>(tokenIssuerFromXml.FindType ?? "", X509FindType.FindByThumbprint);
					securityTokenElement2 = securityTokenElement;
					securityTokenElement.FindValue = tokenIssuerFromXml.FindValue ?? "";
				}
				else
				{
					securityTokenElement2 = new SecurityTokenElement();
				}
				SecurityTokenElement securityTokenElement3 = securityTokenElement2;
				Saml2Response saml2Response = new Saml2Response();
				saml2Response.ReadXml(text2, securityTokenElement3);
				SamlResponseStatusCode? samlResponseStatusCode = saml2Response.StatusCode;
				bool flag;
				if (samlResponseStatusCode != null)
				{
					samlResponseStatusCode = saml2Response.StatusCode;
					flag = samlResponseStatusCode.Value > SamlResponseStatusCode.Success;
				}
				else
				{
					flag = true;
				}
				bool flag2 = flag;
				if (flag2)
				{
					string text4 = "SamlResponseParse failed - Status code=";
					samlResponseStatusCode = saml2Response.StatusCode;
					throw new Exception(text4 + ((samlResponseStatusCode != null) ? samlResponseStatusCode.GetValueOrDefault().ToString() : null));
				}
				IDictionary<string, string> claims = saml2Response.GetClaims();
				bool flag3 = Request.ContextItem.Args == null;
				if (flag3)
				{
					Request.ContextItem.Args = new Dictionary<string, string>();
				}
				string text5 = (Request.ContextItem.Args.ContainsKey("student_no_field") ? (Request.ContextItem.Args["student_no_field"] ?? "") : "");
				string text6 = (Request.ContextItem.Args.ContainsKey("username_field") ? (Request.ContextItem.Args["username_field"] ?? "http://schemas.microsoft.com/ws/2008/06/identity/claims/windowsaccountname") : "http://schemas.microsoft.com/ws/2008/06/identity/claims/windowsaccountname");
				string text7 = (Request.ContextItem.Args.ContainsKey("email_field") ? (Request.ContextItem.Args["email_field"] ?? "") : "");
				string text8 = ((text5.Length > 0 && claims.ContainsKey(text5)) ? (claims[text5] ?? "").Trim() : "");
				string text9 = ((text6.Length > 0 && claims.ContainsKey(text6)) ? (claims[text6] ?? "").Trim() : "");
				string text10 = ((text7.Length > 0 && claims.ContainsKey(text7)) ? (claims[text7] ?? "").Trim() : "");
				bool flag4 = text5.Length > 0 && text8.Length < 1;
				if (flag4)
				{
					CWLogger.Logger.Warn("Common.Core.AuthenticationAuthorization.ClockWorkAuthenticationManager.TryToAuthenticatePortalGuard:Can't find snum:snumField={0}:Request.AuthenticationArgs={1}", text5, string.Join(", ", claims.Select<KeyValuePair<string, string>, string>((KeyValuePair<string, string> g) => g.Key + "=" + (g.Value ?? "NULL")).ToArray<string>()));
				}
				bool flag5 = text8.Length > 0 || text9.Length > 0;
				if (flag5)
				{
					return new AuthenticationResultParameters
					{
						ExternalUserInfo = new ExternalUserInfo
						{
							StudentNumber = text8,
							UserName = ((text9.Length > 0) ? text9 : text8),
							Email = text10
						},
						IsSuccess = true,
						Args = new Dictionary<string, string> { { "email", text10 } }
					};
				}
			}
			catch (Exception ex)
			{
				text = "Common.Core.Authentication.ClockWorkAuthenticationManager.TryToAuthenticatPortalGuard:Step Error:ex=" + ex.ToString();
			}
			return new AuthenticationResultParameters
			{
				IsSuccess = false,
				LoggingMessage = text
			};
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00005EC4 File Offset: 0x000040C4
		private AuthenticationResultParameters TryToAuthenticateAdfs(AuthenticationRequestParameters Request)
		{
			string text = string.Empty;
			try
			{
				foreach (KeyValuePair<string, string> keyValuePair in Request.AuthenticationArgs.SecureArgs)
				{
					CWLogger.Logger.Trace("TryToAuthenticateAdfs:secureauthargs:{0}={1}", keyValuePair.Key, keyValuePair.Value ?? "NULL");
				}
				foreach (KeyValuePair<string, string> keyValuePair2 in Request.AuthenticationArgs.InsecureArgs)
				{
					CWLogger.Logger.Trace("TryToAuthenticateAdfs:insecureauthargs:{0}={1}", keyValuePair2.Key, keyValuePair2.Value ?? "NULL");
				}
				string text2 = this.GetInSecureOrSecureValueFromArgs(Request.AuthenticationArgs, "samlresponse");
				string inSecureOrSecureValueFromArgs = this.GetInSecureOrSecureValueFromArgs(Request.AuthenticationArgs, "samlart");
				CWLogger.Logger.Trace("TryToAuthenticateAdfs:token={0}:samlArt={1}", text2 ?? "NULL", inSecureOrSecureValueFromArgs ?? "NULL");
				string text3 = (Request.ContextItem.Args.ContainsKey("token_issuer") ? (Request.ContextItem.Args["token_issuer"] ?? "") : "");
				TokenIssuerAuthParameter tokenIssuerFromXml = text3.GetTokenIssuerFromXml();
				SecurityTokenElement securityTokenElement2;
				if (tokenIssuerFromXml != null)
				{
					SecurityTokenElement securityTokenElement = new SecurityTokenElement();
					securityTokenElement.Name = tokenIssuerFromXml.Name ?? "";
					securityTokenElement.UriToken = new Uri(tokenIssuerFromXml.UriToken ?? "");
					securityTokenElement.StoreLocation = ClockWorkAuthenticationManager.ParseEnum<StoreLocation>(tokenIssuerFromXml.StoreLocation ?? "", StoreLocation.LocalMachine);
					securityTokenElement.StoreName = ClockWorkAuthenticationManager.ParseEnum<StoreName>(tokenIssuerFromXml.StoreName ?? "", StoreName.TrustedPeople);
					securityTokenElement.FindType = ClockWorkAuthenticationManager.ParseEnum<X509FindType>(tokenIssuerFromXml.FindType ?? "", X509FindType.FindByThumbprint);
					securityTokenElement2 = securityTokenElement;
					securityTokenElement.FindValue = tokenIssuerFromXml.FindValue ?? "";
				}
				else
				{
					securityTokenElement2 = new SecurityTokenElement();
				}
				SecurityTokenElement securityTokenElement3 = securityTokenElement2;
				CWLogger.Logger.Trace("TryToAuthenticateAdfs:issuername={0}:storeLocation={1}:storename={2}:uritoken={3}:CertificateThumbprint={4}", new object[]
				{
					securityTokenElement3.Name ?? "NULL",
					securityTokenElement3.StoreLocation.ToString() ?? "NULL",
					securityTokenElement3.StoreName.ToString() ?? "NULL",
					((tokenIssuerFromXml != null) ? tokenIssuerFromXml.UriToken : null) ?? "",
					securityTokenElement3.FindValue ?? "NULL"
				});
				IADFSAuthManager iadfsauthManager = new ADFS2AuthManager();
				string text4 = (((tokenIssuerFromXml != null) ? tokenIssuerFromXml.UriToken : null) ?? "").Trim();
				bool flag = text4.Length > 1 && text4[text4.Length - 1] == '/';
				if (flag)
				{
					text4 = text4.Substring(0, text4.Length - 1);
				}
				iadfsauthManager.Parameters = new AdfsParameters
				{
					IssuerName = securityTokenElement3.Name,
					StoreLocation = securityTokenElement3.StoreLocation,
					StoreName = securityTokenElement3.StoreName,
					UriToken = text4,
					CertificateThumbprint = securityTokenElement3.FindValue
				};
				bool flag2 = string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(inSecureOrSecureValueFromArgs);
				if (flag2)
				{
					CWLogger.Logger.Debug("ClockWorkAuthenticationManager:TryToAuthenticateAdfs:Detected Saml Artifact:samlArt={0}", inSecureOrSecureValueFromArgs);
					string text5 = (Request.ContextItem.Args.ContainsKey("request_signing_key") ? (Request.ContextItem.Args["request_signing_key"] ?? "") : "");
					string text6 = (text4.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ? ("https://" + text4.Substring(7) + "/artifactresolution") : (text4 + "/artifactresolution"));
					CWLogger.Logger.Debug("ArtifactResolveServiceUri=" + text6);
					CertificateLocation certificateLocation = text5.CertificateLocationFromXml();
					bool flag3 = certificateLocation == null;
					if (flag3)
					{
						throw new Exception("Saml artifact is present but no signing key is available.  request_signing_key='" + (text5 ?? "NULL") + "'");
					}
					text2 = iadfsauthManager.GetSamlResponseFromSamlArtifact(inSecureOrSecureValueFromArgs, "", certificateLocation, text6);
					bool flag4 = string.IsNullOrEmpty(text2);
					if (flag4)
					{
						CWLogger.Logger.Warn("Saml artifact is present but unable to get request.  Artifact={0}", inSecureOrSecureValueFromArgs);
					}
				}
				ClaimsPrincipal claimsPrincipal;
				bool flag5 = iadfsauthManager.ValidateToken(text2, out claimsPrincipal);
				bool flag6 = !flag5;
				if (flag6)
				{
					throw new Exception("SamlResponseParse failed.");
				}
				CWLogger.Logger.Trace("TryToAuthenticateAdfs:authenticationSucceeded={0}", flag5);
				Dictionary<string, string> dictionary = claimsPrincipal.Claims.ToDictionary<Claim, string, string>((Claim g) => g.Type, (Claim g) => g.Value);
				CWLogger.Logger.Trace("TryToAuthenticateAdfs:claims={0}", dictionary.Count.ToString());
				foreach (KeyValuePair<string, string> keyValuePair3 in dictionary)
				{
					CWLogger.Logger.Trace("TryToAuthenticateAdfs:claim:{0}={1}", keyValuePair3.Key.ToString(), (keyValuePair3.Value == null) ? "NULL" : keyValuePair3.Value.ToString());
				}
				bool flag7 = Request.ContextItem.Args == null;
				if (flag7)
				{
					Request.ContextItem.Args = new Dictionary<string, string>();
				}
				string text7 = (Request.ContextItem.Args.ContainsKey("student_no_field") ? (Request.ContextItem.Args["student_no_field"] ?? "") : "");
				string text8 = (Request.ContextItem.Args.ContainsKey("username_field") ? (Request.ContextItem.Args["username_field"] ?? "http://schemas.microsoft.com/ws/2008/06/identity/claims/windowsaccountname") : "http://schemas.microsoft.com/ws/2008/06/identity/claims/windowsaccountname");
				string text9 = (Request.ContextItem.Args.ContainsKey("email_field") ? (Request.ContextItem.Args["email_field"] ?? "") : "");
				string text10 = ((text7.Length > 0 && dictionary.ContainsKey(text7)) ? (dictionary[text7] ?? "").Trim() : "");
				string text11 = ((text8.Length > 0 && dictionary.ContainsKey(text8)) ? (dictionary[text8] ?? "").Trim() : "");
				string text12 = ((text9.Length > 0 && dictionary.ContainsKey(text9)) ? (dictionary[text9] ?? "").Trim() : "");
				bool flag8 = text7.Length > 0 && text10.Length < 1;
				if (flag8)
				{
					CWLogger.Logger.Warn("Common.Core.AuthenticationAuthorization.ClockWorkAuthenticationManager.TryToAuthenticateAdfs:Can't find snum:snumField={0}:Request.AuthenticationArgs={1}", text7, string.Join(", ", dictionary.Select<KeyValuePair<string, string>, string>((KeyValuePair<string, string> g) => g.Key + "=" + (g.Value ?? "NULL")).ToArray<string>()));
				}
				bool flag9 = text10.Length > 0 || text11.Length > 0;
				if (flag9)
				{
					return new AuthenticationResultParameters
					{
						ExternalUserInfo = new ExternalUserInfo
						{
							StudentNumber = text10,
							UserName = ((text11.Length > 0) ? text11 : text10),
							Email = text12
						},
						IsSuccess = true,
						Args = new Dictionary<string, string> { { "email", text12 } }
					};
				}
			}
			catch (Exception ex)
			{
				CWLogger.Logger.Error("TryToAuthenticateAdfs:errorex={0}", ex.ToString());
				text = "Common.Core.Authentication.ClockWorkAuthenticationManager.TryToAuthenticatAdfs:Step Error:ex=" + ex.ToString();
			}
			return new AuthenticationResultParameters
			{
				IsSuccess = false,
				LoggingMessage = text
			};
		}

		// Token: 0x06000031 RID: 49 RVA: 0x0000675C File Offset: 0x0000495C
		private AuthenticationResultParameters TryToAuthenticationCAS(AuthenticationRequestParameters Request)
		{
			string text = string.Empty;
			try
			{
				string text2 = this.GetInSecureOrSecureValueFromArgs(Request.AuthenticationArgs, "ticket") ?? "";
				ICASAuthManager icasauthManager = new CASAuthManager(this.OpContext);
				CASAuthenticationResult casauthenticationResult = icasauthManager.AuthenticateCAS(text2);
				bool isAuthenticated = casauthenticationResult.IsAuthenticated;
				if (isAuthenticated)
				{
					return new AuthenticationResultParameters
					{
						ExternalUserInfo = new ExternalUserInfo
						{
							UserName = casauthenticationResult.UserName
						},
						IsSuccess = true,
						Args = casauthenticationResult.ReturnAttributes
					};
				}
				text = "Failed CAS ticket check";
			}
			catch (Exception ex)
			{
				text = "Common.Core.Authentication.ClockWorkAuthenticationManager.TryToAuthenticationCAS:Step Error:ex=" + ex.ToString();
			}
			return new AuthenticationResultParameters
			{
				IsSuccess = false,
				LoggingMessage = text
			};
		}

		// Token: 0x02000003 RID: 3
		internal class AuthenticationToDoItem
		{
			// Token: 0x06000032 RID: 50 RVA: 0x00006830 File Offset: 0x00004A30
			public AuthenticationToDoItem()
			{
			}

			// Token: 0x06000033 RID: 51 RVA: 0x0000683A File Offset: 0x00004A3A
			public AuthenticationToDoItem(Func<AuthenticationRequestParameters, AuthenticationResultParameters> func, AuthenticationContextItem contextItem)
			{
				this.Func = func;
				this.ContextItem = contextItem;
			}

			// Token: 0x17000002 RID: 2
			// (get) Token: 0x06000034 RID: 52 RVA: 0x00006854 File Offset: 0x00004A54
			// (set) Token: 0x06000035 RID: 53 RVA: 0x0000685C File Offset: 0x00004A5C
			public AuthenticationContextItem ContextItem { get; set; }

			// Token: 0x17000003 RID: 3
			// (get) Token: 0x06000036 RID: 54 RVA: 0x00006865 File Offset: 0x00004A65
			// (set) Token: 0x06000037 RID: 55 RVA: 0x0000686D File Offset: 0x00004A6D
			public Func<AuthenticationRequestParameters, AuthenticationResultParameters> Func { get; set; }
		}

		// Token: 0x02000004 RID: 4
		internal class AuthenticationTodoListResult
		{
			// Token: 0x17000004 RID: 4
			// (get) Token: 0x06000038 RID: 56 RVA: 0x00006876 File Offset: 0x00004A76
			// (set) Token: 0x06000039 RID: 57 RVA: 0x0000687E File Offset: 0x00004A7E
			public AuthenticationResultParameters Res { get; set; }

			// Token: 0x17000005 RID: 5
			// (get) Token: 0x0600003A RID: 58 RVA: 0x00006887 File Offset: 0x00004A87
			// (set) Token: 0x0600003B RID: 59 RVA: 0x0000688F File Offset: 0x00004A8F
			public AuthenticationRequestParameters Req { get; set; }
		}

		// Token: 0x02000005 RID: 5
		internal class PostAuthenticationReportResult
		{
			// Token: 0x17000006 RID: 6
			// (get) Token: 0x0600003D RID: 61 RVA: 0x000068A1 File Offset: 0x00004AA1
			// (set) Token: 0x0600003E RID: 62 RVA: 0x000068A9 File Offset: 0x00004AA9
			public string OverrideStudentNumber { get; set; }

			// Token: 0x17000007 RID: 7
			// (get) Token: 0x0600003F RID: 63 RVA: 0x000068B2 File Offset: 0x00004AB2
			// (set) Token: 0x06000040 RID: 64 RVA: 0x000068BA File Offset: 0x00004ABA
			public string OverrideUsername { get; set; }

			// Token: 0x17000008 RID: 8
			// (get) Token: 0x06000041 RID: 65 RVA: 0x000068C3 File Offset: 0x00004AC3
			// (set) Token: 0x06000042 RID: 66 RVA: 0x000068CB File Offset: 0x00004ACB
			public string OverrideEmail { get; set; }

			// Token: 0x17000009 RID: 9
			// (get) Token: 0x06000043 RID: 67 RVA: 0x000068D4 File Offset: 0x00004AD4
			// (set) Token: 0x06000044 RID: 68 RVA: 0x000068DC File Offset: 0x00004ADC
			public bool? OverrideIsAuthenticated { get; set; }
		}
	}
}
