using System;
using System.ComponentModel;

namespace Newtonsoft.Json.Linq
{
	/// <summary>
	/// Represents a view of a <see cref="T:Newtonsoft.Json.Linq.JProperty" />.
	/// </summary>
	// Token: 0x020000B4 RID: 180
	public class JPropertyDescriptor : PropertyDescriptor
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.Linq.JPropertyDescriptor" /> class.
		/// </summary>
		/// <param name="name">The name.</param>
		// Token: 0x06000A43 RID: 2627 RVA: 0x00029B03 File Offset: 0x00027D03
		public JPropertyDescriptor(string name)
			: base(name, null)
		{
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x00029B0D File Offset: 0x00027D0D
		private static JObject CastInstance(object instance)
		{
			return (JObject)instance;
		}

		/// <summary>
		/// When overridden in a derived class, returns whether resetting an object changes its value.
		/// </summary>
		/// <returns>
		/// <c>true</c> if resetting the component changes its value; otherwise, <c>false</c>.
		/// </returns>
		/// <param name="component">The component to test for reset capability.</param>
		// Token: 0x06000A45 RID: 2629 RVA: 0x00029B15 File Offset: 0x00027D15
		public override bool CanResetValue(object component)
		{
			return false;
		}

		/// <summary>
		/// When overridden in a derived class, gets the current value of the property on a component.
		/// </summary>
		/// <returns>
		/// The value of a property for a given component.
		/// </returns>
		/// <param name="component">The component with the property for which to retrieve the value.</param>
		// Token: 0x06000A46 RID: 2630 RVA: 0x00029B18 File Offset: 0x00027D18
		public override object GetValue(object component)
		{
			return JPropertyDescriptor.CastInstance(component)[this.Name];
		}

		/// <summary>
		/// When overridden in a derived class, resets the value for this property of the component to the default value.
		/// </summary>
		/// <param name="component">The component with the property value that is to be reset to the default value.</param>
		// Token: 0x06000A47 RID: 2631 RVA: 0x00029B2B File Offset: 0x00027D2B
		public override void ResetValue(object component)
		{
		}

		/// <summary>
		/// When overridden in a derived class, sets the value of the component to a different value.
		/// </summary>
		/// <param name="component">The component with the property value that is to be set.</param>
		/// <param name="value">The new value.</param>
		// Token: 0x06000A48 RID: 2632 RVA: 0x00029B30 File Offset: 0x00027D30
		public override void SetValue(object component, object value)
		{
			JToken jtoken = (value as JToken) ?? new JValue(value);
			JPropertyDescriptor.CastInstance(component)[this.Name] = jtoken;
		}

		/// <summary>
		/// When overridden in a derived class, determines a value indicating whether the value of this property needs to be persisted.
		/// </summary>
		/// <returns>
		/// <c>true</c> if the property should be persisted; otherwise, <c>false</c>.
		/// </returns>
		/// <param name="component">The component with the property to be examined for persistence.</param>
		// Token: 0x06000A49 RID: 2633 RVA: 0x00029B60 File Offset: 0x00027D60
		public override bool ShouldSerializeValue(object component)
		{
			return false;
		}

		/// <summary>
		/// When overridden in a derived class, gets the type of the component this property is bound to.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.Type" /> that represents the type of component this property is bound to.
		/// When the <see cref="M:System.ComponentModel.PropertyDescriptor.GetValue(System.Object)" /> or
		/// <see cref="M:System.ComponentModel.PropertyDescriptor.SetValue(System.Object,System.Object)" />
		/// methods are invoked, the object specified might be an instance of this type.
		/// </returns>
		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000A4A RID: 2634 RVA: 0x00029B63 File Offset: 0x00027D63
		public override Type ComponentType
		{
			get
			{
				return typeof(JObject);
			}
		}

		/// <summary>
		/// When overridden in a derived class, gets a value indicating whether this property is read-only.
		/// </summary>
		/// <returns>
		/// <c>true</c> if the property is read-only; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000A4B RID: 2635 RVA: 0x00029B6F File Offset: 0x00027D6F
		public override bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// When overridden in a derived class, gets the type of the property.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.Type" /> that represents the type of the property.
		/// </returns>
		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x00029B72 File Offset: 0x00027D72
		public override Type PropertyType
		{
			get
			{
				return typeof(object);
			}
		}

		/// <summary>
		/// Gets the hash code for the name of the member.
		/// </summary>
		/// <value></value>
		/// <returns>
		/// The hash code for the name of the member.
		/// </returns>
		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000A4D RID: 2637 RVA: 0x00029B7E File Offset: 0x00027D7E
		protected override int NameHashCode
		{
			get
			{
				return base.NameHashCode;
			}
		}
	}
}
