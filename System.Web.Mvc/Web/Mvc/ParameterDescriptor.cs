using System;
using System.Reflection;

namespace System.Web.Mvc
{
	/// <summary>Contains information that describes a parameter.</summary>
	// Token: 0x020001B1 RID: 433
	public abstract class ParameterDescriptor : ICustomAttributeProvider
	{
		/// <summary>Gets the action descriptor.</summary>
		/// <returns>The action descriptor.</returns>
		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000C3A RID: 3130
		public abstract ActionDescriptor ActionDescriptor { get; }

		/// <summary>Gets the binding information.</summary>
		/// <returns>The binding information.</returns>
		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000C3B RID: 3131 RVA: 0x000208CB File Offset: 0x0001EACB
		public virtual ParameterBindingInfo BindingInfo
		{
			get
			{
				return ParameterDescriptor._emptyBindingInfo;
			}
		}

		/// <summary>Gets the default value of the parameter.</summary>
		/// <returns>The default value of the parameter.</returns>
		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000C3C RID: 3132 RVA: 0x000208D2 File Offset: 0x0001EAD2
		public virtual object DefaultValue
		{
			get
			{
				return null;
			}
		}

		/// <summary>Gets the name of the parameter.</summary>
		/// <returns>The name of the parameter.</returns>
		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000C3D RID: 3133
		public abstract string ParameterName { get; }

		/// <summary>Gets the type of the parameter.</summary>
		/// <returns>The type of the parameter.</returns>
		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000C3E RID: 3134
		public abstract Type ParameterType { get; }

		/// <summary>Returns an array of custom attributes that are defined for this member, excluding named attributes.</summary>
		/// <returns>An array of custom attributes, or an empty array if no custom attributes exist.</returns>
		/// <param name="inherit">true to look up the hierarchy chain for the inherited custom attribute; otherwise, false.</param>
		/// <exception cref="T:System.TypeLoadException">The custom attribute type cannot be loaded.</exception>
		/// <exception cref="T:System.Reflection.AmbiguousMatchException">There is more than one attribute of type <paramref name="attributeType" /> defined for this member.</exception>
		// Token: 0x06000C3F RID: 3135 RVA: 0x000208D5 File Offset: 0x0001EAD5
		public virtual object[] GetCustomAttributes(bool inherit)
		{
			return this.GetCustomAttributes(typeof(object), inherit);
		}

		/// <summary>Returns an array of custom attributes that are defined for this member, identified by type.</summary>
		/// <returns>An array of custom attributes, or an empty array if no custom attributes exist.</returns>
		/// <param name="attributeType">The type of the custom attributes.</param>
		/// <param name="inherit">true to look up the hierarchy chain for the inherited custom attribute; otherwise, false.</param>
		/// <exception cref="T:System.TypeLoadException">The custom attribute type cannot be loaded.</exception>
		/// <exception cref="T:System.Reflection.AmbiguousMatchException">There is more than one attribute of type <paramref name="attributeType" /> defined for this member.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="attributeType" /> parameter is null.</exception>
		// Token: 0x06000C40 RID: 3136 RVA: 0x000208E8 File Offset: 0x0001EAE8
		public virtual object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			if (attributeType == null)
			{
				throw new ArgumentNullException("attributeType");
			}
			return (object[])Array.CreateInstance(attributeType, 0);
		}

		/// <summary>Indicates whether one or more instances of a custom attribute type are defined for this member.</summary>
		/// <returns>true if the custom attribute type is defined for this member; otherwise, false.</returns>
		/// <param name="attributeType">The type of the custom attributes.</param>
		/// <param name="inherit">true to look up the hierarchy chain for the inherited custom attribute; otherwise, false.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="attributeType" /> parameter is null.</exception>
		// Token: 0x06000C41 RID: 3137 RVA: 0x0002090A File Offset: 0x0001EB0A
		public virtual bool IsDefined(Type attributeType, bool inherit)
		{
			if (attributeType == null)
			{
				throw new ArgumentNullException("attributeType");
			}
			return false;
		}

		// Token: 0x0400034A RID: 842
		private static readonly ParameterDescriptor.EmptyParameterBindingInfo _emptyBindingInfo = new ParameterDescriptor.EmptyParameterBindingInfo();

		// Token: 0x020001B2 RID: 434
		private sealed class EmptyParameterBindingInfo : ParameterBindingInfo
		{
		}
	}
}
