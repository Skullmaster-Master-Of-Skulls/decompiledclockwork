using System;
using System.Reflection;

namespace System.Web.Mvc
{
	/// <summary>Contains information that describes a reflected action-method parameter.</summary>
	// Token: 0x020001B5 RID: 437
	public class ReflectedParameterDescriptor : ParameterDescriptor
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.ReflectedParameterDescriptor" /> class.</summary>
		/// <param name="parameterInfo">The parameter information.</param>
		/// <param name="actionDescriptor">The action descriptor.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="parameterInfo" /> or <paramref name="actionDescriptor" /> parameter is null.</exception>
		// Token: 0x06000C52 RID: 3154 RVA: 0x00020A75 File Offset: 0x0001EC75
		public ReflectedParameterDescriptor(ParameterInfo parameterInfo, ActionDescriptor actionDescriptor)
		{
			if (parameterInfo == null)
			{
				throw new ArgumentNullException("parameterInfo");
			}
			if (actionDescriptor == null)
			{
				throw new ArgumentNullException("actionDescriptor");
			}
			this.ParameterInfo = parameterInfo;
			this._actionDescriptor = actionDescriptor;
			this._bindingInfo = new ReflectedParameterBindingInfo(parameterInfo);
		}

		/// <summary>Gets the action descriptor.</summary>
		/// <returns>The action descriptor.</returns>
		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000C53 RID: 3155 RVA: 0x00020AB3 File Offset: 0x0001ECB3
		public override ActionDescriptor ActionDescriptor
		{
			get
			{
				return this._actionDescriptor;
			}
		}

		/// <summary>Gets the binding information.</summary>
		/// <returns>The binding information.</returns>
		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000C54 RID: 3156 RVA: 0x00020ABB File Offset: 0x0001ECBB
		public override ParameterBindingInfo BindingInfo
		{
			get
			{
				return this._bindingInfo;
			}
		}

		/// <summary>Gets the default value of the reflected parameter.</summary>
		/// <returns>The default value of the reflected parameter.</returns>
		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000C55 RID: 3157 RVA: 0x00020AC4 File Offset: 0x0001ECC4
		public override object DefaultValue
		{
			get
			{
				object obj;
				if (ParameterInfoUtil.TryGetDefaultValue(this.ParameterInfo, out obj))
				{
					return obj;
				}
				return base.DefaultValue;
			}
		}

		/// <summary>Gets or sets the parameter information.</summary>
		/// <returns>The parameter information.</returns>
		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000C56 RID: 3158 RVA: 0x00020AE8 File Offset: 0x0001ECE8
		// (set) Token: 0x06000C57 RID: 3159 RVA: 0x00020AF0 File Offset: 0x0001ECF0
		public ParameterInfo ParameterInfo { get; private set; }

		/// <summary>Gets the name of the parameter.</summary>
		/// <returns>The name of the parameter.</returns>
		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000C58 RID: 3160 RVA: 0x00020AF9 File Offset: 0x0001ECF9
		public override string ParameterName
		{
			get
			{
				return this.ParameterInfo.Name;
			}
		}

		/// <summary>Gets the type of the parameter.</summary>
		/// <returns>The type of the parameter.</returns>
		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000C59 RID: 3161 RVA: 0x00020B06 File Offset: 0x0001ED06
		public override Type ParameterType
		{
			get
			{
				return this.ParameterInfo.ParameterType;
			}
		}

		/// <summary>Returns an array of custom attributes that are defined for this member, excluding named attributes.</summary>
		/// <returns>An array of custom attributes, or an empty array if no custom attributes exist.</returns>
		/// <param name="inherit">true to look up the hierarchy chain for the inherited custom attribute; otherwise, false.</param>
		/// <exception cref="T:System.TypeLoadException">The custom attribute type cannot be loaded.</exception>
		/// <exception cref="T:System.Reflection.AmbiguousMatchException">There is more than one attribute of type <paramref name="attributeType" /> defined for this member.</exception>
		// Token: 0x06000C5A RID: 3162 RVA: 0x00020B13 File Offset: 0x0001ED13
		public override object[] GetCustomAttributes(bool inherit)
		{
			return this.ParameterInfo.GetCustomAttributes(inherit);
		}

		/// <summary>Returns an array of custom attributes that are defined for this member, identified by type.</summary>
		/// <returns>An array of custom attributes, or an empty array if no custom attributes exist.</returns>
		/// <param name="attributeType">The type of the custom attributes.</param>
		/// <param name="inherit">true to look up the hierarchy chain for the inherited custom attribute; otherwise, false.</param>
		/// <exception cref="T:System.TypeLoadException">The custom attribute type cannot be loaded.</exception>
		/// <exception cref="T:System.Reflection.AmbiguousMatchException">There is more than one attribute of type <paramref name="attributeType" /> defined for this member.</exception>
		// Token: 0x06000C5B RID: 3163 RVA: 0x00020B21 File Offset: 0x0001ED21
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return this.ParameterInfo.GetCustomAttributes(attributeType, inherit);
		}

		/// <summary>Returns a value that indicates whether one or more instances of a custom attribute type are defined for this member.</summary>
		/// <returns>true if the custom attribute type is defined for this member; otherwise, false.</returns>
		/// <param name="attributeType">The type of the custom attributes.</param>
		/// <param name="inherit">true to look up the hierarchy chain for the inherited custom attribute; otherwise, false.</param>
		// Token: 0x06000C5C RID: 3164 RVA: 0x00020B30 File Offset: 0x0001ED30
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return this.ParameterInfo.IsDefined(attributeType, inherit);
		}

		// Token: 0x04000350 RID: 848
		private readonly ActionDescriptor _actionDescriptor;

		// Token: 0x04000351 RID: 849
		private readonly ReflectedParameterBindingInfo _bindingInfo;
	}
}
