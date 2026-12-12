using System;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Represents a primitive property value.
	/// </summary>
	// Token: 0x02000158 RID: 344
	public sealed class ODataPrimitiveValue : ODataValue
	{
		/// <summary>
		/// Creates a new primitive value from the given CLR value.
		/// </summary>
		/// <param name="value">The primitive to wrap.</param>
		/// <remarks>The primitive value should not be an instance of ODataValue.</remarks>
		// Token: 0x06000948 RID: 2376 RVA: 0x0001D2FB File Offset: 0x0001B4FB
		public ODataPrimitiveValue(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException(Strings.ODataPrimitiveValue_CannotCreateODataPrimitiveValueFromNull, null);
			}
			if (!EdmLibraryExtensions.IsPrimitiveType(value.GetType()))
			{
				throw new ODataException(Strings.ODataPrimitiveValue_CannotCreateODataPrimitiveValueFromUnsupportedValueType(value.GetType()));
			}
			this.Value = value;
		}

		/// <summary>
		/// Gets the underlying CLR object wrapped by this <see cref="T:Microsoft.Data.OData.ODataPrimitiveValue" />.
		/// </summary>
		/// <value> The underlying primitive CLR value. </value>
		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x0001D337 File Offset: 0x0001B537
		// (set) Token: 0x0600094A RID: 2378 RVA: 0x0001D33F File Offset: 0x0001B53F
		public object Value { get; private set; }
	}
}
