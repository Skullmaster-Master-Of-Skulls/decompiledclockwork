using System;
using Telerik.Web.Apoc.DataTypes;
using Telerik.Web.Apoc.Fo.Expr;

namespace Telerik.Web.Apoc.Fo
{
	// Token: 0x02001390 RID: 5008
	internal class PropertyMaker
	{
		/// <summary>
		///     Return the name of the property whose value is being set.
		/// </summary>
		// Token: 0x170042D9 RID: 17113
		// (get) Token: 0x0600D0AF RID: 53423 RVA: 0x002E3711 File Offset: 0x002E1911
		protected string PropName
		{
			get
			{
				return this.propName;
			}
		}

		/// <summary>
		///     Construct an instance of a PropertyMaker.
		/// </summary>
		/// <remarks>
		///     The property name is set to "UNKNOWN".
		/// </remarks>
		// Token: 0x0600D0B0 RID: 53424 RVA: 0x002E3719 File Offset: 0x002E1919
		protected PropertyMaker()
		{
			this.propName = "UNKNOWN";
		}

		/// <summary>
		///     Construct an instance of a PropertyMaker for the given property.
		/// </summary>
		/// <param name="propName">The name of the property to be made.</param>
		// Token: 0x0600D0B1 RID: 53425 RVA: 0x002E372C File Offset: 0x002E192C
		protected PropertyMaker(string propName)
		{
			this.propName = propName;
		}

		/// <summary>
		///     Default implementation of isInherited.
		/// </summary>
		/// <returns>A boolean indicating whether this property is inherited.</returns>
		// Token: 0x0600D0B2 RID: 53426 RVA: 0x002E373B File Offset: 0x002E193B
		public virtual bool IsInherited()
		{
			return false;
		}

		/// <summary>
		///     Return a boolean indicating whether this property inherits the
		///     "specified" value rather than the "computed" value. The default is 
		///     to inherit the "computed" value.
		/// </summary>
		/// <returns>If true, property inherits the value specified.</returns>
		// Token: 0x0600D0B3 RID: 53427 RVA: 0x002E373E File Offset: 0x002E193E
		public virtual bool InheritsSpecified()
		{
			return false;
		}

		/// <summary>
		///     Return an object implementing the PercentBase interface.  This is 
		///     used to handle properties specified as a percentage of some "base 
		///     length", such as the content width of their containing box.  
		///     Overridden by subclasses which allow percent specifications. See
		///     the documentation on properties.xsl for details.
		/// </summary>
		/// <param name="fo"></param>
		/// <param name="pl"></param>
		/// <returns></returns>
		// Token: 0x0600D0B4 RID: 53428 RVA: 0x002E3741 File Offset: 0x002E1941
		public virtual IPercentBase GetPercentBase(FObj fo, PropertyList pl)
		{
			return null;
		}

		/// <summary>
		///     Return a Maker object which is used to set the values on components 
		///     of compound property types, such as "space".  Overridden by property 
		///     maker subclasses which handle compound properties.
		/// </summary>
		/// <param name="subprop">
		///     The name of the component for which a Maker is to returned, for 
		///     example "optimum", if the FO attribute is space.optimum='10pt'.
		/// </param>
		/// <returns></returns>
		// Token: 0x0600D0B5 RID: 53429 RVA: 0x002E3744 File Offset: 0x002E1944
		protected virtual PropertyMaker GetSubpropMaker(string subprop)
		{
			return null;
		}

		/// <summary>
		///     Return a property value for the given component of a compound 
		///     property.
		/// </summary>
		/// <remarks>
		///     NOTE: this is only to ease porting when calls are made to 
		///     PropertyList.get() using a component name of a compound property,
		///     such as get("space.optimum"). 
		///     The recommended technique is: get("space").getOptimum().
		///     Overridden by property maker subclasses which handle compound properties.
		/// </remarks>
		/// <param name="p">A property value for a compound property type such as SpaceProperty.</param>
		/// <param name="subprop">The name of the component whose value is to be returned.</param>
		/// <returns></returns>
		// Token: 0x0600D0B6 RID: 53430 RVA: 0x002E3747 File Offset: 0x002E1947
		public virtual Property GetSubpropValue(Property p, string subprop)
		{
			return null;
		}

