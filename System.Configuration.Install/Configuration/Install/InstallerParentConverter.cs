using System;
using System.ComponentModel;

namespace System.Configuration.Install
{
	// Token: 0x0200000F RID: 15
	internal class InstallerParentConverter : ReferenceConverter
	{
		// Token: 0x06000071 RID: 113 RVA: 0x000046AF File Offset: 0x000028AF
		public InstallerParentConverter(Type type)
			: base(type)
		{
		}

		// Token: 0x06000072 RID: 114 RVA: 0x000046B8 File Offset: 0x000028B8
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			TypeConverter.StandardValuesCollection standardValues = base.GetStandardValues(context);
			object instance = context.Instance;
			int i = 0;
			int num = 0;
			object[] array = new object[standardValues.Count - 1];
			while (i < standardValues.Count)
			{
				if (standardValues[i] != instance)
				{
					array[num] = standardValues[i];
					num++;
				}
				i++;
			}
			return new TypeConverter.StandardValuesCollection(array);
		}
	}
}
