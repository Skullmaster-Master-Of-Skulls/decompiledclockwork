using System;
using System.ComponentModel;

namespace System.Web.UI
{
	/// <summary>Declares the base type of the container control of a property that returns an <see cref="T:System.Web.UI.ITemplate" /> interface and is marked with the <see cref="T:System.Web.UI.TemplateContainerAttribute" /> attribute. The control with the <see cref="T:System.Web.UI.ITemplate" /> property must implement the <see cref="T:System.Web.UI.INamingContainer" /> interface. This class cannot be inherited.</summary>
	// Token: 0x0200030A RID: 778
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class TemplateContainerAttribute : Attribute
	{
		/// <summary>Gets the binding direction of the container control.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.BindingDirection" /> indicating the container control's binding direction. The default is <see cref="F:System.ComponentModel.BindingDirection.OneWay" />.</returns>
		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x060023F3 RID: 9203 RVA: 0x00075739 File Offset: 0x00073939
		public BindingDirection BindingDirection
		{
			get
			{
				return this._bindingDirection;
			}
		}

		/// <summary>Gets the container control type.</summary>
		/// <returns>The container control <see cref="T:System.Type" />.</returns>
		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x060023F4 RID: 9204 RVA: 0x00075741 File Offset: 0x00073941
		public Type ContainerType
		{
			get
			{
				return this._containerType;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.TemplateContainerAttribute" /> class using the specified container type.</summary>
		/// <param name="containerType">The <see cref="T:System.Type" /> for the container control. </param>
		// Token: 0x060023F5 RID: 9205 RVA: 0x00075749 File Offset: 0x00073949
		public TemplateContainerAttribute(Type containerType)
			: this(containerType, BindingDirection.OneWay)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.TemplateContainerAttribute" /> class using the specified container type and the <see cref="P:System.Web.UI.TemplateContainerAttribute.BindingDirection" /> property.</summary>
		/// <param name="containerType">The <see cref="T:System.Type" /> for the container control.</param>
		/// <param name="bindingDirection">The <see cref="P:System.Web.UI.TemplateContainerAttribute.BindingDirection" /> for the container control.</param>
		// Token: 0x060023F6 RID: 9206 RVA: 0x00075753 File Offset: 0x00073953
		public TemplateContainerAttribute(Type containerType, BindingDirection bindingDirection)
		{
			this._containerType = containerType;
			this._bindingDirection = bindingDirection;
		}

		// Token: 0x04001CDB RID: 7387
		private Type _containerType;

		// Token: 0x04001CDC RID: 7388
		private BindingDirection _bindingDirection;
	}
}
