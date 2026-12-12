using System;
using System.Collections.Generic;
using System.Linq;

namespace TechnoPro.Common.Public.Entities.AppointmentSync.Adapters
{
	// Token: 0x020004EF RID: 1263
	public static class ExternalAppointmentAdapter
	{
		// Token: 0x06002628 RID: 9768 RVA: 0x00028BB0 File Offset: 0x00026DB0
		public static ExternalAppointmentId ExternalAppointmentId(this ExternalAppointment exApp)
		{
			ExternalAppointmentId externalAppointmentId;
			if (exApp == null)
			{
				externalAppointmentId = null;
			}
			else
			{
				ExternalAppointmentId externalAppointmentId2 = new ExternalAppointmentId();
				externalAppointmentId2.UniqueId = exApp.UniqueId;
				externalAppointmentId2.UniqueId2 = exApp.UniqueId2;
				externalAppointmentId2.GlobalAppId = exApp.LegacyGlobalAppointmentId;
				externalAppointmentId = externalAppointmentId2;
				externalAppointmentId2.ClockWorkAppId = ((exApp.Mapping != null) ? exApp.Mapping.ClockWorkAppointmentId : 0);
			}
			return externalAppointmentId;
		}

		// Token: 0x06002629 RID: 9769 RVA: 0x00028C14 File Offset: 0x00026E14
		public static string FirstClockWorkSyncAttendee(this ExternalAppointment app, SyncApplicationSettings syncSettings)
		{
			bool flag = app == null;
			string text;
			if (flag)
			{
				text = string.Empty;
			}
			else
			{
				List<string> allSyncUsers = (from u in syncSettings.SyncUsers
					where !string.IsNullOrEmpty(u.ExternalApplicationUsername)
					select u.ExternalApplicationUsername).ToList<string>();
				bool flag2 = app.Organizer != null && !string.IsNullOrEmpty(app.Organizer.Username) && allSyncUsers.Contains(app.Organizer.Username);
				if (flag2)
				{
					text = app.Organizer.Username;
				}
				else
				{
					ExternalAttendee externalAttendee = app.Attendees.FirstOrDefault<ExternalAttendee>((ExternalAttendee a) => allSyncUsers.Contains(a.Username));
					text = ((externalAttendee != null) ? (externalAttendee.Username ?? string.Empty) : string.Empty);
				}
			}
			return text;
		}
	}
}
