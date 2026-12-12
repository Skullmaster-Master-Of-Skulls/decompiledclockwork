using System;
using System.ComponentModel;
using System.Globalization;

namespace System.ServiceProcess.Design
{
	// Token: 0x02000025 RID: 37
	internal class ServiceNameConverter : TypeConverter
	{
		// Token: 0x06000104 RID: 260 RVA: 0x00006909 File Offset: 0x00004B09
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00006928 File Offset: 0x00004B28
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value is string)
			{
				return ((string)value).Trim();
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00006954 File Offset: 0x00004B54
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			ServiceController serviceController = ((context == null) ? null : (context.Instance as ServiceController));
			string text = ".";
			if (serviceController != null)
			{
				text = serviceController.MachineName;
			}
			if (this.values == null || text != this.previousMachineName)
			{
				try
				{
					ServiceController[] services = ServiceController.GetServices(text);
					string[] array = new string[services.Length];
					for (int i = 0; i < services.Length; i++)
					{
						array[i] = services[i].ServiceName;
					}
					this.values = new TypeConverter.StandardValuesCollection(array);
					this.previousMachineName = text;
				}
				catch
				{
				}
			}
			return this.values;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x000069F8 File Offset: 0x00004BF8
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return false;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00002799 File Offset: 0x00000999
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x04000233 RID: 563
		private TypeConverter.StandardValuesCollection values;

		// Token: 0x04000234 RID: 564
		private string previousMachineName;
	}
}
