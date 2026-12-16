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
	/// 复选组合框
	/// </summary>
	// Token: 0x0200051B RID: 1307
	[ComVisible(true)]
	public class CheckedComboBox : Control, O_OooOo0_
	{
		// Token: 0x060056CE RID: 22222 RVA: 0x0025BA4C File Offset: 0x00259C4C
		internal CheckedComboBox(O_0Oo_00o A_0) : base(A_0, ControlTypeEnum.CheckedComboBox)
		{
			this.O_0.OoOOo0_. = A_0;
			this.O_0.OoOOo0_..InitialSelection = InitialSelectionEnum.CaretAtStart;
		}

		/// <summary>
		/// 文本内容
		/// </summary>
		// Token: 0x170013C6 RID: 5062
		// (get) Token: 0x060056CF RID: 22223 RVA: 0x0025BA6A File Offset: 0x00259C6A
		// (set) Token: 0x060056D0 RID: 22224 RVA: 0x0025BA77 File Offset: 0x00259C77
		[o_00__("0750")]
		public string Text
		{
			get
			{
				return this.O_0.OoOOo0_..Text;
			}
			set
			{
				this.O_0.OoOOo0_..Value = value;
			}
		}

		/// <summary>
		/// 返回或设置输入框的值
		/// </summary>
		// Token: 0x170013C7 RID: 5063
		// (get) Token: 0x060056D1 RID: 22225 RVA: 0x0025BA88 File Offset: 0x00259C88
		// (set) Token: 0x060056D2 RID: 22226 RVA: 0x0025BAC3 File Offset: 0x00259CC3
		[o_00__("0751")]
		public object Value
		{
			get
			{
				object objectValue = RuntimeHelpers.GetObjectValue(this.O_0.OoOOo0_..Value);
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
				this.O_0.OoOOo0_..Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		/// <summary>
		/// 是否只读
		/// </summary>
		// Token: 0x170013C8 RID: 5064
		// (get) Token: 0x060056D3 RID: 22227 RVA: 0x0025BAD6 File Offset: 0x00259CD6
		// (set) Token: 0x060056D4 RID: 22228 RVA: 0x0025BAE3 File Offset: 0x00259CE3
		[o_00__("0749")]
		public override BooleanEnum ReadOnly
		{
			get
			{
				return this.O_0.OoOOo0_..oo_oOO_._.();
			}
			set
			{
				this.O_0.OoOOo0_..O_Oo0.O.(value);
			}
		}

		/// <summary>
		/// 绑定字段
		/// </summary>
		// Token: 0x170013C9 RID: 5065
		// (get) Token: 0x060056D5 RID: 22229 RVA: 0x0025BAF1 File Offset: 0x00259CF1
		// (set) Token: 0x060056D6 RID: 22230 RVA: 0x0025BAFC File Offset: 0x00259CFC
		[o_00__("1860")]
		public override string BindingField
		{
			get
			{
				return base.BindingField;
			}
			set
			{
				this.O_0.OoOOo0_..DataBindings.Clear();
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.Form.Pane.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.CheckedComboBox, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.O_0.OoOOo0_..DataBindings.Add("Value2", OO_00oOO.Vars.VariableTable, text);
								this.O_0.OoOOo0_..DataType = OO_00oOO.Vars.VariableTable.Columns[text].DataType;
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("Value2", value);
							binding.DataSourceUpdateMode = DataSourceUpdateMode.Never;
							if (binding != null)
							{
								this.O_0.OoOOo0_..DataBindings.Add(binding);
							}
							this.O_0.OoOOo0_..DataType = base.BindCol.DataCol.BaseColumn.DataType;
						}
					}
				}
			}
		}

		/// <summary>
		/// 是否允许用户输入不在列表项目中的内容
		/// </summary>
		// Token: 0x170013CA RID: 5066
		// (get) Token: 0x060056D7 RID: 22231 RVA: 0x0025BC24 File Offset: 0x00259E24
		// (set) Token: 0x060056D8 RID: 22232 RVA: 0x0025BC31 File Offset: 0x00259E31
		public bool AllowEditValue
		{
			get
			{
				return this.O_0.OoOOo0_..O0O0oO._oo_.();
			}
			set
			{
				this.O_0.OoOOo0_..oO_OO._.(value);
			}
		}

		/// <summary>
		/// 下拉宽度
		/// </summary>
		// Token: 0x170013CB RID: 5067
		// (get) Token: 0x060056D9 RID: 22233 RVA: 0x0025BC3F File Offset: 0x00259E3F
		// (set) Token: 0x060056DA RID: 22234 RVA: 0x0025BC4C File Offset: 0x00259E4C
		public int DropDownWidth
		{
			get
			{
				return this.O_0.OoOOo0_..o_o_.0_O0oOO__.();
			}
			set
			{
				this.O_0.OoOOo0_..o.0o.(value);
			}
		}

		/// <summary>
		/// 下拉高度
		/// </summary>
		// Token: 0x170013CC RID: 5068
		// (get) Token: 0x060056DB RID: 22235 RVA: 0x0025BC5A File Offset: 0x00259E5A
		// (set) Token: 0x060056DC RID: 22236 RVA: 0x0025BC67 File Offset: 0x00259E67
		public int DropDownHeight
		{
			get
			{
				return this.O_0.OoOOo0_..oo_oOO_._.();
			}
			set
			{
				this.O_0.OoOOo0_..oO_OO._.(value);
			}
		}

		/// <summary>
		/// 下拉列表显示的最大项目数
		/// </summary>
		// Token: 0x170013CD RID: 5069
		// (get) Token: 0x060056DD RID: 22237 RVA: 0x0025BC75 File Offset: 0x00259E75
		// (set) Token: 0x060056DE RID: 22238 RVA: 0x0025BC82 File Offset: 0x00259E82
		public int MaxDropDownItems
		{
			get
			{
				return this.O_0.OoOOo0_..O___O_OO_0.0.();
			}
			set
			{
				this.O_0.OoOOo0_..O_Oo0.O.(value);
			}
		}

		/// <summary>
		/// 用于设置自定义列表项目，项目之间用符号“|”隔开
		/// </summary>
		// Token: 0x170013CE RID: 5070
		// (get) Token: 0x060056DF RID: 22239 RVA: 0x0025BC90 File Offset: 0x00259E90
		// (set) Token: 0x060056E0 RID: 22240 RVA: 0x0025BD14 File Offset: 0x00259F14
		[o_00__("0925")]
		public string ComboList
		{
			get
			{
				string text = "";
				try
				{
					foreach (object value in this.O_0.OoOOo0_..oo_oOO_._.())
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
				if (this.O_0.OoOOo0_..O_OO_0O.oo.() == null)
				{
					this.O_0.OoOOo0_..oo_oOO_._.().Clear();
				}
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.O_0.OoOOo0_..oo_oOO_._.().AddRange(value.Split(new char[]
					{
						'\n',
						'\r',
						'|'
					}, StringSplitOptions.RemoveEmptyEntries));
				}
			}
		}

		/// <summary>
		/// 返回或设置显示列的名称
		/// </summary>
		// Token: 0x170013CF RID: 5071
		// (get) Token: 0x060056E1 RID: 22241 RVA: 0x0025BD75 File Offset: 0x00259F75
		// (set) Token: 0x060056E2 RID: 22242 RVA: 0x0025BD82 File Offset: 0x00259F82
		[o_00__("0927")]
		public string DisplayMember
		{
			get
			{
				return this.O_0.OoOOo0_..oo_oOO_._.();
			}
			set
			{
				this.O_0.OoOOo0_..Oo0.O00Oo0O_0o.(value);
			}
		}

		/// <summary>
		/// 返回或设置取值列的名称
		/// </summary>
		// Token: 0x170013D0 RID: 5072
		// (get) Token: 0x060056E3 RID: 22243 RVA: 0x0025BD90 File Offset: 0x00259F90
		// (set) Token: 0x060056E4 RID: 22244 RVA: 0x0025BDA0 File Offset: 0x00259FA0
		[o_00__("0928")]
		public string ValueMember
		{
			get
			{
				return this.O_0.OoOOo0_..oo0o.o.();
			}
			set
			{
				if (this.O_0.OoOOo0_..O_OO_0O.oo.() != null)
				{
					DataView dataView = (DataView)this.O_0.OoOOo0_..O_OO_0O.oo.();
					if (dataView.Table.Columns.Contains(value))
					{
						dataView.Sort = value;
					}
				}
				this.O_0.OoOOo0_..O_Oo0.O.(value);
			}
		}

		/// <summary>
		/// 返回或设置列表项目来源表的名称
		/// </summary>
		// Token: 0x170013D1 RID: 5073
		// (get) Token: 0x060056E5 RID: 22245 RVA: 0x0025BDF4 File Offset: 0x00259FF4
		// (set) Token: 0x060056E6 RID: 22246 RVA: 0x0025BE34 File Offset: 0x0025A034
		[o_00__("0926")]
		public string DataSource
		{
			get
			{
				string result;
				if (this.O_0.OoOOo0_..O_OO_0O.oo.() == null)
				{
					result = "";
				}
				else
				{
					result = ((DataView)this.O_0.OoOOo0_..O_OO_0O.oo.()).Table.TableName;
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
						this.O_0.OoOOo0_..Oo0.O00Oo0O_0o.(null);
					}
					else
					{
						DataView a_ = new DataView(O00O0_oo_.o0._OO.().Tables[value], this.DataFilter, this.ValueMember, DataViewRowState.CurrentRows);
						this.O_0.OoOOo0_..Oo0.O00Oo0O_0o.(a_);
					}
					return;
				}
				this.O_0.OoOOo0_..Oo0.O00Oo0O_0o.(null);
			}
		}

		/// <summary>
		/// 列表项目来自于数据表时，可以用此属性返回或设置过滤条件
		/// </summary>
		// Token: 0x170013D2 RID: 5074
		// (get) Token: 0x060056E7 RID: 22247 RVA: 0x0025BEEC File Offset: 0x0025A0EC
		// (set) Token: 0x060056E8 RID: 22248 RVA: 0x0025BF21 File Offset: 0x0025A121
		public string DataFilter
		{
			get
			{
				string result;
				if (this.O_0.OoOOo0_..O_OO_0O.oo.() != null)
				{
					result = ((DataView)this.O_0.OoOOo0_..O_OO_0O.oo.()).RowFilter;
				}
				else
				{
					result = null;
				}
				return result;
			}
			set
			{
				if (this.O_0.OoOOo0_..O_OO_0O.oo.() != null)
				{
					((DataView)this.O_0.OoOOo0_..O_OO_0O.oo.()).RowFilter = value;
				}
			}
		}

		/// <summary>
		/// 是否多列显示
		/// </summary>
		// Token: 0x170013D3 RID: 5075
		// (get) Token: 0x060056E9 RID: 22249 RVA: 0x0025BF46 File Offset: 0x0025A146
		// (set) Token: 0x060056EA RID: 22250 RVA: 0x0025BF53 File Offset: 0x0025A153
		[o_00__("0946")]
		public bool MultiColumn
		{
			get
			{
				return this.O_0.OoOOo0_..O_OO_0O.oo.();
			}
			set
			{
				this.O_0.OoOOo0_..OO_oo.0.(value);
			}
		}

		/// <summary>
		/// 多列显示时，用于设置每列宽度
		/// </summary>
		// Token: 0x170013D4 RID: 5076
		// (get) Token: 0x060056EB RID: 22251 RVA: 0x0025BF61 File Offset: 0x0025A161
		// (set) Token: 0x060056EC RID: 22252 RVA: 0x0025BF6E File Offset: 0x0025A16E
		[o_00__("0946")]
		public int ColumnWidth
		{
			get
			{
				return this.O_0.OoOOo0_..o0.__o0ooo.();
			}
			set
			{
				if (value > 0)
				{
					this.O_0.OoOOo0_..Oo0.O00Oo0O_0o.(value);
				}
			}
		}

		/// <summary>
		/// 首次单击某项目时，是否切换该项目的勾选状态
		/// </summary>
		// Token: 0x170013D5 RID: 5077
		// (get) Token: 0x060056ED RID: 22253 RVA: 0x0025BF80 File Offset: 0x0025A180
		// (set) Token: 0x060056EE RID: 22254 RVA: 0x0025BF8D File Offset: 0x0025A18D
		[o_00__("3103")]
		public bool CheckOnClick
		{
			get
			{
				return this.O_0.OoOOo0_..oo__0Oo_o.o_0.();
			}
			set
			{
				this.O_0.OoOOo0_..oO__O_0.O.(value);
			}
		}

		/// <summary>
		/// 值与值之间的分隔符号
		/// </summary>
		// Token: 0x170013D6 RID: 5078
		// (get) Token: 0x060056EF RID: 22255 RVA: 0x0025BF9B File Offset: 0x0025A19B
		// (set) Token: 0x060056F0 RID: 22256 RVA: 0x0025BFA8 File Offset: 0x0025A1A8
		[o_00__("0945")]
		public char Separator
		{
			get
			{
				return this.O_0.OoOOo0_..o__oo.0_0_oO_O.();
			}
			set
			{
				if (Operators.CompareString(Conversions.ToString(value), "", true) == 0)
				{
					this.O_0.OoOOo0_..O_Oo0.O.(',');
					return;
				}
				this.O_0.OoOOo0_..O_Oo0.O.(value);
			}
		}

		/// <summary>
		/// 样式
		/// </summary>
		// Token: 0x170013D7 RID: 5079
		// (get) Token: 0x060056F1 RID: 22257 RVA: 0x0025BFD8 File Offset: 0x0025A1D8
		// (set) Token: 0x060056F2 RID: 22258 RVA: 0x0025BFE6 File Offset: 0x0025A1E6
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
		/// 文本对齐方式
		/// </summary>
		// Token: 0x170013D8 RID: 5080
		// (get) Token: 0x060056F3 RID: 22259 RVA: 0x0025BFE8 File Offset: 0x0025A1E8
		// (set) Token: 0x060056F4 RID: 22260 RVA: 0x0025BFF5 File Offset: 0x0025A1F5
		[o_00__("1861")]
		public HorizontalAlignment TextAlign
		{
			get
			{
				return this.O_0.OoOOo0_..TextAlign;
			}
			set
			{
				this.O_0.OoOOo0_..TextAlign = value;
			}
		}

		/// <summary>
		/// 是否自动更改输入内容的大小写
		/// </summary>
		// Token: 0x170013D9 RID: 5081
		// (get) Token: 0x060056F5 RID: 22261 RVA: 0x0025C003 File Offset: 0x0025A203
		// (set) Token: 0x060056F6 RID: 22262 RVA: 0x0025C010 File Offset: 0x0025A210
		public CharacterCasing CharacterCasing
		{
			get
			{
				return this.O_0.OoOOo0_..CharacterCasing;
			}
			set
			{
				this.O_0.OoOOo0_..CharacterCasing = value;
			}
		}

		/// <summary>
		/// 边框样式
		/// </summary>
		// Token: 0x170013DA RID: 5082
		// (get) Token: 0x060056F7 RID: 22263 RVA: 0x0025C01E File Offset: 0x0025A21E
		// (set) Token: 0x060056F8 RID: 22264 RVA: 0x0025C02B File Offset: 0x0025A22B
		public BorderStyle BorderStyle
		{
			get
			{
				return this.O_0.OoOOo0_..BorderStyle;
			}
			set
			{
				this.O_0.OoOOo0_..BorderStyle = value;
			}
		}

		/// <summary>
		/// 边框颜色
		/// </summary>
		// Token: 0x170013DB RID: 5083
		// (get) Token: 0x060056F9 RID: 22265 RVA: 0x0025C039 File Offset: 0x0025A239
		// (set) Token: 0x060056FA RID: 22266 RVA: 0x0025C046 File Offset: 0x0025A246
		public Color BorderColor
		{
			get
			{
				return this.O_0.OoOOo0_..BorderColor;
			}
			set
			{
				this.O_0.OoOOo0_..BorderColor = value;
			}
		}

		/// <summary>
		/// 背景颜色
		/// </summary>
		// Token: 0x170013DC RID: 5084
		// (get) Token: 0x060056FB RID: 22267 RVA: 0x0025C054 File Offset: 0x0025A254
		// (set) Token: 0x060056FC RID: 22268 RVA: 0x0025C061 File Offset: 0x0025A261
		public override Color BackColor
		{
			get
			{
				return this.O_0.OoOOo0_..BackColor;
			}
			set
			{
				this.O_0.OoOOo0_..BackColor = value;
			}
		}

		/// <summary>
		/// 字体颜色
		/// </summary>
		// Token: 0x170013DD RID: 5085
		// (get) Token: 0x060056FD RID: 22269 RVA: 0x0025C06F File Offset: 0x0025A26F
		// (set) Token: 0x060056FE RID: 22270 RVA: 0x0025C07C File Offset: 0x0025A27C
		public override Color ForeColor
		{
			get
			{
				return this.O_0.OoOOo0_..ForeColor;
			}
			set
			{
				this.O_0.OoOOo0_..ForeColor = value;
			}
		}

		/// <summary>
		/// 可输入内容的最大长度
		/// </summary>
		// Token: 0x170013DE RID: 5086
		// (get) Token: 0x060056FF RID: 22271 RVA: 0x0025C08A File Offset: 0x0025A28A
		// (set) Token: 0x06005700 RID: 22272 RVA: 0x0025C097 File Offset: 0x0025A297
		public int MaxLength
		{
			get
			{
				return this.O_0.OoOOo0_..MaxLength;
			}
			set
			{
				this.O_0.OoOOo0_..MaxLength = value;
			}
		}

		/// <summary>
		/// 密码字符
		/// </summary>
		// Token: 0x170013DF RID: 5087
		// (get) Token: 0x06005701 RID: 22273 RVA: 0x0025C0A5 File Offset: 0x0025A2A5
		// (set) Token: 0x06005702 RID: 22274 RVA: 0x0025C0B2 File Offset: 0x0025A2B2
		[o_00__("1865")]
		public char PasswordChar
		{
			get
			{
				return this.O_0.OoOOo0_..PasswordChar;
			}
			set
			{
				this.O_0.OoOOo0_..PasswordChar = value;
			}
		}

		/// <summary>
		/// 输入掩码
		/// </summary>
		// Token: 0x170013E0 RID: 5088
		// (get) Token: 0x06005703 RID: 22275 RVA: 0x0025C0C0 File Offset: 0x0025A2C0
		// (set) Token: 0x06005704 RID: 22276 RVA: 0x0025C0CD File Offset: 0x0025A2CD
		[o_00__("1866")]
		public string EditMask
		{
			get
			{
				return this.O_0.OoOOo0_..EditMask;
			}
			set
			{
				this.O_0.OoOOo0_..EditMask = value;
			}
		}

		/// <summary>
		/// 格式符号
		/// </summary>
		// Token: 0x170013E1 RID: 5089
		// (get) Token: 0x06005705 RID: 22277 RVA: 0x0025C0DB File Offset: 0x0025A2DB
		// (set) Token: 0x06005706 RID: 22278 RVA: 0x0025C0E8 File Offset: 0x0025A2E8
		[o_00__("1867")]
		public string FormatString
		{
			get
			{
				return this.O_0.OoOOo0_..CustomFormat;
			}
			set
			{
				this.O_0.OoOOo0_..CustomFormat = value;
				this.O_0.OoOOo0_..EditFormat.CustomFormat = null;
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.O_0.OoOOo0_..FormatType = FormatTypeEnum.CustomFormat;
					return;
				}
				this.O_0.OoOOo0_..FormatType = FormatTypeEnum.DefaultFormat;
			}
		}

		/// <summary>
		/// 是否自动删除前导空格
		/// </summary>
		// Token: 0x170013E2 RID: 5090
		// (get) Token: 0x06005707 RID: 22279 RVA: 0x0025C13A File Offset: 0x0025A33A
		// (set) Token: 0x06005708 RID: 22280 RVA: 0x0025C147 File Offset: 0x0025A347
		public bool TrimStart
		{
			get
			{
				return this.O_0.OoOOo0_..TrimStart;
			}
			set
			{
				this.O_0.OoOOo0_..TrimStart = value;
			}
		}

		/// <summary>
		/// 是否自动删除尾随空格
		/// </summary>
		// Token: 0x170013E3 RID: 5091
		// (get) Token: 0x06005709 RID: 22281 RVA: 0x0025C155 File Offset: 0x0025A355
		// (set) Token: 0x0600570A RID: 22282 RVA: 0x0025C162 File Offset: 0x0025A362
		public bool TrimEnd
		{
			get
			{
				return this.O_0.OoOOo0_..TrimStart;
			}
			set
			{
				this.O_0.OoOOo0_..TrimEnd = value;
			}
		}

		/// <summary>
		/// 默认选中范围
		/// </summary>
		// Token: 0x170013E4 RID: 5092
		// (get) Token: 0x0600570B RID: 22283 RVA: 0x0025C170 File Offset: 0x0025A370
		// (set) Token: 0x0600570C RID: 22284 RVA: 0x0025C17D File Offset: 0x0025A37D
		public InitialSelectionEnum InitialSelection
		{
			get
			{
				return this.O_0.OoOOo0_..InitialSelection;
			}
			set
			{
				this.O_0.OoOOo0_..InitialSelection = value;
			}
		}

		/// <summary>
		/// 项目集合
		/// </summary>
		// Token: 0x170013E5 RID: 5093
		// (get) Token: 0x0600570D RID: 22285 RVA: 0x0025C18B File Offset: 0x0025A38B
		[o_00__("0934")]
		public CheckedListBox.ObjectCollection Items
		{
			get
			{
				return this.O_0.OoOOo0_..oo_oOO_._.();
			}
		}

		/// <summary>
		/// 所输入或所选择的项目，在项目集合中的位置
		/// </summary>
		// Token: 0x170013E6 RID: 5094
		// (get) Token: 0x0600570E RID: 22286 RVA: 0x0025C198 File Offset: 0x0025A398
		// (set) Token: 0x0600570F RID: 22287 RVA: 0x0025C1A5 File Offset: 0x0025A3A5
		[o_00__("0930")]
		public int SelectedIndex
		{
			get
			{
				return this.O_0.OoOOo0_..oo0o.o.();
			}
			set
			{
				this.O_0.OoOOo0_..o_o.oOOOO0Oo_.(value);
			}
		}

		/// <summary>
		/// 所选择的项目
		/// </summary>
		// Token: 0x170013E7 RID: 5095
		// (get) Token: 0x06005710 RID: 22288 RVA: 0x0025C1B3 File Offset: 0x0025A3B3
		// (set) Token: 0x06005711 RID: 22289 RVA: 0x0025C1C0 File Offset: 0x0025A3C0
		[o_00__("0932")]
		public object SelectedItem
		{
			get
			{
				return this.O_0.OoOOo0_..oo0o.o.();
			}
			set
			{
				this.O_0.OoOOo0_..oOO0OOoo_._0__.(RuntimeHelpers.GetObjectValue(value));
			}
		}

		/// <summary>
		/// 返回或设置输入框中选定的文本
		/// </summary>
		// Token: 0x170013E8 RID: 5096
		// (get) Token: 0x06005712 RID: 22290 RVA: 0x0025C1D3 File Offset: 0x0025A3D3
		// (set) Token: 0x06005713 RID: 22291 RVA: 0x0025C1E0 File Offset: 0x0025A3E0
		[o_00__("0740")]
		public string SelectedText
		{
			get
			{
				return this.O_0.OoOOo0_..SelectedText;
			}
			set
			{
				this.O_0.OoOOo0_..SelectedText = value;
			}
		}

		/// <summary>
		/// 返回或设置组合框选择的值
		/// </summary>
		// Token: 0x170013E9 RID: 5097
		// (get) Token: 0x06005714 RID: 22292 RVA: 0x0025C1EE File Offset: 0x0025A3EE
		// (set) Token: 0x06005715 RID: 22293 RVA: 0x0025C1FB File Offset: 0x0025A3FB
		[o_00__("0933")]
		public object SelectedValue
		{
			get
			{
				return this.O_0.OoOOo0_..o__oo.0_0_oO_O.();
			}
			set
			{
				this.O_0.OoOOo0_..O_Oo0.O.(RuntimeHelpers.GetObjectValue(value));
			}
		}

		/// <summary>
		/// 返回文本框中选定字符的起始位置
		/// </summary>
		// Token: 0x170013EA RID: 5098
		// (get) Token: 0x06005716 RID: 22294 RVA: 0x0025C20E File Offset: 0x0025A40E
		// (set) Token: 0x06005717 RID: 22295 RVA: 0x0025C21B File Offset: 0x0025A41B
		public int SelectionStart
		{
			get
			{
				return this.O_0.OoOOo0_..SelectionStart;
			}
			set
			{
				this.O_0.OoOOo0_..SelectionStart = value;
			}
		}

		/// <summary>
		/// 返回或设置文本框中选定字符的长度
		/// </summary>
		// Token: 0x170013EB RID: 5099
		// (get) Token: 0x06005718 RID: 22296 RVA: 0x0025C229 File Offset: 0x0025A429
		// (set) Token: 0x06005719 RID: 22297 RVA: 0x0025C236 File Offset: 0x0025A436
		public int SelectionLength
		{
			get
			{
				return this.O_0.OoOOo0_..SelectionLength;
			}
			set
			{
				this.O_0.OoOOo0_..SelectionLength = value;
			}
		}

		/// <summary>
		/// 选定输入框中的全部内容
		/// </summary>
		// Token: 0x0600571A RID: 22298 RVA: 0x0025C244 File Offset: 0x0025A444
		public void SelectAll()
		{
			this.O_0.OoOOo0_..SelectAll();
		}

		/// <summary>
		/// 复制内容到剪贴板
		/// </summary>
		// Token: 0x0600571B RID: 22299 RVA: 0x0025C251 File Offset: 0x0025A451
		public void Copy()
		{
			this.O_0.OoOOo0_..Copy();
		}

		/// <summary>
		/// 剪切选定内容到剪贴板
		/// </summary>
		// Token: 0x0600571C RID: 22300 RVA: 0x0025C25E File Offset: 0x0025A45E
		public void Cut()
		{
			this.O_0.OoOOo0_..Cut();
		}

		/// <summary>
		/// 用剪贴板内容替换输入框中的选定内容
		/// </summary>
		// Token: 0x0600571D RID: 22301 RVA: 0x0025C26B File Offset: 0x0025A46B
		public void Paste()
		{
			this.O_0.OoOOo0_..Paste();
		}

		/// <summary>
		/// 撤销上次操作
		/// </summary>
		// Token: 0x0600571E RID: 22302 RVA: 0x0025C278 File Offset: 0x0025A478
		public void Undo()
		{
			this.O_0.OoOOo0_..Undo();
		}

		/// <summary>
		/// 重置文本内容
		/// </summary>
		// Token: 0x0600571F RID: 22303 RVA: 0x0025C285 File Offset: 0x0025A485
		public void ResetText()
		{
			this.O_0.OoOOo0_..ResetText();
		}

		// Token: 0x170013EC RID: 5100
		// (get) Token: 0x06005720 RID: 22304 RVA: 0x0025C292 File Offset: 0x0025A492
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string[] Lines
		{
			get
			{
				return this.O_0.OoOOo0_..Lines;
			}
		}

		/// <summary>
		/// 打开下拉列表
		/// </summary>
		// Token: 0x06005721 RID: 22305 RVA: 0x0025C29F File Offset: 0x0025A49F
		public void OpenDropDown()
		{
			this.O_0.OoOOo0_..OpenDropDown();
		}

		/// <summary>
		/// 关闭下拉列表
		/// </summary>
		// Token: 0x06005722 RID: 22306 RVA: 0x0025C2AC File Offset: 0x0025A4AC
		public void CloseDropDown()
		{
			this.O_0.OoOOo0_..CloseDropDown();
		}

		/// <summary>
		/// 下拉列表是否已经打开
		/// </summary>
		// Token: 0x170013ED RID: 5101
		// (get) Token: 0x06005723 RID: 22307 RVA: 0x0025C2B9 File Offset: 0x0025A4B9
		public bool DroppedDown
		{
			get
			{
				return this.O_0.OoOOo0_..DroppedDown;
			}
		}

		// Token: 0x06005724 RID: 22308 RVA: 0x0025C2C6 File Offset: 0x0025A4C6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x040022D1 RID: 8913
		private O_0Oo_00o <<EMPTY_NAME>>;
	}
}
