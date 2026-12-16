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
	// Token: 0x02000509 RID: 1289
	[ComVisible(true)]
	public class CheckedListBox : Control, O_OooOo0_
	{
		// Token: 0x0600543B RID: 21563 RVA: 0x0021F417 File Offset: 0x0021D617
		internal CheckedListBox(CustomCheckedListBox A_0) : base(A_0, ControlTypeEnum.CheckedListBox)
		{
			this.OO_Oo0o.o_o. = A_0;
		}

		// Token: 0x170013E9 RID: 5097
		// (get) Token: 0x0600543C RID: 21564 RVA: 0x0021F429 File Offset: 0x0021D629
		// (set) Token: 0x0600543D RID: 21565 RVA: 0x0021F436 File Offset: 0x0021D636
		public BorderStyle BorderStyle
		{
			get
			{
				return this.OO_Oo0o.o_o..BorderStyle;
			}
			set
			{
				this.OO_Oo0o.o_o..BorderStyle = value;
			}
		}

		// Token: 0x170013EA RID: 5098
		// (get) Token: 0x0600543E RID: 21566 RVA: 0x0021F444 File Offset: 0x0021D644
		// (set) Token: 0x0600543F RID: 21567 RVA: 0x0021F451 File Offset: 0x0021D651
		public virtual BooleanEnum ReadOnly
		{
			get
			{
				return this.OO_Oo0o.o_o..ReadOnly;
			}
			set
			{
				this.OO_Oo0o.o_o..ReadOnly = value;
			}
		}

		// Token: 0x170013EB RID: 5099
		// (get) Token: 0x06005440 RID: 21568 RVA: 0x0021F45F File Offset: 0x0021D65F
		// (set) Token: 0x06005441 RID: 21569 RVA: 0x0021F468 File Offset: 0x0021D668
		[o_00__("1860")]
		public virtual string BindingField
		{
			get
			{
				return base.BindingField;
			}
			set
			{
				this.OO_Oo0o.o_o..DataBindings.Clear();
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.Form.Pane.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.CheckedListBox, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.OO_Oo0o.o_o..DataBindings.Add("Value", OO_00oOO.Vars.VariableTable, text);
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("Value", value);
							if (binding != null)
							{
								this.OO_Oo0o.o_o..DataBindings.Add(binding);
							}
						}
					}
				}
			}
		}

		// Token: 0x170013EC RID: 5100
		// (get) Token: 0x06005442 RID: 21570 RVA: 0x0021F540 File Offset: 0x0021D740
		// (set) Token: 0x06005443 RID: 21571 RVA: 0x0021F5C4 File Offset: 0x0021D7C4
		[o_00__("0953")]
		public string ComboList
		{
			get
			{
				string text = "";
				try
				{
					foreach (object value in this.OO_Oo0o.o_o..Items)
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
				if (this.OO_Oo0o.o_o..DataSource == null)
				{
					this.OO_Oo0o.o_o..Items.Clear();
				}
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.OO_Oo0o.o_o..BeginUpdate();
					this.OO_Oo0o.o_o..Items.AddRange(value.Split(new char[]
					{
						'\n',
						'\r',
						'|'
					}, StringSplitOptions.RemoveEmptyEntries));
					this.OO_Oo0o.o_o..EndUpdate();
				}
			}
		}

		// Token: 0x170013ED RID: 5101
		// (get) Token: 0x06005444 RID: 21572 RVA: 0x0021F63B File Offset: 0x0021D83B
		// (set) Token: 0x06005445 RID: 21573 RVA: 0x0021F648 File Offset: 0x0021D848
		[o_00__("0956")]
		public string DisplayMember
		{
			get
			{
				return this.OO_Oo0o.o_o..DisplayMember;
			}
			set
			{
				this.OO_Oo0o.o_o..DisplayMember = value;
			}
		}

		// Token: 0x170013EE RID: 5102
		// (get) Token: 0x06005446 RID: 21574 RVA: 0x0021F656 File Offset: 0x0021D856
		// (set) Token: 0x06005447 RID: 21575 RVA: 0x0021F663 File Offset: 0x0021D863
		[o_00__("0957")]
		public string ValueMember
		{
			get
			{
				return this.OO_Oo0o.o_o..ValueMember;
			}
			set
			{
				this.OO_Oo0o.o_o..ValueMember = value;
			}
		}

		// Token: 0x170013EF RID: 5103
		// (get) Token: 0x06005448 RID: 21576 RVA: 0x0021F674 File Offset: 0x0021D874
		// (set) Token: 0x06005449 RID: 21577 RVA: 0x0021F6B4 File Offset: 0x0021D8B4
		[o_00__("0955")]
		public string DataSource
		{
			get
			{
				string result;
				if (this.OO_Oo0o.o_o..DataSource == null)
				{
					result = "";
				}
				else
				{
					result = ((DataView)this.OO_Oo0o.o_o..DataSource).Table.TableName;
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
						this.OO_Oo0o.o_o..DataSource = null;
					}
					else
					{
						DataView dataSource = new DataView(O00O0_oo_.o0._OO.().Tables[value], this.DataFilter, "", DataViewRowState.CurrentRows);
						string displayMember = this.DisplayMember;
						this.OO_Oo0o.o_o..DataSource = dataSource;
						this.OO_Oo0o.o_o..DisplayMember = displayMember;
					}
					return;
				}
				this.OO_Oo0o.o_o..DataSource = null;
			}
		}

		// Token: 0x170013F0 RID: 5104
		// (get) Token: 0x0600544A RID: 21578 RVA: 0x0021F780 File Offset: 0x0021D980
		// (set) Token: 0x0600544B RID: 21579 RVA: 0x0021F7B5 File Offset: 0x0021D9B5
		public string DataFilter
		{
			get
			{
				string result;
				if (this.OO_Oo0o.o_o..DataSource != null)
				{
					result = ((DataView)this.OO_Oo0o.o_o..DataSource).RowFilter;
				}
				else
				{
					result = null;
				}
				return result;
			}
			set
			{
				if (this.OO_Oo0o.o_o..DataSource != null)
				{
					((DataView)this.OO_Oo0o.o_o..DataSource).RowFilter = value;
				}
			}
		}

		// Token: 0x170013F1 RID: 5105
		// (get) Token: 0x0600544C RID: 21580 RVA: 0x0021F7DC File Offset: 0x0021D9DC
		// (set) Token: 0x0600544D RID: 21581 RVA: 0x0021F811 File Offset: 0x0021DA11
		public string DataSort
		{
			get
			{
				string result;
				if (this.OO_Oo0o.o_o..DataSource != null)
				{
					result = ((DataView)this.OO_Oo0o.o_o..DataSource).Sort;
				}
				else
				{
					result = null;
				}
				return result;
			}
			set
			{
				if (this.OO_Oo0o.o_o..DataSource != null)
				{
					((DataView)this.OO_Oo0o.o_o..DataSource).Sort = value;
				}
			}
		}

		// Token: 0x170013F2 RID: 5106
		// (get) Token: 0x0600544E RID: 21582 RVA: 0x0021F836 File Offset: 0x0021DA36
		// (set) Token: 0x0600544F RID: 21583 RVA: 0x0021F843 File Offset: 0x0021DA43
		public bool MultiColumn
		{
			get
			{
				return this.OO_Oo0o.o_o..MultiColumn;
			}
			set
			{
				this.OO_Oo0o.o_o..MultiColumn = value;
			}
		}

		// Token: 0x170013F3 RID: 5107
		// (get) Token: 0x06005450 RID: 21584 RVA: 0x0021F851 File Offset: 0x0021DA51
		// (set) Token: 0x06005451 RID: 21585 RVA: 0x0021F85E File Offset: 0x0021DA5E
		public int ColumnWidth
		{
			get
			{
				return this.OO_Oo0o.o_o..ColumnWidth;
			}
			set
			{
				this.OO_Oo0o.o_o..ColumnWidth = value;
			}
		}

		// Token: 0x170013F4 RID: 5108
		// (get) Token: 0x06005452 RID: 21586 RVA: 0x0021F86C File Offset: 0x0021DA6C
		// (set) Token: 0x06005453 RID: 21587 RVA: 0x0021F879 File Offset: 0x0021DA79
		[o_00__("3103")]
		public bool CheckOnClick
		{
			get
			{
				return this.OO_Oo0o.o_o..CheckOnClick;
			}
			set
			{
				this.OO_Oo0o.o_o..CheckOnClick = value;
			}
		}

		// Token: 0x170013F5 RID: 5109
		// (get) Token: 0x06005454 RID: 21588 RVA: 0x0021F887 File Offset: 0x0021DA87
		// (set) Token: 0x06005455 RID: 21589 RVA: 0x0021F894 File Offset: 0x0021DA94
		public string Separator
		{
			get
			{
				return this.OO_Oo0o.o_o..Separator;
			}
			set
			{
				if (value != null && value.Length == 1)
				{
					this.OO_Oo0o.o_o..Separator = value;
				}
			}
		}

		// Token: 0x170013F6 RID: 5110
		// (get) Token: 0x06005456 RID: 21590 RVA: 0x0021F8AE File Offset: 0x0021DAAE
		// (set) Token: 0x06005457 RID: 21591 RVA: 0x0021F8BB File Offset: 0x0021DABB
		[o_00__("0949")]
		public string Value
		{
			get
			{
				return this.OO_Oo0o.o_o..Value;
			}
			set
			{
				this.OO_Oo0o.o_o..Value = value;
			}
		}

		// Token: 0x170013F7 RID: 5111
		// (get) Token: 0x06005458 RID: 21592 RVA: 0x0021F8C9 File Offset: 0x0021DAC9
		[o_00__("0954")]
		public CheckedListBox.ObjectCollection Items
		{
			get
			{
				return this.OO_Oo0o.o_o..Items;
			}
		}

		// Token: 0x170013F8 RID: 5112
		// (get) Token: 0x06005459 RID: 21593 RVA: 0x0021F8D6 File Offset: 0x0021DAD6
		public CheckedListBox.CheckedItemCollection CheckedItems
		{
			get
			{
				return this.OO_Oo0o.o_o..CheckedItems;
			}
		}

		// Token: 0x170013F9 RID: 5113
		// (get) Token: 0x0600545A RID: 21594 RVA: 0x0021F8E3 File Offset: 0x0021DAE3
		[o_00__("0950")]
		public CheckedListBox.CheckedIndexCollection CheckedIndices
		{
			get
			{
				return this.OO_Oo0o.o_o..CheckedIndices;
			}
		}

		// Token: 0x170013FA RID: 5114
		// (get) Token: 0x0600545B RID: 21595 RVA: 0x0021F8F0 File Offset: 0x0021DAF0
		// (set) Token: 0x0600545C RID: 21596 RVA: 0x0021F8FD File Offset: 0x0021DAFD
		[o_00__("0958")]
		public int SelectedIndex
		{
			get
			{
				return this.OO_Oo0o.o_o..SelectedIndex;
			}
			set
			{
				this.OO_Oo0o.o_o..SelectedIndex = value;
			}
		}

		// Token: 0x170013FB RID: 5115
		// (get) Token: 0x0600545D RID: 21597 RVA: 0x0021F90C File Offset: 0x0021DB0C
		// (set) Token: 0x0600545E RID: 21598 RVA: 0x0021F974 File Offset: 0x0021DB74
		[o_00__("0959")]
		public object SelectedItem
		{
			get
			{
				object result;
				if (this.OO_Oo0o.o_o..DataSource == null)
				{
					result = this.OO_Oo0o.o_o..SelectedItem;
				}
				else if (this.OO_Oo0o.o_o..SelectedIndex < 0)
				{
					result = null;
				}
				else
				{
					result = new DataRow(((DataView)this.OO_Oo0o.o_o..DataSource)[this.OO_Oo0o.o_o..SelectedIndex].Row);
				}
				return result;
			}
			set
			{
				if (value == null)
				{
					this.OO_Oo0o.o_o..SelectedIndex = -1;
					return;
				}
				if (this.OO_Oo0o.o_o..DataSource == null)
				{
					this.OO_Oo0o.o_o..SelectedItem = RuntimeHelpers.GetObjectValue(value);
					return;
				}
				DataRow dataRow = (DataRow)value;
				int num = ((DataView)this.OO_Oo0o.o_o..DataSource).Find(RuntimeHelpers.GetObjectValue(dataRow[this.ValueMember]));
				if (num >= 0)
				{
					this.SelectedIndex = num;
				}
			}
		}

		// Token: 0x170013FC RID: 5116
		// (get) Token: 0x0600545F RID: 21599 RVA: 0x0021F9EB File Offset: 0x0021DBEB
		// (set) Token: 0x06005460 RID: 21600 RVA: 0x0021F9F8 File Offset: 0x0021DBF8
		[o_00__("0960")]
		public object SelectedValue
		{
			get
			{
				return this.OO_Oo0o.o_o..SelectedValue2;
			}
			set
			{
				this.OO_Oo0o.o_o..SelectedValue2 = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x06005461 RID: 21601 RVA: 0x0021FA0B File Offset: 0x0021DC0B
		[o_00__("0951")]
		public void SetItemChecked(int Index, bool Checked)
		{
			this.OO_Oo0o.o_o..SetItemChecked(Index, Checked);
		}

		// Token: 0x06005462 RID: 21602 RVA: 0x0021FA1A File Offset: 0x0021DC1A
		[o_00__("0952")]
		public bool GetItemChecked(int Index)
		{
			return this.OO_Oo0o.o_o..GetItemChecked(Index);
		}

		// Token: 0x06005463 RID: 21603 RVA: 0x0021FA28 File Offset: 0x0021DC28
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x040021E0 RID: 8672
		private CustomCheckedListBox <<EMPTY_NAME>>;
	}
}
