using System;
using System.Collections;
using System.Collections.Specialized;
using System.Web.Util;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Represents the personalization attribute. This class cannot be inherited.</summary>
	/// <exception cref="T:System.Web.HttpException">The property is a read-only or write-only public property.- or -The property is a private or protected read/write property.- or -The property has index parameters.</exception>
	// Token: 0x02000553 RID: 1363
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class PersonalizableAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizableAttribute" /> class. </summary>
		// Token: 0x06004547 RID: 17735 RVA: 0x000E481D File Offset: 0x000E2A1D
		public PersonalizableAttribute()
			: this(true, PersonalizationScope.User, false)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizableAttribute" /> class using the provided parameter.</summary>
		/// <param name="isPersonalizable">A Boolean value indicating whether the property can be personalized.</param>
		// Token: 0x06004548 RID: 17736 RVA: 0x000E4828 File Offset: 0x000E2A28
		public PersonalizableAttribute(bool isPersonalizable)
			: this(isPersonalizable, PersonalizationScope.User, false)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizableAttribute" /> class using the provided parameter.</summary>
		/// <param name="scope">A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> indicating the scope of the personalization.</param>
		// Token: 0x06004549 RID: 17737 RVA: 0x000E4833 File Offset: 0x000E2A33
		public PersonalizableAttribute(PersonalizationScope scope)
			: this(true, scope, false)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizableAttribute" /> class using the provided parameters.</summary>
		/// <param name="scope">A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> indicating the scope of the personalization.</param>
		/// <param name="isSensitive">A Boolean value indicating whether the property information is considered sensitive.</param>
		// Token: 0x0600454A RID: 17738 RVA: 0x000E483E File Offset: 0x000E2A3E
		public PersonalizableAttribute(PersonalizationScope scope, bool isSensitive)
			: this(true, scope, isSensitive)
		{
		}

		// Token: 0x0600454B RID: 17739 RVA: 0x000E4849 File Offset: 0x000E2A49
		private PersonalizableAttribute(bool isPersonalizable, PersonalizationScope scope, bool isSensitive)
		{
			this._isPersonalizable = isPersonalizable;
			this._isSensitive = isSensitive;
			if (this._isPersonalizable)
			{
				this._scope = scope;
			}
		}

		/// <summary>Gets the setting that indicates whether the attribute can be personalized, as established by one of the constructors.</summary>
		/// <returns>
		///     <see langword="true" /> if the property can be personalized; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001472 RID: 5234
		// (get) Token: 0x0600454C RID: 17740 RVA: 0x000E486E File Offset: 0x000E2A6E
		public bool IsPersonalizable
		{
			get
			{
				return this._isPersonalizable;
			}
		}

		/// <summary>Gets the setting that indicates whether the attribute is sensitive, as established by one of the constructors.</summary>
		/// <returns>
		///     <see langword="true" /> if the property is sensitive; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001473 RID: 5235
		// (get) Token: 0x0600454D RID: 17741 RVA: 0x000E4876 File Offset: 0x000E2A76
		public bool IsSensitive
		{
			get
			{
				return this._isSensitive;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> enumeration value for the class instance, as set by one of the constructors.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> enumeration value.</returns>
		// Token: 0x17001474 RID: 5236
		// (get) Token: 0x0600454E RID: 17742 RVA: 0x000E487E File Offset: 0x000E2A7E
		public PersonalizationScope Scope
		{
			get
			{
				return this._scope;
			}
		}

		/// <summary>When overridden, returns a Boolean evaluation of the current instance of <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizableAttribute" /> and another <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizableAttribute" /> instance supplied as a parameter.</summary>
		/// <param name="obj">The <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizableAttribute" /> to be compared to the current instance.</param>
		/// <returns>
		///     <see langword="true" /> if the values are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600454F RID: 17743 RVA: 0x000E4888 File Offset: 0x000E2A88
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			PersonalizableAttribute personalizableAttribute = obj as PersonalizableAttribute;
			return personalizableAttribute != null && (personalizableAttribute.IsPersonalizable == this.IsPersonalizable && personalizableAttribute.Scope == this.Scope) && personalizableAttribute.IsSensitive == this.IsSensitive;
		}

		/// <summary>When overridden, returns a hash code of the attribute.</summary>
		/// <returns>A hash code in the form of an integer.</returns>
		// Token: 0x06004550 RID: 17744 RVA: 0x000E48D3 File Offset: 0x000E2AD3
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes(this._isPersonalizable.GetHashCode(), this._scope.GetHashCode(), this._isSensitive.GetHashCode());
		}

		/// <summary>Returns a collection of <see cref="T:System.Reflection.PropertyInfo" /> objects for the properties that match the parameter type and are marked as personalizable.</summary>
		/// <param name="type">The type on which to look for <see langword="Personalizable" /> properties.</param>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> of personalizable properties.</returns>
		/// <exception cref="T:System.Web.HttpException">A public property on the type is marked as personalizable but is read-only.</exception>
		// Token: 0x06004551 RID: 17745 RVA: 0x000E4904 File Offset: 0x000E2B04
		public static ICollection GetPersonalizableProperties(Type type)
		{
			PersonalizableTypeEntry personalizableTypeEntry = (PersonalizableTypeEntry)PersonalizableAttribute.PersonalizableTypeTable[type];
			if (personalizableTypeEntry == null)
			{
				personalizableTypeEntry = new PersonalizableTypeEntry(type);
				PersonalizableAttribute.PersonalizableTypeTable[type] = personalizableTypeEntry;
			}
			return personalizableTypeEntry.PropertyInfos;
		}

		// Token: 0x06004552 RID: 17746 RVA: 0x000E4940 File Offset: 0x000E2B40
		internal static IDictionary GetPersonalizablePropertyEntries(Type type)
		{
			PersonalizableTypeEntry personalizableTypeEntry = (PersonalizableTypeEntry)PersonalizableAttribute.PersonalizableTypeTable[type];
			if (personalizableTypeEntry == null)
			{
				personalizableTypeEntry = new PersonalizableTypeEntry(type);
				PersonalizableAttribute.PersonalizableTypeTable[type] = personalizableTypeEntry;
			}
			return personalizableTypeEntry.PropertyEntries;
		}

		// Token: 0x06004553 RID: 17747 RVA: 0x000E497C File Offset: 0x000E2B7C
		internal static IDictionary GetPersonalizablePropertyValues(Control control, PersonalizationScope scope, bool excludeSensitive)
		{
			IDictionary dictionary = null;
			IDictionary personalizablePropertyEntries = PersonalizableAttribute.GetPersonalizablePropertyEntries(control.GetType());
			if (personalizablePropertyEntries.Count != 0)
			{
				foreach (object obj in personalizablePropertyEntries)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					string text = (string)dictionaryEntry.Key;
					PersonalizablePropertyEntry personalizablePropertyEntry = (PersonalizablePropertyEntry)dictionaryEntry.Value;
					if ((!excludeSensitive || !personalizablePropertyEntry.IsSensitive) && (scope != PersonalizationScope.User || personalizablePropertyEntry.Scope != PersonalizationScope.Shared))
					{
						if (dictionary == null)
						{
							dictionary = new HybridDictionary(personalizablePropertyEntries.Count, false);
						}
						object property = FastPropertyAccessor.GetProperty(control, text, control.DesignMode);
						dictionary[text] = new Pair(personalizablePropertyEntry.PropertyInfo, property);
					}
				}
			}
			if (dictionary == null)
			{
				dictionary = new HybridDictionary(false);
			}
			return dictionary;
		}

		/// <summary>When overridden, returns a value that indicates whether the attribute instance equals the value of the static <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizableAttribute.Default" /> field.</summary>
		/// <returns>
		///     <see langword="true" /> if the attribute instance equals the static <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizableAttribute.Default" /> field; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004554 RID: 17748 RVA: 0x000E4A5C File Offset: 0x000E2C5C
		public override bool IsDefaultAttribute()
		{
			return this.Equals(PersonalizableAttribute.Default);
		}

		/// <summary>Returns a value that indicates whether the current instance of <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizableAttribute" /> and the specified <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizableAttribute" /> have the same <see cref="P:System.Web.UI.WebControls.WebParts.PersonalizableAttribute.IsPersonalizable" /> property value.</summary>
		/// <param name="obj">The <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizableAttribute" /> to be compared to the current instance.</param>
		/// <returns>
		///     <see langword="true" /> if the two attributes have the same <see cref="P:System.Web.UI.WebControls.WebParts.PersonalizableAttribute.IsPersonalizable" /> value; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004555 RID: 17749 RVA: 0x000E4A6C File Offset: 0x000E2C6C
		public override bool Match(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			PersonalizableAttribute personalizableAttribute = obj as PersonalizableAttribute;
			return personalizableAttribute != null && personalizableAttribute.IsPersonalizable == this.IsPersonalizable;
		}

		// Token: 0x04002657 RID: 9815
		internal static readonly Type PersonalizableAttributeType = typeof(PersonalizableAttribute);

		// Token: 0x04002658 RID: 9816
		private static readonly IDictionary PersonalizableTypeTable = Hashtable.Synchronized(new Hashtable());

		/// <summary>Returns an attribute instance that indicates no support for personalization. This field is read-only.</summary>
		// Token: 0x04002659 RID: 9817
		public static readonly PersonalizableAttribute NotPersonalizable = new PersonalizableAttribute(false);

		/// <summary>Returns an attribute instance that indicates support for personalization. This field is read-only.</summary>
		// Token: 0x0400265A RID: 9818
		public static readonly PersonalizableAttribute Personalizable = new PersonalizableAttribute(true);

		/// <summary>Returns an attribute instance that indicates support for personalization in <see cref="F:System.Web.UI.WebControls.WebParts.PersonalizationScope.User" /> scope. This field is read-only.</summary>
		// Token: 0x0400265B RID: 9819
		public static readonly PersonalizableAttribute UserPersonalizable = new PersonalizableAttribute(PersonalizationScope.User);

		/// <summary>Returns an attribute instance that indicates support for personalization with a shared scope. This field is read-only.</summary>
		// Token: 0x0400265C RID: 9820
		public static readonly PersonalizableAttribute SharedPersonalizable = new PersonalizableAttribute(PersonalizationScope.Shared);

		/// <summary>Returns an attribute instance that indicates no support for personalization. This field is read-only.</summary>
		// Token: 0x0400265D RID: 9821
		public static readonly PersonalizableAttribute Default = PersonalizableAttribute.NotPersonalizable;

		// Token: 0x0400265E RID: 9822
		private bool _isPersonalizable;

		// Token: 0x0400265F RID: 9823
		private bool _isSensitive;

		// Token: 0x04002660 RID: 9824
		private PersonalizationScope _scope;
	}
}
