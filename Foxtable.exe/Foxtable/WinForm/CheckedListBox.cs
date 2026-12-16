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
	/// 复选列表框
	/// </summary>
	// Token: 0x0200051C RID: 1308
	[ComVisible(true)]
	public class CheckedListBox : Control, O_OooOo0_
	{
		// Token: 0x06005725 RID: 22309 RVA: 0x0025C2CF File Offset: 0x0025A4CF
		internal CheckedListBox(CustomCheckedListBox A_0) : base(A_0, ControlTypeEnum.CheckedListBox)
		{
			this.OO_Oo0o.o_o. = A_0;
		}

		/// <summary>
		/// 边框样式
		/// </summary>
		// Token: 0x170013EE RID: 5102
		// (get) Token: 0x06005726 RID: 22310 RVA: 0x0025C2E1 File Offset: 0x0025A4E1
		// (set) Token: 0x06005727 RID: 22311 RVA: 0x0025C2EE File Offset: 0x0025A4EE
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

		/// <summary>
		/// 是否只读
		/// </summary>
		// Token: 0x170013EF RID: 5103
		// (get) Token: 0x06005728 RID: 22312 RVA: 0x0025C2FC File Offset: 0x0025A4FC
		// (set) Token: 0x06005729 RID: 22313 RVA: 0x0025C309 File Offset: 0x0025A509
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

		/// <summary>
		/// 绑定字段
		/// </summary>
		// Token: 0x170013F0 RID: 5104
		// (get) Token: 0x0600572A RID: 22314 RVA: 0x0025C317 File Offset: 0x0025A517
		// (set) Token: 0x0600572B RID: 22315 RVA: 0x0025C320 File Offset: 0x0025A520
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

		/// <summary>
		/// 用于设置自定义列表项目，项目之间用符号“|”隔开
		/// </summary>
		// Token: 0x170013F1 RID: 5105
		// (get) Token: 0x0600572C RID: 22316 RVA: 0x0025C3F8 File Offset: 0x0025A5F8
		// (set) Token: 0x0600572D RID: 22317 RVA: 0x0025C47C File Offset: 0x0025A67C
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

		/// <summary>
		/// 返回或设置显示列的名称
		/// </summary>
		// Token: 0x170013F2 RID: 5106
		// (get) Token: 0x0600572E RID: 22318 RVA: 0x0025C4F3 File Offset: 0x0025A6F3
		// (set) Token: 0x0600572F RID: 22319 RVA: 0x0025C500 File Offset: 0x0025A700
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

		/// <summary>
		/// 返回或设置取值列的名称
		/// </summary>
		// Token: 0x170013F3 RID: 5107
		// (get) Token: 0x06005730 RID: 22320 RVA: 0x0025C50E File Offset: 0x0025A70E
		// (set) Token: 0x06005731 RID: 22321 RVA: 0x0025C51B File Offset: 0x0025A71B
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

		/// <summary>
		/// 返回或设置列表项目来源表的名称
		/// </summary>
		// Token: 0x170013F4 RID: 5108
		// (get) Token: 0x06005732 RID: 22322 RVA: 0x0025C52C File Offset: 0x0025A72C
		// (set) Token: 0x06005733 RID: 22323 RVA: 0x0025C56C File Offset: 0x0025A76C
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

		/// <summary>
		/// 列表项目来自于数据表时，可以用此属性返回或设置过滤条件
		/// </summary>
		// Token: 0x170013F5 RID: 5109
		// (get) Token: 0x06005734 RID: 22324 RVA: 0x0025C638 File Offset: 0x0025A838
		// (set) Token: 0x06005735 RID: 22325 RVA: 0x0025C66D File Offset: 0x0025A86D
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

		/// <summary>
		/// 列表项目来自于数据表时，可以用此属性返回或设置排序字段
		/// </summary>
		// Token: 0x170013F6 RID: 5110
		// (get) Token: 0x06005736 RID: 22326 RVA: 0x0025C694 File Offset: 0x0025A894
		// (set) Token: 0x06005737 RID: 22327 RVA: 0x0025C6C9 File Offset: 0x0025A8C9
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

		/// <summary>
		/// 是否多列显示
		/// </summary>
		// Token: 0x170013F7 RID: 5111
		// (get) Token: 0x06005738 RID: 22328 RVA: 0x0025C6EE File Offset: 0x0025A8EE
		// (set) Token: 0x06005739 RID: 22329 RVA: 0x0025C6FB File Offset: 0x0025A8FB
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

		/// <summary>
		/// 多列显示时，用于设置每列宽度
		/// </summary>
		// Token: 0x170013F8 RID: 5112
		// (get) Token: 0x0600573A RID: 22330 RVA: 0x0025C709 File Offset: 0x0025A909
		// (set) Token: 0x0600573B RID: 22331 RVA: 0x0025C716 File Offset: 0x0025A916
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

		/// <summary>
		/// 首次单击某项目时，是否切换该项目的勾选状态
		/// </summary>
		// Token: 0x170013F9 RID: 5113
		// (get) Token: 0x0600573C RID: 22332 RVA: 0x0025C724 File Offset: 0x0025A924
		// (set) Token: 0x0600573D RID: 22333 RVA: 0x0025C731 File Offset: 0x0025A931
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

		/// <summary>
		/// 值与值之间的分隔符号
		/// </summary>
		// Token: 0x170013FA RID: 5114
		// (get) Token: 0x0600573E RID: 22334 RVA: 0x0025C73F File Offset: 0x0025A93F
		// (set) Token: 0x0600573F RID: 22335 RVA: 0x0025C74C File Offset: 0x0025A94C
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

		/// <summary>
		/// 返回或设置列表框已经勾选的值，可用逗号分割多个值
		/// </summary>
		// Token: 0x170013FB RID: 5115
		// (get) Token: 0x06005740 RID: 22336 RVA: 0x0025C766 File Offset: 0x0025A966
		// (set) Token: 0x06005741 RID: 22337 RVA: 0x0025C773 File Offset: 0x0025A973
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

		/// <summary>
		/// 自定义列表项目集合
		/// </summary>
		// Token: 0x170013FC RID: 5116
		// (get) Token: 0x06005742 RID: 22338 RVA: 0x0025C781 File Offset: 0x0025A981
		[o_00__("0954")]
		public CheckedListBox.ObjectCollection Items
		{
			get
			{
				return this.OO_Oo0o.o_o..Items;
			}
		}

		/// <summary>
		/// 一个集合，包括所有已经勾选的项目
		/// </summary>
		// Token: 0x170013FD RID: 5117
		// (get) Token: 0x06005743 RID: 22339 RVA: 0x0025C78E File Offset: 0x0025A98E
		public CheckedListBox.CheckedItemCollection CheckedItems
		{
			get
			{
				return this.OO_Oo0o.o_o..CheckedItems;
			}
		}

		/// <summary>
		/// 一个集合，包括所有已勾选项目的位置
		/// </summary>
		// Token: 0x170013FE RID: 5118
		// (get) Token: 0x06005744 RID: 22340 RVA: 0x0025C79B File Offset: 0x0025A99B
		[o_00__("0950")]
		public CheckedListBox.CheckedIndexCollection CheckedIndices
		{
			get
			{
				return this.OO_Oo0o.o_o..CheckedIndices;
			}
		}

		/// <summary>
		/// 返回或设置选定项目的位置
		/// </summary>
		// Token: 0x170013FF RID: 5119
		// (get) Token: 0x06005745 RID: 22341 RVA: 0x0025C7A8 File Offset: 0x0025A9A8
		// (set) Token: 0x06005746 RID: 22342 RVA: 0x0025C7B5 File Offset: 0x0025A9B5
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

		/// <summary>
		/// 返回或设置选定项目
		/// </summary>
		// Token: 0x17001400 RID: 5120
		// (get) Token: 0x06005747 RID: 22343 RVA: 0x0025C7C4 File Offset: 0x0025A9C4
		// (set) Token: 0x06005748 RID: 22344 RVA: 0x0025C82C File Offset: 0x0025AA2C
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

		/// <summary>
		/// 返回或设置选定的值
		/// </summary>
		// Token: 0x17001401 RID: 5121
		// (get) Token: 0x06005749 RID: 22345 RVA: 0x0025C8A3 File Offset: 0x0025AAA3
		// (set) Token: 0x0600574A RID: 22346 RVA: 0x0025C8B0 File Offset: 0x0025AAB0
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

		/// <summary>
		/// 设置指定项目的勾选状态
		/// </summary>
		/// <param name="Index">项目位置</param>
		/// <param name="Checked">是否勾选</param>
		// Token: 0x0600574B RID: 22347 RVA: 0x0025C8C3 File Offset: 0x0025AAC3
		[o_00__("0951")]
		public void SetItemChecked(int Index, bool Checked)
		{
			this.OO_Oo0o.o_o..SetItemChecked(Index, Checked);
		}

		/// <summary>
		/// 获取选定项目的勾选状态
		/// </summary>
		/// <param name="Index">项目位置</param>
		// Token: 0x0600574C RID: 22348 RVA: 0x0025C8D2 File Offset: 0x0025AAD2
		[o_00__("0952")]
		public bool GetItemChecked(int Index)
		{
			return this.OO_Oo0o.o_o..GetItemChecked(Index);
		}

		// Token: 0x0600574D RID: 22349 RVA: 0x0025C8E0 File Offset: 0x0025AAE0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x040022D2 RID: 8914
		private CustomCheckedListBox <<EMPTY_NAME>>;
	}
}
