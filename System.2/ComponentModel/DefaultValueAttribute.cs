using System;

namespace System.ComponentModel
{
	/// <summary>Specifies the default value for a property.</summary>
	// Token: 0x0200053C RID: 1340
	[AttributeUsage(AttributeTargets.All)]
	[global::__DynamicallyInvokable]
	public class DefaultValueAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DefaultValueAttribute" /> class, converting the specified value to the specified type, and using an invariant culture as the translation context.</summary>
		/// <param name="type">A <see cref="T:System.Type" /> that represents the type to convert the value to.</param>
		/// <param name="value">A <see cref="T:System.String" /> that can be converted to the type using the <see cref="T:System.ComponentModel.TypeConverter" /> for the type and the U.S. English culture.</param>
		// Token: 0x06003271 RID: 12913 RVA: 0x000E1AD4 File Offset: 0x000DFCD4
		[global::__DynamicallyInvokable]
		public DefaultValueAttribute(Type type, string value)
		{
			try
			{
				this.value = TypeDescriptor.GetConverter(type).ConvertFromInvariantString(value);
			}
			catch
			{
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DefaultValueAttribute" /> class using a Unicode character.</summary>
		/// <param name="value">A Unicode character that is the default value.</param>
		// Token: 0x06003272 RID: 12914 RVA: 0x000E1B10 File Offset: 0x000DFD10
		[global::__DynamicallyInvokable]
		public DefaultValueAttribute(char value)
		{
			this.value = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DefaultValueAttribute" /> class using an 8-bit unsigned integer.</summary>
		/// <param name="value">An 8-bit unsigned integer that is the default value.</param>
		// Token: 0x06003273 RID: 12915 RVA: 0x000E1B24 File Offset: 0x000DFD24
		[global::__DynamicallyInvokable]
		public DefaultValueAttribute(byte value)
		{
			this.value = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DefaultValueAttribute" /> class using a 16-bit signed integer.</summary>
		/// <param name="value">A 16-bit signed integer that is the default value.</param>
		// Token: 0x06003274 RID: 12916 RVA: 0x000E1B38 File Offset: 0x000DFD38
		[global::__DynamicallyInvokable]
		public DefaultValueAttribute(short value)
		{
			this.value = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DefaultValueAttribute" /> class using a 32-bit signed integer.</summary>
		/// <param name="value">A 32-bit signed integer that is the default value.</param>
		// Token: 0x06003275 RID: 12917 RVA: 0x000E1B4C File Offset: 0x000DFD4C
		[global::__DynamicallyInvokable]
		public DefaultValueAttribute(int value)
		{
			this.value = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DefaultValueAttribute" /> class using a 64-bit signed integer.</summary>
		/// <param name="value">A 64-bit signed integer that is the default value.</param>
		// Token: 0x06003276 RID: 12918 RVA: 0x000E1B60 File Offset: 0x000DFD60
		[global::__DynamicallyInvokable]
		public DefaultValueAttribute(long value)
		{
			this.value = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DefaultValueAttribute" /> class using a single-precision floating point number.</summary>
		/// <param name="value">A single-precision floating point number that is the default value.</param>
		// Token: 0x06003277 RID: 12919 RVA: 0x000E1B74 File Offset: 0x000DFD74
		[global::__DynamicallyInvokable]
		public DefaultValueAttribute(float value)
		{
			this.value = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DefaultValueAttribute" /> class using a double-precision floating point number.</summary>
		/// <param name="value">A double-precision floating point number that is the default value.</param>
		// Token: 0x06003278 RID: 12920 RVA: 0x000E1B88 File Offset: 0x000DFD88
		[global::__DynamicallyInvokable]
		public DefaultValueAttribute(double value)
		{
			this.value = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DefaultValueAttribute" /> class using a <see cref="T:System.Boolean" /> value.</summary>
		/// <param name="value">A <see cref="T:System.Boolean" /> that is the default value.</param>
		// Token: 0x06003279 RID: 12921 RVA: 0x000E1B9C File Offset: 0x000DFD9C
		[global::__DynamicallyInvokable]
		public DefaultValueAttribute(bool value)
		{
			this.value = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DefaultValueAttribute" /> class using a <see cref="T:System.String" />.</summary>
		/// <param name="value">A <see cref="T:System.String" /> that is the default value.</param>
		// Token: 0x0600327A RID: 12922 RVA: 0x000E1BB0 File Offset: 0x000DFDB0
		[global::__DynamicallyInvokable]
		public DefaultValueAttribute(string value)
		{
			this.value = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DefaultValueAttribute" /> class.</summary>
		/// <param name="value">An <see cref="T:System.Object" /> that represents the default value.</param>
		// Token: 0x0600327B RID: 12923 RVA: 0x000E1BBF File Offset: 0x000DFDBF
		[global::__DynamicallyInvokable]
		public DefaultValueAttribute(object value)
		{
			this.value = value;
		}

		/// <summary>Gets the default value of the property this attribute is bound to.</summary>
		/// <returns>An <see cref="T:System.Object" /> that represents the default value of the property this attribute is bound to.</returns>
		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x0600327C RID: 12924 RVA: 0x000E1BCE File Offset: 0x000DFDCE
		[global::__DynamicallyInvokable]
		public virtual object Value
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.value;
			}
		}

		/// <summary>Returns whether the value of the given object is equal to the current <see cref="T:System.ComponentModel.DefaultValueAttribute" />.</summary>
		/// <param name="obj">The object to test the value equality of.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the given object is equal to that of the current; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600327D RID: 12925 RVA: 0x000E1BD8 File Offset: 0x000DFDD8
		[global::__DynamicallyInvokable]
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DefaultValueAttribute defaultValueAttribute = obj as DefaultValueAttribute;
			if (defaultValueAttribute == null)
			{
				return false;
			}
			if (this.Value != null)
			{
				return this.Value.Equals(defaultValueAttribute.Value);
			}
			return defaultValueAttribute.Value == null;
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x0600327E RID: 12926 RVA: 0x000E1C1A File Offset: 0x000DFE1A
		[global::__DynamicallyInvokable]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <summary>Sets the default value for the property to which this attribute is bound.</summary>
		/// <param name="value">The default value.</param>
		// Token: 0x0600327F RID: 12927 RVA: 0x000E1C22 File Offset: 0x000DFE22
		protected void SetValue(object value)
		{
			this.value = value;
		}

		// Token: 0x04002965 RID: 10597
		private object value;
	}
}
