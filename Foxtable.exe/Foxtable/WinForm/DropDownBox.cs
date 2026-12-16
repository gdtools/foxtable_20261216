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
	/// 自定义下拉列表框
	/// </summary>
	// Token: 0x02000510 RID: 1296
	[ComVisible(true)]
	public class DropDownBox : Control, O_OooOo0_
	{
		// Token: 0x060054CB RID: 21707 RVA: 0x00258E63 File Offset: 0x00257063
		internal DropDownBox(OoOO_O__oo A_0) : base(A_0, ControlTypeEnum.TextBox)
		{
			this.O0.__O_ooo. = A_0;
		}

		/// <summary>
		/// 设置下拉窗口名
		/// </summary>
		// Token: 0x170012D6 RID: 4822
		// (get) Token: 0x060054CC RID: 21708 RVA: 0x00258E74 File Offset: 0x00257074
		// (set) Token: 0x060054CD RID: 21709 RVA: 0x00258E84 File Offset: 0x00257084
		[o_00__("2102")]
		public string DropFormName
		{
			get
			{
				return this.O0.__O_ooo..O_.0_0OoO0_.();
			}
			set
			{
				if (Operators.CompareString(value, "", true) > 0 && OO_00oOO.Forms.Contains(value) && Conversions.ToInteger(OO_00oOO.Forms[value].oOOo0OOO_o_.O0.["Type"]) != 233)
				{
					MessageBox.Show(value + "\"不能作为下拉窗口使用！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				this.O0.__O_ooo..O_.0_0OoO0_.(value);
			}
		}

		/// <summary>
		/// 样式
		/// </summary>
		// Token: 0x170012D7 RID: 4823
		// (get) Token: 0x060054CE RID: 21710 RVA: 0x00258EFC File Offset: 0x002570FC
		// (set) Token: 0x060054CF RID: 21711 RVA: 0x00258F0A File Offset: 0x0025710A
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
		/// 是否显示下拉按钮
		/// </summary>
		// Token: 0x170012D8 RID: 4824
		// (get) Token: 0x060054D0 RID: 21712 RVA: 0x00258F0C File Offset: 0x0025710C
		// (set) Token: 0x060054D1 RID: 21713 RVA: 0x00258F19 File Offset: 0x00257119
		[o_00__("2103")]
		public bool ShowDropDownButton
		{
			get
			{
				return this.O0.__O_ooo..ShowDropDownButton;
			}
			set
			{
				this.O0.__O_ooo..ShowDropDownButton = value;
			}
		}

		/// <summary>
		/// 是否显示微调按钮
		/// </summary>
		// Token: 0x170012D9 RID: 4825
		// (get) Token: 0x060054D2 RID: 21714 RVA: 0x00258F27 File Offset: 0x00257127
		// (set) Token: 0x060054D3 RID: 21715 RVA: 0x00258F34 File Offset: 0x00257134
		[o_00__("2104")]
		public bool ShowUpDownButtons
		{
			get
			{
				return this.O0.__O_ooo..ShowUpDownButtons;
			}
			set
			{
				this.O0.__O_ooo..ShowUpDownButtons = value;
			}
		}

		/// <summary>
		/// 是否显示命令按钮
		/// </summary>
		// Token: 0x170012DA RID: 4826
		// (get) Token: 0x060054D4 RID: 21716 RVA: 0x00258F42 File Offset: 0x00257142
		// (set) Token: 0x060054D5 RID: 21717 RVA: 0x00258F4F File Offset: 0x0025714F
		[o_00__("2105")]
		public bool ShowModalButton
		{
			get
			{
				return this.O0.__O_ooo..ShowModalButton;
			}
			set
			{
				this.O0.__O_ooo..ShowModalButton = value;
			}
		}

		// Token: 0x170012DB RID: 4827
		// (get) Token: 0x060054D6 RID: 21718 RVA: 0x00258F5D File Offset: 0x0025715D
		// (set) Token: 0x060054D7 RID: 21719 RVA: 0x00258F6A File Offset: 0x0025716A
		public InitialSelectionEnum InitialSelection
		{
			get
			{
				return this.O0.__O_ooo..InitialSelection;
			}
			set
			{
				this.O0.__O_ooo..InitialSelection = value;
			}
		}

		/// <summary>
		/// 文本内容
		/// </summary>
		// Token: 0x170012DC RID: 4828
		// (get) Token: 0x060054D8 RID: 21720 RVA: 0x00258F78 File Offset: 0x00257178
		// (set) Token: 0x060054D9 RID: 21721 RVA: 0x00258F85 File Offset: 0x00257185
		[o_00__("0750")]
		public string Text
		{
			get
			{
				return this.O0.__O_ooo..Text;
			}
			set
			{
				this.O0.__O_ooo..Value = value;
			}
		}

		/// <summary>
		/// 返回或设置输入框的值
		/// </summary>
		// Token: 0x170012DD RID: 4829
		// (get) Token: 0x060054DA RID: 21722 RVA: 0x00258F93 File Offset: 0x00257193
		// (set) Token: 0x060054DB RID: 21723 RVA: 0x00258FA0 File Offset: 0x002571A0
		[o_00__("0751")]
		public object Value
		{
			get
			{
				return this.O0.__O_ooo..Value;
			}
			set
			{
				this.O0.__O_ooo..Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		/// <summary>
		/// 是否只读
		/// </summary>
		// Token: 0x170012DE RID: 4830
		// (get) Token: 0x060054DC RID: 21724 RVA: 0x00258FB3 File Offset: 0x002571B3
		// (set) Token: 0x060054DD RID: 21725 RVA: 0x00258FC0 File Offset: 0x002571C0
		[o_00__("0749")]
		public override BooleanEnum ReadOnly
		{
			get
			{
				return this.O0.__O_ooo..O_.0_0OoO0_.();
			}
			set
			{
				this.O0.__O_ooo..O_o0oOO.___0.(value);
			}
		}

		/// <summary>
		/// 绑定字段
		/// </summary>
		// Token: 0x170012DF RID: 4831
		// (get) Token: 0x060054DE RID: 21726 RVA: 0x00258FCE File Offset: 0x002571CE
		// (set) Token: 0x060054DF RID: 21727 RVA: 0x00258FD8 File Offset: 0x002571D8
		[o_00__("1860")]
		public override string BindingField
		{
			get
			{
				return base.BindingField;
			}
			set
			{
				this.O0.__O_ooo..DataBindings.Clear();
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.Form.Pane.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.DropDownBox, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.O0.__O_ooo..DataBindings.Add("Value2", OO_00oOO.Vars.VariableTable, text);
								this.O0.__O_ooo..DataType = OO_00oOO.Vars.VariableTable.Columns[text].DataType;
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("Value2", value);
							binding.DataSourceUpdateMode = DataSourceUpdateMode.Never;
							if (binding != null)
							{
								this.O0.__O_ooo..DataBindings.Add(binding);
								if (this.O0.__O_ooo..DataBindings.Count > 0)
								{
									int num = value.LastIndexOf('.');
									string a_ = value.Substring(0, num);
									string name = value.Substring(num + 1);
									this.O0.__O_ooo..DataType = OO_00oOO.Tables[a_].DataTable.BaseTable.Columns[name].DataType;
								}
							}
						}
					}
				}
			}
		}

		/// <summary>
		/// 文本水平对齐方式
		/// </summary>
		// Token: 0x170012E0 RID: 4832
		// (get) Token: 0x060054E0 RID: 21728 RVA: 0x00259141 File Offset: 0x00257341
		// (set) Token: 0x060054E1 RID: 21729 RVA: 0x0025914E File Offset: 0x0025734E
		[o_00__("1861")]
		public HorizontalAlignment TextAlign
		{
			get
			{
				return this.O0.__O_ooo..TextAlign;
			}
			set
			{
				this.O0.__O_ooo..TextAlign = value;
			}
		}

		// Token: 0x170012E1 RID: 4833
		// (get) Token: 0x060054E2 RID: 21730 RVA: 0x0025915C File Offset: 0x0025735C
		// (set) Token: 0x060054E3 RID: 21731 RVA: 0x00259169 File Offset: 0x00257369
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool MultiLine
		{
			get
			{
				return this.O0.__O_ooo..Multiline;
			}
			set
			{
				this.O0.__O_ooo..Multiline = value;
			}
		}

		// Token: 0x170012E2 RID: 4834
		// (get) Token: 0x060054E4 RID: 21732 RVA: 0x00259177 File Offset: 0x00257377
		// (set) Token: 0x060054E5 RID: 21733 RVA: 0x00259184 File Offset: 0x00257384
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool WordWrap
		{
			get
			{
				return this.O0.__O_ooo..WordWrap;
			}
			set
			{
				this.O0.__O_ooo..WordWrap = value;
			}
		}

		// Token: 0x170012E3 RID: 4835
		// (get) Token: 0x060054E6 RID: 21734 RVA: 0x00259192 File Offset: 0x00257392
		// (set) Token: 0x060054E7 RID: 21735 RVA: 0x0025919F File Offset: 0x0025739F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public ScrollBars ScrollBars
		{
			get
			{
				return this.O0.__O_ooo..ScrollBars;
			}
			set
			{
				this.O0.__O_ooo..ScrollBars = value;
			}
		}

		/// <summary>
		/// 边框样式
		/// </summary>
		// Token: 0x170012E4 RID: 4836
		// (get) Token: 0x060054E8 RID: 21736 RVA: 0x002591AD File Offset: 0x002573AD
		// (set) Token: 0x060054E9 RID: 21737 RVA: 0x002591BA File Offset: 0x002573BA
		public BorderStyle BorderStyle
		{
			get
			{
				return this.O0.__O_ooo..BorderStyle;
			}
			set
			{
				this.O0.__O_ooo..BorderStyle = value;
			}
		}

		/// <summary>
		/// 边框颜色
		/// </summary>
		// Token: 0x170012E5 RID: 4837
		// (get) Token: 0x060054EA RID: 21738 RVA: 0x002591C8 File Offset: 0x002573C8
		// (set) Token: 0x060054EB RID: 21739 RVA: 0x002591D5 File Offset: 0x002573D5
		public Color BorderColor
		{
			get
			{
				return this.O0.__O_ooo..BorderColor;
			}
			set
			{
				this.O0.__O_ooo..BorderColor = value;
			}
		}

		/// <summary>
		/// 是否自动更改输入内容的大小写
		/// </summary>
		// Token: 0x170012E6 RID: 4838
		// (get) Token: 0x060054EC RID: 21740 RVA: 0x002591E3 File Offset: 0x002573E3
		// (set) Token: 0x060054ED RID: 21741 RVA: 0x002591F0 File Offset: 0x002573F0
		public CharacterCasing CharacterCasing
		{
			get
			{
				return this.O0.__O_ooo..CharacterCasing;
			}
			set
			{
				this.O0.__O_ooo..CharacterCasing = value;
			}
		}

		/// <summary>
		/// 可输入内容的最大长度
		/// </summary>
		// Token: 0x170012E7 RID: 4839
		// (get) Token: 0x060054EE RID: 21742 RVA: 0x002591FE File Offset: 0x002573FE
		// (set) Token: 0x060054EF RID: 21743 RVA: 0x0025920B File Offset: 0x0025740B
		public int MaxLength
		{
			get
			{
				return this.O0.__O_ooo..MaxLength;
			}
			set
			{
				this.O0.__O_ooo..MaxLength = value;
			}
		}

		/// <summary>
		/// 密码字符
		/// </summary>
		// Token: 0x170012E8 RID: 4840
		// (get) Token: 0x060054F0 RID: 21744 RVA: 0x00259219 File Offset: 0x00257419
		// (set) Token: 0x060054F1 RID: 21745 RVA: 0x00259226 File Offset: 0x00257426
		[o_00__("1865")]
		public char PasswordChar
		{
			get
			{
				return this.O0.__O_ooo..PasswordChar;
			}
			set
			{
				this.O0.__O_ooo..PasswordChar = value;
			}
		}

		/// <summary>
		/// 输入掩码
		/// </summary>
		// Token: 0x170012E9 RID: 4841
		// (get) Token: 0x060054F2 RID: 21746 RVA: 0x00259234 File Offset: 0x00257434
		// (set) Token: 0x060054F3 RID: 21747 RVA: 0x00259241 File Offset: 0x00257441
		[o_00__("1866")]
		public string EditMask
		{
			get
			{
				return this.O0.__O_ooo..EditMask;
			}
			set
			{
				this.O0.__O_ooo..EditMask = value;
			}
		}

		/// <summary>
		/// 格式符号
		/// </summary>
		// Token: 0x170012EA RID: 4842
		// (get) Token: 0x060054F4 RID: 21748 RVA: 0x0025924F File Offset: 0x0025744F
		// (set) Token: 0x060054F5 RID: 21749 RVA: 0x0025925C File Offset: 0x0025745C
		[o_00__("1867")]
		public string FormatString
		{
			get
			{
				return this.O0.__O_ooo..CustomFormat;
			}
			set
			{
				if (Operators.CompareString(value, "", true) == 0)
				{
					value = this.O0.__O_ooo.;
				}
				this.O0.__O_ooo..CustomFormat = value;
				this.O0.__O_ooo..EditFormat.CustomFormat = null;
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.O0.__O_ooo..FormatType = FormatTypeEnum.CustomFormat;
					return;
				}
				this.O0.__O_ooo..FormatType = FormatTypeEnum.DefaultFormat;
			}
		}

		/// <summary>
		/// 是否删除前导空格
		/// </summary>
		// Token: 0x170012EB RID: 4843
		// (get) Token: 0x060054F6 RID: 21750 RVA: 0x002592C4 File Offset: 0x002574C4
		// (set) Token: 0x060054F7 RID: 21751 RVA: 0x002592D1 File Offset: 0x002574D1
		public bool TrimStart
		{
			get
			{
				return this.O0.__O_ooo..TrimStart;
			}
			set
			{
				this.O0.__O_ooo..TrimStart = value;
			}
		}

		/// <summary>
		/// 是否删除尾随空格
		/// </summary>
		// Token: 0x170012EC RID: 4844
		// (get) Token: 0x060054F8 RID: 21752 RVA: 0x002592DF File Offset: 0x002574DF
		// (set) Token: 0x060054F9 RID: 21753 RVA: 0x002592EC File Offset: 0x002574EC
		public bool TrimEnd
		{
			get
			{
				return this.O0.__O_ooo..TrimStart;
			}
			set
			{
				this.O0.__O_ooo..TrimEnd = value;
			}
		}

		/// <summary>
		/// 背景颜色
		/// </summary>
		// Token: 0x170012ED RID: 4845
		// (get) Token: 0x060054FA RID: 21754 RVA: 0x002592FA File Offset: 0x002574FA
		// (set) Token: 0x060054FB RID: 21755 RVA: 0x00259307 File Offset: 0x00257507
		[o_00__("0720")]
		public override Color BackColor
		{
			get
			{
				return this.O0.__O_ooo..BackColor;
			}
			set
			{
				this.O0.__O_ooo..BackColor = value;
			}
		}

		/// <summary>
		/// 字体颜色
		/// </summary>
		// Token: 0x170012EE RID: 4846
		// (get) Token: 0x060054FC RID: 21756 RVA: 0x00259315 File Offset: 0x00257515
		// (set) Token: 0x060054FD RID: 21757 RVA: 0x00259322 File Offset: 0x00257522
		[o_00__("0721")]
		public override Color ForeColor
		{
			get
			{
				return this.O0.__O_ooo..ForeColor;
			}
			set
			{
				this.O0.__O_ooo..ForeColor = value;
			}
		}

		/// <summary>
		/// 返回或设置输入框中选定的文本
		/// </summary>
		// Token: 0x170012EF RID: 4847
		// (get) Token: 0x060054FE RID: 21758 RVA: 0x00259330 File Offset: 0x00257530
		// (set) Token: 0x060054FF RID: 21759 RVA: 0x0025933D File Offset: 0x0025753D
		[o_00__("0740")]
		public string SelectedText
		{
			get
			{
				return this.O0.__O_ooo..SelectedText;
			}
			set
			{
				this.O0.__O_ooo..SelectedText = value;
			}
		}

		/// <summary>
		/// 返回文本框中选定字符的起始位置
		/// </summary>
		// Token: 0x170012F0 RID: 4848
		// (get) Token: 0x06005500 RID: 21760 RVA: 0x0025934B File Offset: 0x0025754B
		// (set) Token: 0x06005501 RID: 21761 RVA: 0x00259358 File Offset: 0x00257558
		public int SelectionStart
		{
			get
			{
				return this.O0.__O_ooo..SelectionStart;
			}
			set
			{
				this.O0.__O_ooo..SelectionStart = value;
			}
		}

		/// <summary>
		/// 返回或设置文本框中选定字符的长度
		/// </summary>
		// Token: 0x170012F1 RID: 4849
		// (get) Token: 0x06005502 RID: 21762 RVA: 0x00259366 File Offset: 0x00257566
		// (set) Token: 0x06005503 RID: 21763 RVA: 0x00259373 File Offset: 0x00257573
		public int SelectionLength
		{
			get
			{
				return this.O0.__O_ooo..SelectionLength;
			}
			set
			{
				this.O0.__O_ooo..SelectionLength = value;
			}
		}

		// Token: 0x170012F2 RID: 4850
		// (get) Token: 0x06005504 RID: 21764 RVA: 0x00259381 File Offset: 0x00257581
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string[] Lines
		{
			get
			{
				return this.O0.__O_ooo..Lines;
			}
		}

		/// <summary>
		/// 选定输入框中的全部内容
		/// </summary>
		// Token: 0x06005505 RID: 21765 RVA: 0x0025938E File Offset: 0x0025758E
		public void SelectAll()
		{
			this.O0.__O_ooo..SelectAll();
		}

		/// <summary>
		/// 复制选定内容到剪贴板
		/// </summary>
		// Token: 0x06005506 RID: 21766 RVA: 0x0025939B File Offset: 0x0025759B
		public void Copy()
		{
			this.O0.__O_ooo..Copy();
		}

		/// <summary>
		/// 剪切选定内容到剪贴板
		/// </summary>
		// Token: 0x06005507 RID: 21767 RVA: 0x002593A8 File Offset: 0x002575A8
		public void Cut()
		{
			this.O0.__O_ooo..Cut();
		}

		/// <summary>
		/// 用剪贴板内容替换输入框中的选定内容
		/// </summary>
		// Token: 0x06005508 RID: 21768 RVA: 0x002593B5 File Offset: 0x002575B5
		public void Paste()
		{
			this.O0.__O_ooo..Paste();
		}

		/// <summary>
		/// 撤销上次操作
		/// </summary>
		// Token: 0x06005509 RID: 21769 RVA: 0x002593C2 File Offset: 0x002575C2
		public void Undo()
		{
			this.O0.__O_ooo..Undo();
		}

		/// <summary>
		/// 重置文本内容
		/// </summary>
		// Token: 0x0600550A RID: 21770 RVA: 0x002593CF File Offset: 0x002575CF
		public void ResetText()
		{
			this.O0.__O_ooo..ResetText();
		}

		// Token: 0x0600550B RID: 21771 RVA: 0x002593DC File Offset: 0x002575DC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void CloseDropdown()
		{
			this.O0.__O_ooo..CloseDropDown();
		}

		/// <summary>
		/// 关闭下拉列表
		/// </summary>
		// Token: 0x0600550C RID: 21772 RVA: 0x002593E9 File Offset: 0x002575E9
		public void CloseDropdown(bool doPost)
		{
			this.O0.__O_ooo..CloseDropDown(doPost);
		}

		/// <summary>
		/// 打开下拉列表
		/// </summary>
		// Token: 0x0600550D RID: 21773 RVA: 0x002593F7 File Offset: 0x002575F7
		public void OpenDropDown()
		{
			this.O0.__O_ooo..OpenDropDown();
		}

		/// <summary>
		/// 下拉列表是否已经打开
		/// </summary>
		// Token: 0x170012F3 RID: 4851
		// (get) Token: 0x0600550E RID: 21774 RVA: 0x00259404 File Offset: 0x00257604
		public bool DroppedDown
		{
			get
			{
				return this.O0.__O_ooo..DroppedDown;
			}
		}

		/// <summary>
		/// 是否允许用户直接输入内容
		/// </summary>
		// Token: 0x170012F4 RID: 4852
		// (get) Token: 0x0600550F RID: 21775 RVA: 0x00259411 File Offset: 0x00257611
		// (set) Token: 0x06005510 RID: 21776 RVA: 0x0025941E File Offset: 0x0025761E
		public bool AllowEditValue
		{
			get
			{
				return this.O0.__O_ooo..o.0O.();
			}
			set
			{
				this.O0.__O_ooo..OoOOo0OO.0_oO.(value);
			}
		}

		// Token: 0x06005511 RID: 21777 RVA: 0x0025942C File Offset: 0x0025762C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x040022BD RID: 8893
		private new OoOO_O__oo <<EMPTY_NAME>>;

		// Token: 0x040022BE RID: 8894
		private new string <<EMPTY_NAME>>;
	}
}
