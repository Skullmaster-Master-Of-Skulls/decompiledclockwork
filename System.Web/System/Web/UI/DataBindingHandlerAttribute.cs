using System;

namespace System.Web.UI
{
	/// <summary>Specifies a design-time class that performs data binding of controls within a designer. This class cannot be inherited.</summary>
	// Token: 0x02000270 RID: 624
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class DataBindingHandlerAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.DataBindingHandlerAttribute" /> class using no parameters. This is the default constructor.</summary>
		// Token: 0x06001DB8 RID: 7608 RVA: 0x00060647 File Offset: 0x0005E847
		public DataBindingHandlerAttribute()
		{
			this._typeName = string.Empty;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.DataBindingHandlerAttribute" /> class of the specified <see cref="T:System.Type" />.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> for the data-binding handler. </param>
		// Token: 0x06001DB9 RID: 7609 RVA: 0x0006065A File Offset: 0x0005E85A
		public DataBindingHandlerAttribute(Type type)
		{
			this._typeName = type.AssemblyQualifiedName;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.DataBindingHandlerAttribute" /> class with the specified type name.</summary>
		/// <param name="typeName">The fully qualified name of the data-binding handler <see cref="T:System.Type" />. </param>
		// Token: 0x06001DBA RID: 7610 RVA: 0x0006066E File Offset: 0x0005E86E
		public DataBindingHandlerAttribute(string typeName)
		{
			this._typeName = typeName;
		}

		/// <summary>Gets the type name of the data-binding handler. </summary>
		/// <returns>The type name of the handler. If the type name is <see langword="null" />, this property returns an empty string ("").</returns>
		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x06001DBB RID: 7611 RVA: 0x0006067D File Offset: 0x0005E87D
		public string HandlerTypeName
		{
			get
			{
				if (this._typeName == null)
				{
					return string.Empty;
				}
				return this._typeName;
			}
		}

		/// <summary>Determines whether two object instances are equal.</summary>
		/// <param name="obj">The object to compare to the current <see cref="T:System.Web.UI.DataBindingHandlerAttribute" />.</param>
		/// <returns>
		///     <see langword="true" /> if the <paramref name="obj" /> parameter equals the <see cref="T:System.Web.UI.DataBindingHandlerAttribute" /> object; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001DBC RID: 7612 RVA: 0x00060694 File Offset: 0x0005E894
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DataBindingHandlerAttribute dataBindingHandlerAttribute = obj as DataBindingHandlerAttribute;
			return dataBindingHandlerAttribute != null && string.Compare(this.HandlerTypeName, dataBindingHandlerAttribute.HandlerTypeName, StringComparison.Ordinal) == 0;
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06001DBD RID: 7613 RVA: 0x000606C8 File Offset: 0x0005E8C8
		public override int GetHashCode()
		{
			return this.HandlerTypeName.GetHashCode();
		}

		// Token: 0x04001964 RID: 6500
		private string _typeName;

		/// <summary>Defines the default attribute for the <see cref="T:System.Web.UI.DataBindingHandlerAttribute" /> class.</summary>
		// Token: 0x04001965 RID: 6501
		public static readonly DataBindingHandlerAttribute Default = new DataBindingHandlerAttribute();
	}
}
