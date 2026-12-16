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
	/// <summary>
	/// 列表框
	/// </summary>
	// Token: 0x0200052D RID: 1325
	[ComVisible(true)]
	public class ListBox : Control, O_OooOo0_
	{
		// Token: 0x06005845 RID: 22597 RVA: 0x0025E944 File Offset: 0x0025CB44
		internal ListBox(CustomListBox A_0) : base(A_0, ControlTypeEnum.TextBox)
		{
			this.O__o.O__. = A_0;
		}

		/// <summary>
		/// 边框样式
		/// </summary>
		// Token: 0x1700146C RID: 5228
		// (get) Token: 0x06005846 RID: 22598 RVA: 0x0025E955 File Offset: 0x0025CB55
		// (set) Token: 0x06005847 RID: 22599 RVA: 0x0025E962 File Offset: 0x0025CB62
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

		/// <summary>
		/// 是否只读
		/// </summary>
		// Token: 0x1700146D RID: 5229
		// (get) Token: 0x06005848 RID: 22600 RVA: 0x0025E970 File Offset: 0x0025CB70
		// (set) Token: 0x06005849 RID: 22601 RVA: 0x0025E97D File Offset: 0x0025CB7D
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

		/// <summary>
		/// 绑定字段
		/// </summary>
		// Token: 0x1700146E RID: 5230
		// (get) Token: 0x0600584A RID: 22602 RVA: 0x0025E98B File Offset: 0x0025CB8B
		// (set) Token: 0x0600584B RID: 22603 RVA: 0x0025E994 File Offset: 0x0025CB94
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

		/// <summary>
		/// 用于设置自定义列表项目，项目之间用符号“|”隔开
		/// </summary>
		// Token: 0x1700146F RID: 5231
		// (get) Token: 0x0600584C RID: 22604 RVA: 0x0025EA6C File Offset: 0x0025CC6C
		// (set) Token: 0x0600584D RID: 22605 RVA: 0x0025EAF0 File Offset: 0x0025CCF0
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

		/// <summary>
		/// 返回或设置显示列的名称
		/// </summary>
		// Token: 0x17001470 RID: 5232
		// (get) Token: 0x0600584E RID: 22606 RVA: 0x0025EB5A File Offset: 0x0025CD5A
		// (set) Token: 0x0600584F RID: 22607 RVA: 0x0025EB67 File Offset: 0x0025CD67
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

		/// <summary>
		/// 返回或设置取值列的名称
		/// </summary>
		// Token: 0x17001471 RID: 5233
		// (get) Token: 0x06005850 RID: 22608 RVA: 0x0025EB75 File Offset: 0x0025CD75
		// (set) Token: 0x06005851 RID: 22609 RVA: 0x0025EB82 File Offset: 0x0025CD82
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

		/// <summary>
		/// 返回或设置列表项目来源表的名称
		/// </summary>
		// Token: 0x17001472 RID: 5234
		// (get) Token: 0x06005852 RID: 22610 RVA: 0x0025EB90 File Offset: 0x0025CD90
		// (set) Token: 0x06005853 RID: 22611 RVA: 0x0025EBD0 File Offset: 0x0025CDD0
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

		/// <summary>
		/// 列表项目来自于数据表时，可以用此属性返回或设置过滤条件
		/// </summary>
		// Token: 0x17001473 RID: 5235
		// (get) Token: 0x06005854 RID: 22612 RVA: 0x0025EC88 File Offset: 0x0025CE88
		// (set) Token: 0x06005855 RID: 22613 RVA: 0x0025ECBD File Offset: 0x0025CEBD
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

		/// <summary>
		/// 列表项目来自于数据表时，可以用此属性返回或设置排序字段
		/// </summary>
		// Token: 0x17001474 RID: 5236
		// (get) Token: 0x06005856 RID: 22614 RVA: 0x0025ECE4 File Offset: 0x0025CEE4
		// (set) Token: 0x06005857 RID: 22615 RVA: 0x0025ED19 File Offset: 0x0025CF19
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

		/// <summary>
		/// 是否多列显示
		/// </summary>
		// Token: 0x17001475 RID: 5237
		// (get) Token: 0x06005858 RID: 22616 RVA: 0x0025ED3E File Offset: 0x0025CF3E
		// (set) Token: 0x06005859 RID: 22617 RVA: 0x0025ED4B File Offset: 0x0025CF4B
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

		/// <summary>
		/// 多列显示时，用于设置每列宽度
		/// </summary>
		// Token: 0x17001476 RID: 5238
		// (get) Token: 0x0600585A RID: 22618 RVA: 0x0025ED59 File Offset: 0x0025CF59
		// (set) Token: 0x0600585B RID: 22619 RVA: 0x0025ED66 File Offset: 0x0025CF66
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

		/// <summary>
		/// 项目间隔，单位为像素
		/// </summary>
		// Token: 0x17001477 RID: 5239
		// (get) Token: 0x0600585C RID: 22620 RVA: 0x0025ED74 File Offset: 0x0025CF74
		// (set) Token: 0x0600585D RID: 22621 RVA: 0x0025ED81 File Offset: 0x0025CF81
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

		/// <summary>
		/// 自定义列表项目集合
		/// </summary>
		// Token: 0x17001478 RID: 5240
		// (get) Token: 0x0600585E RID: 22622 RVA: 0x0025ED8F File Offset: 0x0025CF8F
		[o_00__("0954")]
		public ListBox.ObjectCollection Items
		{
			get
			{
				return this.O__o.O__..Items;
			}
		}

		// Token: 0x17001479 RID: 5241
		// (get) Token: 0x0600585F RID: 22623 RVA: 0x0025ED9C File Offset: 0x0025CF9C
		// (set) Token: 0x06005860 RID: 22624 RVA: 0x0025EDA9 File Offset: 0x0025CFA9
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

		/// <summary>
		/// 返回或设置选定项目的位置
		/// </summary>
		// Token: 0x1700147A RID: 5242
		// (get) Token: 0x06005861 RID: 22625 RVA: 0x0025EDBC File Offset: 0x0025CFBC
		// (set) Token: 0x06005862 RID: 22626 RVA: 0x0025EDC9 File Offset: 0x0025CFC9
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

		/// <summary>
		/// 返回或设置选定的项目
		/// </summary>
		// Token: 0x1700147B RID: 5243
		// (get) Token: 0x06005863 RID: 22627 RVA: 0x0025EDD8 File Offset: 0x0025CFD8
		// (set) Token: 0x06005864 RID: 22628 RVA: 0x0025EE3C File Offset: 0x0025D03C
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

		/// <summary>
		/// 返回或设置选定的值
		/// </summary>
		// Token: 0x1700147C RID: 5244
		// (get) Token: 0x06005865 RID: 22629 RVA: 0x0025EEAA File Offset: 0x0025D0AA
		// (set) Token: 0x06005866 RID: 22630 RVA: 0x0025EEB2 File Offset: 0x0025D0B2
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

		// Token: 0x06005867 RID: 22631 RVA: 0x0025EEC0 File Offset: 0x0025D0C0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x0400230C RID: 8972
		private CustomListBox <<EMPTY_NAME>>;
	}
}
