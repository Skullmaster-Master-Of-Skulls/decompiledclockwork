using System;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Class to represent a null value with or without type information for URI paremeters.
	/// </summary>
	/// <remarks>This class is only intended for use as a sentinal for null values in URI parameters.  It cannot be used elsewhere.</remarks>
	// Token: 0x020001DE RID: 478
	public sealed class ODataUriNullValue : ODataAnnotatable
	{
		/// <summary>
		/// String representation of the type of this null value. 'null' indicates that no type information was provided.
		/// </summary>
		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000ED2 RID: 3794 RVA: 0x00034A58 File Offset: 0x00032C58
		// (set) Token: 0x06000ED3 RID: 3795 RVA: 0x00034A60 File Offset: 0x00032C60
		public string TypeName { get; set; }
	}
}
