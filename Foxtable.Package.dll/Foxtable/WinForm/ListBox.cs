using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x0200051A RID: 1306
	[ComVisible(true)]
	public class ListBox : Control, O_OooOo0_
	{
		// Token: 0x0600555B RID: 21851 RVA: 0x00221A8C File Offset: 0x0021FC8C
		internal ListBox(CustomListBox A_0) : base(A_0, ControlTypeEnum.TextBox)
		{
			this.O__o.O__. = A_0;
		}

		// Token: 0x17001467 RID: 5223
		// (get) Token: 0x0600555C RID: 21852 RVA: 0x00221A9D File Offset: 0x0021FC9D
		// (set) Token: 0x0600555D RID: 21853 RVA: 0x00221AAA File Offset: 0x0021FCAA
		public BorderStyle BorderStyle
		{
			get
			{
				return this.O__o.O__..BorderStyle;
			}
			set
			{
				this.O__o.O__..BorderStyle = value;
			}
		}

		// Token: 0x17001468 RID: 5224
		// (get) Token: 0x0600555E RID: 21854 RVA: 0x00221AB8 File Offset: 0x0021FCB8
		// (set) Token: 0x0600555F RID: 21855 RVA: 0x00221AC5 File Offset: 0x0021FCC5
		public override BooleanEnum ReadOnly
		{
			get
			{
				return this.O__o.O__..ReadOnly;
			}
			set
			{
				this.O__o.O__..ReadOnly = value;
			}
		}

		// Token: 0x17001469 RID: 5225
		// (get) Token: 0x06005560 RID: 21856 RVA: 0x00221AD3 File Offset: 0x0021FCD3
		// (set) Token: 0x06005561 RID: 21857 RVA: 0x00221ADC File Offset: 0x0021FCDC
		[o_00__("1860")]
		public override string BindingField
		{
			get
			{
				return base.BindingField;
			}
			set
			{
				this.O__o.O__..DataBindings.Clear();
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.Form.Pane.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.ListBox, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.O__o.O__..DataBindings.Add("Value", OO_00oOO.Vars.VariableTable, text);
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("Value", value);
							if (binding != null)
							{
								this.O__o.O__..DataBindings.Add(binding);
							}
						}
					}
				}
			}
		}

		// Token: 0x1700146A RID: 5226
		// (get) Token: 0x06005562 RID: 21858 RVA: 0x00221BB4 File Offset: 0x0021FDB4
		// (set) Token: 0x06005563 RID: 21859 RVA: 0x00221C38 File Offset: 0x0021FE38
		[o_00__("0953")]
		public string ComboList
		{
			get
			{
				string text = "";
				try
				{
					foreach (object value in this.O__o.O__..Items)
					{
						string str = Conversions.ToString(value);
						if (Operators.CompareString(text, "", true) > 0)
						{
							text += "|";
						}
						text += str;
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				return text;
			}
			set
			{
				this.O__o.O__..Items.Clear();
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.O__o.O__..BeginUpdate();
					this.O__o.O__..Items.AddRange(value.Split(new char[]
					{
						'\n',
						'\r',
						'|'
					}, StringSplitOptions.RemoveEmptyEntries));
					this.O__o.O__..EndUpdate();
				}
			}
		}

		// Token: 0x1700146B RID: 5227
		// (get) Token: 0x06005564 RID: 21860 RVA: 0x00221CA2 File Offset: 0x0021FEA2
		// (set) Token: 0x06005565 RID: 21861 RVA: 0x00221CAF File Offset: 0x0021FEAF
		[o_00__("0956")]
		public string DisplayMember
		{
			get
			{
				return this.O__o.O__..DisplayMember;
			}
			set
			{
				this.O__o.O__..DisplayMember = value;
			}
		}

		// Token: 0x1700146C RID: 5228
		// (get) Token: 0x06005566 RID: 21862 RVA: 0x00221CBD File Offset: 0x0021FEBD
		// (set) Token: 0x06005567 RID: 21863 RVA: 0x00221CCA File Offset: 0x0021FECA
		[o_00__("0957")]
		public string ValueMember
		{
			get
			{
				return this.O__o.O__..ValueMember;
			}
			set
			{
				this.O__o.O__..ValueMember = value;
			}
		}

		// Token: 0x1700146D RID: 5229
		// (get) Token: 0x06005568 RID: 21864 RVA: 0x00221CD8 File Offset: 0x0021FED8
		// (set) Token: 0x06005569 RID: 21865 RVA: 0x00221D18 File Offset: 0x0021FF18
		[o_00__("0955")]
		public string DataSource
		{
			get
			{
				string result;
				if (this.O__o.O__..DataSource == null)
				{
					result = "";
				}
				else
				{
					result = ((DataView)this.O__o.O__..DataSource).Table.TableName;
				}
				return result;
			}
			set
			{
				if (Operators.CompareString(value, "", true) > 0 && O00O0_oo_.o0._OO.().Tables.Contains(value))
				{
					DataTable dataTable = O00O0_oo_.o0._OO.().Tables[value];
					if (Operators.CompareString(this.ValueMember, "", true) == 0 || !dataTable.Columns.Contains(this.ValueMember))
					{
						this.O__o.O__..DataSource = null;
					}
					else
					{
						DataView dataSource = new DataView(O00O0_oo_.o0._OO.().Tables[value], this.DataFilter, this.ValueMember, DataViewRowState.CurrentRows);
						this.O__o.O__..DataSource = dataSource;
					}
					return;
				}
				this.O__o.O__..DataSource = null;
			}
		}

		// Token: 0x1700146E RID: 5230
		// (get) Token: 0x0600556A RID: 21866 RVA: 0x00221DD0 File Offset: 0x0021FFD0
		// (set) Token: 0x0600556B RID: 21867 RVA: 0x00221E05 File Offset: 0x00220005
		public string DataFilter
		{
			get
			{
				string result;
				if (this.O__o.O__..DataSource != null)
				{
					result = ((DataView)this.O__o.O__..DataSource).RowFilter;
				}
				else
				{
					result = null;
				}
				return result;
			}
			set
			{
				if (this.O__o.O__..DataSource != null)
				{
					((DataView)this.O__o.O__..DataSource).RowFilter = value;
				}
			}
		}

		// Token: 0x1700146F RID: 5231
		// (get) Token: 0x0600556C RID: 21868 RVA: 0x00221E2C File Offset: 0x0022002C
		// (set) Token: 0x0600556D RID: 21869 RVA: 0x00221E61 File Offset: 0x00220061
		public string DataSort
		{
			get
			{
				string result;
				if (this.O__o.O__..DataSource != null)
				{
					result = ((DataView)this.O__o.O__..DataSource).Sort;
				}
				else
				{
					result = null;
				}
				return result;
			}
			set
			{
				if (this.O__o.O__..DataSource != null)
				{
					((DataView)this.O__o.O__..DataSource).Sort = value;
				}
			}
		}

		// Token: 0x17001470 RID: 5232
		// (get) Token: 0x0600556E RID: 21870 RVA: 0x00221E86 File Offset: 0x00220086
		// (set) Token: 0x0600556F RID: 21871 RVA: 0x00221E93 File Offset: 0x00220093
		public bool MultiColumn
		{
			get
			{
				return this.O__o.O__..MultiColumn;
			}
			set
			{
				this.O__o.O__..MultiColumn = value;
			}
		}

		// Token: 0x17001471 RID: 5233
		// (get) Token: 0x06005570 RID: 21872 RVA: 0x00221EA1 File Offset: 0x002200A1
		// (set) Token: 0x06005571 RID: 21873 RVA: 0x00221EAE File Offset: 0x002200AE
		public int ColumnWidth
		{
			get
			{
				return this.O__o.O__..ColumnWidth;
			}
			set
			{
				this.O__o.O__..ColumnWidth = value;
			}
		}

		// Token: 0x17001472 RID: 5234
		// (get) Token: 0x06005572 RID: 21874 RVA: 0x00221EBC File Offset: 0x002200BC
		// (set) Token: 0x06005573 RID: 21875 RVA: 0x00221EC9 File Offset: 0x002200C9
		public int ItemSpacing
		{
			get
			{
				return this.O__o.O__..ItemSpacing;
			}
			set
			{
				this.O__o.O__..ItemSpacing = value;
			}
		}

		// Token: 0x17001473 RID: 5235
		// (get) Token: 0x06005574 RID: 21876 RVA: 0x00221ED7 File Offset: 0x002200D7
		[o_00__("0954")]
		public ListBox.ObjectCollection Items
		{
			get
			{
				return this.O__o.O__..Items;
			}
		}

		// Token: 0x17001474 RID: 5236
		// (get) Token: 0x06005575 RID: 21877 RVA: 0x00221EE4 File Offset: 0x002200E4
		// (set) Token: 0x06005576 RID: 21878 RVA: 0x00221EF1 File Offset: 0x002200F1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object Value
		{
			get
			{
				return this.O__o.O__..Value;
			}
			set
			{
				this.O__o.O__..Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x17001475 RID: 5237
		// (get) Token: 0x06005577 RID: 21879 RVA: 0x00221F04 File Offset: 0x00220104
		// (set) Token: 0x06005578 RID: 21880 RVA: 0x00221F11 File Offset: 0x00220111
		[o_00__("0958")]
		public int SelectedIndex
		{
			get
			{
				return this.O__o.O__..SelectedIndex;
			}
			set
			{
				this.O__o.O__..SelectedIndex = value;
			}
		}

		// Token: 0x17001476 RID: 5238
		// (get) Token: 0x06005579 RID: 21881 RVA: 0x00221F20 File Offset: 0x00220120
		// (set) Token: 0x0600557A RID: 21882 RVA: 0x00221F84 File Offset: 0x00220184
		[o_00__("0959")]
		public object SelectedItem
		{
			get
			{
				object result;
				if (this.O__o.O__..DataSource == null)
				{
					result = this.Value;
				}
				else if (this.O__o.O__..SelectedIndex < 0)
				{
					result = null;
				}
				else
				{
					result = new DataRow(((DataView)this.O__o.O__..DataSource)[this.O__o.O__..SelectedIndex].Row);
				}
				return result;
			}
			set
			{
				if (value == null)
				{
					this.O__o.O__..SelectedIndex = -1;
					return;
				}
				if (this.O__o.O__..DataSource == null)
				{
					this.Value = RuntimeHelpers.GetObjectValue(value);
					return;
				}
				DataRow dataRow = (DataRow)value;
				int selectedIndex = ((DataView)this.O__o.O__..DataSource).Find(RuntimeHelpers.GetObjectValue(dataRow[this.ValueMember]));
				this.SelectedIndex = selectedIndex;
			}
		}

		// Token: 0x17001477 RID: 5239
		// (get) Token: 0x0600557B RID: 21883 RVA: 0x00221FF2 File Offset: 0x002201F2
		// (set) Token: 0x0600557C RID: 21884 RVA: 0x00221FFA File Offset: 0x002201FA
		[o_00__("0960")]
		public object SelectedValue
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x0600557D RID: 21885 RVA: 0x00222008 File Offset: 0x00220208
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x0400221A RID: 8730
		private CustomListBox <<EMPTY_NAME>>;
	}
}
