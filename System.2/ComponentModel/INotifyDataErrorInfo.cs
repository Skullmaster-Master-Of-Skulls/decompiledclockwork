using System;
using System.Collections;

namespace System.ComponentModel
{
	/// <summary>Defines members that data entity classes can implement to provide custom synchronous and asynchronous validation support.</summary>
	// Token: 0x02000567 RID: 1383
	[global::__DynamicallyInvokable]
	public interface INotifyDataErrorInfo
	{
		/// <summary>Gets a value that indicates whether the entity has validation errors.</summary>
		/// <returns>
		///   <see langword="true" /> if the entity currently has validation errors; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x06003398 RID: 13208
		[global::__DynamicallyInvokable]
		bool HasErrors
		{
			[global::__DynamicallyInvokable]
			get;
		}

		/// <summary>Gets the validation errors for a specified property or for the entire entity.</summary>
		/// <param name="propertyName">The name of the property to retrieve validation errors for; or <see langword="null" /> or <see cref="F:System.String.Empty" />, to retrieve entity-level errors.</param>
		/// <returns>The validation errors for the property or entity.</returns>
		// Token: 0x06003399 RID: 13209
		[global::__DynamicallyInvokable]
		IEnumerable GetErrors(string propertyName);

		/// <summary>Occurs when the validation errors have changed for a property or for the entire entity.</summary>
		// Token: 0x1400004D RID: 77
		// (add) Token: 0x0600339A RID: 13210
		// (remove) Token: 0x0600339B RID: 13211
		[global::__DynamicallyInvokable]
		event EventHandler<DataErrorsChangedEventArgs> ErrorsChanged;
	}
}
