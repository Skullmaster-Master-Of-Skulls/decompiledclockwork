using System;
using System.Reflection;

namespace System.Xml.Serialization
{
	/// <summary>Specifies that the member can be further detected by using an enumeration.</summary>
	// Token: 0x0200018E RID: 398
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = false)]
	[__DynamicallyInvokable]
	public class XmlChoiceIdentifierAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlChoiceIdentifierAttribute" /> class.</summary>
		// Token: 0x06001A0B RID: 6667 RVA: 0x00073AC9 File Offset: 0x00071CC9
		[__DynamicallyInvokable]
		public XmlChoiceIdentifierAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlChoiceIdentifierAttribute" /> class.</summary>
		/// <param name="name">The member name that returns the enumeration used to detect a choice. </param>
		// Token: 0x06001A0C RID: 6668 RVA: 0x00073AD1 File Offset: 0x00071CD1
		[__DynamicallyInvokable]
		public XmlChoiceIdentifierAttribute(string name)
		{
			this.name = name;
		}

		/// <summary>Gets or sets the name of the field that returns the enumeration to use when detecting types.</summary>
		/// <returns>The name of a field that returns an enumeration.</returns>
		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06001A0D RID: 6669 RVA: 0x00073AE0 File Offset: 0x00071CE0
		// (set) Token: 0x06001A0E RID: 6670 RVA: 0x00073AF6 File Offset: 0x00071CF6
		[__DynamicallyInvokable]
		public string MemberName
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.name != null)
				{
					return this.name;
				}
				return string.Empty;
			}
			[__DynamicallyInvokable]
			set
			{
				this.name = value;
			}
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06001A0F RID: 6671 RVA: 0x00073AFF File Offset: 0x00071CFF
		// (set) Token: 0x06001A10 RID: 6672 RVA: 0x00073B07 File Offset: 0x00071D07
		internal MemberInfo MemberInfo
		{
			get
			{
				return this.memberInfo;
			}
			set
			{
				this.memberInfo = value;
			}
		}

		// Token: 0x04000BE4 RID: 3044
		private string name;

		// Token: 0x04000BE5 RID: 3045
		private MemberInfo memberInfo;
	}
}