		/// <summary>
		///     Return a property value for a compound property. If the property
		///     value is already partially initialized, this method will modify it.
		/// </summary>
		/// <param name="baseProp">
		///     The Property object representing the compound property, such as 
		///     SpaceProperty.
		/// </param>
		/// <param name="partName">The name of the component whose value is specified.</param>
		/// <param name="propertyList">The propertyList being built.</param>
		/// <param name="value"></param>
		/// <param name="fo">The FO whose properties are being set.</param>
		/// <returns>A compound property object.</returns>
		// Token: 0x0600D0B7 RID: 53431 RVA: 0x002E374C File Offset: 0x002E194C
		public Property Make(Property baseProp, string partName, PropertyList propertyList, string value, FObj fo)
		{
			if (baseProp == null)
			{
				baseProp = this.MakeCompound(propertyList, fo);
			}
			PropertyMaker subpropMaker = this.GetSubpropMaker(partName);
			if (subpropMaker != null)
			{
				Property property = subpropMaker.Make(propertyList, value, fo);
				if (property != null)
				{
					return this.SetSubprop(baseProp, partName, property);
				}
			}
			return baseProp;
		}

		/// <summary>
		///     Set a component in a compound property and return the modified
		///     compound property object.  This default implementation returns 
		///     the original base property without modifying it.  It is overridden 
		///     by property maker subclasses which handle compound properties.
		/// </summary>
		/// <param name="baseProp">
		///     The Property object representing the compound property, such as SpaceProperty.
		/// </param>
		/// <param name="partName">The name of the component whose value is specified.</param>
		/// <param name="subProp">
		///     A Property object holding the specified value of the component to be set.
		/// </param>
		/// <returns>The modified compound property object.</returns>
		// Token: 0x0600D0B8 RID: 53432 RVA: 0x002E378C File Offset: 0x002E198C
		protected virtual Property SetSubprop(Property baseProp, string partName, Property subProp)
		{
			return baseProp;
		}

		/// <summary>
		///     Create a Property object from an attribute specification.
		/// </summary>
		/// <param name="propertyList">The PropertyList object being built for this FO.</param>
		/// <param name="value">The attribute value.</param>
		/// <param name="fo">The current FO whose properties are being set.</param>
		/// <returns>The initialized Property object.</returns>
		// Token: 0x0600D0B9 RID: 53433 RVA: 0x002E3790 File Offset: 0x002E1990
		public virtual Property Make(PropertyList propertyList, string value, FObj fo)
		{
			Property property3;
			try
			{
				string text = value;
				Property property = this.CheckEnumValues(value);
				if (property == null)
				{
					text = this.CheckValueKeywords(value);
					Property property2 = PropertyParser.parse(text, new PropertyInfo(this, propertyList, fo));
					property = this.ConvertProperty(property2, propertyList, fo);
				}
				else if (this.IsCompoundMaker())
				{
					property = this.ConvertProperty(property, propertyList, fo);
				}
				if (property != null && this.InheritsSpecified())
				{
					property.SpecifiedValue = text;
				}
				property3 = property;
			}
			catch (PropertyException ex)
			{
				throw new ApocException(string.Concat(new string[] { "Error in ", this.propName, " property value '", value, "': ", ex.Message }));
			}
			return property3;
		}

		// Token: 0x0600D0BA RID: 53434 RVA: 0x002E3854 File Offset: 0x002E1A54
		public Property ConvertShorthandProperty(PropertyList propertyList, Property prop, FObj fo)
		{
			Property property = null;
			try
			{
				property = this.ConvertProperty(prop, propertyList, fo);
				if (property == null)
				{
					string ncname = prop.GetNCname();
					if (ncname != null)
					{
						property = this.CheckEnumValues(ncname);
						if (property == null)
						{
							string text = this.CheckValueKeywords(ncname);
							if (!text.Equals(ncname))
							{
								Property property2 = PropertyParser.parse(text, new PropertyInfo(this, propertyList, fo));
								property = this.ConvertProperty(property2, propertyList, fo);
							}
						}
					}
				}
			}
			catch (ApocException)
			{
			}
			catch (PropertyException)
			{
			}
			return property;
		}

		// Token: 0x0600D0BB RID: 53435 RVA: 0x002E38D8 File Offset: 0x002E1AD8
		protected virtual bool IsCompoundMaker()
		{
			return false;
		}

		// Token: 0x0600D0BC RID: 53436 RVA: 0x002E38DB File Offset: 0x002E1ADB
		public virtual Property CheckEnumValues(string value)
		{
			return null;
		}

