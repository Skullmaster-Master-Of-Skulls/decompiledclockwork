using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Represents a single property of an entry.
	/// </summary>
	// Token: 0x020002AF RID: 687
	public sealed class ODataProperty : ODataAnnotatable
	{
		/// <summary>Gets or sets the property name.</summary>
		/// <returns>The property name.</returns>
		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06001732 RID: 5938 RVA: 0x00053E76 File Offset: 0x00052076
		// (set) Token: 0x06001733 RID: 5939 RVA: 0x00053E7E File Offset: 0x0005207E
		public string Name { get; set; }

		/// <summary>Gets or sets the property value.</summary>
		/// <returns>The property value.</returns>
		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06001734 RID: 5940 RVA: 0x00053E88 File Offset: 0x00052088
		// (set) Token: 0x06001735 RID: 5941 RVA: 0x00053EC0 File Offset: 0x000520C0
		public object Value
		{
			get
			{
				if (this.odataOrUntypedValue == null)
				{
					return null;
				}
				ODataUntypedValue odataUntypedValue = this.odataOrUntypedValue as ODataUntypedValue;
				if (odataUntypedValue != null)
				{
					return odataUntypedValue;
				}
				return ((ODataValue)this.odataOrUntypedValue).FromODataValue();
			}
			set
			{
				ODataUntypedValue odataUntypedValue = value as ODataUntypedValue;
				if (odataUntypedValue != null)
				{
					this.odataOrUntypedValue = odataUntypedValue;
					return;
				}
				this.odataOrUntypedValue = value.ToODataValue();
			}
		}

		/// <summary>
		/// Property value, represented as an ODataValue.
		/// </summary>
		/// <remarks>
		/// This value is the same as <see cref="P:Microsoft.Data.OData.ODataProperty.Value" />, except that primitive types are wrapped 
		/// in an instance of ODataPrimitiveValue, and null values are represented by an instance of ODataNullValue.
		/// </remarks>
		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06001736 RID: 5942 RVA: 0x00053EEB File Offset: 0x000520EB
		internal ODataValue ODataValue
		{
			get
			{
				return (ODataValue)this.odataOrUntypedValue;
			}
		}

		/// <summary>
		/// Provides additional serialization information to the <see cref="T:Microsoft.Data.OData.ODataWriter" /> for this <see cref="T:Microsoft.Data.OData.ODataProperty" />.
		/// </summary>
		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06001737 RID: 5943 RVA: 0x00053EF8 File Offset: 0x000520F8
		// (set) Token: 0x06001738 RID: 5944 RVA: 0x00053F00 File Offset: 0x00052100
		internal ODataPropertySerializationInfo SerializationInfo
		{
			get
			{
				return this.serializationInfo;
			}
			set
			{
				this.serializationInfo = value;
			}
		}

		/// <summary>
		/// The value of this property, accessed and set by both <seealso cref="P:Microsoft.Data.OData.ODataProperty.Value" /> and <seealso cref="P:Microsoft.Data.OData.ODataProperty.ODataValue" />.
		/// </summary>
		// Token: 0x04000998 RID: 2456
		private ODataAnnotatable odataOrUntypedValue;

		/// <summary>
		/// Provides additional serialization information to the <see cref="T:Microsoft.Data.OData.ODataWriter" /> for this <see cref="T:Microsoft.Data.OData.ODataProperty" />.
		/// </summary>
		// Token: 0x04000999 RID: 2457
		private ODataPropertySerializationInfo serializationInfo;
	}
}
