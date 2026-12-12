using System;
using System.CodeDom;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;

namespace System.Windows.Forms.Design
{
	/// <summary>Serializes string dictionaries.</summary>
	// Token: 0x020002F0 RID: 752
	public class ImageListCodeDomSerializer : CodeDomSerializer
	{
		/// <summary>Deserializes the specified serialized Code Document Object Model (CodeDOM) object into an object.</summary>
		/// <param name="manager">A serialization manager interface that is used during the deserialization process.</param>
		/// <param name="codeObject">A serialized CodeDOM object to deserialize.</param>
		/// <returns>The deserialized CodeDOM object.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="manager" /> or <paramref name="codeObject" /> is <see langword="null" />.</exception>
		// Token: 0x06001E0D RID: 7693 RVA: 0x000B65BC File Offset: 0x000B47BC
		public override object Deserialize(IDesignerSerializationManager manager, object codeObject)
		{
			if (manager == null || codeObject == null)
			{
				throw new ArgumentNullException((manager == null) ? "manager" : "codeObject");
			}
			CodeDomSerializer codeDomSerializer = (CodeDomSerializer)manager.GetSerializer(typeof(Component), typeof(CodeDomSerializer));
			if (codeDomSerializer == null)
			{
				return null;
			}
			return codeDomSerializer.Deserialize(manager, codeObject);
		}

		/// <summary>Serializes the specified object into a Code Document Object Model (CodeDOM) object.</summary>
		/// <param name="manager">The serialization manager to use during serialization.</param>
		/// <param name="value">The object to serialize.</param>
		/// <returns>A CodeDOM object representing the object that has been serialized.</returns>
		// Token: 0x06001E0E RID: 7694 RVA: 0x000B6614 File Offset: 0x000B4814
		public override object Serialize(IDesignerSerializationManager manager, object value)
		{
			CodeDomSerializer codeDomSerializer = (CodeDomSerializer)manager.GetSerializer(typeof(ImageList).BaseType, typeof(CodeDomSerializer));
			object obj = codeDomSerializer.Serialize(manager, value);
			ImageList imageList = value as ImageList;
			if (imageList != null)
			{
				StringCollection keys = imageList.Images.Keys;
				if (obj is CodeStatementCollection)
				{
					CodeExpression expression = base.GetExpression(manager, value);
					if (expression != null)
					{
						CodeExpression codeExpression = new CodePropertyReferenceExpression(expression, "Images");
						if (codeExpression != null)
						{
							for (int i = 0; i < keys.Count; i++)
							{
								if (keys[i] != null || keys[i].Length != 0)
								{
									CodeMethodInvokeExpression codeMethodInvokeExpression = new CodeMethodInvokeExpression(codeExpression, "SetKeyName", new CodeExpression[]
									{
										new CodePrimitiveExpression(i),
										new CodePrimitiveExpression(keys[i])
									});
									((CodeStatementCollection)obj).Add(codeMethodInvokeExpression);
								}
							}
						}
					}
				}
			}
			return obj;
		}
	}
}
