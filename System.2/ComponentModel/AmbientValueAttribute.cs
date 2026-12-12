using System;

namespace System.ComponentModel
{
	/// <summary>Specifies the value to pass to a property to cause the property to get its value from another source. This is known as ambience. This class cannot be inherited.</summary>
	// Token: 0x0200050C RID: 1292
	[AttributeUsage(AttributeTargets.All)]
	public sealed class AmbientValueAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.AmbientValueAttribute" /> class, given the value and its type.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of the <paramref name="value" /> parameter.</param>
		/// <param name="value">The value for this attribute.</param>
		// Token: 0x060030F5 RID: 12533 RVA: 0x000DE204 File Offset: 0x000DC404
		public AmbientValueAttribute(Type type, string value)
		{
			try
			{
				this.value = TypeDescriptor.GetConverter(type).ConvertFromInvariantString(value);
			}
			catch
			{
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.AmbientValueAttribute" /> class, given a Unicode character for its value.</summary>
		/// <param name="value">The value of this attribute.</param>
		// Token: 0x060030F6 RID: 12534 RVA: 0x000DE240 File Offset: 0x000DC440
		public AmbientValueAttribute(char value)
		{
			this.value = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.AmbientValueAttribute" /> class, given an 8-bit unsigned integer for its value.</summary>
		/// <param name="value">The value of this attribute.</param>
		// Token: 0x060030F7 RID: 12535 RVA: 0x000DE254 File Offset: 0x000DC454
		public AmbientValueAttribute(byte value)
		{
			this.value = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.AmbientValueAttribute" /> class, given a 16-bit signed integer for its value.</summary>
		/// <param name="value">The value of this attribute.</param>
		// Token: 0x060030F8 RID: 12536 RVA: 0x000DE268 File Offset: 0x000DC468
		public AmbientValueAttribute(short value)
		{
			this.value = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.AmbientValueAttribute" /> class, given a 32-bit signed integer for its value.</summary>
		/// <param name="value">The value of this attribute.</param>
		// Token: 0x060030F9 RID: 12537 RVA: 0x000DE27C File Offset: 0x000DC47C
		public AmbientValueAttribute(int value)
		{
			this.value = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.AmbientValueAttribute" /> class, given a 64-bit signed integer for its value.</summary>
		/// <param name="value">The value of this attribute.</param>
		// Token: 0x060030FA RID: 12538 RVA: 0x000DE290 File Offset: 0x000DC490
		public AmbientValueAttribute(long value)
		{
			this.value = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.AmbientValueAttribute" /> class, given a single-precision floating point number for its value.</summary>
		/// <param name="value">The value of this attribute.</param>
		// Token: 0x060030FB RID: 12539 RVA: 0x000DE2A4 File Offset: 0x000DC4A4
		public AmbientValueAttribute(float value)
		{
			this.value = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.AmbientValueAttribute" /> class, given a double-precision floating-point number for its value.</summary>
		/// <param name="value">The value of this attribute.</param>
		// Token: 0x060030FC RID: 12540 RVA: 0x000DE2B8 File Offset: 0x000DC4B8
		public AmbientValueAttribute(double value)
		{
			this.value = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.AmbientValueAttribute" /> class, given a Boolean value for its value.</summary>
		/// <param name="value">The value of this attribute.</param>
		// Token: 0x060030FD RID: 12541 RVA: 0x000DE2CC File Offset: 0x000DC4CC
		public AmbientValueAttribute(bool value)
		{
			this.value = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.AmbientValueAttribute" /> class, given a string for its value.</summary>
		/// <param name="value">The value of this attribute.</param>
		// Token: 0x060030FE RID: 12542 RVA: 0x000DE2E0 File Offset: 0x000DC4E0
		public AmbientValueAttribute(string value)
		{
			this.value = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.AmbientValueAttribute" /> class, given an object for its value.</summary>
		/// <param name="value">The value of this attribute.</param>
		// Token: 0x060030FF RID: 12543 RVA: 0x000DE2EF File Offset: 0x000DC4EF
		public AmbientValueAttribute(object value)
		{
			this.value = value;
		}

		/// <summary>Gets the object that is the value of this <see cref="T:System.ComponentModel.AmbientValueAttribute" />.</summary>
		/// <returns>The object that is the value of this <see cref="T:System.ComponentModel.AmbientValueAttribute" />.</returns>
		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x06003100 RID: 12544 RVA: 0x000DE2FE File Offset: 0x000DC4FE
		public object Value
		{
			get
			{
				return this.value;
			}
		}

		/// <summary>Determines whether the specified <see cref="T:System.ComponentModel.AmbientValueAttribute" /> is equal to the current <see cref="T:System.ComponentModel.AmbientValueAttribute" />.</summary>
		/// <param name="obj">The <see cref="T:System.ComponentModel.AmbientValueAttribute" /> to compare with the current <see cref="T:System.ComponentModel.AmbientValueAttribute" />.</param>
		/// <returns>
		///   <see langword="true" /> if the specified <see cref="T:System.ComponentModel.AmbientValueAttribute" /> is equal to the current <see cref="T:System.ComponentModel.AmbientValueAttribute" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003101 RID: 12545 RVA: 0x000DE308 File Offset: 0x000DC508
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			AmbientValueAttribute ambientValueAttribute = obj as AmbientValueAttribute;
			if (ambientValueAttribute == null)
			{
				return false;
			}
			if (this.value != null)
			{
				return this.value.Equals(ambientValueAttribute.Value);
			}
			return ambientValueAttribute.Value == null;
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A hash code for the current <see cref="T:System.ComponentModel.AmbientValueAttribute" />.</returns>
		// Token: 0x06003102 RID: 12546 RVA: 0x000DE34A File Offset: 0x000DC54A
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x040028E9 RID: 10473
		private readonly object value;
	}
}
