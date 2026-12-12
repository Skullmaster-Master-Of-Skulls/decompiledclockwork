using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using Databases;
using EncryptionClassLibrary;
using TechnoPro.Common.DAO.Appointments;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.Appointments;

namespace TechnoPro.Common.DAO.Impl.Appointments
{
	// Token: 0x02000129 RID: 297
	public class AppointmentRoomDAO : IAppointmentRoomDAO, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000883 RID: 2179 RVA: 0x000572C4 File Offset: 0x000554C4
		// (set) Token: 0x06000884 RID: 2180 RVA: 0x000572CC File Offset: 0x000554CC
		public OperationContext OpContext { get; set; }

		// Token: 0x06000885 RID: 2181 RVA: 0x000572D5 File Offset: 0x000554D5
		public AppointmentRoomDAO(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x000572E8 File Offset: 0x000554E8
		public static T GetAppointmentRoomBaseFromRecord<T>(IDataReader record, OperationContext opContext, IBatchDecryptor batchDecryptor = null) where T : AppointmentRoom
		{
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, (opContext != null) ? opContext.TenantId : null);
			IEncryption encryption = databaseLayer.Encryption;
			bool flag = record == null;
			T t;
			if (flag)
			{
				t = default(T);
			}
			else
			{
				int num = ((record["personid"] is DBNull) ? 0 : ((int)record["personid"]));
				bool flag2 = num < 1;
				if (flag2)
				{
					t = default(T);
				}
				else
				{
					T t2 = Activator.CreateInstance<T>();
					t2.RoomId = num;
					t2.RoomDescription = AppointmentRoomDAO.DecryptString(record, "lastname", encryption, batchDecryptor);
					t2.RoomTitle = AppointmentRoomDAO.DecryptString(record, "firstname", encryption, batchDecryptor);
					t2.RoomUniqueId = AppointmentRoomDAO.DecryptString(record, "student_no", encryption, batchDecryptor);
					t2.RoomInfo = AppointmentRoomDAO.DecryptString(record, "middlename", encryption, batchDecryptor);
					t = t2;
				}
			}
			return t;
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x000573E8 File Offset: 0x000555E8
		private static string DecryptString(IDataReader record, string colName, IEncryption encryption, IBatchDecryptor batchDecryptor)
		{
			bool flag = record[colName] is DBNull;
			string text;
			if (flag)
			{
				text = string.Empty;
			}
			else
			{
				byte[] array = (byte[])record[colName];
				bool flag2 = batchDecryptor == null;
				if (flag2)
				{
					text = encryption.Decrypt(array);
				}
				else
				{
					text = batchDecryptor.Decrypt(array);
				}
			}
			return text;
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x0005743C File Offset: 0x0005563C
		private AppointmentRoom GetAppointmentRoomFromRecord(IDataReader record)
		{
			return AppointmentRoomDAO.GetAppointmentRoomBaseFromRecord<AppointmentRoom>(record, this.OpContext, null);
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x0005745C File Offset: 0x0005565C
		public IList<AppointmentRoom> LoadAllRooms()
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			IList<AppointmentRoom> list;
			using (IDataReader dataReader = databaseLayer.ExecuteQueryReader("SELECT    pg.personid,p.firstname,p.middlename,p.lastname,p.student_no\r\nFROM        peoplegroups pg LEFT JOIN people p ON p.personid=pg.personid\r\nWHERE       pg.groupid=3 AND p.isactive=1"))
			{
				bool flag = dataReader == null;
				if (flag)
				{
					list = null;
				}
				else
				{
					List<AppointmentRoom> list2 = new List<AppointmentRoom>();
					while (dataReader.Read())
					{
						AppointmentRoom appointmentRoomFromRecord = this.GetAppointmentRoomFromRecord(dataReader);
						bool flag2 = appointmentRoomFromRecord != null;
						if (flag2)
						{
							list2.Add(appointmentRoomFromRecord);
						}
					}
					list2.Sort((AppointmentRoom g1, AppointmentRoom g2) => (g1.RoomTitle ?? "").CompareTo(g2.RoomTitle ?? ""));
					list = list2;
				}
			}
			return list;
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x00057518 File Offset: 0x00055718
		public IList<AppointmentRoomWithAvailability> LoadRoomsWithAvailability(IList<int> RoomIds, DateTime StartDateTime, DateTime EndDateTime)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] array = new DbParameter[3];
			int num = 0;
			DatabaseLayer databaseLayer2 = databaseLayer;
			string text = "@pids";
			DbType dbType = DbType.String;
			object obj;
			if (RoomIds != null)
			{
				obj = string.Join(",", RoomIds.ToList<int>().ConvertAll<string>((int g) => g.ToString()).ToArray());
			}
			else
			{
				obj = "";
			}
			array[num] = databaseLayer2.GetParameter(text, dbType, obj);
			array[1] = databaseLayer.GetParameter("@startdate", DbType.DateTime, StartDateTime);
			array[2] = databaseLayer.GetParameter("@enddate", DbType.DateTime, EndDateTime);
			DbParameter[] array2 = array;
			IList<AppointmentRoomWithAvailability> list;
			using (IDataReader dataReader = databaseLayer.ExecuteQueryReader("SELECT orderid AS personid INTO #t1 FROM splitorderids(@pids,',');\r\n\r\nSELECT    pg.personid,p.firstname,p.middlename,p.lastname,p.student_no,\r\n          CASE WHEN EXISTS(SELECT appointmentid FROM apps WHERE cancelled=0 AND personid=pg.personid AND NOT ( ( enddate<=@startdate ) OR (startdate >= @enddate ) ))\r\n            THEN CAST(0 AS bit)\r\n          ELSE CAST(1 as bit) END AS isavailable\r\nFROM      peoplegroups pg LEFT JOIN people p ON p.personid=pg.personid\r\nWHERE     pg.groupid=3 AND p.isactive=1\r\n          AND pg.personid IN (SELECT personid FROM #t1);\r\n\r\nDROP TABLE #t1", array2))
			{
				bool flag = dataReader == null;
				if (flag)
				{
					list = null;
				}
				else
				{
					List<AppointmentRoomWithAvailability> list2 = new List<AppointmentRoomWithAvailability>();
					while (dataReader.Read())
					{
						AppointmentRoomWithAvailability appointmentRoomBaseFromRecord = AppointmentRoomDAO.GetAppointmentRoomBaseFromRecord<AppointmentRoomWithAvailability>(dataReader, this.OpContext, null);
						bool flag2 = appointmentRoomBaseFromRecord != null;
						if (flag2)
						{
							object obj2 = dataReader["isavailable"];
							bool flag3 = obj2 != DBNull.Value;
							if (flag3)
							{
								bool flag4 = obj2 is bool;
								if (flag4)
								{
									appointmentRoomBaseFromRecord.IsAvailable = (bool)obj2;
								}
								else
								{
									appointmentRoomBaseFromRecord.IsAvailable = Convert.ToBoolean(dataReader["isavailable"]);
								}
							}
							else
							{
								appointmentRoomBaseFromRecord.IsAvailable = false;
							}
							list2.Add(appointmentRoomBaseFromRecord);
						}
					}
					list2.Sort((AppointmentRoomWithAvailability g1, AppointmentRoomWithAvailability g2) => (g1.RoomTitle ?? "").CompareTo(g2.RoomTitle ?? ""));
					list = list2;
				}
			}
			return list;
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x000576D4 File Offset: 0x000558D4
		public AppointmentRoom LoadRoomById(int RoomId)
		{
			eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
			OperationContext opContext = this.OpContext;
			DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
			DbParameter[] array = new DbParameter[] { databaseLayer.GetParameter("@pid", DbType.Int32, RoomId) };
			AppointmentRoom appointmentRoom;
			using (IDataReader dataReader = databaseLayer.ExecuteQueryReader("SELECT    p.personid,p.firstname,p.middlename,p.lastname,p.student_no\r\nFROM        people p\r\nWHERE       p.personid=@pid", array))
			{
				bool flag = dataReader == null || !dataReader.Read();
				if (flag)
				{
					appointmentRoom = null;
				}
				else
				{
					appointmentRoom = this.GetAppointmentRoomFromRecord(dataReader);
				}
			}
			return appointmentRoom;
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x00057768 File Offset: 0x00055968
		public IList<AppointmentRoom> LoadRoomsInGrousp(params int[] GroupIds)
		{
			List<AppointmentRoom> list = new List<AppointmentRoom>();
			List<int> list2;
			if (GroupIds == null)
			{
				list2 = null;
			}
			else
			{
				list2 = GroupIds.Where<int>((int g) => g > 0).Distinct<int>().ToList<int>();
			}
			List<int> list3 = list2;
			bool flag = list3 == null || list3.Count < 1;
			IList<AppointmentRoom> list4;
			if (flag)
			{
				list4 = list;
			}
			else
			{
				eDatabaseConnectionStringName eDatabaseConnectionStringName = eDatabaseConnectionStringName.ClockWork;
				OperationContext opContext = this.OpContext;
				DatabaseLayer databaseLayer = DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName, (opContext != null) ? opContext.TenantId : null);
				DbParameter[] array = new DbParameter[1];
				array[0] = databaseLayer.GetParameter("@gids", DbType.String, string.Join(",", list3.Select<int, string>((int g) => g.ToString()).ToArray<string>()));
				DbParameter[] array2 = array;
				using (IDataReader dataReader = databaseLayer.ExecuteQueryReader("SELECT DISTINCT pg.personid,p.firstname,p.middlename,p.lastname,p.student_no\r\nFROM    peoplegroups pg LEFT JOIN people p ON p.personid=pg.personid\r\nWHERE   pg.groupid IN (SELECT orderid AS groupid FROM splitorderids(@gids,',')) \r\n        AND pg.groupid IN (SELECT groupid FROM peoplegroups WHERE groupid=3) AND p.isactive=1", array2))
				{
					bool flag2 = dataReader == null;
					if (flag2)
					{
						return null;
					}
					while (dataReader.Read())
					{
						AppointmentRoom room = this.GetAppointmentRoomFromRecord(dataReader);
						bool flag3 = room != null && room.RoomId > 0 && list.FirstOrDefault<AppointmentRoom>((AppointmentRoom g) => g.RoomId == room.RoomId) == null;
						if (flag3)
						{
							list.Add(room);
						}
					}
				}
				list4 = list;
			}
			return list4;
		}
	}
}
