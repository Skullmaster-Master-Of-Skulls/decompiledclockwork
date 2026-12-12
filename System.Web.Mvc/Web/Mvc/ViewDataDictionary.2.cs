using System;

namespace System.Web.Mvc
{
	/// <summary>Represents a container that is used to pass strongly typed data between a controller and a view.</summary>
	/// <typeparam name="TModel">The type of the model.</typeparam>
	// Token: 0x020001DD RID: 477
	public class ViewDataDictionary<TModel> : ViewDataDictionary
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.ViewDataDictionary`1" /> class.</summary>
		// Token: 0x06000E3D RID: 3645 RVA: 0x00025B7C File Offset: 0x00023D7C
		public ViewDataDictionary()
			: base(default(TModel))
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.ViewDataDictionary`1" /> class by using the specified model.</summary>
		/// <param name="model">The data model to use for the view.</param>
		// Token: 0x06000E3E RID: 3646 RVA: 0x00025B9D File Offset: 0x00023D9D
		public ViewDataDictionary(TModel model)
			: base(model)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.ViewDataDictionary`1" /> class by using the specified view data dictionary.</summary>
		/// <param name="viewDataDictionary">An existing view data dictionary to copy into this instance.</param>
		// Token: 0x06000E3F RID: 3647 RVA: 0x00025BAB File Offset: 0x00023DAB
		public ViewDataDictionary(ViewDataDictionary viewDataDictionary)
			: base(viewDataDictionary)
		{
		}

		/// <summary>Gets or sets the model.</summary>
		/// <returns>A reference to the data model.</returns>
		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000E40 RID: 3648 RVA: 0x00025BB4 File Offset: 0x00023DB4
		// (set) Token: 0x06000E41 RID: 3649 RVA: 0x00025BC1 File Offset: 0x00023DC1
		public new TModel Model
		{
			get
			{
				return (TModel)((object)base.Model);
			}
			set
			{
				this.SetModel(value);
			}
		}

		/// <summary>Gets or sets information about the model.</summary>
		/// <returns>Information about the model.</returns>
		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x00025BD0 File Offset: 0x00023DD0
		// (set) Token: 0x06000E43 RID: 3651 RVA: 0x00025C07 File Offset: 0x00023E07
		public override ModelMetadata ModelMetadata
		{
			get
			{
				ModelMetadata modelMetadata = base.ModelMetadata;
				if (modelMetadata == null)
				{
					modelMetadata = (base.ModelMetadata = ModelMetadataProviders.Current.GetMetadataForType(null, typeof(TModel)));
				}
				return modelMetadata;
			}
			set
			{
				base.ModelMetadata = value;
			}
		}

		/// <summary>Sets the data model to use for the view.</summary>
		/// <param name="value">The data model to use for the view.</param>
		/// <exception cref="T:System.InvalidOperationException">An error occurred while the model was being set.</exception>
		// Token: 0x06000E44 RID: 3652 RVA: 0x00025C10 File Offset: 0x00023E10
		protected override void SetModel(object value)
		{
			bool flag = TypeHelpers.IsCompatibleObject<TModel>(value);
			if (flag)
			{
				base.SetModel((TModel)((object)value));
				return;
			}
			InvalidOperationException ex = ((value != null) ? Error.ViewDataDictionary_WrongTModelType(value.GetType(), typeof(TModel)) : Error.ViewDataDictionary_ModelCannotBeNull(typeof(TModel)));
			throw ex;
		}
	}
}
