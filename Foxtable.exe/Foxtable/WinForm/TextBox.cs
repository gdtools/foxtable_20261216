using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 文本输入框
	/// </summary>
	// Token: 0x0200053A RID: 1338
	[ComVisible(true)]
	public class TextBox : Control, O_OooOo0_
	{
		// Token: 0x060059A9 RID: 22953 RVA: 0x00260CAA File Offset: 0x0025EEAA
		internal TextBox(Ooo_0ooo_ A_0) : base(A_0, ControlTypeEnum.TextBox)
		{
			this.Ooo_.o. = A_0;
		}

		/// <summary>
		/// 文本内容
		/// </summary>
		// Token: 0x17001519 RID: 5401
		// (get) Token: 0x060059AA RID: 22954 RVA: 0x00260CBB File Offset: 0x0025EEBB
		// (set) Token: 0x060059AB RID: 22955 RVA: 0x00260CC8 File Offset: 0x0025EEC8
		[o_00__("0750")]
		public string Text
		{
			get
			{
				return this.Ooo_.o..Text;
			}
			set
			{
				this.Ooo_.o..Value = value;
			}
		}

		/// <summary>
		/// 返回或设置输入框的值
		/// </summary>
		// Token: 0x1700151A RID: 5402
		// (get) Token: 0x060059AC RID: 22956 RVA: 0x00260CD8 File Offset: 0x0025EED8
		// (set) Token: 0x060059AD RID: 22957 RVA: 0x00260D13 File Offset: 0x0025EF13
		[o_00__("0751")]
		public object Value
		{
			get
			{
				object objectValue = RuntimeHelpers.GetObjectValue(this.Ooo_.o..Value);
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
				this.Ooo_.o..Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		/// <summary>
		/// 是否只读
		/// </summary>
		// Token: 0x1700151B RID: 5403
		// (get) Token: 0x060059AE RID: 22958 RVA: 0x00260D26 File Offset: 0x0025EF26
		// (set) Token: 0x060059AF RID: 22959 RVA: 0x00260D33 File Offset: 0x0025EF33
		[o_00__("0749")]
		public override BooleanEnum ReadOnly
		{
			get
			{
				return this.Ooo_.o..ooo0.oo_.();
			}
			set
			{
				this.Ooo_.o..ooo0.oo_.(value);
			}
		}

		/// <summary>
		/// 绑定字段
		/// </summary>
		// Token: 0x1700151C RID: 5404
		// (get) Token: 0x060059B0 RID: 22960 RVA: 0x00260D41 File Offset: 0x0025EF41
		// (set) Token: 0x060059B1 RID: 22961 RVA: 0x00260D4C File Offset: 0x0025EF4C
		[o_00__("1860")]
		public override string BindingField
		{
			get
			{
				return base.BindingField;
			}
			set
			{
				this.Ooo_.o..DataBindings.Clear();
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.Form.Pane.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.TextBox, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.Ooo_.o..DataBindings.Add("Value2", OO_00oOO.Vars.VariableTable, text);
								this.Ooo_.o..DataType = OO_00oOO.Vars.VariableTable.Columns[text].DataType;
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("Value2", value);
							binding.DataSourceUpdateMode = DataSourceUpdateMode.Never;
							if (binding != null)
							{
								this.Ooo_.o..DataBindings.Add(binding);
								if (this.Ooo_.o..DataBindings.Count > 0)
								{
									int num = value.LastIndexOf('.');
									string a_ = value.Substring(0, num);
									string name = value.Substring(num + 1);
									if (this.Ooo_.o..DataType != OO_00oOO.Tables[a_].DataTable.BaseTable.Columns[name].DataType)
									{
										this.Ooo_.o..DataType = OO_00oOO.Tables[a_].DataTable.BaseTable.Columns[name].DataType;
										base.ReadValue();
									}
								}
							}
						}
					}
				}
			}
		}

		/// <summary>
		/// 样式
		/// </summary>
		// Token: 0x1700151D RID: 5405
		// (get) Token: 0x060059B2 RID: 22962 RVA: 0x00260EF4 File Offset: 0x0025F0F4
		// (set) Token: 0x060059B3 RID: 22963 RVA: 0x00260F02 File Offset: 0x0025F102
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
		/// 文本水平对齐方式
		/// </summary>
		// Token: 0x1700151E RID: 5406
		// (get) Token: 0x060059B4 RID: 22964 RVA: 0x00260F04 File Offset: 0x0025F104
		// (set) Token: 0x060059B5 RID: 22965 RVA: 0x00260F11 File Offset: 0x0025F111
		[o_00__("1861")]
		public HorizontalAlignment TextAlign
		{
			get
			{
				return this.Ooo_.o..TextAlign;
			}
			set
			{
				this.Ooo_.o..TextAlign = value;
			}
		}

		/// <summary>
		/// 文本垂直对齐方式
		/// </summary>
		// Token: 0x1700151F RID: 5407
		// (get) Token: 0x060059B6 RID: 22966 RVA: 0x00260F1F File Offset: 0x0025F11F
		// (set) Token: 0x060059B7 RID: 22967 RVA: 0x00260F2C File Offset: 0x0025F12C
		public VerticalAlignEnum VeticalAlign
		{
			get
			{
				return this.Ooo_.o..VerticalAlign;
			}
			set
			{
				this.Ooo_.o..VerticalAlign = value;
			}
		}

		/// <summary>
		/// 是否为多行文本框
		/// </summary>
		// Token: 0x17001520 RID: 5408
		// (get) Token: 0x060059B8 RID: 22968 RVA: 0x00260F3A File Offset: 0x0025F13A
		// (set) Token: 0x060059B9 RID: 22969 RVA: 0x00260F48 File Offset: 0x0025F148
		[o_00__("1862")]
		public bool MultiLine
		{
			get
			{
				return this.Ooo_.o..Multiline;
			}
			set
			{
				this.Ooo_.o..Multiline = value;
				if (value)
				{
					this.Ooo_.o..VerticalAlign = VerticalAlignEnum.Top;
				}
				else
				{
					this.Ooo_.o..VerticalAlign = VerticalAlignEnum.Top;
				}
				this.Ooo_.o..AcceptsReturn = value;
				this.Ooo_.o..TrimEnd = false;
			}
		}

		/// <summary>
		/// 是否自动换行
		/// </summary>
		// Token: 0x17001521 RID: 5409
		// (get) Token: 0x060059BA RID: 22970 RVA: 0x00260F96 File Offset: 0x0025F196
		// (set) Token: 0x060059BB RID: 22971 RVA: 0x00260FA3 File Offset: 0x0025F1A3
		public bool WordWrap
		{
			get
			{
				return this.Ooo_.o..WordWrap;
			}
			set
			{
				this.Ooo_.o..WordWrap = value;
			}
		}

		/// <summary>
		/// 设置如何显示滚动条
		/// </summary>
		// Token: 0x17001522 RID: 5410
		// (get) Token: 0x060059BC RID: 22972 RVA: 0x00260FB1 File Offset: 0x0025F1B1
		// (set) Token: 0x060059BD RID: 22973 RVA: 0x00260FBE File Offset: 0x0025F1BE
		public ScrollBars ScrollBars
		{
			get
			{
				return this.Ooo_.o..ScrollBars;
			}
			set
			{
				this.Ooo_.o..ScrollBars = value;
			}
		}

		/// <summary>
		/// 边框样式
		/// </summary>
		// Token: 0x17001523 RID: 5411
		// (get) Token: 0x060059BE RID: 22974 RVA: 0x00260FCC File Offset: 0x0025F1CC
		// (set) Token: 0x060059BF RID: 22975 RVA: 0x00260FD9 File Offset: 0x0025F1D9
		[o_00__("3098")]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.Ooo_.o..BorderStyle;
			}
			set
			{
				this.Ooo_.o..BorderStyle = value;
			}
		}

		/// <summary>
		/// 边框颜色
		/// </summary>
		// Token: 0x17001524 RID: 5412
		// (get) Token: 0x060059C0 RID: 22976 RVA: 0x00260FE7 File Offset: 0x0025F1E7
		// (set) Token: 0x060059C1 RID: 22977 RVA: 0x00260FF4 File Offset: 0x0025F1F4
		[o_00__("3097")]
		public Color BorderColor
		{
			get
			{
				return this.Ooo_.o..BorderColor;
			}
			set
			{
				this.Ooo_.o..BorderColor = value;
			}
		}

		/// <summary>
		/// 是否自动更改输入内容的大小写
		/// </summary>
		// Token: 0x17001525 RID: 5413
		// (get) Token: 0x060059C2 RID: 22978 RVA: 0x00261002 File Offset: 0x0025F202
		// (set) Token: 0x060059C3 RID: 22979 RVA: 0x0026100F File Offset: 0x0025F20F
		public CharacterCasing CharacterCasing
		{
			get
			{
				return this.Ooo_.o..CharacterCasing;
			}
			set
			{
				this.Ooo_.o..CharacterCasing = value;
			}
		}

		/// <summary>
		/// 可输入内容的最大长度
		/// </summary>
		// Token: 0x17001526 RID: 5414
		// (get) Token: 0x060059C4 RID: 22980 RVA: 0x0026101D File Offset: 0x0025F21D
		// (set) Token: 0x060059C5 RID: 22981 RVA: 0x0026102A File Offset: 0x0025F22A
		public int MaxLength
		{
			get
			{
				return this.Ooo_.o..MaxLength;
			}
			set
			{
				this.Ooo_.o..MaxLength = value;
			}
		}

		/// <summary>
		/// 密码字符
		/// </summary>
		// Token: 0x17001527 RID: 5415
		// (get) Token: 0x060059C6 RID: 22982 RVA: 0x00261038 File Offset: 0x0025F238
		// (set) Token: 0x060059C7 RID: 22983 RVA: 0x00261045 File Offset: 0x0025F245
		[o_00__("1865")]
		public char PasswordChar
		{
			get
			{
				return this.Ooo_.o..PasswordChar;
			}
			set
			{
				this.Ooo_.o..PasswordChar = value;
			}
		}

		/// <summary>
		/// 输入掩码
		/// </summary>
		// Token: 0x17001528 RID: 5416
		// (get) Token: 0x060059C8 RID: 22984 RVA: 0x00261053 File Offset: 0x0025F253
		// (set) Token: 0x060059C9 RID: 22985 RVA: 0x00261060 File Offset: 0x0025F260
		[o_00__("1866")]
		public string EditMask
		{
			get
			{
				return this.Ooo_.o..EditMask;
			}
			set
			{
				this.Ooo_.o..EditMask = value;
			}
		}

		/// <summary>
		/// 格式符号
		/// </summary>
		// Token: 0x17001529 RID: 5417
		// (get) Token: 0x060059CA RID: 22986 RVA: 0x0026106E File Offset: 0x0025F26E
		// (set) Token: 0x060059CB RID: 22987 RVA: 0x00261080 File Offset: 0x0025F280
		[o_00__("1867")]
		public string FormatString
		{
			get
			{
				return this.Ooo_.o..DisplayFormat.CustomFormat;
			}
			set
			{
				if (Operators.CompareString(value, "", true) == 0)
				{
					value = this.Ooo_.o.;
				}
				this.Ooo_.o..DisplayFormat.CustomFormat = value;
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.Ooo_.o..DisplayFormat.FormatType = FormatTypeEnum.CustomFormat;
					return;
				}
				this.Ooo_.o..DisplayFormat.FormatType = FormatTypeEnum.DefaultFormat;
			}
		}

		/// <summary>
		/// 是否自动删除前导空格
		/// </summary>
		// Token: 0x1700152A RID: 5418
		// (get) Token: 0x060059CC RID: 22988 RVA: 0x002610E6 File Offset: 0x0025F2E6
		// (set) Token: 0x060059CD RID: 22989 RVA: 0x002610F3 File Offset: 0x0025F2F3
		public bool TrimStart
		{
			get
			{
				return this.Ooo_.o..TrimStart;
			}
			set
			{
				this.Ooo_.o..TrimStart = value;
			}
		}

		/// <summary>
		/// 是否自动删除尾随空格
		/// </summary>
		// Token: 0x1700152B RID: 5419
		// (get) Token: 0x060059CE RID: 22990 RVA: 0x00261101 File Offset: 0x0025F301
		// (set) Token: 0x060059CF RID: 22991 RVA: 0x0026110E File Offset: 0x0025F30E
		public bool TrimEnd
		{
			get
			{
				return this.Ooo_.o..TrimStart;
			}
			set
			{
				this.Ooo_.o..TrimEnd = value;
			}
		}

		/// <summary>
		/// 背景颜色
		/// </summary>
		// Token: 0x1700152C RID: 5420
		// (get) Token: 0x060059D0 RID: 22992 RVA: 0x0026111C File Offset: 0x0025F31C
		// (set) Token: 0x060059D1 RID: 22993 RVA: 0x00261129 File Offset: 0x0025F329
		[o_00__("0720")]
		public override Color BackColor
		{
			get
			{
				return this.Ooo_.o..BackColor;
			}
			set
			{
				this.Ooo_.o..BackColor = value;
			}
		}

		/// <summary>
		/// 字体颜色
		/// </summary>
		// Token: 0x1700152D RID: 5421
		// (get) Token: 0x060059D2 RID: 22994 RVA: 0x00261137 File Offset: 0x0025F337
		// (set) Token: 0x060059D3 RID: 22995 RVA: 0x00261144 File Offset: 0x0025F344
		[o_00__("0721")]
		public override Color ForeColor
		{
			get
			{
				return this.Ooo_.o..ForeColor;
			}
			set
			{
				this.Ooo_.o..ForeColor = value;
				this.Ooo_.o..NegativeForeColor = value;
			}
		}

		/// <summary>
		/// 输入框获得焦点后，内容的初始选定范围
		/// </summary>
		// Token: 0x1700152E RID: 5422
		// (get) Token: 0x060059D4 RID: 22996 RVA: 0x0026115E File Offset: 0x0025F35E
		// (set) Token: 0x060059D5 RID: 22997 RVA: 0x0026116B File Offset: 0x0025F36B
		public InitialSelectionEnum InitialSelection
		{
			get
			{
				return this.Ooo_.o..InitialSelection;
			}
			set
			{
				this.Ooo_.o..InitialSelection = value;
			}
		}

		/// <summary>
		/// 返回或设置输入框中选定的文本
		/// </summary>
		// Token: 0x1700152F RID: 5423
		// (get) Token: 0x060059D6 RID: 22998 RVA: 0x00261179 File Offset: 0x0025F379
		// (set) Token: 0x060059D7 RID: 22999 RVA: 0x00261186 File Offset: 0x0025F386
		[o_00__("0740")]
		public string SelectedText
		{
			get
			{
				return this.Ooo_.o..SelectedText;
			}
			set
			{
				this.Ooo_.o..SelectedText = value;
			}
		}

		/// <summary>
		/// 返回文本框中选定字符的起始位置
		/// </summary>
		// Token: 0x17001530 RID: 5424
		// (get) Token: 0x060059D8 RID: 23000 RVA: 0x00261194 File Offset: 0x0025F394
		// (set) Token: 0x060059D9 RID: 23001 RVA: 0x002611A1 File Offset: 0x0025F3A1
		public int SelectionStart
		{
			get
			{
				return this.Ooo_.o..SelectionStart;
			}
			set
			{
				this.Ooo_.o..SelectionStart = value;
			}
		}

		/// <summary>
		/// 返回或设置文本框中选定字符的长度
		/// </summary>
		// Token: 0x17001531 RID: 5425
		// (get) Token: 0x060059DA RID: 23002 RVA: 0x002611AF File Offset: 0x0025F3AF
		// (set) Token: 0x060059DB RID: 23003 RVA: 0x002611BC File Offset: 0x0025F3BC
		public int SelectionLength
		{
			get
			{
				return this.Ooo_.o..SelectionLength;
			}
			set
			{
				this.Ooo_.o..SelectionLength = value;
			}
		}

		/// <summary>
		/// 一个字符型数组，可以返回文本框中指定行号的内容
		/// </summary>
		// Token: 0x17001532 RID: 5426
		// (get) Token: 0x060059DC RID: 23004 RVA: 0x002611CA File Offset: 0x0025F3CA
		[o_00__("0760")]
		public string[] Lines
		{
			get
			{
				return this.Ooo_.o..Lines;
			}
		}

		/// <summary>
		/// 选定输入框中的全部内容
		/// </summary>
		// Token: 0x060059DD RID: 23005 RVA: 0x002611D7 File Offset: 0x0025F3D7
		public void SelectAll()
		{
			this.Ooo_.o..SelectAll();
		}

		/// <summary>
		/// 复制选定内容到剪贴板
		/// </summary>
		// Token: 0x060059DE RID: 23006 RVA: 0x002611E4 File Offset: 0x0025F3E4
		public void Copy()
		{
			this.Ooo_.o..Copy();
		}

		/// <summary>
		/// 剪切选定内容到剪贴板
		/// </summary>
		// Token: 0x060059DF RID: 23007 RVA: 0x002611F1 File Offset: 0x0025F3F1
		public void Cut()
		{
			this.Ooo_.o..Cut();
			this.Ooo_.o..UpdateValueWithCurrentText();
		}

		/// <summary>
		/// 用剪贴板内容替换输入框中的选定内容
		/// </summary>
		// Token: 0x060059E0 RID: 23008 RVA: 0x0026120A File Offset: 0x0025F40A
		public void Paste()
		{
			this.Ooo_.o..Paste();
			this.Ooo_.o..UpdateValueWithCurrentText();
		}

		/// <summary>
		/// 撤销上次操作
		/// </summary>
		// Token: 0x060059E1 RID: 23009 RVA: 0x00261223 File Offset: 0x0025F423
		public void Undo()
		{
			this.Ooo_.o..Undo();
			this.Ooo_.o..UpdateValueWithCurrentText();
		}

		/// <summary>
		/// 重置文本内容
		/// </summary>
		// Token: 0x060059E2 RID: 23010 RVA: 0x0026123C File Offset: 0x0025F43C
		public void ResetText()
		{
			this.Ooo_.o..ResetText();
		}

		// Token: 0x060059E3 RID: 23011 RVA: 0x00261249 File Offset: 0x0025F449
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x060059E4 RID: 23012 RVA: 0x00261252 File Offset: 0x0025F452
		public void AppendText(string text)
		{
			this.Ooo_.o..AppendText(text);
		}

		// Token: 0x04002334 RID: 9012
		private Ooo_0ooo_ <<EMPTY_NAME>>;

		// Token: 0x04002335 RID: 9013
		private string <<EMPTY_NAME>>;
	}
}
