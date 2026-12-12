using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a folder containing task items.
	/// </summary>
	// Token: 0x02000193 RID: 403
	[ServiceObjectDefinition("TasksFolder")]
	public class TasksFolder : Folder
	{
		/// <summary>
		/// Initializes an unsaved local instance of <see cref="T:Microsoft.Exchange.WebServices.Data.TasksFolder" />. To bind to an existing tasks folder, use TasksFolder.Bind() instead.
		/// </summary>
		/// <param name="service">The ExchangeService object to which the tasks folder will be bound.</param>
		// Token: 0x060011E3 RID: 4579 RVA: 0x0003380E File Offset: 0x0003280E
		public TasksFolder(ExchangeService service)
			: base(service)
		{
		}

		/// <summary>
		/// Binds to an existing tasks folder and loads the specified set of properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the tasks folder.</param>
		/// <param name="id">The Id of the tasks folder to bind to.</param>
		/// <param name="propertySet">The set of properties to load.</param>
		/// <returns>A TasksFolder instance representing the task folder corresponding to the specified Id.</returns>
		// Token: 0x060011E4 RID: 4580 RVA: 0x00033817 File Offset: 0x00032817
		public new static TasksFolder Bind(ExchangeService service, FolderId id, PropertySet propertySet)
		{
			return service.BindToFolder<TasksFolder>(id, propertySet);
		}

		/// <summary>
		/// Binds to an existing tasks folder and loads its first class properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the tasks folder.</param>
		/// <param name="id">The Id of the tasks folder to bind to.</param>
		/// <returns>A TasksFolder instance representing the task folder corresponding to the specified Id.</returns>
		// Token: 0x060011E5 RID: 4581 RVA: 0x00033821 File Offset: 0x00032821
		public new static TasksFolder Bind(ExchangeService service, FolderId id)
		{
			return TasksFolder.Bind(service, id, PropertySet.FirstClassProperties);
		}

		/// <summary>
		/// Binds to an existing tasks folder and loads the specified set of properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the tasks folder.</param>
		/// <param name="name">The name of the tasks folder to bind to.</param>
		/// <param name="propertySet">The set of properties to load.</param>
		/// <returns>A TasksFolder instance representing the tasks folder with the specified name.</returns>
		// Token: 0x060011E6 RID: 4582 RVA: 0x0003382F File Offset: 0x0003282F
		public new static TasksFolder Bind(ExchangeService service, WellKnownFolderName name, PropertySet propertySet)
		{
			return TasksFolder.Bind(service, new FolderId(name), propertySet);
		}

		/// <summary>
		/// Binds to an existing tasks folder and loads its first class properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the tasks folder.</param>
		/// <param name="name">The name of the tasks folder to bind to.</param>
		/// <returns>A TasksFolder instance representing the tasks folder with the specified name.</returns>
		// Token: 0x060011E7 RID: 4583 RVA: 0x0003383E File Offset: 0x0003283E
		public new static TasksFolder Bind(ExchangeService service, WellKnownFolderName name)
		{
			return TasksFolder.Bind(service, new FolderId(name), PropertySet.FirstClassProperties);
		}

		/// <summary>
		/// Gets the minimum required server version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this service object type is supported.</returns>
		// Token: 0x060011E8 RID: 4584 RVA: 0x00033851 File Offset: 0x00032851
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}
	}
}
