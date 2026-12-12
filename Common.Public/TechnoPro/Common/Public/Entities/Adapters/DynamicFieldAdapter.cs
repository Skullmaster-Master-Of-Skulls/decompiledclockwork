using System;
using System.Collections.Generic;
using TechnoPro.Common.DataStructure.Tree;
using TechnoPro.Common.Public.Adapters;
using TechnoPro.Common.Public.Entities.DynamicForms;

namespace TechnoPro.Common.Public.Entities.Adapters
{
	// Token: 0x020005C0 RID: 1472
	public static class DynamicFieldAdapter
	{
		// Token: 0x06002F76 RID: 12150 RVA: 0x00036058 File Offset: 0x00034258
		public static bool IsDataEncrypted(this DynamicField field)
		{
			bool flag = field == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				eControlCode controlCode = field.ControlCode;
				eControlCode eControlCode = controlCode;
				if (eControlCode <= eControlCode.MyTextBox)
				{
					if (eControlCode == eControlCode.TextBox)
					{
						goto IL_006A;
					}
					if (eControlCode != eControlCode.DropList)
					{
						if (eControlCode != eControlCode.MyTextBox)
						{
							goto IL_0076;
						}
						goto IL_006A;
					}
				}
				else if (eControlCode <= eControlCode.RtfTextBox)
				{
					if (eControlCode != eControlCode.MaskedTextBox && eControlCode != eControlCode.RtfTextBox)
					{
						goto IL_0076;
					}
					goto IL_006A;
				}
				else
				{
					if (eControlCode == eControlCode.AccommodationTextBox)
					{
						goto IL_006A;
					}
					if (eControlCode != eControlCode.AccommodationDropList)
					{
						goto IL_0076;
					}
				}
				return field.Setting3 == -1;
				IL_006A:
				return field.Setting3 != 0;
				IL_0076:
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x06002F77 RID: 12151 RVA: 0x000360E0 File Offset: 0x000342E0
		public static Forest<DynamicField> FieldListToForest(this List<DynamicField> Fields)
		{
			Forest<DynamicField> forest = new Forest<DynamicField>();
			Stack<TreeNode<DynamicField>> stack = new Stack<TreeNode<DynamicField>>();
			stack.Push(null);
			foreach (DynamicField dynamicField in Fields)
			{
				TreeNode<DynamicField> treeNode = stack.Peek();
				DynamicControlAttribute dynamicControlAttribute = dynamicField.ControlCode.GetDynamicControlAttribute();
				bool isControlCollectionStart = dynamicControlAttribute.IsControlCollectionStart;
				if (isControlCollectionStart)
				{
					TreeNode<DynamicField> treeNode2 = forest.AppendNode(treeNode, dynamicField);
					stack.Push(treeNode2);
				}
				else
				{
					bool isControlCollectionEnd = dynamicControlAttribute.IsControlCollectionEnd;
					if (isControlCollectionEnd)
					{
						stack.Pop();
					}
					else
					{
						forest.AppendNode(treeNode, dynamicField);
					}
				}
			}
			return forest;
		}

		// Token: 0x06002F78 RID: 12152 RVA: 0x000361A8 File Offset: 0x000343A8
		public static DynamicControlAttribute GetDynamicControlAttribute(this eControlCode eControlCodeDTO)
		{
			DynamicControlAttribute dynamicControlAttribute = eControlCodeDTO.GetAttribute<DynamicControlAttribute>();
			bool flag = dynamicControlAttribute == null;
			if (flag)
			{
				dynamicControlAttribute = new DynamicControlAttribute();
			}
			return dynamicControlAttribute;
		}
	}
}
