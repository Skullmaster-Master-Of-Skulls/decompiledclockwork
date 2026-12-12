using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity.Internal;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// A collection of all the properties for an underlying entity or complex object.
	/// </summary>
	/// <remarks>
	/// An instance of this class can be converted to an instance of the generic class
	/// using the Cast method.
	/// Complex properties in the underlying entity or complex object are represented in
	/// the property values as nested instances of this class.
	/// </remarks>
	// Token: 0x02000750 RID: 1872
	public class DbPropertyValues
	{
		// Token: 0x060054E4 RID: 21732 RVA: 0x00172458 File Offset: 0x00170658
		internal DbPropertyValues(InternalPropertyValues internalValues)
		{
			this._internalValues = internalValues;
		}

		/// <summary>
		/// Creates an object of the underlying type for this dictionary and hydrates it with property
		/// values from this dictionary.
		/// </summary>
		/// <returns> The properties of this dictionary copied into a new object. </returns>
		// Token: 0x060054E5 RID: 21733 RVA: 0x00172467 File Offset: 0x00170667
		public object ToObject()
		{
			return this._internalValues.ToObject();
		}

		/// <summary>
		/// Sets the values of this dictionary by reading values out of the given object.
		/// The given object can be of any type.  Any property on the object with a name that
		/// matches a property name in the dictionary and can be read will be read.  Other
		/// properties will be ignored.  This allows, for example, copying of properties from
		/// simple Data Transfer Objects (DTOs).
		/// </summary>
		/// <param name="obj"> The object to read values from. </param>
		// Token: 0x060054E6 RID: 21734 RVA: 0x00172474 File Offset: 0x00170674
		[SuppressMessage("Microsoft.Naming", "CA1720:IdentifiersShouldNotContainTypeNames", MessageId = "obj", Justification = "Naming is intentional.")]
		public void SetValues(object obj)
		{
			Check.NotNull<object>(obj, "obj");
			this._internalValues.SetValues(obj);
		}

		/// <summary>
		/// Creates a new dictionary containing copies of all the properties in this dictionary.
		/// Changes made to the new dictionary will not be reflected in this dictionary and vice versa.
		/// </summary>
		/// <returns> A clone of this dictionary. </returns>
		// Token: 0x060054E7 RID: 21735 RVA: 0x0017248E File Offset: 0x0017068E
		public DbPropertyValues Clone()
		{
			return new DbPropertyValues(this._internalValues.Clone());
		}

		/// <summary>
		/// Sets the values of this dictionary by reading values from another dictionary.
		/// The other dictionary must be based on the same type as this dictionary, or a type derived
		/// from the type for this dictionary.
		/// </summary>
		/// <param name="propertyValues"> The dictionary to read values from. </param>
		// Token: 0x060054E8 RID: 21736 RVA: 0x001724A0 File Offset: 0x001706A0
		public void SetValues(DbPropertyValues propertyValues)
		{
			Check.NotNull<DbPropertyValues>(propertyValues, "propertyValues");
			this._internalValues.SetValues(propertyValues._internalValues);
		}

		/// <summary>
		/// Gets the set of names of all properties in this dictionary as a read-only set.
		/// </summary>
		/// <value> The property names. </value>
		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x060054E9 RID: 21737 RVA: 0x001724BF File Offset: 0x001706BF
		public IEnumerable<string> PropertyNames
		{
			get
			{
				return this._internalValues.PropertyNames;
			}
		}

		/// <summary>
		/// Gets or sets the value of the property with the specified property name.
		/// The value may be a nested instance of this class.
		/// </summary>
		/// <param name="propertyName"> The property name. </param>
		/// <returns> The value of the property. </returns>
		// Token: 0x17000E7E RID: 3710
		public object this[string propertyName]
		{
			get
			{
				Check.NotEmpty(propertyName, "propertyName");
				object obj = this._internalValues[propertyName];
				InternalPropertyValues internalPropertyValues = obj as InternalPropertyValues;
				if (internalPropertyValues != null)
				{
					obj = new DbPropertyValues(internalPropertyValues);
				}
				return obj;
			}
			set
			{
				Check.NotEmpty(propertyName, "propertyName");
				this._internalValues[propertyName] = value;
			}
		}

		/// <summary>
		/// Gets the value of the property just like using the indexed property getter but
		/// typed to the type of the generic parameter.  This is useful especially with
		/// nested dictionaries to avoid writing expressions with lots of casts.
		/// </summary>
		/// <typeparam name="TValue"> The type of the property. </typeparam>
		/// <param name="propertyName"> Name of the property. </param>
		/// <returns> The value of the property. </returns>
		// Token: 0x060054EC RID: 21740 RVA: 0x0017251F File Offset: 0x0017071F
		public TValue GetValue<TValue>(string propertyName)
		{
			return (TValue)((object)this[propertyName]);
		}

		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x060054ED RID: 21741 RVA: 0x0017252D File Offset: 0x0017072D
		internal InternalPropertyValues InternalPropertyValues
		{
			get
			{
				return this._internalValues;
			}
		}

		/// <inheritdoc />
		// Token: 0x060054EE RID: 21742 RVA: 0x00172535 File Offset: 0x00170735
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x060054EF RID: 21743 RVA: 0x0017253D File Offset: 0x0017073D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x060054F0 RID: 21744 RVA: 0x00172546 File Offset: 0x00170746
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <summary>
		/// Gets the <see cref="T:System.Type" /> of the current instance.
		/// </summary>
		/// <returns>The exact runtime type of the current instance.</returns>
		// Token: 0x060054F1 RID: 21745 RVA: 0x0017254E File Offset: 0x0017074E
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x04002299 RID: 8857
		private readonly InternalPropertyValues _internalValues;
	}
}
