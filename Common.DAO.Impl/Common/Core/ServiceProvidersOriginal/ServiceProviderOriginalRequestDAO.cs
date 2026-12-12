using System;
using System.Data;
using Databases;
using EncryptionClassLibrary;
using TechnoPro.Common.DAO.Impl.Adapters;
using TechnoPro.Common.DAO.Impl.LookupCourses;
using TechnoPro.Common.DAO.Impl.People;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities.OperationContexts;
using TechnoPro.Common.Public.Entities.ServiceProvidersOriginal;

namespace TechnoPro.Common.Core.ServiceProvidersOriginal
{
	// Token: 0x02000014 RID: 20
	public class ServiceProviderOriginalRequestDAO : IServiceProviderOriginalRequestDAO, IBaseOperationContext<ServiceProvidersOperationContext>
	{
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000070 RID: 112 RVA: 0x000039A0 File Offset: 0x00001BA0
		// (set) Token: 0x06000071 RID: 113 RVA: 0x000039A8 File Offset: 0x00001BA8
		public DatabaseLayer DatabaseManager { get; private set; }

		// Token: 0x06000072 RID: 114 RVA: 0x000039B1 File Offset: 0x00001BB1
		public ServiceProviderOriginalRequestDAO(ServiceProvidersOperationContext opContext)
		{
			this.OpContext = opContext;
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			ServiceProvidersOperationContext opContext2 = this.OpContext;
			this.DatabaseManager = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext2 != null) ? opContext2.TenantId : null);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000039E4 File Offset: 0x00001BE4
		public ServiceRequest GetServiceRequestFromRecord(IDataReader record)
		{
			return this.GetServiceRequestFromRecord<ServiceRequest>(record, null);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003A00 File Offset: 0x00001C00
		public T GetServiceRequestFromRecord<T>(IDataReader record, IBatchDecryptor decryptor = null) where T : ServiceRequest
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			ServiceProvidersOperationContext opContext = this.OpContext;
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			int num = ((record["serviceproviderrequestid"] is DBNull) ? 0 : ((int)record["serviceproviderrequestid"]));
			bool flag = num < 1;
			T t;
			if (flag)
			{
				t = default(T);
			}
			else
			{
				T t2 = Activator.CreateInstance<T>();
				t2.ServiceProviderRequestId = num;
				t2.CourseBase = LookupCourseDAO.GetCourseBaseFromReader("student_", record);
				t2.AssignedServiceProviderCourse = LookupCourseDAO.GetCourseBaseFromReader("provider_", record);
				t2.Student = PeopleDAO.GetPersonFromReader("student_", record, this.OpContext, decryptor);
				t2.WhoEntered = PeopleDAO.GetPersonFromReader("whoentered_", record, this.OpContext, decryptor);
				t2.StartDate = ((record["startdate"] is DBNull) ? null : new DateTime?((DateTime)record["startdate"]));
				t2.EndDate = ((record["enddate"] is DBNull) ? null : new DateTime?((DateTime)record["enddate"]));
				t2.DateEntered = ((record["dateentered"] is DBNull) ? null : new DateTime?((DateTime)record["dateentered"]));
				t2.DateAssigned = ((record["dateassigned"] is DBNull) ? null : new DateTime?((DateTime)record["dateassigned"]));
				t2.DateInserted = ((record["dateinserted"] is DBNull) ? null : new DateTime?((DateTime)record["dateinserted"]));
				t2.StartDateTimeRequest = ((record["startdatetimerequest"] is DBNull) ? null : new DateTime?((DateTime)record["startdatetimerequest"]));
				t2.EndDateTimeRequest = ((record["enddatetimerequest"] is DBNull) ? null : new DateTime?((DateTime)record["enddatetimerequest"]));
				t2.AssignedServiceProviderId = ((record["ServiceProviderId"] is DBNull) ? 0 : ((int)record["ServiceProviderId"]));
				t2.IsActive = record["isactive"] != DBNull.Value && (bool)record["isactive"];
				t2.IsAssignedPrivate = t2.DateAssigned != null && t2.AssignedServiceProviderId < 1;
				t2.StudentRequested = record["studentrequested"] != DBNull.Value && (bool)record["studentrequested"];
				t2.Notes = ((record["notes"] is DBNull) ? "" : ((decryptor == null) ? databaseLayer.Encryption.Decrypt((byte[])record["notes"]) : decryptor.Decrypt((byte[])record["notes"])));
				t2.SpecialInstructions = ((record["SpecialInstructions"] is DBNull) ? "" : ((decryptor == null) ? databaseLayer.Encryption.Decrypt((byte[])record["SpecialInstructions"]) : decryptor.Decrypt((byte[])record["SpecialInstructions"])));
				t2.StudentRequestedCancelNote = ((record["studentrequestedcancelnote"] is DBNull) ? "" : ((decryptor == null) ? databaseLayer.Encryption.Decrypt((byte[])record["studentrequestedcancelnote"]) : decryptor.Decrypt((byte[])record["studentrequestedcancelnote"])));
				t2.DateTimeRequestTitle = ((record["datetimerequesttitle"] is DBNull) ? "" : record["datetimerequesttitle"].ToString().Trim());
				int num2 = ((record["serviceprovidertype"] is DBNull) ? 0 : ((int)record["serviceprovidertype"]));
				t2.ProviderType = num2.GetServiceProviderType(this.OpContext);
				t2.PartsDescription = ((record["partsdescription"] is DBNull) ? "" : record["partsdescription"].ToString());
				t = t2;
			}
			return t;
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00003F29 File Offset: 0x00002129
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00003F31 File Offset: 0x00002131
		public ServiceProvidersOperationContext OpContext { get; set; }
	}
}
