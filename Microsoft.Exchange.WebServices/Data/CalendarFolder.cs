using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a folder containing appointments.
	/// </summary>
	// Token: 0x02000190 RID: 400
	[ServiceObjectDefinition("CalendarFolder")]
	public class CalendarFolder : Folder
	{
		/// <summary>
		/// Binds to an existing calendar folder and loads the specified set of properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the calendar folder.</param>
		/// <param name="id">The Id of the calendar folder to bind to.</param>
		/// <param name="propertySet">The set of properties to load.</param>
		/// <returns>A CalendarFolder instance representing the calendar folder corresponding to the specified Id.</returns>
		// Token: 0x060011CD RID: 4557 RVA: 0x000336D4 File Offset: 0x000326D4
		public new static CalendarFolder Bind(ExchangeService service, FolderId id, PropertySet propertySet)
		{
			return service.BindToFolder<CalendarFolder>(id, propertySet);
		}

		/// <summary>
		/// Binds to an existing calendar folder and loads its first class properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the calendar folder.</param>
		/// <param name="id">The Id of the calendar folder to bind to.</param>
		/// <returns>A CalendarFolder instance representing the calendar folder corresponding to the specified Id.</returns>
		// Token: 0x060011CE RID: 4558 RVA: 0x000336DE File Offset: 0x000326DE
		public new static CalendarFolder Bind(ExchangeService service, FolderId id)
		{
			return CalendarFolder.Bind(service, id, PropertySet.FirstClassProperties);
		}

		/// <summary>
		/// Binds to an existing calendar folder and loads the specified set of properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the calendar folder.</param>
		/// <param name="name">The name of the calendar folder to bind to.</param>
		/// <param name="propertySet">The set of properties to load.</param>
		/// <returns>A CalendarFolder instance representing the calendar folder with the specified name.</returns>
		// Token: 0x060011CF RID: 4559 RVA: 0x000336EC File Offset: 0x000326EC
		public new static CalendarFolder Bind(ExchangeService service, WellKnownFolderName name, PropertySet propertySet)
		{
			return CalendarFolder.Bind(service, new FolderId(name), propertySet);
		}

		/// <summary>
		/// Binds to an existing calendar folder and loads its first class properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the calendar folder.</param>
		/// <param name="name">The name of the calendar folder to bind to.</param>
		/// <returns>A CalendarFolder instance representing the calendar folder with the specified name.</returns>
		// Token: 0x060011D0 RID: 4560 RVA: 0x000336FB File Offset: 0x000326FB
		public new static CalendarFolder Bind(ExchangeService service, WellKnownFolderName name)
		{
			return CalendarFolder.Bind(service, new FolderId(name), PropertySet.FirstClassProperties);
		}

		/// <summary>
		/// Initializes an unsaved local instance of <see cref="T:Microsoft.Exchange.WebServices.Data.CalendarFolder" />. To bind to an existing calendar folder, use CalendarFolder.Bind() instead.
		/// </summary>
		/// <param name="service">The ExchangeService object to which the calendar folder will be bound.</param>
		// Token: 0x060011D1 RID: 4561 RVA: 0x0003370E File Offset: 0x0003270E
		public CalendarFolder(ExchangeService service)
			: base(service)
		{
		}

		/// <summary>
		/// Obtains a list of appointments by searching the contents of this folder and performing recurrence expansion
		/// for recurring appointments. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="view">The view controlling the range of appointments returned.</param>
		/// <returns>An object representing the results of the search operation.</returns>
		// Token: 0x060011D2 RID: 4562 RVA: 0x00033718 File Offset: 0x00032718
		public FindItemsResults<Appointment> FindAppointments(CalendarView view)
		{
			EwsUtilities.ValidateParam(view, "view");
			ServiceResponseCollection<FindItemResponse<Appointment>> serviceResponseCollection = base.InternalFindItems<Appointment>(null, view, null);
			return serviceResponseCollection[0].Results;
		}

		/// <summary>
		/// Gets the minimum required server version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this service object type is supported.</returns>
		// Token: 0x060011D3 RID: 4563 RVA: 0x00033746 File Offset: 0x00032746
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}
	}
}
