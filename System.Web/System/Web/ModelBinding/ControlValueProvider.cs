using System;
using System.ComponentModel;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace System.Web.ModelBinding
{
	/// <summary>Represents a value provider for control values.</summary>
	// Token: 0x02000639 RID: 1593
	public sealed class ControlValueProvider : SimpleValueProvider
	{
		/// <summary>Gets the name of the control property to get the value from.</summary>
		/// <returns>The property name.</returns>
		// Token: 0x170016D6 RID: 5846
		// (get) Token: 0x06004F06 RID: 20230 RVA: 0x00112A81 File Offset: 0x00110C81
		// (set) Token: 0x06004F07 RID: 20231 RVA: 0x00112A89 File Offset: 0x00110C89
		public string PropertyName { get; private set; }

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ControlValueProvider" /> class.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="propertyName">The name of the control property to get the value from.</param>
		// Token: 0x06004F08 RID: 20232 RVA: 0x00112A92 File Offset: 0x00110C92
		public ControlValueProvider(ModelBindingExecutionContext modelBindingExecutionContext, string propertyName)
			: base(modelBindingExecutionContext)
		{
			this.PropertyName = propertyName;
		}

		// Token: 0x06004F09 RID: 20233 RVA: 0x00112AA4 File Offset: 0x00110CA4
		protected override object FetchValue(string controlId)
		{
			if (string.IsNullOrEmpty(controlId))
			{
				return null;
			}
			Control service = base.ModelBindingExecutionContext.GetService<Control>();
			string text = this.PropertyName;
			Control control = service.FindControl(controlId) ?? DataBoundControlHelper.FindControl(service, controlId);
			if (control == null)
			{
				return null;
			}
			ControlValuePropertyAttribute controlValuePropertyAttribute = (ControlValuePropertyAttribute)TypeDescriptor.GetAttributes(control)[typeof(ControlValuePropertyAttribute)];
			if (string.IsNullOrEmpty(text))
			{
				if (controlValuePropertyAttribute == null || string.IsNullOrEmpty(controlValuePropertyAttribute.Name))
				{
					return null;
				}
				text = controlValuePropertyAttribute.Name;
			}
			object obj = DataBinder.Eval(control, text);
			if (controlValuePropertyAttribute != null && controlValuePropertyAttribute.DefaultValue != null && controlValuePropertyAttribute.DefaultValue.Equals(obj))
			{
				return null;
			}
			return obj;
		}
	}
}
