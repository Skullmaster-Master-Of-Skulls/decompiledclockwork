using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace System.Web.ModelBinding
{
	/// <summary>Describes a complex model, using a collection rather than individual properties as the data store.</summary>
	// Token: 0x02000634 RID: 1588
	public class ComplexModel
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ComplexModel" /> class.</summary>
		/// <param name="modelMetadata">Metadata for the model.</param>
		/// <param name="propertyMetadata">Metadata for the properties of the model.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="modelMetadata" /> or <paramref name="propertyMetadata" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06004EEB RID: 20203 RVA: 0x00112838 File Offset: 0x00110A38
		public ComplexModel(ModelMetadata modelMetadata, IEnumerable<ModelMetadata> propertyMetadata)
		{
			if (modelMetadata == null)
			{
				throw new ArgumentNullException("modelMetadata");
			}
			if (propertyMetadata == null)
			{
				throw new ArgumentNullException("propertyMetadata");
			}
			this.ModelMetadata = modelMetadata;
			this.PropertyMetadata = new ReadOnlyCollection<ModelMetadata>(propertyMetadata.ToList<ModelMetadata>());
			this.Results = new Dictionary<ModelMetadata, ComplexModelResult>();
		}

		/// <summary>Gets the metadata for the model.</summary>
		/// <returns>The metadata for the model.</returns>
		// Token: 0x170016CF RID: 5839
		// (get) Token: 0x06004EEC RID: 20204 RVA: 0x0011288A File Offset: 0x00110A8A
		// (set) Token: 0x06004EED RID: 20205 RVA: 0x00112892 File Offset: 0x00110A92
		public ModelMetadata ModelMetadata { get; private set; }

		/// <summary>Gets the metadata for the properties of the model.</summary>
		/// <returns>The metadata for the properties of the model.</returns>
		// Token: 0x170016D0 RID: 5840
		// (get) Token: 0x06004EEE RID: 20206 RVA: 0x0011289B File Offset: 0x00110A9B
		// (set) Token: 0x06004EEF RID: 20207 RVA: 0x001128A3 File Offset: 0x00110AA3
		public ReadOnlyCollection<ModelMetadata> PropertyMetadata { get; private set; }

		/// <summary>Gets a collection that contains entries that correspond to each property for which binding was attempted.</summary>
		/// <returns>Metadata for model properties for which model binding was attempted.</returns>
		// Token: 0x170016D1 RID: 5841
		// (get) Token: 0x06004EF0 RID: 20208 RVA: 0x001128AC File Offset: 0x00110AAC
		// (set) Token: 0x06004EF1 RID: 20209 RVA: 0x001128B4 File Offset: 0x00110AB4
		public IDictionary<ModelMetadata, ComplexModelResult> Results { get; private set; }
	}
}
