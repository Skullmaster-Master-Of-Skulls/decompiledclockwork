using System;

namespace System.Web.Compilation
{
	/// <summary>Specifies the design-time editor of the expression builder. This class cannot be inherited.</summary>
	// Token: 0x0200083B RID: 2107
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public sealed class ExpressionEditorAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Compilation.ExpressionEditorAttribute" /> class using the specified type object.</summary>
		/// <param name="type">The type reference to associate with the <see cref="T:System.Web.UI.Design.ExpressionEditor" />.</param>
		// Token: 0x06006483 RID: 25731 RVA: 0x001603DB File Offset: 0x0015E5DB
		public ExpressionEditorAttribute(Type type)
			: this((type != null) ? type.AssemblyQualifiedName : null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Compilation.ExpressionEditorAttribute" /> class using the specified type name.</summary>
		/// <param name="typeName">The name of the type to associate with the <see cref="T:System.Web.UI.Design.ExpressionEditor" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="typeName" /> is <see langword="null" /> (<see langword="Nothing" /> in Visual Basic).</exception>
		// Token: 0x06006484 RID: 25732 RVA: 0x001603F5 File Offset: 0x0015E5F5
		public ExpressionEditorAttribute(string typeName)
		{
			if (string.IsNullOrEmpty(typeName))
			{
				throw new ArgumentNullException("typeName");
			}
			this._editorTypeName = typeName;
		}

		/// <summary>Used by an expression editor to retrieve the editor type name.</summary>
		/// <returns>The name of the editor type.</returns>
		// Token: 0x17001C51 RID: 7249
		// (get) Token: 0x06006485 RID: 25733 RVA: 0x00160417 File Offset: 0x0015E617
		public string EditorTypeName
		{
			get
			{
				return this._editorTypeName;
			}
		}

		/// <summary>Indicates whether this instance of the <see cref="T:System.Web.Compilation.ExpressionEditorAttribute" /> class and a specified object are equal.</summary>
		/// <param name="obj">An instance of the <see cref="T:System.Web.Compilation.ExpressionEditorAttribute" /> class or a class that derives from it.</param>
		/// <returns>
		///     <see langword="true" /> if value is not <see langword="null" /> and <see cref="P:System.Web.Compilation.ExpressionEditorAttribute.EditorTypeName" /> is equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x06006486 RID: 25734 RVA: 0x00160420 File Offset: 0x0015E620
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ExpressionEditorAttribute expressionEditorAttribute = obj as ExpressionEditorAttribute;
			return expressionEditorAttribute != null && expressionEditorAttribute.EditorTypeName == this.EditorTypeName;
		}

		/// <summary>Retrieves the hash code for the value of this <see cref="T:System.Web.Compilation.ExpressionEditorAttribute" /> attribute.</summary>
		/// <returns>The hash code of the value of this <see cref="T:System.Web.Compilation.ExpressionEditorAttribute" />.</returns>
		// Token: 0x06006487 RID: 25735 RVA: 0x00160450 File Offset: 0x0015E650
		public override int GetHashCode()
		{
			return this.EditorTypeName.GetHashCode();
		}

		// Token: 0x040033E1 RID: 13281
		private string _editorTypeName;
	}
}
