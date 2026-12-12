using System;
using System.Globalization;

namespace System.Web.ModelBinding
{
	// Token: 0x0200063D RID: 1597
	internal sealed class ElementalValueProvider : IValueProvider
	{
		// Token: 0x06004F16 RID: 20246 RVA: 0x00112C2E File Offset: 0x00110E2E
		public ElementalValueProvider(string name, object rawValue, CultureInfo culture)
		{
			this.Name = name;
			this.RawValue = rawValue;
			this.Culture = culture;
		}

		// Token: 0x170016D9 RID: 5849
		// (get) Token: 0x06004F17 RID: 20247 RVA: 0x00112C4B File Offset: 0x00110E4B
		// (set) Token: 0x06004F18 RID: 20248 RVA: 0x00112C53 File Offset: 0x00110E53
		public CultureInfo Culture { get; private set; }

		// Token: 0x170016DA RID: 5850
		// (get) Token: 0x06004F19 RID: 20249 RVA: 0x00112C5C File Offset: 0x00110E5C
		// (set) Token: 0x06004F1A RID: 20250 RVA: 0x00112C64 File Offset: 0x00110E64
		public string Name { get; private set; }

		// Token: 0x170016DB RID: 5851
		// (get) Token: 0x06004F1B RID: 20251 RVA: 0x00112C6D File Offset: 0x00110E6D
		// (set) Token: 0x06004F1C RID: 20252 RVA: 0x00112C75 File Offset: 0x00110E75
		public object RawValue { get; private set; }

		// Token: 0x06004F1D RID: 20253 RVA: 0x00112C7E File Offset: 0x00110E7E
		public bool ContainsPrefix(string prefix)
		{
			return PrefixContainer.IsPrefixMatch(this.Name, prefix);
		}

		// Token: 0x06004F1E RID: 20254 RVA: 0x00112C8C File Offset: 0x00110E8C
		public ValueProviderResult GetValue(string key)
		{
			if (!string.Equals(key, this.Name, StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}
			return new ValueProviderResult(this.RawValue, Convert.ToString(this.RawValue, this.Culture), this.Culture);
		}
	}
}