		/// <summary>
		///     Return a String to be parsed if the passed value corresponds to
		///     a keyword which can be parsed and used to initialize the property.
		///     For example, the border-width family of properties can have the
		///     initializers "thin", "medium", or "thick". The foproperties.xml
		///     file specifies a length value equivalent for these keywords,
		///     such as "0.5pt" for "thin". These values are considered parseable,
		///     since the Length object is no longer responsible for parsing
		///     unit expresssions.
		/// </summary>
		/// <param name="value">The string value of property attribute.</param>
		/// <returns>
		///     A string containging a parseable equivalent or null if the passed 
		///     value isn't a keyword initializer for this Property.
		/// </returns>
		// Token: 0x0600D0BD RID: 53437 RVA: 0x002E38DE File Offset: 0x002E1ADE
		protected virtual string CheckValueKeywords(string value)
		{
			return value;
		}

		/// <summary>
		///     Return a Property object based on the passed Property object.
		///     This method is called if the Property object built by the parser
		///     isn't the right type for this property.
		///     It is overridden by subclasses when the property specification in
		///     foproperties.xml specifies conversion rules.
		/// </summary>
		/// <param name="p">The Property object return by the expression parser</param>
		/// <param name="propertyList">The PropertyList object being built for this FO.</param>
		/// <param name="fo">The current FO whose properties are being set.</param>
		/// <returns>
		///     A Property of the correct type or null if the parsed value
		///     can't be converted to the correct type.
		/// </returns>
		// Token: 0x0600D0BE RID: 53438 RVA: 0x002E38E1 File Offset: 0x002E1AE1
		public virtual Property ConvertProperty(Property p, PropertyList propertyList, FObj fo)
		{
			return null;
		}

		// Token: 0x0600D0BF RID: 53439 RVA: 0x002E38E4 File Offset: 0x002E1AE4
		protected virtual Property ConvertPropertyDatatype(Property p, PropertyList propertyList, FObj fo)
		{
			return null;
		}

		/// <summary>
		///     Return a Property object representing the initial value.
		/// </summary>
		/// <param name="propertyList">The PropertyList object being built for this FO.</param>
		/// <returns></returns>
		// Token: 0x0600D0C0 RID: 53440 RVA: 0x002E38E7 File Offset: 0x002E1AE7
		public virtual Property Make(PropertyList propertyList)
		{
			return null;
		}

		/// <summary>
		///     Return a Property object representing the initial value.
		/// </summary>
		/// <param name="propertyList">The PropertyList object being built for this FO.</param>
		/// <param name="parentFO">The parent FO for the FO whose property is being made.</param>
		/// <returns>
		///     A Property subclass object holding a "compound" property object
		///     initialized to the default values for each component.
		/// </returns>
		// Token: 0x0600D0C1 RID: 53441 RVA: 0x002E38EA File Offset: 0x002E1AEA
		protected virtual Property MakeCompound(PropertyList propertyList, FObj parentFO)
		{
			return null;
		}

		/// <summary>
		///     Return a Property object representing the value of this property,
		///     based on other property values for this FO.
		///     A special case is properties which inherit the specified value,
		///     rather than the computed value.
		/// </summary>
		/// <param name="propertyList">The PropertyList for the FO.</param>
		/// <returns>
		///     Property A computed Property value or null if no rules are 
		///     specified (in foproperties.xml) to compute the value.
		/// </returns>
		// Token: 0x0600D0C2 RID: 53442 RVA: 0x002E38F0 File Offset: 0x002E1AF0
		public virtual Property Compute(PropertyList propertyList)
		{
			if (this.InheritsSpecified())
			{
				Property nearestSpecifiedProperty = propertyList.GetNearestSpecifiedProperty(this.propName);
				if (nearestSpecifiedProperty != null)
				{
					string specifiedValue = nearestSpecifiedProperty.SpecifiedValue;
					if (specifiedValue != null)
					{
						try
						{
							return this.Make(propertyList, specifiedValue, propertyList.getParentFObj());
						}
						catch (ApocException)
						{
							return null;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x0600D0C3 RID: 53443 RVA: 0x002E3948 File Offset: 0x002E1B48
		public virtual bool IsCorrespondingForced(PropertyList propertyList)
		{
			return false;
		}

		// Token: 0x0600D0C4 RID: 53444 RVA: 0x002E394B File Offset: 0x002E1B4B
		public virtual Property GetShorthand(PropertyList propertyList)
		{
			return null;
		}

		// Token: 0x0600D0C5 RID: 53445 RVA: 0x002E394E File Offset: 0x002E1B4E
		public static PropertyMaker Maker(string propName)
		{
			throw new Exception("This method should not be called!");
		}

		// Token: 0x040037FF RID: 14335
		private const string UNKNOWN = "UNKNOWN";

		// Token: 0x04003800 RID: 14336
		private string propName;
	}
}
