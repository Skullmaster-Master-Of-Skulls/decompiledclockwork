using System;
using System.Collections.Generic;
using System.Data.Services.Client.Metadata;
using Microsoft.Data.OData;

namespace System.Data.Services.Client.Materialization
{
	/// <summary>
	/// Materializer for LoadProperty API call for navigation properties.
	/// </summary>
	// Token: 0x0200003B RID: 59
	internal class ODataLoadNavigationPropertyMaterializer : ODataReaderEntityMaterializer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Services.Client.Materialization.ODataLoadNavigationPropertyMaterializer" /> class.
		/// </summary>
		/// <param name="odataMessageReader">The odata message reader.</param>
		/// <param name="reader">The reader.</param>
		/// <param name="materializerContext">The materializer context.</param>
		/// <param name="entityTrackingAdapter">The entity tracking adapter.</param>
		/// <param name="queryComponents">The query components.</param>
		/// <param name="expectedType">The expected type.</param>
		/// <param name="materializeEntryPlan">The materialize entry plan.</param>
		/// <param name="responseInfo">LoadProperty Response Info object.</param>
		// Token: 0x060001F2 RID: 498 RVA: 0x0000AA98 File Offset: 0x00008C98
		public ODataLoadNavigationPropertyMaterializer(ODataMessageReader odataMessageReader, ODataReaderWrapper reader, IODataMaterializerContext materializerContext, EntityTrackingAdapter entityTrackingAdapter, QueryComponents queryComponents, Type expectedType, ProjectionPlan materializeEntryPlan, LoadPropertyResponseInfo responseInfo)
			: base(odataMessageReader, reader, materializerContext, entityTrackingAdapter, queryComponents, expectedType, materializeEntryPlan)
		{
			this.responseInfo = responseInfo;
			this.items = new List<object>();
		}

		/// <summary>
		/// Implementation of Read/&gt;.
		/// </summary>
		/// <returns>
		/// Return value of Read/&gt;
		/// </returns>
		// Token: 0x060001F3 RID: 499 RVA: 0x0000AAC0 File Offset: 0x00008CC0
		protected override bool ReadImplementation()
		{
			if (this.iteration == 0)
			{
				while (base.ReadImplementation())
				{
					this.items.Add(this.currentValue);
				}
				ClientPropertyAnnotation property = this.responseInfo.Property;
				EntityDescriptor entityDescriptor = this.responseInfo.EntityDescriptor;
				object entity = entityDescriptor.Entity;
				MaterializerEntry materializerEntry = MaterializerEntry.CreateEntryForLoadProperty(entityDescriptor, this.Format, this.responseInfo.MergeOption != MergeOption.NoTracking);
				materializerEntry.ActualType = this.responseInfo.Model.GetClientTypeAnnotation(this.responseInfo.Model.GetOrCreateEdmType(entity.GetType()));
				if (property.IsEntityCollection)
				{
					base.EntryValueMaterializationPolicy.ApplyItemsToCollection(materializerEntry, property, this.items, (this.CurrentFeed != null) ? this.CurrentFeed.NextPageLink : null, this.MaterializeEntryPlan, this.responseInfo.IsContinuation);
				}
				else
				{
					object obj = ((this.items.Count > 0) ? this.items[0] : null);
					base.EntityTrackingAdapter.MaterializationLog.SetLink(materializerEntry, property.PropertyName, obj);
					property.SetValue(entity, obj, property.PropertyName, false);
				}
				this.ApplyLogToContext();
				this.ClearLog();
			}
			if (this.items.Count > this.iteration)
			{
				this.currentValue = this.items[this.iteration];
				this.iteration++;
				return true;
			}
			this.currentValue = null;
			return false;
		}

		/// <summary>
		/// Response Info object.
		/// </summary>
		// Token: 0x04000212 RID: 530
		private LoadPropertyResponseInfo responseInfo;

		/// <summary>
		/// Items that have been read from the feed or entry.
		/// </summary>
		// Token: 0x04000213 RID: 531
		private List<object> items;

		/// <summary>
		/// Iteration of the entity collection reader.
		/// </summary>
		// Token: 0x04000214 RID: 532
		private int iteration;
	}
}
