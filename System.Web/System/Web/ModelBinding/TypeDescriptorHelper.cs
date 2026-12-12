using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace System.Web.ModelBinding
{
	// Token: 0x0200066A RID: 1642
	internal static class TypeDescriptorHelper
	{
		// Token: 0x06005047 RID: 20551 RVA: 0x0011518E File Offset: 0x0011338E
		public static ICustomTypeDescriptor Get(Type type)
		{
			return new AssociatedMetadataTypeTypeDescriptionProvider(type).GetTypeDescriptor(type);
		}
	}
}
