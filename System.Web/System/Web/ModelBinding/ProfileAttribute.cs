using System;

namespace System.Web.ModelBinding
{
	/// <summary>Represents an attribute that specifies that values for model binding are provided by a profile.</summary>
	// Token: 0x02000681 RID: 1665
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
	public sealed class ProfileAttribute : ValueProviderSourceAttribute
	{
		/// <summary>Gets the profile key.</summary>
		/// <returns>The profile key.</returns>
		// Token: 0x1700173B RID: 5947
		// (get) Token: 0x060050DC RID: 20700 RVA: 0x00116C9F File Offset: 0x00114E9F
		// (set) Token: 0x060050DD RID: 20701 RVA: 0x00116CA7 File Offset: 0x00114EA7
		public string Key { get; private set; }

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ProfileAttribute" /> class.</summary>
		// Token: 0x060050DE RID: 20702 RVA: 0x00116CB0 File Offset: 0x00114EB0
		public ProfileAttribute()
			: this(null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ProfileAttribute" /> class, using the profile key.</summary>
		/// <param name="key">The key.</param>
		// Token: 0x060050DF RID: 20703 RVA: 0x00116CB9 File Offset: 0x00114EB9
		public ProfileAttribute(string key)
		{
			this.Key = key;
		}

		/// <summary>Gets the value provider.</summary>
		/// <param name="modelBindingExecutionContext">the execution context.</param>
		/// <returns>A new instance of the <see cref="T:System.Web.ModelBinding.ProfileValueProvider" /> class.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="modelBindingExecutionContext" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060050E0 RID: 20704 RVA: 0x00116CC8 File Offset: 0x00114EC8
		public override IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			return new ProfileValueProvider(modelBindingExecutionContext);
		}

		/// <summary>Gets the model name.</summary>
		/// <returns>The model name.</returns>
		// Token: 0x060050E1 RID: 20705 RVA: 0x00116CDE File Offset: 0x00114EDE
		public override string GetModelName()
		{
			return this.Key;
		}
	}
}
