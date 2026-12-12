using System;
using System.Collections.Generic;
using System.Globalization;

namespace System.Web.ModelBinding
{
	/// <summary>Represents an attribute that specifies that values for model binding are provided by session state.</summary>
	// Token: 0x02000685 RID: 1669
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
	public sealed class SessionAttribute : ValueProviderSourceAttribute
	{
		/// <summary>Gets the session state name.</summary>
		/// <returns>The session state name.</returns>
		// Token: 0x1700173D RID: 5949
		// (get) Token: 0x060050EC RID: 20716 RVA: 0x00116DAB File Offset: 0x00114FAB
		// (set) Token: 0x060050ED RID: 20717 RVA: 0x00116DB3 File Offset: 0x00114FB3
		public string Name { get; private set; }

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.SessionAttribute" /> class.</summary>
		// Token: 0x060050EE RID: 20718 RVA: 0x00116DBC File Offset: 0x00114FBC
		public SessionAttribute()
			: this(null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.SessionAttribute" /> class, using the session state name.</summary>
		/// <param name="name">The name.</param>
		// Token: 0x060050EF RID: 20719 RVA: 0x00116DC5 File Offset: 0x00114FC5
		public SessionAttribute(string name)
		{
			this.Name = name;
		}

		/// <summary>Gets the value provider.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <returns>A new instance of the <see cref="T:System.Web.ModelBinding.DictionaryValueProvider`1" /> that contains session state values.</returns>
		// Token: 0x060050F0 RID: 20720 RVA: 0x00116DD4 File Offset: 0x00114FD4
		public override IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			HttpSessionStateBase session = modelBindingExecutionContext.HttpContext.Session;
			if (session == null)
			{
				return null;
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
			foreach (object obj in session)
			{
				string text = (string)obj;
				if (text != null)
				{
					dictionary[text] = session[text];
				}
			}
			return new DictionaryValueProvider<object>(dictionary, CultureInfo.InvariantCulture);
		}

		/// <summary>Gets the model name.</summary>
		/// <returns>The model name.</returns>
		// Token: 0x060050F1 RID: 20721 RVA: 0x00116E6C File Offset: 0x0011506C
		public override string GetModelName()
		{
			return this.Name;
		}
	}
}
