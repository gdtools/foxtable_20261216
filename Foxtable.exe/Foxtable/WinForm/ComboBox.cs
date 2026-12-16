using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 组合框
	/// </summary>
	// Token: 0x0200051E RID: 1310
	[ComVisible(true)]
	public class ComboBox : Control, O_OooOo0_
	{
		// Token: 0x0600575C RID: 22364 RVA: 0x0025CA6F File Offset: 0x0025AC6F
		internal ComboBox(oo00o0o_00O A_0) : base(A_0, ControlTypeEnum.ComboBox)
		{
			this.O0_.__0o. = A_0;
		}

		/// <summary>
		/// 文本内容
		/// </summary>
		// Token: 0x17001408 RID: 5128
		// (get) Token: 0x0600575D RID: 22365 RVA: 0x0025CA80 File Offset: 0x0025AC80
		// (set) Token: 0x0600575E RID: 22366 RVA: 0x0025CA8D File Offset: 0x0025AC8D
		[o_00__("0750")]
		public string Text
		{
			get
			{
				return this.O0_.__0o..Text;
			}
			set
			{
				this.O0_.__0o..Value = value;
			}
		}

		/// <summary>
		/// 返回或设置输入框的值
		/// </summary>
		// Token: 0x17001409 RID: 5129
		// (get) Token: 0x0600575F RID: 22367 RVA: 0x0025CA9C File Offset: 0x0025AC9C
		// (set) Token: 0x06005760 RID: 22368 RVA: 0x0025CAD7 File Offset: 0x0025ACD7
		[o_00__("0751")]
		public object Value
		{
			get
			{
				object objectValue = RuntimeHelpers.GetObjectValue(this.O0_.__0o..Value);
				object result;
				if (objectValue != null && Operators.CompareString(objectValue.ToString(), "", true) == 0)
				{
					result = null;
				}
				else
				{
					result = objectValue;
				}
				return result;
			}
			set
			{
				this.O0_.__0o..Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		/// <summary>
		/// 是否只读
		/// </summary>
		// Token: 0x1700140A RID: 5130
		// (get) Token: 0x06005761 RID: 22369 RVA: 0x0025CAEA File Offset: 0x0025ACEA
		// (set) Token: 0x06005762 RID: 22370 RVA: 0x0025CAF7 File Offset: 0x0025ACF7
		[o_00__("0749")]
		public override BooleanEnum ReadOnly
		{
			get
			{
				return this.O0_.__0o..o.O0.();
			}
			set
			{
				this.O0_.__0o..o.__O0.(value);
			}
		}

		/// <summary>
		/// 绑定字段
		/// </summary>
		// Token: 0x1700140B RID: 5131
		// (get) Token: 0x06005763 RID: 22371 RVA: 0x0025CB05 File Offset: 0x0025AD05
		// (set) Token: 0x06005764 RID: 22372 RVA: 0x0025CB10 File Offset: 0x0025AD10
		[o_00__("1860")]
		public override string BindingField
		{
			get
			{
				return base.BindingField;
			}
			set
			{
				this.O0_.__0o..DataBindings.Clear();
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.Form.Pane.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.ComboBox, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.O0_.__0o..DataBindings.Add("Value2", OO_00oOO.Vars.VariableTable, text);
								this.O0_.__0o..DataType = OO_00oOO.Vars.VariableTable.Columns[text].DataType;
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("Value2", value);
							binding.DataSourceUpdateMode = DataSourceUpdateMode.Never;
							if (binding != null)
							{
								this.O0_.__0o..DataBindings.Add(binding);
								if (this.O0_.__0o..DataBindings.Count > 0)
								{
									int num = value.LastIndexOf('.');
									string a_ = value.Substring(0, num);
									string name = value.Substring(num + 1);
									this.O0_.__0o..DataType = OO_00oOO.Tables[a_].DataTable.BaseTable.Columns[name].DataType;
								}
							}
						}
					}
				}
			}
		}

		/// <summary>
		/// 文本对齐方式
		/// </summary>
		// Token: 0x1700140C RID: 5132
		// (get) Token: 0x06005765 RID: 22373 RVA: 0x0025CC78 File Offset: 0x0025AE78
		// (set) Token: 0x06005766 RID: 22374 RVA: 0x0025CC85 File Offset: 0x0025AE85
		[o_00__("1861")]
		public HorizontalAlignment TextAlign
		{
			get
			{
				return this.O0_.__0o..TextAlign;
			}
			set
			{
				this.O0_.__0o..TextAlign = value;
			}
		}

		/// <summary>
		/// 是否自动更改输入内容的大小写
		/// </summary>
		// Token: 0x1700140D RID: 5133
		// (get) Token: 0x06005767 RID: 22375 RVA: 0x0025CC93 File Offset: 0x0025AE93
		// (set) Token: 0x06005768 RID: 22376 RVA: 0x0025CCA0 File Offset: 0x0025AEA0
		public CharacterCasing CharacterCasing
		{
			get
			{
				return this.O0_.__0o..CharacterCasing;
			}
			set
			{
				this.O0_.__0o..CharacterCasing = value;
			}
		}

		/// <summary>
		/// 样式
		/// </summary>
		// Token: 0x1700140E RID: 5134
		// (get) Token: 0x06005769 RID: 22377 RVA: 0x0025CCB0 File Offset: 0x0025AEB0
		// (set) Token: 0x0600576A RID: 22378 RVA: 0x0025CCBE File Offset: 0x0025AEBE
		public VisualStyle VisualStyle
		{
			get
			{
				VisualStyle result;
				return result;
			}
			set
			{
			}
		}

		/// <summary>
		/// 边框样式
		/// </summary>
		// Token: 0x1700140F RID: 5135
		// (get) Token: 0x0600576B RID: 22379 RVA: 0x0025CCC0 File Offset: 0x0025AEC0
		// (set) Token: 0x0600576C RID: 22380 RVA: 0x0025CCCD File Offset: 0x0025AECD
		public BorderStyle BorderStyle
		{
			get
			{
				return this.O0_.__0o..BorderStyle;
			}
			set
			{
				this.O0_.__0o..BorderStyle = value;
			}
		}

		/// <summary>
		/// 边框颜色
		/// </summary>
		// Token: 0x17001410 RID: 5136
		// (get) Token: 0x0600576D RID: 22381 RVA: 0x0025CCDB File Offset: 0x0025AEDB
		// (set) Token: 0x0600576E RID: 22382 RVA: 0x0025CCE8 File Offset: 0x0025AEE8
		public Color BorderColor
		{
			get
			{
				return this.O0_.__0o..BorderColor;
			}
			set
			{
				this.O0_.__0o..BorderColor = value;
			}
		}

		/// <summary>
		/// 可输入内容的最大长度
		/// </summary>
		// Token: 0x17001411 RID: 5137
		// (get) Token: 0x0600576F RID: 22383 RVA: 0x0025CCF6 File Offset: 0x0025AEF6
		// (set) Token: 0x06005770 RID: 22384 RVA: 0x0025CD03 File Offset: 0x0025AF03
		public int MaxLength
		{
			get
			{
				return this.O0_.__0o..MaxLength;
			}
			set
			{
				this.O0_.__0o..MaxLength = value;
			}
		}

		/// <summary>
		/// 密码字符
		/// </summary>
		// Token: 0x17001412 RID: 5138
		// (get) Token: 0x06005771 RID: 22385 RVA: 0x0025CD11 File Offset: 0x0025AF11
		// (set) Token: 0x06005772 RID: 22386 RVA: 0x0025CD1E File Offset: 0x0025AF1E
		[o_00__("1865")]
		public char PasswordChar
		{
			get
			{
				return this.O0_.__0o..PasswordChar;
			}
			set
			{
				this.O0_.__0o..PasswordChar = value;
			}
		}

		/// <summary>
		/// 背景颜色
		/// </summary>
		// Token: 0x17001413 RID: 5139
		// (get) Token: 0x06005773 RID: 22387 RVA: 0x0025CD2C File Offset: 0x0025AF2C
		// (set) Token: 0x06005774 RID: 22388 RVA: 0x0025CD39 File Offset: 0x0025AF39
		public override Color BackColor
		{
			get
			{
				return this.O0_.__0o..BackColor;
			}
			set
			{
				this.O0_.__0o..BackColor = value;
			}
		}

		/// <summary>
		/// 字体颜色
		/// </summary>
		// Token: 0x17001414 RID: 5140
		// (get) Token: 0x06005775 RID: 22389 RVA: 0x0025CD47 File Offset: 0x0025AF47
		// (set) Token: 0x06005776 RID: 22390 RVA: 0x0025CD54 File Offset: 0x0025AF54
		public override Color ForeColor
		{
			get
			{
				return this.O0_.__0o..ForeColor;
			}
			set
			{
				this.O0_.__0o..ForeColor = value;
			}
		}

		/// <summary>
		/// 输入掩码
		/// </summary>
		// Token: 0x17001415 RID: 5141
		// (get) Token: 0x06005777 RID: 22391 RVA: 0x0025CD62 File Offset: 0x0025AF62
		// (set) Token: 0x06005778 RID: 22392 RVA: 0x0025CD6F File Offset: 0x0025AF6F
		[o_00__("1866")]
		public string EditMask
		{
			get
			{
				return this.O0_.__0o..EditMask;
			}
			set
			{
				this.O0_.__0o..EditMask = value;
			}
		}

		/// <summary>
		/// 格式符号
		/// </summary>
		// Token: 0x17001416 RID: 5142
		// (get) Token: 0x06005779 RID: 22393 RVA: 0x0025CD7D File Offset: 0x0025AF7D
		// (set) Token: 0x0600577A RID: 22394 RVA: 0x0025CD90 File Offset: 0x0025AF90
		[o_00__("1867")]
		public string FormatString
		{
			get
			{
				return this.O0_.__0o..DisplayFormat.CustomFormat;
			}
			set
			{
				this.O0_.__0o..DisplayFormat.CustomFormat = value;
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.O0_.__0o..DisplayFormat.FormatType = FormatTypeEnum.CustomFormat;
					return;
				}
				this.O0_.__0o..DisplayFormat.FormatType = FormatTypeEnum.DefaultFormat;
			}
		}

		/// <summary>
		/// 是否自动删除前导空格
		/// </summary>
		// Token: 0x17001417 RID: 5143
		// (get) Token: 0x0600577B RID: 22395 RVA: 0x0025CDE0 File Offset: 0x0025AFE0
		// (set) Token: 0x0600577C RID: 22396 RVA: 0x0025CDED File Offset: 0x0025AFED
		public bool TrimStart
		{
			get
			{
				return this.O0_.__0o..TrimStart;
			}
			set
			{
				this.O0_.__0o..TrimStart = value;
			}
		}

		/// <summary>
		/// 是否自动删除尾随空格
		/// </summary>
		// Token: 0x17001418 RID: 5144
		// (get) Token: 0x0600577D RID: 22397 RVA: 0x0025CDFB File Offset: 0x0025AFFB
		// (set) Token: 0x0600577E RID: 22398 RVA: 0x0025CE08 File Offset: 0x0025B008
		public bool TrimEnd
		{
			get
			{
				return this.O0_.__0o..TrimStart;
			}
			set
			{
				this.O0_.__0o..TrimEnd = value;
			}
		}

		/// <summary>
		/// 是否允许用户输入不在列表项目中的内容
		/// </summary>
		// Token: 0x17001419 RID: 5145
		// (get) Token: 0x0600577F RID: 22399 RVA: 0x0025CE16 File Offset: 0x0025B016
		// (set) Token: 0x06005780 RID: 22400 RVA: 0x0025CE23 File Offset: 0x0025B023
		public bool AllowEditValue
		{
			get
			{
				return this.O0_.__0o..Ooo.oO0_O_.();
			}
			set
			{
				this.O0_.__0o..O.OOo.(value);
			}
		}

		/// <summary>
		/// 是否启用输入助手
		/// </summary>
		// Token: 0x1700141A RID: 5146
		// (get) Token: 0x06005781 RID: 22401 RVA: 0x0025CE31 File Offset: 0x0025B031
		// (set) Token: 0x06005782 RID: 22402 RVA: 0x0025CE41 File Offset: 0x0025B041
		[o_00__("0943")]
		public bool AutoComplete
		{
			get
			{
				return this.O0_.__0o..AutoCompleteMode == AutoCompleteMode.SuggestAppend;
			}
			set
			{
				if (value)
				{
					this.O0_.__0o..AutoCompleteMode = AutoCompleteMode.SuggestAppend;
					return;
				}
				this.O0_.__0o..AutoCompleteMode = AutoCompleteMode.None;
			}
		}

		/// <summary>
		/// 下拉宽度
		/// </summary>
		// Token: 0x1700141B RID: 5147
		// (get) Token: 0x06005783 RID: 22403 RVA: 0x0025CE5F File Offset: 0x0025B05F
		// (set) Token: 0x06005784 RID: 22404 RVA: 0x0025CE6C File Offset: 0x0025B06C
		public int DropDownWidth
		{
			get
			{
				return this.O0_.__0o..O___0.O00.();
			}
			set
			{
				this.O0_.__0o..oo0OO_0oo.o_Oo.(value);
			}
		}

		/// <summary>
		/// 下拉高度
		/// </summary>
		// Token: 0x1700141C RID: 5148
		// (get) Token: 0x06005785 RID: 22405 RVA: 0x0025CE7A File Offset: 0x0025B07A
		// (set) Token: 0x06005786 RID: 22406 RVA: 0x0025CE87 File Offset: 0x0025B087
		public int DropDownHeight
		{
			get
			{
				return this.O0_.__0o..Ooo._OO0oo0_0o.();
			}
			set
			{
				this.O0_.__0o..OoO0oo.OO_oO.(value);
			}
		}

		/// <summary>
		/// 下拉列表显示的最大项目数
		/// </summary>
		// Token: 0x1700141D RID: 5149
		// (get) Token: 0x06005787 RID: 22407 RVA: 0x0025CE95 File Offset: 0x0025B095
		// (set) Token: 0x06005788 RID: 22408 RVA: 0x0025CEA2 File Offset: 0x0025B0A2
		public int MaxDropDownItems
		{
			get
			{
				return this.O0_.__0o..O.o_O_.();
			}
			set
			{
				this.O0_.__0o..o.__O0.(value);
			}
		}

		/// <summary>
		/// 用于设置自定义列表项目，项目之间用符号“|”隔开
		/// </summary>
		// Token: 0x1700141E RID: 5150
		// (get) Token: 0x06005789 RID: 22409 RVA: 0x0025CEB0 File Offset: 0x0025B0B0
		// (set) Token: 0x0600578A RID: 22410 RVA: 0x0025CF34 File Offset: 0x0025B134
		[o_00__("0925")]
		public string ComboList
		{
			get
			{
				string text = "";
				try
				{
					foreach (object value in this.O0_.__0o..o.O0.())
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
				this.O0_.__0o..o.O0.().Clear();
				this.O0_.__0o..OoO0o0O.o__. = false;
				if (Operators.CompareString(value, "", true) > 0)
				{
					string[] array = value.Split(new char[]
					{
						'\n',
						'\r',
						'|'
					}, StringSplitOptions.RemoveEmptyEntries);
					this.O0_.__0o..o.O0.().AddRange(array);
					if (this.AutoComplete && this.AllowEditValue)
					{
						this.O0_.__0o..AutoCompleteSource = AutoCompleteSource.CustomSource;
						this.O0_.__0o..AutoCompleteMode = AutoCompleteMode.SuggestAppend;
						this.O0_.__0o..AutoCompleteCustomSource.Clear();
						this.O0_.__0o..AutoCompleteCustomSource.AddRange(array);
					}
				}
			}
		}

		/// <summary>
		/// 返回或设置显示列的名称
		/// </summary>
		// Token: 0x1700141F RID: 5151
		// (get) Token: 0x0600578B RID: 22411 RVA: 0x0025CFE0 File Offset: 0x0025B1E0
		// (set) Token: 0x0600578C RID: 22412 RVA: 0x0025CFED File Offset: 0x0025B1ED
		[o_00__("0927")]
		public string DisplayMember
		{
			get
			{
				return this.O0_.__0o..Ooo._OO0oo0_0o.();
			}
			set
			{
				this.O0_.__0o..O0.ooo.(value);
			}
		}

		/// <summary>
		/// 返回或设置取值列的名称
		/// </summary>
		// Token: 0x17001420 RID: 5152
		// (get) Token: 0x0600578D RID: 22413 RVA: 0x0025CFFB File Offset: 0x0025B1FB
		// (set) Token: 0x0600578E RID: 22414 RVA: 0x0025D008 File Offset: 0x0025B208
		[o_00__("0928")]
		public string ValueMember
		{
			get
			{
				return this.O0_.__0o..O__._Oo00_.();
			}
			set
			{
				if (this.O0_.__0o..ooOO_00___O.o.() != null)
				{
					DataView dataView = (DataView)this.O0_.__0o..ooOO_00___O.o.();
					if (dataView.Table.Columns.Contains(value))
					{
						dataView.Sort = value;
					}
				}
				this.O0_.__0o..o0.O0__O.(value);
			}
		}

		/// <summary>
		/// 返回或设置列表项目来源表的名称
		/// </summary>
		// Token: 0x17001421 RID: 5153
		// (get) Token: 0x0600578F RID: 22415 RVA: 0x0025D05C File Offset: 0x0025B25C
		// (set) Token: 0x06005790 RID: 22416 RVA: 0x0025D09C File Offset: 0x0025B29C
		[o_00__("0926")]
		public string DataSource
		{
			get
			{
				string result;
				if (this.O0_.__0o..ooOO_00___O.o.() != null)
				{
					result = ((DataView)this.O0_.__0o..ooOO_00___O.o.()).Table.TableName;
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				this.O0_.__0o..OoO0o0O.o__. = false;
				if (Operators.CompareString(value, "", true) > 0 && O00O0_oo_.o0._OO.().Tables.Contains(value))
				{
					DataTable dataTable = O00O0_oo_.o0._OO.().Tables[value];
					if (Operators.CompareString(this.ValueMember, "", true) == 0 || !dataTable.Columns.Contains(this.ValueMember))
					{
						this.O0_.__0o..O__._Oo00_.(null);
					}
					else
					{
						DataView a_ = new DataView(O00O0_oo_.o0._OO.().Tables[value], this.DataFilter, this.ValueMember, DataViewRowState.CurrentRows);
						this.O0_.__0o..O__._Oo00_.(a_);
						if (this.AutoComplete && this.AllowEditValue)
						{
							this.O0_.__0o..AutoCompleteSource = AutoCompleteSource.CustomSource;
							this.O0_.__0o..AutoCompleteMode = AutoCompleteMode.SuggestAppend;
							this.O0_.__0o..OoO0o0O.o__. = true;
						}
					}
					return;
				}
				this.O0_.__0o..O__._Oo00_.(null);
			}
		}

		/// <summary>
		/// 列表项目来自于数据表时，可以用此属性返回或设置过滤条件
		/// </summary>
		// Token: 0x17001422 RID: 5154
		// (get) Token: 0x06005791 RID: 22417 RVA: 0x0025D198 File Offset: 0x0025B398
		// (set) Token: 0x06005792 RID: 22418 RVA: 0x0025D1CD File Offset: 0x0025B3CD
		public string DataFilter
		{
			get
			{
				string result;
				if (this.O0_.__0o..ooOO_00___O.o.() != null)
				{
					result = ((DataView)this.O0_.__0o..ooOO_00___O.o.()).RowFilter;
				}
				else
				{
					result = null;
				}
				return result;
			}
			set
			{
				if (this.O0_.__0o..ooOO_00___O.o.() != null)
				{
					((DataView)this.O0_.__0o..ooOO_00___O.o.()).RowFilter = value;
				}
			}
		}

		// Token: 0x17001423 RID: 5155
		// (get) Token: 0x06005793 RID: 22419 RVA: 0x0025D1F2 File Offset: 0x0025B3F2
		// (set) Token: 0x06005794 RID: 22420 RVA: 0x0025D201 File Offset: 0x0025B401
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string DataSort
		{
			get
			{
				this.O0_.__0o..ooOO_00___O.o.();
				return null;
			}
			set
			{
				this.O0_.__0o..ooOO_00___O.o.();
			}
		}

		/// <summary>
		/// 是否多列显示
		/// </summary>
		// Token: 0x17001424 RID: 5156
		// (get) Token: 0x06005795 RID: 22421 RVA: 0x0025D20F File Offset: 0x0025B40F
		// (set) Token: 0x06005796 RID: 22422 RVA: 0x0025D21C File Offset: 0x0025B41C
		[o_00__("0946")]
		public bool MultiColumn
		{
			get
			{
				return this.O0_.__0o..O.o_O_.();
			}
			set
			{
				this.O0_.__0o..O00_o__ooO_.0.(value);
			}
		}

		/// <summary>
		/// 多列显示时，用于设置每列宽度
		/// </summary>
		// Token: 0x17001425 RID: 5157
		// (get) Token: 0x06005797 RID: 22423 RVA: 0x0025D22A File Offset: 0x0025B42A
		// (set) Token: 0x06005798 RID: 22424 RVA: 0x0025D237 File Offset: 0x0025B437
		[o_00__("0946")]
		public int ColumnWidth
		{
			get
			{
				return this.O0_.__0o..O_o0_.o_.();
			}
			set
			{
				if (value > 0)
				{
					this.O0_.__0o..O__._Oo00_.(value);
				}
			}
		}

		/// <summary>
		/// 默认选中范围
		/// </summary>
		// Token: 0x17001426 RID: 5158
		// (get) Token: 0x06005799 RID: 22425 RVA: 0x0025D249 File Offset: 0x0025B449
		// (set) Token: 0x0600579A RID: 22426 RVA: 0x0025D256 File Offset: 0x0025B456
		public InitialSelectionEnum InitialSelection
		{
			get
			{
				return this.O0_.__0o..InitialSelection;
			}
			set
			{
				this.O0_.__0o..InitialSelection = value;
			}
		}

		/// <summary>
		/// 项目集合
		/// </summary>
		// Token: 0x17001427 RID: 5159
		// (get) Token: 0x0600579B RID: 22427 RVA: 0x0025D264 File Offset: 0x0025B464
		[o_00__("0934")]
		public ListBox.ObjectCollection Items
		{
			get
			{
				return this.O0_.__0o..o.O0.();
			}
		}

		/// <summary>
		/// 所输入或所选择的项目，在项目集合中的位置
		/// </summary>
		// Token: 0x17001428 RID: 5160
		// (get) Token: 0x0600579C RID: 22428 RVA: 0x0025D271 File Offset: 0x0025B471
		// (set) Token: 0x0600579D RID: 22429 RVA: 0x0025D27E File Offset: 0x0025B47E
		[o_00__("0930")]
		public int SelectedIndex
		{
			get
			{
				return this.O0_.__0o..oO_O.O_0o0O.();
			}
			set
			{
				this.O0_.__0o..oO.0o0.(value);
			}
		}

		/// <summary>
		/// 所选择的项目
		/// </summary>
		// Token: 0x17001429 RID: 5161
		// (get) Token: 0x0600579E RID: 22430 RVA: 0x0025D28C File Offset: 0x0025B48C
		// (set) Token: 0x0600579F RID: 22431 RVA: 0x0025D299 File Offset: 0x0025B499
		[o_00__("0932")]
		public object SelectedItem
		{
			get
			{
				return this.O0_.__0o..O__._Oo00_.();
			}
			set
			{
				this.O0_.__0o..o.O0OoO0.(RuntimeHelpers.GetObjectValue(value));
			}
		}

		/// <summary>
		/// 返回或设置组合框的值
		/// </summary>
		// Token: 0x1700142A RID: 5162
		// (get) Token: 0x060057A0 RID: 22432 RVA: 0x0025D2AC File Offset: 0x0025B4AC
		// (set) Token: 0x060057A1 RID: 22433 RVA: 0x0025D2B9 File Offset: 0x0025B4B9
		[o_00__("0933")]
		public object SelectedValue
		{
			get
			{
				return this.O0_.__0o..OO_o.oo0.();
			}
			set
			{
				this.O0_.__0o..o0.O0__O.(RuntimeHelpers.GetObjectValue(value));
			}
		}

		/// <summary>
		/// 返回或设置输入框中选定的文本
		/// </summary>
		// Token: 0x1700142B RID: 5163
		// (get) Token: 0x060057A2 RID: 22434 RVA: 0x0025D2CC File Offset: 0x0025B4CC
		// (set) Token: 0x060057A3 RID: 22435 RVA: 0x0025D2D9 File Offset: 0x0025B4D9
		[o_00__("0740")]
		public string SelectedText
		{
			get
			{
				return this.O0_.__0o..SelectedText;
			}
			set
			{
				this.O0_.__0o..SelectedText = value;
			}
		}

		/// <summary>
		/// 返回文本框中选定字符的起始位置
		/// </summary>
		// Token: 0x1700142C RID: 5164
		// (get) Token: 0x060057A4 RID: 22436 RVA: 0x0025D2E7 File Offset: 0x0025B4E7
		// (set) Token: 0x060057A5 RID: 22437 RVA: 0x0025D2F4 File Offset: 0x0025B4F4
		public int SelectionStart
		{
			get
			{
				return this.O0_.__0o..SelectionStart;
			}
			set
			{
				this.O0_.__0o..SelectionStart = value;
			}
		}

		/// <summary>
		/// 返回或设置输入框中选定字符的长度
		/// </summary>
		// Token: 0x1700142D RID: 5165
		// (get) Token: 0x060057A6 RID: 22438 RVA: 0x0025D302 File Offset: 0x0025B502
		// (set) Token: 0x060057A7 RID: 22439 RVA: 0x0025D30F File Offset: 0x0025B50F
		public int SelectionLength
		{
			get
			{
				return this.O0_.__0o..SelectionLength;
			}
			set
			{
				this.O0_.__0o..SelectionLength = value;
			}
		}

		/// <summary>
		/// 选定输入框中的全部内容
		/// </summary>
		// Token: 0x060057A8 RID: 22440 RVA: 0x0025D31D File Offset: 0x0025B51D
		public void SelectAll()
		{
			this.O0_.__0o..SelectAll();
		}

		/// <summary>
		/// 复制选定内容到剪贴板
		/// </summary>
		// Token: 0x060057A9 RID: 22441 RVA: 0x0025D32A File Offset: 0x0025B52A
		public void Copy()
		{
			this.O0_.__0o..Copy();
		}

		/// <summary>
		/// 剪切选定内容到剪贴板
		/// </summary>
		// Token: 0x060057AA RID: 22442 RVA: 0x0025D337 File Offset: 0x0025B537
		public void Cut()
		{
			this.O0_.__0o..Cut();
		}

		/// <summary>
		/// 用剪贴板内容替换输入框中的选定内容
		/// </summary>
		// Token: 0x060057AB RID: 22443 RVA: 0x0025D344 File Offset: 0x0025B544
		public void Paste()
		{
			this.O0_.__0o..Paste();
		}

		/// <summary>
		/// 撤销上次操作
		/// </summary>
		// Token: 0x060057AC RID: 22444 RVA: 0x0025D351 File Offset: 0x0025B551
		public void Undo()
		{
			this.O0_.__0o..Undo();
		}

		/// <summary>
		/// 重置文本内容
		/// </summary>
		// Token: 0x060057AD RID: 22445 RVA: 0x0025D35E File Offset: 0x0025B55E
		public void ResetText()
		{
			this.O0_.__0o..ResetText();
		}

		/// <summary>
		/// 打开下拉列表
		/// </summary>
		// Token: 0x060057AE RID: 22446 RVA: 0x0025D36B File Offset: 0x0025B56B
		public void OpenDropDown()
		{
			this.O0_.__0o..OpenDropDown();
		}

		/// <summary>
		/// 下拉列表是否已经打开
		/// </summary>
		// Token: 0x1700142E RID: 5166
		// (get) Token: 0x060057AF RID: 22447 RVA: 0x0025D378 File Offset: 0x0025B578
		public bool DroppedDown
		{
			get
			{
				return this.O0_.__0o..DroppedDown;
			}
		}

		/// <summary>
		/// 关闭下拉列表
		/// </summary>
		// Token: 0x060057B0 RID: 22448 RVA: 0x0025D385 File Offset: 0x0025B585
		public void CloseDropDown()
		{
			this.O0_.__0o..CloseDropDown();
		}

		// Token: 0x060057B1 RID: 22449 RVA: 0x0025D392 File Offset: 0x0025B592
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		/// <summary>
		/// 设置项目间隔，单位为像素
		/// </summary>
		// Token: 0x1700142F RID: 5167
		// (get) Token: 0x060057B2 RID: 22450 RVA: 0x0025D39B File Offset: 0x0025B59B
		// (set) Token: 0x060057B3 RID: 22451 RVA: 0x0025D3A8 File Offset: 0x0025B5A8
		public int ItemSpacing
		{
			get
			{
				return this.O0_.__0o..O00O0.O_o__.();
			}
			set
			{
				this.O0_.__0o..ooO0o0.o_.(value);
			}
		}

		// Token: 0x040022D4 RID: 8916
		private new oo00o0o_00O <<EMPTY_NAME>>;
	}
}
