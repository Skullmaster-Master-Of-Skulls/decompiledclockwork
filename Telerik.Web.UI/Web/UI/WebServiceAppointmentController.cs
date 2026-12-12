using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web.Configuration;
using Telerik.Web.UI.Scheduling;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The WebServiceAppointmentController provides a facade over a <see cref="T:Telerik.Web.UI.SchedulerProviderBase" /> object
	/// and is used to call your provider from web services.
	/// </summary>
	// Token: 0x02001A27 RID: 6695
	public class WebServiceAppointmentController : IDisposable
	{
		// Token: 0x17004EBF RID: 20159
		// (get) Token: 0x06010405 RID: 66565 RVA: 0x003A159C File Offset: 0x0039F79C
		private SchedulerProviderBase Provider
		{
			get
			{
				return this._provider;
			}
		}

		// Token: 0x17004EC0 RID: 20160
		// (get) Token: 0x06010406 RID: 66566 RVA: 0x003A15A4 File Offset: 0x0039F7A4
		private RadScheduler Scheduler
		{
			get
			{
				if (this._scheduler == null)
				{
					this._scheduler = new RadScheduler();
					this._scheduler.Provider = this.Provider;
				}
				return this._scheduler;
			}
		}

		// Token: 0x17004EC1 RID: 20161
		// (get) Token: 0x06010407 RID: 66567 RVA: 0x003A15D0 File Offset: 0x0039F7D0
		private AppointmentController Controller
		{
			get
			{
				if (this._controller == null)
				{
					this._controller = new AppointmentController(this.Scheduler);
				}
				return this._controller;
			}
		}

		/// <summary>
		/// A factory for appointment instances.
		/// </summary>
		/// <remarks>
		/// <para>
		/// 	The default factory returns instances of the
		/// 	<see cref="T:Telerik.Web.UI.Appointment">Appointment</see> class.
		/// </para>
		/// <para>
		/// 	WebServiceAppointmentController needs to create appointment instances
		/// 	before passing them to the provider. You can use custom appointment
		/// 	classes by implementing an IAppointmentFactory and setting this property.
		/// </para>
		/// </remarks>
		// Token: 0x17004EC2 RID: 20162
		// (get) Token: 0x06010408 RID: 66568 RVA: 0x003A15F1 File Offset: 0x0039F7F1
		// (set) Token: 0x06010409 RID: 66569 RVA: 0x003A160C File Offset: 0x0039F80C
		public IAppointmentFactory AppointmentFactory
		{
			get
			{
				if (this._appointmentFactory == null)
				{
					this._appointmentFactory = new DefaultAppointmentFactory();
				}
				return this._appointmentFactory;
			}
			set
			{
				this._appointmentFactory = value;
			}
		}

		/// <summary>
		/// Gets or sets the comparer instance used to determine the appointment ordering within the same slot.
		/// By default, appointments are ordered by start time and duration.
		/// </summary>
		/// <remarks>
		/// You need to implement an appointment comparer only if you've overriden
		/// the client-side Telerik.Web.UI.Appointment.prototype.compare(appointment) function.
		/// In this case both the server-side and client-side implementation must work in the same manner.
		/// </remarks>
		// Token: 0x17004EC3 RID: 20163
		// (get) Token: 0x0601040A RID: 66570 RVA: 0x003A1615 File Offset: 0x0039F815
		// (set) Token: 0x0601040B RID: 66571 RVA: 0x003A1630 File Offset: 0x0039F830
		public IComparer<Appointment> AppointmentComparer
		{
			get
			{
				if (this._appointmentComparer == null)
				{
					this._appointmentComparer = new AppointmentComparer();
				}
				return this._appointmentComparer;
			}
			set
			{
				this._appointmentComparer = value;
			}
		}

		/// <summary>
		/// Instantiates a new <see cref="T:Telerik.Web.UI.WebServiceAppointmentController" /> based on the default provider configured
		/// in web.config.
		/// </summary>
		/// <exception cref="T:System.Configuration.ConfigurationException">
		/// If there is no provider configured in the web.config file a <see cref="T:System.Configuration.ConfigurationException" /> will be thrown.
		/// </exception>
		// Token: 0x0601040C RID: 66572 RVA: 0x003A163C File Offset: 0x0039F83C
		public WebServiceAppointmentController()
		{
			RadSchedulerConfigurationSection radSchedulerConfigurationSection = (RadSchedulerConfigurationSection)WebConfigurationManager.GetSection("telerik.web.ui/radScheduler");
			if (radSchedulerConfigurationSection == null)
			{
				throw new ConfigurationErrorsException("The telerik.web.ui/radScheduler section is missing from web.config. Unable to load default provider.");
			}
			this.LoadProvider(radSchedulerConfigurationSection.DefaultAppointmentProvider);
		}

		/// <summary>
		/// Instantiates a new <see cref="T:Telerik.Web.UI.WebServiceAppointmentController" /> by using the specified provider name.
		/// </summary>
		/// <param name="providerName">The name of the provider configured in web.config</param>
		// Token: 0x0601040D RID: 66573 RVA: 0x003A168D File Offset: 0x0039F88D
		public WebServiceAppointmentController(string providerName)
		{
			this.LoadProvider(providerName);
		}

		/// <summary>
		/// Instantiates a new <see cref="T:Telerik.Web.UI.WebServiceAppointmentController" /> based on the supplied <see cref="T:Telerik.Web.UI.SchedulerProviderBase" />
		/// </summary>
		/// <param name="provider">The provider which will be used</param>
		/// <example>
		/// <code lang="CS">
		/// 	XmlSchedulerProvider provider = new XmlSchedulerProvider(Server.MapPath("~/App_Data/data.xml"), true);
		/// 	WebServiceAppointmentController controller = new WebServiceAppointmentController(provider);
		/// </code>
		/// <code lang="VB">
		/// 	Dim provider As New XmlSchedulerProvider(Server.MapPath("~/App_Data/data.xml"), True)
		/// 	Dim controller As New WebServiceAppointmentController(provider)
		/// </code>
		/// </example>
		// Token: 0x0601040E RID: 66574 RVA: 0x003A16B0 File Offset: 0x0039F8B0
		public WebServiceAppointmentController(SchedulerProviderBase provider)
		{
			this._provider = provider;
		}

		// Token: 0x0601040F RID: 66575 RVA: 0x003A16D3 File Offset: 0x0039F8D3
		private IEnumerable<T> GetAppointments<T>(ISchedulerInfo schedulerInfo, Appointment appointment) where T : IAppointmentData, new()
		{
			if (schedulerInfo.UpdateMode != AppointmentUpdateMode.Batch)
			{
				return this.GetAppointment<T>(schedulerInfo, appointment);
			}
			return this.GetAppointments<T>(schedulerInfo);
		}

		/// <summary>
		/// Gets the appointments corresponding to specified time period
		/// </summary>
		/// <param name="schedulerInfo">Contains the current time period</param>
		/// <example>
		/// <code lang="CS">
		/// 	[WebMethod]
		/// 	public IEnumerable&lt;AppointmentData&gt; GetAppointments(SchedulerInfo schedulerInfo)
		/// 	{
		/// 		return Controller.GetAppointments(schedulerInfo);
		/// 	}
		/// </code>
		/// <code lang="VB">
		/// 	&lt;WebMethod&gt; _
		/// 	Public Function GetAppointments(schedulerInfo As SchedulerInfo) As IEnumerable(Of AppointmentData)
		/// 		Return Controller.GetAppointments(schedulerInfo)
		/// 	End Function
		/// </code>
		/// </example>
		// Token: 0x06010410 RID: 66576 RVA: 0x003A16ED File Offset: 0x0039F8ED
		public IEnumerable<AppointmentData> GetAppointments(ISchedulerInfo schedulerInfo)
		{
			return this.GetAppointments<AppointmentData>(schedulerInfo);
		}

		// Token: 0x06010411 RID: 66577 RVA: 0x003A17D4 File Offset: 0x0039F9D4
		public IEnumerable<T> GetAppointment<T>(ISchedulerInfo schedulerInfo, Appointment appointment) where T : IAppointmentData, new()
		{
			this.PopulateAppointments(schedulerInfo);
			List<T> appointmentData = new List<T>();
			if (appointment == null)
			{
				return appointmentData;
			}
			Action<IEnumerable<Appointment>> action = delegate(IEnumerable<Appointment> appointments)
			{
				foreach (Appointment appointment2 in appointments)
				{
					T t = ((default(T) == null) ? new T() : default(T));
					t.CopyFrom(appointment2);
					appointmentData.Add(t);
				}
			};
			if (appointment.IsMaster())
			{
				RecurrenceRule recurrenceRule;
				if (RecurrenceRule.TryParse(appointment.RecurrenceRule, out recurrenceRule))
				{
					recurrenceRule.SetEffectiveRange(schedulerInfo.ViewStart, schedulerInfo.ViewEnd);
					action(this.Scheduler.Appointments.Where<Appointment>((Appointment a) => object.Equals(a.ID, appointment.ID) || object.Equals(a.RecurrenceParentID, appointment.ID)));
				}
			}
			else if (appointment.IsException())
			{
				Appointment parent = this.Scheduler.Appointments.FindByID(appointment.RecurrenceParentID);
				List<Appointment> list = this.Scheduler.Appointments.Where<Appointment>((Appointment a) => object.Equals(a.RecurrenceParentID, parent.ID)).ToList<Appointment>();
				list.Insert(0, parent);
				action(list);
			}
			else if (appointment.IsNotRecurring())
			{
				action(new Appointment[] { appointment });
			}
			return appointmentData;
		}

		/// <summary>
		/// Gets the appointments.
		/// </summary>
		/// <param name="schedulerInfo">The scheduler info.</param>
		/// <returns></returns>
		// Token: 0x06010412 RID: 66578 RVA: 0x003A1DFC File Offset: 0x0039FFFC
		public IEnumerable<T> GetAppointments<T>(ISchedulerInfo schedulerInfo) where T : IAppointmentData, new()
		{
			this.PopulateAppointments(schedulerInfo);
			bool hasDayLimit = schedulerInfo.VisibleAppointmentsPerDay > 0 && schedulerInfo.UpdateMode == AppointmentUpdateMode.Batch;
			if (hasDayLimit)
			{
				this.Scheduler.Appointments.Sort(this.AppointmentComparer);
			}
			Hashtable parentAppointmentKeys = new Hashtable();
			DateTime start = this.Scheduler.UtcDayStart(schedulerInfo.ViewStart);
			DateTime end = this.Scheduler.UtcDayStart(schedulerInfo.ViewEnd);
			end = end.AddDays(1.0);
			LinkedList<T> filteredAppointments = new LinkedList<T>();
			foreach (Appointment appointment in this.Scheduler.Appointments)
			{
				if (appointment.Overlaps(start, end) || appointment.RecurrenceState == RecurrenceState.Master || appointment.Reminders.Count > 0)
				{
					T t = ((default(T) == null) ? new T() : default(T));
					t.CopyFrom(appointment);
					filteredAppointments.AddLast(t);
					if (appointment.RecurrenceParentID != null && !parentAppointmentKeys.ContainsKey(appointment.RecurrenceParentID))
					{
						parentAppointmentKeys.Add(appointment.RecurrenceParentID, null);
					}
				}
			}
			AppointmentsPerDayCounter counter = new AppointmentsPerDayCounter();
			foreach (T aptData in filteredAppointments)
			{
				T t2 = aptData;
				bool flag;
				if (t2.RecurrenceState == RecurrenceState.Master)
				{
					T t3 = aptData;
					flag = t3.Visible;
				}
				else
				{
					flag = false;
				}
				bool visibleMaster = flag;
				T t4 = aptData;
				bool flag2;
				if (t4.RecurrenceState == RecurrenceState.Master)
				{
					Hashtable hashtable = parentAppointmentKeys;
					T t5 = aptData;
					flag2 = hashtable.ContainsKey(t5.ID);
				}
				else
				{
					flag2 = false;
				}
				bool masterWithOccurrences = flag2;
				T t6 = aptData;
				bool withReminders = t6.Reminders.Count > 0;
				T t7 = aptData;
				if (t7.RecurrenceState != RecurrenceState.Master || visibleMaster || masterWithOccurrences || withReminders)
				{
					if (hasDayLimit && !masterWithOccurrences)
					{
						RadScheduler scheduler = this.Scheduler;
						T t8 = aptData;
						DateTime date = scheduler.UtcToDisplay(t8.Start).Date;
						T t9 = aptData;
						DateTime end2 = t9.End;
						T t10 = aptData;
						TimeSpan timeSpan = end2 - t10.Start;
						bool flag3 = counter.RegisterAppointment(date, timeSpan, schedulerInfo);
						if (!flag3)
						{
							continue;
						}
					}
					yield return aptData;
				}
			}
			yield break;
		}

		/// <summary>
		/// Inserts the specified appointment and returns the available appointments.
		/// </summary>
		/// <param name="schedulerInfo">A <see cref="T:Telerik.Web.UI.ISchedulerInfo" /> object which contains the current time period.</param>
		/// <param name="appointmentData">A <see cref="T:Telerik.Web.UI.AppointmentData" /> object which contains the appointment properties.</param>
		/// <example>
		/// <code lang="CS">
		/// [WebMethod]
		/// public IEnumerable&lt;AppointmentData&gt; InsertAppointment(SchedulerInfo schedulerInfo, AppointmentData appointmentData)
		/// {
		/// 	return Controller.InsertAppointment(schedulerInfo, appointmentData);
		/// }
		/// </code>
		/// <code lang="VB">
		/// &lt;WebMethod&gt; _
		/// Public Function InsertAppointment(schedulerInfo As SchedulerInfo, appointmentData As AppointmentData) As IEnumerable(Of AppointmentData)
		/// 	Return Controller.InsertAppointment(schedulerInfo, appointmentData)
		/// End Function
		/// </code>
		/// </example>
		// Token: 0x06010413 RID: 66579 RVA: 0x003A1E20 File Offset: 0x003A0020
		public IEnumerable<AppointmentData> InsertAppointment(ISchedulerInfo schedulerInfo, AppointmentData appointmentData)
		{
			return this.InsertAppointment<AppointmentData>(schedulerInfo, appointmentData);
		}

		/// <summary>
		/// Inserts the appointment.
		/// </summary>
		/// <param name="schedulerInfo">The scheduler info.</param>
		/// <param name="appointmentData">The appointment data.</param>
		/// <returns></returns>
		// Token: 0x06010414 RID: 66580 RVA: 0x003A1E2C File Offset: 0x003A002C
		public IEnumerable<T> InsertAppointment<T>(ISchedulerInfo schedulerInfo, T appointmentData) where T : IAppointmentData, new()
		{
			this.InitializeScheduler(schedulerInfo);
			Appointment appointment = this.Scheduler.CreateAppointment();
			appointmentData.CopyTo(appointment);
			this.Controller.InsertAppointment(schedulerInfo, appointment);
			return this.GetAppointments<T>(schedulerInfo, appointment);
		}

		/// <summary>
		/// Updates the specified appointment and returns the available appointments.
		/// </summary>
		/// <param name="schedulerInfo">A <see cref="T:Telerik.Web.UI.ISchedulerInfo" /> object which contains the current time period.</param>
		/// <param name="appointmentData">A <see cref="T:Telerik.Web.UI.AppointmentData" /> object which contains the appointment properties.</param>
		/// <example>
		/// <code lang="CS">
		/// [WebMethod]
		/// public IEnumerable&lt;AppointmentData&gt; UpdateAppointment(SchedulerInfo schedulerInfo, AppointmentData appointmentData)
		/// {
		/// 	return Controller.UpdateAppointment(schedulerInfo, appointmentData);
		/// }
		/// </code>
		/// <code lang="VB">
		/// &lt;WebMethod&gt; _
		/// Public Function UpdateAppointment(schedulerInfo As SchedulerInfo, appointmentData As AppointmentData) As IEnumerable(Of AppointmentData)
		/// 	Return Controller.UpdateAppointment(schedulerInfo, appointmentData)
		/// End Function
		/// </code>
		/// </example>
		// Token: 0x06010415 RID: 66581 RVA: 0x003A1E6F File Offset: 0x003A006F
		public IEnumerable<AppointmentData> UpdateAppointment(ISchedulerInfo schedulerInfo, AppointmentData appointmentData)
		{
			return this.UpdateAppointment<AppointmentData>(schedulerInfo, appointmentData);
		}

		/// <summary>
		/// Updates the appointment.
		/// </summary>
		/// <param name="schedulerInfo">The scheduler info.</param>
		/// <param name="appointmentData">The appointment data.</param>
		/// <returns></returns>
		// Token: 0x06010416 RID: 66582 RVA: 0x003A1E7C File Offset: 0x003A007C
		public IEnumerable<T> UpdateAppointment<T>(ISchedulerInfo schedulerInfo, T appointmentData) where T : IAppointmentData, new()
		{
			this.PopulateAppointments(schedulerInfo);
			Appointment appointment = this.Scheduler.Appointments.FindByID(appointmentData.ID);
			if (appointment == null)
			{
				return this.GetAppointments<T>(schedulerInfo, null);
			}
			Appointment appointment2 = this.Scheduler.CreateAppointment();
			appointmentData.CopyTo(appointment2);
			this.Controller.UpdateAppointment(schedulerInfo, appointment, appointment2);
			if (schedulerInfo.UpdateMode == AppointmentUpdateMode.Single && appointment2.IsException())
			{
				T t = ((default(T) == null) ? new T() : default(T));
				t.CopyFrom(appointment2);
				return new List<T> { t };
			}
			return this.GetAppointments<T>(schedulerInfo, appointment2);
		}

		/// <summary>
		/// Creates a recurrence exception with the specified appointment data and returns the available appointments.
		/// </summary>
		/// <param name="schedulerInfo">A <see cref="T:Telerik.Web.UI.ISchedulerInfo" /> object which contains the current time period.</param>
		/// <param name="recurrenceExceptionData">A <see cref="T:Telerik.Web.UI.AppointmentData" /> object which contains the exception properties.</param>
		/// <example>
		/// <code lang="CS">
		/// [WebMethod]
		/// public IEnumerable&lt;AppointmentData&gt; CreateRecurrenceException(SchedulerInfo schedulerInfo, AppointmentData recurrenceExceptionData)
		/// {
		/// 	return Controller.CreateRecurrenceException(schedulerInfo, recurrenceExceptionData);
		/// }
		/// </code>
		/// <code lang="VB">
		/// &lt;WebMethod&gt; _
		/// Public Function CreateRecurrenceException(schedulerInfo As SchedulerInfo, recurrenceExceptionData As AppointmentData) As IEnumerable(Of AppointmentData)
		/// 	Return Controller.CreateRecurrenceException(schedulerInfo, recurrenceExceptionData)
		/// End Function
		/// </code>
		/// </example>
		// Token: 0x06010417 RID: 66583 RVA: 0x003A1F3B File Offset: 0x003A013B
		public IEnumerable<AppointmentData> CreateRecurrenceException(ISchedulerInfo schedulerInfo, AppointmentData recurrenceExceptionData)
		{
			return this.CreateRecurrenceException<AppointmentData>(schedulerInfo, recurrenceExceptionData);
		}

		/// <summary>
		/// Creates the recurrence exception.
		/// </summary>
		/// <param name="schedulerInfo">The scheduler info.</param>
		/// <param name="recurrenceExceptionData">The recurrence exception data.</param>
		/// <returns></returns>
		// Token: 0x06010418 RID: 66584 RVA: 0x003A1F48 File Offset: 0x003A0148
		public IEnumerable<T> CreateRecurrenceException<T>(ISchedulerInfo schedulerInfo, T recurrenceExceptionData) where T : IAppointmentData, new()
		{
			this.PopulateAppointments(schedulerInfo);
			Appointment appointment = this.Scheduler.Appointments.FindByID(recurrenceExceptionData.ID);
			Appointment appointment2 = this.Controller.PrepareToEdit(appointment, false);
			object recurrenceParentID = appointment2.RecurrenceParentID;
			appointment2.Resources.Clear();
			appointment2.Reminders.Clear();
			recurrenceExceptionData.CopyTo(appointment2);
			appointment2.ID = null;
			appointment2.RecurrenceParentID = recurrenceParentID;
			appointment2.RecurrenceState = RecurrenceState.Exception;
			this.Controller.UpdateAppointment(schedulerInfo, appointment, appointment2);
			return this.GetAppointments<T>(schedulerInfo, appointment2);
		}

		/// <summary>
		/// Removes all recurrence exceptions of the specified recurrence master and returns the available appointments.
		/// </summary>
		/// <param name="schedulerInfo">A <see cref="T:Telerik.Web.UI.ISchedulerInfo" /> object which contains the current time period.</param>
		/// <param name="masterAppointmentData">A <see cref="T:Telerik.Web.UI.AppointmentData" /> object which is the recurrence master.</param>
		/// <example>
		/// <code lang="CS">
		/// [WebMethod]
		/// public IEnumerable&lt;AppointmentData&gt; RemoveRecurrenceExceptions(SchedulerInfo schedulerInfo, AppointmentData masterAppointmentData)
		/// {
		/// 	return Controller.RemoveRecurrenceExceptions(schedulerInfo, masterAppointmentData);
		/// }
		/// </code>
		/// <code lang="VB">
		/// &lt;WebMethod&gt; _
		/// Public Function RemoveRecurrenceExceptions(schedulerInfo As SchedulerInfo, masterAppointmentData As AppointmentData) As IEnumerable(Of AppointmentData)
		/// 	Return Controller.RemoveRecurrenceExceptions(schedulerInfo, masterAppointmentData)
		/// End Function
		/// </code>
		/// </example>
		// Token: 0x06010419 RID: 66585 RVA: 0x003A1FDE File Offset: 0x003A01DE
		public IEnumerable<AppointmentData> RemoveRecurrenceExceptions(ISchedulerInfo schedulerInfo, AppointmentData masterAppointmentData)
		{
			return this.RemoveRecurrenceExceptions<AppointmentData>(schedulerInfo, masterAppointmentData);
		}

		/// <summary>
		/// Removes the recurrence exceptions.
		/// </summary>
		/// <param name="schedulerInfo">The scheduler info.</param>
		/// <param name="masterAppointmentData">The master appointment data.</param>
		/// <returns></returns>
		// Token: 0x0601041A RID: 66586 RVA: 0x003A1FE8 File Offset: 0x003A01E8
		public IEnumerable<T> RemoveRecurrenceExceptions<T>(ISchedulerInfo schedulerInfo, T masterAppointmentData) where T : IAppointmentData, new()
		{
			this.PopulateAppointments(schedulerInfo);
			Appointment appointment = this.Scheduler.CreateAppointment();
			appointment.Owner = this.Scheduler;
			masterAppointmentData.CopyTo(appointment);
			this.Controller.RemoveRecurrenceExceptions(schedulerInfo, appointment);
			return this.GetAppointments<T>(schedulerInfo, appointment);
		}

		/// <summary>
		/// Returns the resources of all appointments within the specified time period.
		/// </summary>
		/// <param name="schedulerInfo">The time period</param>
		// Token: 0x0601041B RID: 66587 RVA: 0x003A2037 File Offset: 0x003A0237
		public IEnumerable<ResourceData> GetResources(ISchedulerInfo schedulerInfo)
		{
			return this.GetResources<ResourceData>(schedulerInfo);
		}

		/// <summary>
		/// Gets the resources.
		/// </summary>
		/// <param name="schedulerInfo">The scheduler info.</param>
		/// <returns></returns>
		// Token: 0x0601041C RID: 66588 RVA: 0x003A2040 File Offset: 0x003A0240
		public IEnumerable<T> GetResources<T>(ISchedulerInfo schedulerInfo) where T : IResourceData, new()
		{
			this.InitializeScheduler(schedulerInfo);
			List<T> list = new List<T>();
			this.Provider.LegacyOwner = this.Scheduler;
			IDictionary<ResourceType, IEnumerable<Resource>> resources = this.Provider.GetResources(schedulerInfo);
			if (resources != null)
			{
				foreach (ResourceType resourceType in resources.Keys)
				{
					foreach (Resource resource in resources[resourceType])
					{
						T t = ((default(T) == null) ? new T() : default(T));
						t.CopyFrom(resource);
						list.Add(t);
					}
				}
			}
			return list;
		}

		/// <summary>
		/// Deletes the specified appointment and returns the available appointments.
		/// </summary>
		/// <param name="schedulerInfo">A <see cref="T:Telerik.Web.UI.ISchedulerInfo" /> object which contains the current time period.</param>
		/// <param name="appointmentData">A <see cref="T:Telerik.Web.UI.AppointmentData" /> which represents the apointment that shoud be deleted.</param>
		/// <param name="deleteSeries">Specified wether to delete the recurring series if the specified appointment is recurrence master.</param>
		/// <example>
		/// <code lang="CS">
		/// [WebMethod]
		/// public IEnumerable&lt;AppointmentData&gt; DeleteAppointment(SchedulerInfo schedulerInfo, AppointmentData appointmentData, bool deleteSeries)
		/// {
		/// 	return Controller.DeleteAppointment(schedulerInfo, masterAppointmentData, deleteSeries);
		/// }
		/// </code>
		/// <code lang="VB">
		/// &lt;WebMethod&gt; _
		/// Public Function DeleteAppointment(schedulerInfo As SchedulerInfo, appointmentData As AppointmentData, deleteSeries As Bool) As IEnumerable(Of AppointmentData)
		/// 	Return Controller.DeleteAppointment(schedulerInfo, masterAppointmentData, deleteSeries)
		/// End Function
		/// </code>
		/// </example>
		// Token: 0x0601041D RID: 66589 RVA: 0x003A2134 File Offset: 0x003A0334
		public IEnumerable<AppointmentData> DeleteAppointment(ISchedulerInfo schedulerInfo, AppointmentData appointmentData, bool deleteSeries)
		{
			return this.DeleteAppointment<AppointmentData>(schedulerInfo, appointmentData, deleteSeries);
		}

		/// <summary>
		/// Deletes the appointment.
		/// </summary>
		/// <param name="schedulerInfo">The scheduler info.</param>
		/// <param name="appointmentData">The appointment data.</param>
		/// <param name="deleteSeries">The delete series.</param>
		/// <returns></returns>
		// Token: 0x0601041E RID: 66590 RVA: 0x003A2140 File Offset: 0x003A0340
		public IEnumerable<T> DeleteAppointment<T>(ISchedulerInfo schedulerInfo, T appointmentData, bool deleteSeries) where T : IAppointmentData, new()
		{
			this.PopulateAppointments(schedulerInfo);
			Appointment appointment = this.Scheduler.CreateAppointment();
			appointmentData.CopyTo(appointment);
			this.Controller.DeleteAppointment(schedulerInfo, appointment, deleteSeries);
			IEnumerable<T> enumerable = new List<T>();
			if (schedulerInfo.UpdateMode == AppointmentUpdateMode.Single)
			{
				if (!deleteSeries)
				{
					switch (appointment.RecurrenceState)
					{
					case RecurrenceState.Master:
						enumerable = this.GetAppointments<T>(schedulerInfo, appointment);
						break;
					case RecurrenceState.Occurrence:
						enumerable = this.GetAppointments<T>(schedulerInfo, this.Scheduler.Appointments.FindByID(appointment.RecurrenceParentID));
						break;
					}
				}
				return enumerable;
			}
			return this.GetAppointments<T>(schedulerInfo);
		}

		// Token: 0x0601041F RID: 66591 RVA: 0x003A21D9 File Offset: 0x003A03D9
		private void LoadProvider(string providerName)
		{
			if (providerName == "Integrated")
			{
				throw new ConfigurationErrorsException("The Integrated provider is not supported when binding to a Web Service.");
			}
			this._provider = SchedulerProviderFactory.GetProvider(providerName);
		}

		// Token: 0x06010420 RID: 66592 RVA: 0x003A2200 File Offset: 0x003A0400
		private void PopulateAppointments(ISchedulerInfo schedulerInfo)
		{
			this.InitializeScheduler(schedulerInfo);
			this.Provider.LegacyOwner = this.Scheduler;
			IEnumerable<Appointment> appointments = this.Provider.GetAppointments(schedulerInfo);
			foreach (Appointment appointment in appointments)
			{
				appointment.Validate();
				DateTime viewStart = schedulerInfo.ViewStart;
				DateTime dateTime = schedulerInfo.ViewEnd;
				if (appointment.Reminders.Count > 0)
				{
					DateTime dateTime2 = viewStart.Add(this.maxReminderTrigger);
					if (dateTime < dateTime2)
					{
						dateTime = dateTime2;
					}
				}
				this.Controller.AddAppointmentAndExpand(appointment, viewStart, dateTime);
			}
		}

		// Token: 0x06010421 RID: 66593 RVA: 0x003A22B8 File Offset: 0x003A04B8
		private void InitializeScheduler(ISchedulerInfo schedulerInfo)
		{
			this.Scheduler.Appointments.Clear();
			this.Scheduler.VisibleRangeStart = schedulerInfo.ViewStart;
			this.Scheduler.VisibleRangeEnd = schedulerInfo.ViewEnd;
			this.Scheduler.AppointmentFactory = this.AppointmentFactory;
			this.Scheduler.EnableDescriptionField = schedulerInfo.EnableDescriptionField;
			if (schedulerInfo.MinutesPerRow > 0)
			{
				this.Scheduler.MinutesPerRow = schedulerInfo.MinutesPerRow;
			}
			this.Scheduler.TimeZoneOffset = TimeSpan.FromMilliseconds((double)schedulerInfo.TimeZoneOffset);
		}

		/// <summary>
		/// Performs application-defined tasks associated with freeing, releasing,
		/// or resetting unmanaged resources.
		/// </summary>
		// Token: 0x06010422 RID: 66594 RVA: 0x003A234A File Offset: 0x003A054A
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06010423 RID: 66595 RVA: 0x003A2353 File Offset: 0x003A0553
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this._scheduler != null)
			{
				this._scheduler.Dispose();
				this._scheduler = null;
			}
		}

		// Token: 0x04004948 RID: 18760
		private SchedulerProviderBase _provider;

		// Token: 0x04004949 RID: 18761
		private AppointmentController _controller;

		// Token: 0x0400494A RID: 18762
		private RadScheduler _scheduler;

		// Token: 0x0400494B RID: 18763
		private IAppointmentFactory _appointmentFactory;

		// Token: 0x0400494C RID: 18764
		private IComparer<Appointment> _appointmentComparer;

		// Token: 0x0400494D RID: 18765
		private readonly TimeSpan maxReminderTrigger = TimeSpan.FromDays(14.0);
	}
}
