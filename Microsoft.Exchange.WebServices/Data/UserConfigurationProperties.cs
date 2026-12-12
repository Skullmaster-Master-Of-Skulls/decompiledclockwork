using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Identifies the user configuration properties to retrieve.
	/// </summary>
	// Token: 0x0200024D RID: 589
	[Flags]
	public enum UserConfigurationProperties
	{
		/// <summary>
		/// Retrieve the Id property.
		/// </summary>
		// Token: 0x04001201 RID: 4609
		Id = 1,
		/// <summary>
		/// Retrieve the Dictionary property.
		/// </summary>
		// Token: 0x04001202 RID: 4610
		Dictionary = 2,
		/// <summary>
		/// Retrieve the XmlData property.
		/// </summary>
		// Token: 0x04001203 RID: 4611
		XmlData = 4,
		/// <summary>
		/// Retrieve the BinaryData property.
		/// </summary>
		// Token: 0x04001204 RID: 4612
		BinaryData = 8,
		/// <summary>
		/// Retrieve all properties.
		/// </summary>
		// Token: 0x04001205 RID: 4613
		All = 15
	}
}
