using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a collection of <see cref="T:System.Web.UI.WebControls.Parameter" /> and <see cref="T:System.Web.UI.WebControls.Parameter" />-derived objects that are used by data source controls in advanced data-binding scenarios.</summary>
	// Token: 0x0200049C RID: 1180
	[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	public class ParameterCollection : StateManagedCollection
	{
		/// <summary>Gets or sets the <see cref="T:System.Web.UI.WebControls.Parameter" /> object at the specified index in the collection.</summary>
		/// <param name="index">The index of the <see cref="T:System.Web.UI.WebControls.Parameter" /> to retrieve from the collection. </param>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.Parameter" /> at the specified index in the collection. </returns>
		// Token: 0x1700112A RID: 4394
		public Parameter this[int index]
		{
			get
			{
				return (Parameter)((IList)this)[index];
			}
			set
			{
				((IList)this)[index] = value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.UI.WebControls.Parameter" /> object with the specified name in the collection.</summary>
		/// <param name="name">The <see cref="P:System.Web.UI.WebControls.Parameter.Name" /> of the <see cref="T:System.Web.UI.WebControls.Parameter" /> to retrieve from the collection. </param>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.Parameter" /> with the specified name in the collection. If the <see cref="T:System.Web.UI.WebControls.Parameter" /> is not found in the collection, the indexer returns <see langword="null" />.</returns>
		// Token: 0x1700112B RID: 4395
		public Parameter this[string name]
		{
			get
			{
				int parameterIndex = this.GetParameterIndex(name);
				if (parameterIndex == -1)
				{
					return null;
				}
				return this[parameterIndex];
			}
			set
			{
				int parameterIndex = this.GetParameterIndex(name);
				if (parameterIndex == -1)
				{
					this.Add(value);
					return;
				}
				this[parameterIndex] = value;
			}
		}

		/// <summary>Occurs when one or more <see cref="T:System.Web.UI.WebControls.Parameter" /> objects contained by the collection changes state.</summary>
		// Token: 0x140000DA RID: 218
		// (add) Token: 0x06003ACF RID: 15055 RVA: 0x000BEAFE File Offset: 0x000BCCFE
		// (remove) Token: 0x06003AD0 RID: 15056 RVA: 0x000BEB17 File Offset: 0x000BCD17
		public event EventHandler ParametersChanged
		{
			add
			{
				this._parametersChangedHandler = (EventHandler)Delegate.Combine(this._parametersChangedHandler, value);
			}
			remove
			{
				this._parametersChangedHandler = (EventHandler)Delegate.Remove(this._parametersChangedHandler, value);
			}
		}

		/// <summary>Appends the specified <see cref="T:System.Web.UI.WebControls.Parameter" /> object to the end of the collection.</summary>
		/// <param name="parameter">The <see cref="T:System.Web.UI.WebControls.Parameter" /> to append to the collection. </param>
		/// <returns>The index value of the added item.</returns>
		// Token: 0x06003AD1 RID: 15057 RVA: 0x000A9915 File Offset: 0x000A7B15
		public int Add(Parameter parameter)
		{
			return ((IList)this).Add(parameter);
		}

		/// <summary>Creates a <see cref="T:System.Web.UI.WebControls.Parameter" /> object with the specified name and default value, and appends it to the end of the collection.</summary>
		/// <param name="name">The name of the parameter. </param>
		/// <param name="value">A string that serves as a default value for the parameter. </param>
		/// <returns>The index value of the added item.</returns>
		// Token: 0x06003AD2 RID: 15058 RVA: 0x000BEB30 File Offset: 0x000BCD30
		public int Add(string name, string value)
		{
			return ((IList)this).Add(new Parameter(name, TypeCode.Empty, value));
		}

		/// <summary>Creates a <see cref="T:System.Web.UI.WebControls.Parameter" /> object with the specified name, <see cref="T:System.TypeCode" />, and default value, and appends it to the end of the collection.</summary>
		/// <param name="name">The name of the parameter. </param>
		/// <param name="type">The type of the parameter.</param>
		/// <param name="value">The default value for the parameter.</param>
		/// <returns>The index value of the added item.</returns>
		// Token: 0x06003AD3 RID: 15059 RVA: 0x000BEB40 File Offset: 0x000BCD40
		public int Add(string name, TypeCode type, string value)
		{
			return ((IList)this).Add(new Parameter(name, type, value));
		}

		/// <summary>Creates a <see cref="T:System.Web.UI.WebControls.Parameter" /> object with the specified name, database type, and default value, and adds it to the end of the collection.</summary>
		/// <param name="name">The name of the parameter. </param>
		/// <param name="dbType">The database type of the parameter.</param>
		/// <param name="value">The default value for the parameter. </param>
		/// <returns>The index value of the added item.</returns>
		// Token: 0x06003AD4 RID: 15060 RVA: 0x000BEB50 File Offset: 0x000BCD50
		public int Add(string name, DbType dbType, string value)
		{
			return ((IList)this).Add(new Parameter(name, dbType, value));
		}

		// Token: 0x06003AD5 RID: 15061 RVA: 0x000BEB60 File Offset: 0x000BCD60
		internal void CallOnParametersChanged()
		{
			this.OnParametersChanged(EventArgs.Empty);
		}

		/// <summary>Determines whether the <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> collection contains a specific value</summary>
		/// <param name="parameter">The <see cref="T:System.Web.UI.WebControls.Parameter" /> to locate in the <see cref="T:System.Web.UI.WebControls.ParameterCollection" />.</param>
		/// <returns>
		///     <see langword="true" /> if the object is found in the <see cref="T:System.Web.UI.WebControls.ParameterCollection" />; otherwise, <see langword="false" />. If <see langword="null" /> is passed for the <paramref name="value" /> parameter, <see langword="false" /> is returned.</returns>
		// Token: 0x06003AD6 RID: 15062 RVA: 0x00095A94 File Offset: 0x00093C94
		public bool Contains(Parameter parameter)
		{
			return ((IList)this).Contains(parameter);
		}

		/// <summary>Copies a specified index of a parameter array to the parameter collection.</summary>
		/// <param name="parameterArray">Parameter array from which the value at a specified index is to be copied from.</param>
		/// <param name="index">The <see langword="integer" /> index of the <paramref name="parameterArray" /> item that is to be copied. </param>
		// Token: 0x06003AD7 RID: 15063 RVA: 0x000B7855 File Offset: 0x000B5A55
		public void CopyTo(Parameter[] parameterArray, int index)
		{
			base.CopyTo(parameterArray, index);
		}

		/// <summary>Creates an instance of a default <see cref="T:System.Web.UI.WebControls.Parameter" /> object.</summary>
		/// <param name="index">The index of the type of <see cref="T:System.Web.UI.WebControls.Parameter" /> to create from the ordered list of types returned by <see cref="M:System.Web.UI.WebControls.ParameterCollection.GetKnownTypes" />. </param>
		/// <returns>A default instance of a <see cref="T:System.Web.UI.WebControls.Parameter" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index is not within the recognized range. </exception>
		// Token: 0x06003AD8 RID: 15064 RVA: 0x000BEB70 File Offset: 0x000BCD70
		protected override object CreateKnownType(int index)
		{
			switch (index)
			{
			case 0:
				return new ControlParameter();
			case 1:
				return new CookieParameter();
			case 2:
				return new FormParameter();
			case 3:
				return new Parameter();
			case 4:
				return new QueryStringParameter();
			case 5:
				return new SessionParameter();
			case 6:
				return new ProfileParameter();
			default:
				throw new ArgumentOutOfRangeException("index");
			}
		}

		/// <summary>Gets an array of <see cref="T:System.Web.UI.WebControls.Parameter" /> types that the <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> collection can contain.</summary>
		/// <returns>An ordered array of <see cref="T:System.Type" /> objects that identify the types of <see cref="T:System.Web.UI.WebControls.Parameter" /> objects that the collection can contain.</returns>
		// Token: 0x06003AD9 RID: 15065 RVA: 0x000BEBD5 File Offset: 0x000BCDD5
		protected override Type[] GetKnownTypes()
		{
			return ParameterCollection.knownTypes;
		}

		// Token: 0x06003ADA RID: 15066 RVA: 0x000BEBDC File Offset: 0x000BCDDC
		private int GetParameterIndex(string name)
		{
			for (int i = 0; i < base.Count; i++)
			{
				if (string.Equals(this[i].Name, name, StringComparison.OrdinalIgnoreCase))
				{
					return i;
				}
			}
			return -1;
		}

		/// <summary>Gets an ordered collection of <see cref="T:System.Web.UI.WebControls.Parameter" /> object names and their corresponding values currently contained by the collection.</summary>
		/// <param name="context">The current <see cref="T:System.Web.HttpRequest" /> that the <see cref="T:System.Web.UI.WebControls.Parameter" /> binds to.</param>
		/// <param name="control">The <see cref="T:System.Web.UI.Control" /> instance that is passed to each parameter's <see cref="M:System.Web.UI.WebControls.ControlParameter.Evaluate(System.Web.HttpContext,System.Web.UI.Control)" /> method. </param>
		/// <returns>An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> of name/value pairs.</returns>
		// Token: 0x06003ADB RID: 15067 RVA: 0x000BEC14 File Offset: 0x000BCE14
		public IOrderedDictionary GetValues(HttpContext context, Control control)
		{
			this.UpdateValues(context, control);
			IOrderedDictionary orderedDictionary = new OrderedDictionary();
			foreach (object obj in this)
			{
				Parameter parameter = (Parameter)obj;
				string text = parameter.Name;
				int num = 1;
				while (orderedDictionary.Contains(text))
				{
					text = parameter.Name + num.ToString(CultureInfo.InvariantCulture);
					num++;
				}
				orderedDictionary.Add(text, parameter.ParameterValue);
			}
			return orderedDictionary;
		}

		/// <summary>Determines the index of a specified <see cref="T:System.Web.UI.WebControls.Parameter" /> object in the <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> collection.</summary>
		/// <param name="parameter">The <see cref="T:System.Web.UI.WebControls.Parameter" /> to locate in the <see cref="T:System.Web.UI.WebControls.ParameterCollection" />.</param>
		/// <returns>The index of <paramref name="parameter" />, if it is found in the collection; otherwise, -1.</returns>
		// Token: 0x06003ADC RID: 15068 RVA: 0x00095B19 File Offset: 0x00093D19
		public int IndexOf(Parameter parameter)
		{
			return ((IList)this).IndexOf(parameter);
		}

		/// <summary>Inserts the specified <see cref="T:System.Web.UI.WebControls.Parameter" /> object into the <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> collection at the specified index.</summary>
		/// <param name="index">The zero-based index at which the <see cref="T:System.Web.UI.WebControls.Parameter" /> is inserted. </param>
		/// <param name="parameter">The <see cref="T:System.Web.UI.WebControls.Parameter" /> to insert. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> is less than zero.-or- 
		///         <paramref name="index" /> is greater than <see langword="Count" />. </exception>
		// Token: 0x06003ADD RID: 15069 RVA: 0x00095B22 File Offset: 0x00093D22
		public void Insert(int index, Parameter parameter)
		{
			((IList)this).Insert(index, parameter);
		}

		/// <summary>Performs additional custom processes after clearing the contents of the collection.</summary>
		// Token: 0x06003ADE RID: 15070 RVA: 0x000BECB4 File Offset: 0x000BCEB4
		protected override void OnClearComplete()
		{
			base.OnClearComplete();
			this.OnParametersChanged(EventArgs.Empty);
		}

		/// <summary>Occurs before the <see cref="M:System.Web.UI.WebControls.ParameterCollection.Insert(System.Int32,System.Web.UI.WebControls.Parameter)" /> method is called.</summary>
		/// <param name="index">The index in the collection that the <see cref="T:System.Web.UI.WebControls.Parameter" /> is inserted at. </param>
		/// <param name="value">The <see cref="T:System.Web.UI.WebControls.Parameter" /> that is inserted into the <see cref="T:System.Web.UI.WebControls.ParameterCollection" />. </param>
		// Token: 0x06003ADF RID: 15071 RVA: 0x000BECC7 File Offset: 0x000BCEC7
		protected override void OnInsert(int index, object value)
		{
			base.OnInsert(index, value);
			((Parameter)value).SetOwner(this);
		}

		/// <summary>Occurs after the <see cref="M:System.Web.UI.WebControls.ParameterCollection.Insert(System.Int32,System.Web.UI.WebControls.Parameter)" /> method completes.</summary>
		/// <param name="index">The index in the collection that the <see cref="T:System.Web.UI.WebControls.Parameter" /> was inserted at. </param>
		/// <param name="value">The <see cref="T:System.Web.UI.WebControls.Parameter" /> that was inserted into the <see cref="T:System.Web.UI.WebControls.ParameterCollection" />. </param>
		// Token: 0x06003AE0 RID: 15072 RVA: 0x000BECDD File Offset: 0x000BCEDD
		protected override void OnInsertComplete(int index, object value)
		{
			base.OnInsertComplete(index, value);
			this.OnParametersChanged(EventArgs.Empty);
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.ParameterCollection.ParametersChanged" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06003AE1 RID: 15073 RVA: 0x000BECF2 File Offset: 0x000BCEF2
		protected virtual void OnParametersChanged(EventArgs e)
		{
			if (this._parametersChangedHandler != null)
			{
				this._parametersChangedHandler(this, e);
			}
		}

		/// <summary>Occurs after the <see cref="M:System.Web.UI.WebControls.ParameterCollection.Remove(System.Web.UI.WebControls.Parameter)" /> method completes.</summary>
		/// <param name="index">The index in the collection that the <see cref="T:System.Web.UI.WebControls.Parameter" /> was removed from. </param>
		/// <param name="value">The <see cref="T:System.Web.UI.WebControls.Parameter" /> that was removed from the <see cref="T:System.Web.UI.WebControls.ParameterCollection" />. </param>
		// Token: 0x06003AE2 RID: 15074 RVA: 0x000BED09 File Offset: 0x000BCF09
		protected override void OnRemoveComplete(int index, object value)
		{
			base.OnRemoveComplete(index, value);
			((Parameter)value).SetOwner(null);
			this.OnParametersChanged(EventArgs.Empty);
		}

		/// <summary>Performs additional custom processes when validating a value.</summary>
		/// <param name="o">The <see langword="object" /> being validated. </param>
		/// <exception cref="T:System.ArgumentException">The object is not an instance of the <see cref="T:System.Web.UI.WebControls.Parameter" /> class or one of its derived classes. </exception>
		/// <exception cref="T:System.ArgumentNullException">The object is <see langword="null" />. </exception>
		// Token: 0x06003AE3 RID: 15075 RVA: 0x000BED2A File Offset: 0x000BCF2A
		protected override void OnValidate(object o)
		{
			base.OnValidate(o);
			if (!(o is Parameter))
			{
				throw new ArgumentException(SR.GetString("ParameterCollection_NotParameter"), "o");
			}
		}

		/// <summary>Removes the specified <see cref="T:System.Web.UI.WebControls.Parameter" /> object from the <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> collection.</summary>
		/// <param name="parameter">The <see cref="T:System.Web.UI.WebControls.Parameter" /> to remove from the <see cref="T:System.Web.UI.WebControls.ParameterCollection" />. </param>
		// Token: 0x06003AE4 RID: 15076 RVA: 0x00095BD9 File Offset: 0x00093DD9
		public void Remove(Parameter parameter)
		{
			((IList)this).Remove(parameter);
		}

		/// <summary>Removes the <see cref="T:System.Web.UI.WebControls.Parameter" /> object at the specified index from the <see cref="T:System.Web.UI.WebControls.ParameterCollection" /> collection.</summary>
		/// <param name="index">The index of the <see cref="T:System.Web.UI.WebControls.Parameter" /> to remove. </param>
		// Token: 0x06003AE5 RID: 15077 RVA: 0x00095BD0 File Offset: 0x00093DD0
		public void RemoveAt(int index)
		{
			((IList)this).RemoveAt(index);
		}

		/// <summary>Marks the specified <see cref="T:System.Web.UI.WebControls.Parameter" /> object as having changed since the last load or save from view state.</summary>
		/// <param name="o">The <see cref="T:System.Web.UI.WebControls.Parameter" /> to mark as having changed since the last load or save from view state. </param>
		// Token: 0x06003AE6 RID: 15078 RVA: 0x000BED50 File Offset: 0x000BCF50
		protected override void SetDirtyObject(object o)
		{
			((Parameter)o).SetDirty();
		}

		/// <summary>Iterates through the <see cref="T:System.Web.UI.WebControls.Parameter" /> objects contained by the collection, and calls the <see langword="Evaluate" /> method on each one.</summary>
		/// <param name="context">The current <see cref="T:System.Web.HttpRequest" /> that the <see cref="T:System.Web.UI.WebControls.Parameter" /> binds to.</param>
		/// <param name="control">The <see cref="T:System.Web.UI.Control" /> instance that is passed to each parameter's <see cref="M:System.Web.UI.WebControls.ControlParameter.Evaluate(System.Web.HttpContext,System.Web.UI.Control)" /> method. </param>
		// Token: 0x06003AE7 RID: 15079 RVA: 0x000BED60 File Offset: 0x000BCF60
		public void UpdateValues(HttpContext context, Control control)
		{
			foreach (object obj in this)
			{
				Parameter parameter = (Parameter)obj;
				parameter.UpdateValue(context, control);
			}
		}

		// Token: 0x0400230C RID: 8972
		private EventHandler _parametersChangedHandler;

		// Token: 0x0400230D RID: 8973
		private static readonly Type[] knownTypes = new Type[]
		{
			typeof(ControlParameter),
			typeof(CookieParameter),
			typeof(FormParameter),
			typeof(Parameter),
			typeof(QueryStringParameter),
			typeof(SessionParameter),
			typeof(ProfileParameter)
		};
	}
}
