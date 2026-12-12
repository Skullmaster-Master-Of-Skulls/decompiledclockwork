using System;
using System.Security.Permissions;

namespace System.Web.Compilation
{
	// Token: 0x0200016E RID: 366
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ExpressionEditorAttribute : Attribute
	{
		// Token: 0x0600105E RID: 4190 RVA: 0x00048EB3 File Offset: 0x00047EB3
		public ExpressionEditorAttribute(Type type)
			: this((type != null) ? type.AssemblyQualifiedName : null)
		{
		}

		// Token: 0x0600105F RID: 4191 RVA: 0x00048EC7 File Offset: 0x00047EC7
		public ExpressionEditorAttribute(string typeName)
		{
			if (string.IsNullOrEmpty(typeName))
			{
				throw new ArgumentNullException("typeName");
			}
			this._editorTypeName = typeName;
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06001060 RID: 4192 RVA: 0x00048EE9 File Offset: 0x00047EE9
		public string EditorTypeName
		{
			get
			{
				return this._editorTypeName;
			}
		}

		// Token: 0x06001061 RID: 4193 RVA: 0x00048EF4 File Offset: 0x00047EF4
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ExpressionEditorAttribute expressionEditorAttribute = obj as ExpressionEditorAttribute;
			return expressionEditorAttribute != null && expressionEditorAttribute.EditorTypeName == this.EditorTypeName;
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x00048F24 File Offset: 0x00047F24
		public override int GetHashCode()
		{
			return this.EditorTypeName.GetHashCode();
		}

		// Token: 0x04001650 RID: 5712
		private string _editorTypeName;
	}
}
