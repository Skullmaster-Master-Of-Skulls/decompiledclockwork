using System;

namespace System.Data.Services.Client
{
	/// <summary>Encapsulates the arguments of a <see cref="E:System.ComponentModel.INotifyPropertyChanged.PropertyChanged" /> delegate</summary>
	// Token: 0x020000F2 RID: 242
	public sealed class EntityChangedParams
	{
		/// <summary>
		/// Construct an EntityChangedParams object.
		/// </summary>
		/// <param name="context">Context to which the entity and propertyValue belong.</param>
		/// <param name="entity">The entity object that has changed.</param>
		/// <param name="propertyName">The property of the target entity object that has changed.</param>
		/// <param name="propertyValue">The current value of the entity property.</param>
		/// <param name="sourceEntitySet">Entity set to which the entity object belongs</param>
		/// <param name="targetEntitySet">Entity set to which the target propertyValue entity belongs</param>
		// Token: 0x0600080C RID: 2060 RVA: 0x00022684 File Offset: 0x00020884
		internal EntityChangedParams(DataServiceContext context, object entity, string propertyName, object propertyValue, string sourceEntitySet, string targetEntitySet)
		{
			this.context = context;
			this.entity = entity;
			this.propertyName = propertyName;
			this.propertyValue = propertyValue;
			this.sourceEntitySet = sourceEntitySet;
			this.targetEntitySet = targetEntitySet;
		}

		/// <summary>The context that is associated with the entity object that has changed.</summary>
		/// <returns>The context that is tracking the changed object.</returns>
		// Token: 0x170001CE RID: 462
		// (get) Token: 0x0600080D RID: 2061 RVA: 0x000226B9 File Offset: 0x000208B9
		public DataServiceContext Context
		{
			get
			{
				return this.context;
			}
		}

		/// <summary>The entity object that has changed.</summary>
		/// <returns>The changed object.</returns>
		// Token: 0x170001CF RID: 463
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x000226C1 File Offset: 0x000208C1
		public object Entity
		{
			get
			{
				return this.entity;
			}
		}

		/// <summary>The name of the property on the entity object that references the target object.</summary>
		/// <returns>The name of the changed property.</returns>
		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x0600080F RID: 2063 RVA: 0x000226C9 File Offset: 0x000208C9
		public string PropertyName
		{
			get
			{
				return this.propertyName;
			}
		}

		/// <summary>The object that is currently referenced by the changed property on the entity object.</summary>
		/// <returns>The current value that references a target entity. </returns>
		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x000226D1 File Offset: 0x000208D1
		public object PropertyValue
		{
			get
			{
				return this.propertyValue;
			}
		}

		/// <summary>The entity set of the source object.</summary>
		/// <returns>An entity set name.</returns>
		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x000226D9 File Offset: 0x000208D9
		public string SourceEntitySet
		{
			get
			{
				return this.sourceEntitySet;
			}
		}

		/// <summary>The entity set to which the target entity object belongs</summary>
		/// <returns>An entity set name.</returns>
		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x000226E1 File Offset: 0x000208E1
		public string TargetEntitySet
		{
			get
			{
				return this.targetEntitySet;
			}
		}

		/// <summary>Context associated with the BindingObserver.</summary>
		// Token: 0x040004C8 RID: 1224
		private readonly DataServiceContext context;

		/// <summary>The entity object that has changed.</summary>
		// Token: 0x040004C9 RID: 1225
		private readonly object entity;

		/// <summary>The property of the entity that has changed.</summary>
		// Token: 0x040004CA RID: 1226
		private readonly string propertyName;

		/// <summary>The current value of the target property.</summary>
		// Token: 0x040004CB RID: 1227
		private readonly object propertyValue;

		/// <summary>Entity set to which the entity object belongs</summary>
		// Token: 0x040004CC RID: 1228
		private readonly string sourceEntitySet;

		/// <summary>Entity set to which the target propertyValue entity belongs</summary>
		// Token: 0x040004CD RID: 1229
		private readonly string targetEntitySet;
	}
}
