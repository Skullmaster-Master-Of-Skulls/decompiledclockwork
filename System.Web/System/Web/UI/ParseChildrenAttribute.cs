using System;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Defines a metadata attribute that you can use when developing ASP.NET server controls. Use the <see cref="T:System.Web.UI.ParseChildrenAttribute" /> class to indicate how the page parser should treat content nested inside a server control tag declared on a page. This class cannot be inherited.</summary>
	// Token: 0x020002E3 RID: 739
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class ParseChildrenAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.ParseChildrenAttribute" /> class.</summary>
		// Token: 0x06002257 RID: 8791 RVA: 0x000701A1 File Offset: 0x0006E3A1
		public ParseChildrenAttribute()
			: this(false, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.ParseChildrenAttribute" /> class using the <see cref="P:System.Web.UI.ParseChildrenAttribute.ChildrenAsProperties" /> property to determine if the elements that are contained within a server control are parsed as properties of the server control.</summary>
		/// <param name="childrenAsProperties">
		///       <see langword="true" /> to parse the elements as properties of the server control; otherwise, <see langword="false" />. </param>
		// Token: 0x06002258 RID: 8792 RVA: 0x000701AB File Offset: 0x0006E3AB
		public ParseChildrenAttribute(bool childrenAsProperties)
			: this(childrenAsProperties, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.ParseChildrenAttribute" /> class using the <see cref="P:System.Web.UI.ParseChildrenAttribute.ChildControlType" /> property to determine which elements that are contained within a server control are parsed as controls.</summary>
		/// <param name="childControlType">The control type to parse as a property. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="childControlType" /> is <see langword="null" />. </exception>
		// Token: 0x06002259 RID: 8793 RVA: 0x000701B5 File Offset: 0x0006E3B5
		public ParseChildrenAttribute(Type childControlType)
			: this(false, null)
		{
			if (childControlType == null)
			{
				throw new ArgumentNullException("childControlType");
			}
			this._childControlType = childControlType;
		}

		// Token: 0x0600225A RID: 8794 RVA: 0x000701DA File Offset: 0x0006E3DA
		private ParseChildrenAttribute(bool childrenAsProperties, bool allowChanges)
			: this(childrenAsProperties, null)
		{
			this._allowChanges = allowChanges;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.ParseChildrenAttribute" /> class using the <paramref name="childrenAsProperties" /> and <paramref name="defaultProperty" /> parameters.</summary>
		/// <param name="childrenAsProperties">
		///       <see langword="true" /> to parse the elements as properties of the server control; otherwise, <see langword="false" />. </param>
		/// <param name="defaultProperty">A string that defines a collection property of the server control into which nested content is parsed by default. </param>
		// Token: 0x0600225B RID: 8795 RVA: 0x000701EB File Offset: 0x0006E3EB
		public ParseChildrenAttribute(bool childrenAsProperties, string defaultProperty)
		{
			this._childrenAsProps = childrenAsProperties;
			if (this._childrenAsProps)
			{
				this._defaultProperty = defaultProperty;
			}
		}

		/// <summary>Gets a value indicating the allowed type of a control. </summary>
		/// <returns>The control type. The default is <see cref="T:System.Web.UI.Control" />. </returns>
		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x0600225C RID: 8796 RVA: 0x00070210 File Offset: 0x0006E410
		public Type ChildControlType
		{
			get
			{
				if (this._childControlType == null)
				{
					return typeof(Control);
				}
				return this._childControlType;
			}
		}

		/// <summary>Gets or sets a value indicating whether to parse the elements that are contained within a server control as properties.</summary>
		/// <returns>
		///     <see langword="true" /> to parse the elements as properties; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		/// <exception cref="T:System.NotSupportedException">The current <see cref="T:System.Web.UI.ParseChildrenAttribute" /> was invoked with <paramref name="childrenAsProperties" /> set to <see langword="false" />.</exception>
		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x0600225D RID: 8797 RVA: 0x00070231 File Offset: 0x0006E431
		// (set) Token: 0x0600225E RID: 8798 RVA: 0x00070239 File Offset: 0x0006E439
		public bool ChildrenAsProperties
		{
			get
			{
				return this._childrenAsProps;
			}
			set
			{
				if (!this._allowChanges)
				{
					throw new NotSupportedException();
				}
				this._childrenAsProps = value;
			}
		}

		/// <summary>Gets or sets the default property for the server control into which the elements are parsed.</summary>
		/// <returns>The name of the default collection property of the server control into which the elements are parsed.</returns>
		/// <exception cref="T:System.NotSupportedException">The current <see cref="T:System.Web.UI.ParseChildrenAttribute" /> was invoked with <paramref name="childrenAsProperties" /> set to <see langword="false" />.</exception>
		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x0600225F RID: 8799 RVA: 0x00070250 File Offset: 0x0006E450
		// (set) Token: 0x06002260 RID: 8800 RVA: 0x00070266 File Offset: 0x0006E466
		public string DefaultProperty
		{
			get
			{
				if (this._defaultProperty == null)
				{
					return string.Empty;
				}
				return this._defaultProperty;
			}
			set
			{
				if (!this._allowChanges)
				{
					throw new NotSupportedException();
				}
				this._defaultProperty = value;
			}
		}

		/// <summary>Serves as a hash function for the <see cref="T:System.Web.UI.ParseChildrenAttribute" /> object.</summary>
		/// <returns>A hash code for the current <see cref="T:System.Web.UI.ParseChildrenAttribute" /> object. </returns>
		// Token: 0x06002261 RID: 8801 RVA: 0x00070280 File Offset: 0x0006E480
		public override int GetHashCode()
		{
			if (!this._childrenAsProps)
			{
				return HashCodeCombiner.CombineHashCodes(this._childrenAsProps.GetHashCode(), this._childControlType.GetHashCode());
			}
			return HashCodeCombiner.CombineHashCodes(this._childrenAsProps.GetHashCode(), this.DefaultProperty.GetHashCode());
		}

		/// <summary>Determines whether the specified object is equal to the current object.</summary>
		/// <param name="obj">The object to compare with the current object.</param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="obj" /> is equal to the current object; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002262 RID: 8802 RVA: 0x000702CC File Offset: 0x0006E4CC
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ParseChildrenAttribute parseChildrenAttribute = obj as ParseChildrenAttribute;
			if (parseChildrenAttribute == null)
			{
				return false;
			}
			if (!this._childrenAsProps)
			{
				return !parseChildrenAttribute.ChildrenAsProperties && parseChildrenAttribute._childControlType == this._childControlType;
			}
			return parseChildrenAttribute.ChildrenAsProperties && this.DefaultProperty.Equals(parseChildrenAttribute.DefaultProperty);
		}

		/// <summary>Returns a value indicating whether the value of the current instance of the <see cref="T:System.Web.UI.ParseChildrenAttribute" /> class is the default value of the derived class.</summary>
		/// <returns>
		///     <see langword="true" /> if the current <see cref="T:System.Web.UI.ParseChildrenAttribute" /> value is the default instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002263 RID: 8803 RVA: 0x0007032A File Offset: 0x0006E52A
		public override bool IsDefaultAttribute()
		{
			return this.Equals(ParseChildrenAttribute.Default);
		}

		/// <summary>Indicates that the nested content that is contained within the server control is parsed as controls.</summary>
		// Token: 0x04001C37 RID: 7223
		public static readonly ParseChildrenAttribute ParseAsChildren = new ParseChildrenAttribute(false, false);

		/// <summary>Indicates that the nested content that is contained within a server control is parsed as properties of the control. </summary>
		// Token: 0x04001C38 RID: 7224
		public static readonly ParseChildrenAttribute ParseAsProperties = new ParseChildrenAttribute(true, false);

		/// <summary>Defines the default value for the <see cref="T:System.Web.UI.ParseChildrenAttribute" /> class. This field is read-only.</summary>
		// Token: 0x04001C39 RID: 7225
		public static readonly ParseChildrenAttribute Default = ParseChildrenAttribute.ParseAsChildren;

		// Token: 0x04001C3A RID: 7226
		private bool _childrenAsProps;

		// Token: 0x04001C3B RID: 7227
		private string _defaultProperty;

		// Token: 0x04001C3C RID: 7228
		private Type _childControlType;

		// Token: 0x04001C3D RID: 7229
		private bool _allowChanges = true;
	}
}
