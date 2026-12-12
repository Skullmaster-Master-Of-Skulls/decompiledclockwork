using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace System.ComponentModel.Design.Data
{
	/// <summary>Implements the basic functionality required of a service for providing access to a data source at the <see langword="EnvDTE.Project" /> level.</summary>
	// Token: 0x020001FA RID: 506
	[Guid("ABE5C1F0-C96E-40c4-A22D-4A5CEC899BDC")]
	public abstract class DataSourceProviderService
	{
		/// <summary>When overridden in a derived class, gets the value indicating whether the service supports adding a new data source using <see cref="M:System.ComponentModel.Design.Data.DataSourceProviderService.InvokeAddNewDataSource(System.Windows.Forms.IWin32Window,System.Windows.Forms.FormStartPosition)" />.</summary>
		/// <returns>
		///   <see langword="true" /> if the service supports adding a new data source using <see cref="M:System.ComponentModel.Design.Data.DataSourceProviderService.InvokeAddNewDataSource(System.Windows.Forms.IWin32Window,System.Windows.Forms.FormStartPosition)" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06001320 RID: 4896
		public abstract bool SupportsAddNewDataSource { get; }

		/// <summary>When overridden in a derived class, gets the value indicating whether the service supports configuring data sources using <see cref="M:System.ComponentModel.Design.Data.DataSourceProviderService.InvokeConfigureDataSource(System.Windows.Forms.IWin32Window,System.Windows.Forms.FormStartPosition,System.ComponentModel.Design.Data.DataSourceDescriptor)" />.</summary>
		/// <returns>
		///   <see langword="true" /> if the service supports configuring a data source using <see cref="M:System.ComponentModel.Design.Data.DataSourceProviderService.InvokeConfigureDataSource(System.Windows.Forms.IWin32Window,System.Windows.Forms.FormStartPosition,System.ComponentModel.Design.Data.DataSourceDescriptor)" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06001321 RID: 4897
		public abstract bool SupportsConfigureDataSource { get; }

		/// <summary>When overridden in a derived class, retrieves the collection of data sources at the <see langword="EnvDTE.Project" /> level.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.Design.Data.DataSourceGroupCollection" />, or <see langword="null" /> if there are no data sources at the <see langword="EnvDTE.Project" /> level.</returns>
		// Token: 0x06001322 RID: 4898
		public abstract DataSourceGroupCollection GetDataSources();

		/// <summary>When overridden in a derived class, invokes the Add New Data Source Wizard.</summary>
		/// <param name="parentWindow">The parent window.</param>
		/// <param name="startPosition">The initial position of a form.</param>
		/// <returns>A <see cref="T:System.ComponentModel.Design.Data.DataSourceGroup" /> collection of newly added data sources, or <see langword="null" /> if no data sources are added.</returns>
		// Token: 0x06001323 RID: 4899
		public abstract DataSourceGroup InvokeAddNewDataSource(IWin32Window parentWindow, FormStartPosition startPosition);

		/// <summary>When overridden in a derived class, invokes the Configure Data Source dialog box on the specified data source.</summary>
		/// <param name="parentWindow">The parent window.</param>
		/// <param name="startPosition">The initial position of a form.</param>
		/// <param name="dataSourceDescriptor">The data source.</param>
		/// <returns>
		///   <see langword="true" /> if any changes were made to that data source; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">The specified data source is invalid or <see langword="null" />.</exception>
		// Token: 0x06001324 RID: 4900
		public abstract bool InvokeConfigureDataSource(IWin32Window parentWindow, FormStartPosition startPosition, DataSourceDescriptor dataSourceDescriptor);

		/// <summary>When overridden in a derived class, creates and returns an instance of the given data source, and adds it to the design surface.</summary>
		/// <param name="host">The designer host.</param>
		/// <param name="dataSourceDescriptor">The data source.</param>
		/// <returns>An <see cref="T:System.Object" /> representing an instance of the added data source.</returns>
		/// <exception cref="T:System.ArgumentException">The type name cannot be created or resolved.</exception>
		// Token: 0x06001325 RID: 4901
		public abstract object AddDataSourceInstance(IDesignerHost host, DataSourceDescriptor dataSourceDescriptor);

		/// <summary>When overridden in a derived class, notifies the service that a component representing a data source was added to the design surface.</summary>
		/// <param name="dsc">The data source component.</param>
		// Token: 0x06001326 RID: 4902
		public abstract void NotifyDataSourceComponentAdded(object dsc);
	}
}
