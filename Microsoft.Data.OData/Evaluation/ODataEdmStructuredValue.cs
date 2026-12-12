using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library.Values;
using Microsoft.Data.Edm.Values;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Evaluation
{
	/// <summary>
	/// An <see cref="T:Microsoft.Data.Edm.Values.IEdmValue" /> implementation of an OData entry or complex value.
	/// </summary>
	// Token: 0x02000180 RID: 384
	internal sealed class ODataEdmStructuredValue : EdmValue, IEdmStructuredValue, IEdmValue, IEdmElement
	{
		/// <summary>
		/// Creates a new Edm structured value from an OData entry.
		/// </summary>
		/// <param name="entry">The <see cref="T:Microsoft.Data.OData.ODataEntry" /> to create the structured value for.</param>
		// Token: 0x06000AC8 RID: 2760 RVA: 0x000240A8 File Offset: 0x000222A8
		internal ODataEdmStructuredValue(ODataEntry entry)
			: base(entry.GetEdmType())
		{
			this.properties = entry.NonComputedProperties;
			this.structuredType = ((base.Type == null) ? null : base.Type.AsStructured());
		}

		/// <summary>
		/// Creates a new Edm structured value from an OData complex value.
		/// </summary>
		/// <param name="complexValue">The <see cref="T:Microsoft.Data.OData.ODataComplexValue" /> to create the structured value for.</param>
		// Token: 0x06000AC9 RID: 2761 RVA: 0x000240DE File Offset: 0x000222DE
		internal ODataEdmStructuredValue(ODataComplexValue complexValue)
			: base(complexValue.GetEdmType())
		{
			this.properties = complexValue.Properties;
			this.structuredType = ((base.Type == null) ? null : base.Type.AsStructured());
		}

		/// <summary>
		/// Gets the property values of this structured value.
		/// </summary>
		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000ACA RID: 2762 RVA: 0x000242C4 File Offset: 0x000224C4
		public IEnumerable<IEdmPropertyValue> PropertyValues
		{
			get
			{
				if (this.properties != null)
				{
					foreach (ODataProperty property in this.properties)
					{
						yield return property.GetEdmPropertyValue(this.structuredType);
					}
				}
				yield break;
			}
		}

		/// <summary>
		/// Gets the kind of this value.
		/// </summary>
		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000ACB RID: 2763 RVA: 0x000242E1 File Offset: 0x000224E1
		public override EdmValueKind ValueKind
		{
			get
			{
				return EdmValueKind.Structured;
			}
		}

		/// <summary>
		/// Finds the value corresponding to the provided property name.
		/// </summary>
		/// <param name="propertyName">Property to find the value of.</param>
		/// <returns>The found property, or null if no property was found.</returns>
		// Token: 0x06000ACC RID: 2764 RVA: 0x00024300 File Offset: 0x00022500
		public IEdmPropertyValue FindPropertyValue(string propertyName)
		{
			ODataProperty odataProperty = ((this.properties == null) ? null : this.properties.Where<ODataProperty>((ODataProperty p) => p.Name == propertyName).FirstOrDefault<ODataProperty>());
			if (odataProperty == null)
			{
				return null;
			}
			return odataProperty.GetEdmPropertyValue(this.structuredType);
		}

		/// <summary>Properties of an OData entry or complex value.</summary>
		// Token: 0x040003FF RID: 1023
		private readonly IEnumerable<ODataProperty> properties;

		/// <summary>The type of this structured value.</summary>
		// Token: 0x04000400 RID: 1024
		private readonly IEdmStructuredTypeReference structuredType;
	}
}
