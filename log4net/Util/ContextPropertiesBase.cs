using System;

namespace log4net.Util
{
	/// <summary>
	/// Base class for Context Properties implementations
	/// </summary>
	/// <remarks>
	/// <para>
	/// This class defines a basic property get set accessor
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x020000F1 RID: 241
	public abstract class ContextPropertiesBase
	{
		/// <summary>
		/// Gets or sets the value of a property
		/// </summary>
		/// <value>
		/// The value for the property with the specified key
		/// </value>
		/// <remarks>
		/// <para>
		/// Gets or sets the value of a property
		/// </para>
		/// </remarks>
		// Token: 0x1700015F RID: 351
		public abstract object this[string key] { get; set; }
	}
}
