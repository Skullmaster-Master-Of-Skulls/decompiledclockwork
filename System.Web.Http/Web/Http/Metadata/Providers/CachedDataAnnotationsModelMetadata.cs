using System;
using System.Collections.Generic;

namespace System.Web.Http.Metadata.Providers
{
	/// <summary>Provides a container for common metadata, for the <see cref="T:System.Web.Http.Metadata.Providers.DataAnnotationsModelMetadataProvider" /> class, for a data model.</summary>
	// Token: 0x02000137 RID: 311
	public class CachedDataAnnotationsModelMetadata : CachedModelMetadata<CachedDataAnnotationsMetadataAttributes>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Metadata.Providers.CachedDataAnnotationsModelMetadata" /> class.</summary>
		/// <param name="prototype">The prototype used to initialize the model metadata.</param>
		/// <param name="modelAccessor">The model accessor.</param>
		// Token: 0x060007CB RID: 1995 RVA: 0x00019FC8 File Offset: 0x000181C8
		public CachedDataAnnotationsModelMetadata(CachedDataAnnotationsModelMetadata prototype, Func<object> modelAccessor)
			: base(prototype, modelAccessor)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Metadata.Providers.CachedDataAnnotationsModelMetadata" /> class.</summary>
		/// <param name="provider">The metadata provider.</param>
		/// <param name="containerType">The type of the container.</param>
		/// <param name="modelType">The type of the model.</param>
		/// <param name="propertyName">The name of the property.</param>
		/// <param name="attributes">The attributes that provides data for the initialization.</param>
		// Token: 0x060007CC RID: 1996 RVA: 0x00019FD2 File Offset: 0x000181D2
		public CachedDataAnnotationsModelMetadata(DataAnnotationsModelMetadataProvider provider, Type containerType, Type modelType, string propertyName, IEnumerable<Attribute> attributes)
			: base(provider, containerType, modelType, propertyName, new CachedDataAnnotationsMetadataAttributes(attributes))
		{
		}

		/// <summary>Retrieves a value that indicates whether empty strings that are posted back in forms should be converted to null.</summary>
		/// <returns>true if empty strings that are posted back in forms should be converted to null; otherwise, false.</returns>
		// Token: 0x060007CD RID: 1997 RVA: 0x00019FE6 File Offset: 0x000181E6
		protected override bool ComputeConvertEmptyStringToNull()
		{
			if (base.PrototypeCache.DisplayFormat == null)
			{
				return base.ComputeConvertEmptyStringToNull();
			}
			return base.PrototypeCache.DisplayFormat.ConvertEmptyStringToNull;
		}

		/// <summary>Retrieves the description of the model.</summary>
		/// <returns>The description of the model.</returns>
		// Token: 0x060007CE RID: 1998 RVA: 0x0001A00C File Offset: 0x0001820C
		protected override string ComputeDescription()
		{
			if (base.PrototypeCache.Display == null)
			{
				return base.ComputeDescription();
			}
			return base.PrototypeCache.Display.GetDescription();
		}

		/// <summary>Retrieves a value that indicates whether the model is read-only.</summary>
		/// <returns>true if the model is read-only; otherwise, false.</returns>
		// Token: 0x060007CF RID: 1999 RVA: 0x0001A034 File Offset: 0x00018234
		protected override bool ComputeIsReadOnly()
		{
			if (base.PrototypeCache.Editable != null)
			{
				return !base.PrototypeCache.Editable.AllowEdit;
			}
			if (base.PrototypeCache.ReadOnly != null)
			{
				return base.PrototypeCache.ReadOnly.IsReadOnly;
			}
			return base.ComputeIsReadOnly();
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x0001A088 File Offset: 0x00018288
		public override string GetDisplayName()
		{
			if (base.PrototypeCache.Display != null)
			{
				string name = base.PrototypeCache.Display.GetName();
				if (name != null)
				{
					return name;
				}
			}
			if (base.PrototypeCache.DisplayName != null)
			{
				string displayName = base.PrototypeCache.DisplayName.DisplayName;
				if (displayName != null)
				{
					return displayName;
				}
			}
			return base.GetDisplayName();
		}
	}
}
