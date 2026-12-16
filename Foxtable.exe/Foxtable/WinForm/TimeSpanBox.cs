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
	/// 时段输入框
	/// </summary>
	// Token: 0x02000512 RID: 1298
	[ComVisible(true)]
	public class TimeSpanBox : Control, O_OooOo0_
	{
		// Token: 0x0600551F RID: 21791 RVA: 0x0025955F File Offset: 0x0025775F
		internal TimeSpanBox(o0_0 A_0) : base(A_0, ControlTypeEnum.TimeSpanBox)
		{
			this.Ooo_.o. = A_0;
		}

		/// <summary>
		/// 文本内容
		/// </summary>
		// Token: 0x170012FA RID: 4858
		// (get) Token: 0x06005520 RID: 21792 RVA: 0x00259571 File Offset: 0x00257771
		// (set) Token: 0x06005521 RID: 21793 RVA: 0x0025957E File Offset: 0x0025777E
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
		/// 返回TimeSpanBox的值，以秒为单位
		/// </summary>
		// Token: 0x170012FB RID: 4859
		// (get) Token: 0x06005522 RID: 21794 RVA: 0x0025958C File Offset: 0x0025778C
		// (set) Token: 0x06005523 RID: 21795 RVA: 0x002595C7 File Offset: 0x002577C7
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
		// Token: 0x170012FC RID: 4860
		// (get) Token: 0x06005524 RID: 21796 RVA: 0x002595DA File Offset: 0x002577DA
		// (set) Token: 0x06005525 RID: 21797 RVA: 0x002595E7 File Offset: 0x002577E7
		[o_00__("0749")]
		public override BooleanEnum ReadOnly
		{
			get
			{
				return this.Ooo_.o..o.OOo.();
			}
			set
			{
				this.Ooo_.o..o.OOo.(value);
			}
		}

		/// <summary>
		/// 绑定字段
		/// </summary>
		// Token: 0x170012FD RID: 4861
		// (get) Token: 0x06005526 RID: 21798 RVA: 0x002595F5 File Offset: 0x002577F5
		// (set) Token: 0x06005527 RID: 21799 RVA: 0x00259600 File Offset: 0x00257800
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
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.TimeSpanBox, value, null))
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
									this.Ooo_.o..DataType = OO_00oOO.Tables[a_].DataTable.BaseTable.Columns[name].DataType;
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
		// Token: 0x170012FE RID: 4862
		// (get) Token: 0x06005528 RID: 21800 RVA: 0x00259769 File Offset: 0x00257969
		// (set) Token: 0x06005529 RID: 21801 RVA: 0x00259776 File Offset: 0x00257976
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
		/// 边框样式
		/// </summary>
		// Token: 0x170012FF RID: 4863
		// (get) Token: 0x0600552A RID: 21802 RVA: 0x00259784 File Offset: 0x00257984
		// (set) Token: 0x0600552B RID: 21803 RVA: 0x00259791 File Offset: 0x00257991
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
		// Token: 0x17001300 RID: 4864
		// (get) Token: 0x0600552C RID: 21804 RVA: 0x0025979F File Offset: 0x0025799F
		// (set) Token: 0x0600552D RID: 21805 RVA: 0x002597AC File Offset: 0x002579AC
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
		/// 输入掩码
		/// </summary>
		// Token: 0x17001301 RID: 4865
		// (get) Token: 0x0600552E RID: 21806 RVA: 0x002597BA File Offset: 0x002579BA
		// (set) Token: 0x0600552F RID: 21807 RVA: 0x002597C7 File Offset: 0x002579C7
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
		/// 背景颜色
		/// </summary>
		// Token: 0x17001302 RID: 4866
		// (get) Token: 0x06005530 RID: 21808 RVA: 0x002597D5 File Offset: 0x002579D5
		// (set) Token: 0x06005531 RID: 21809 RVA: 0x002597E2 File Offset: 0x002579E2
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
		// Token: 0x17001303 RID: 4867
		// (get) Token: 0x06005532 RID: 21810 RVA: 0x002597F0 File Offset: 0x002579F0
		// (set) Token: 0x06005533 RID: 21811 RVA: 0x002597FD File Offset: 0x002579FD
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
			}
		}

		/// <summary>
		/// 输入框获得焦点后，内容的初始选定范围
		/// </summary>
		// Token: 0x17001304 RID: 4868
		// (get) Token: 0x06005534 RID: 21812 RVA: 0x0025980B File Offset: 0x00257A0B
		// (set) Token: 0x06005535 RID: 21813 RVA: 0x00259818 File Offset: 0x00257A18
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
		/// 样式
		/// </summary>
		// Token: 0x17001305 RID: 4869
		// (get) Token: 0x06005536 RID: 21814 RVA: 0x00259828 File Offset: 0x00257A28
		// (set) Token: 0x06005537 RID: 21815 RVA: 0x00259836 File Offset: 0x00257A36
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
		/// 返回或设置输入框中选定的文本
		/// </summary>
		// Token: 0x17001306 RID: 4870
		// (get) Token: 0x06005538 RID: 21816 RVA: 0x00259838 File Offset: 0x00257A38
		// (set) Token: 0x06005539 RID: 21817 RVA: 0x00259845 File Offset: 0x00257A45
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
		// Token: 0x17001307 RID: 4871
		// (get) Token: 0x0600553A RID: 21818 RVA: 0x00259853 File Offset: 0x00257A53
		// (set) Token: 0x0600553B RID: 21819 RVA: 0x00259860 File Offset: 0x00257A60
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
		// Token: 0x17001308 RID: 4872
		// (get) Token: 0x0600553C RID: 21820 RVA: 0x0025986E File Offset: 0x00257A6E
		// (set) Token: 0x0600553D RID: 21821 RVA: 0x0025987B File Offset: 0x00257A7B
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

		// Token: 0x17001309 RID: 4873
		// (get) Token: 0x0600553E RID: 21822 RVA: 0x00259889 File Offset: 0x00257A89
		[EditorBrowsable(EditorBrowsableState.Never)]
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
		// Token: 0x0600553F RID: 21823 RVA: 0x00259896 File Offset: 0x00257A96
		public void SelectAll()
		{
			this.Ooo_.o..SelectAll();
		}

		/// <summary>
		/// 复制选定内容到剪贴板
		/// </summary>
		// Token: 0x06005540 RID: 21824 RVA: 0x002598A3 File Offset: 0x00257AA3
		public void Copy()
		{
			this.Ooo_.o..Copy();
		}

		/// <summary>
		/// 剪切选定内容到剪贴板
		/// </summary>
		// Token: 0x06005541 RID: 21825 RVA: 0x002598B0 File Offset: 0x00257AB0
		public void Cut()
		{
			this.Ooo_.o..Cut();
		}

		/// <summary>
		/// 用剪贴板内容替换输入框中的选定内容
		/// </summary>
		// Token: 0x06005542 RID: 21826 RVA: 0x002598BD File Offset: 0x00257ABD
		public void Paste()
		{
			this.Ooo_.o..Paste();
		}

		/// <summary>
		/// 撤销上次操作
		/// </summary>
		// Token: 0x06005543 RID: 21827 RVA: 0x002598CA File Offset: 0x00257ACA
		public void Undo()
		{
			this.Ooo_.o..Undo();
		}

		/// <summary>
		/// 重置文本内容
		/// </summary>
		// Token: 0x06005544 RID: 21828 RVA: 0x002598D7 File Offset: 0x00257AD7
		public void ResetText()
		{
			this.Ooo_.o..ResetText();
		}

		// Token: 0x06005545 RID: 21829 RVA: 0x002598E4 File Offset: 0x00257AE4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x040022C0 RID: 8896
		private o0_0 <<EMPTY_NAME>>;

		// Token: 0x040022C1 RID: 8897
		private string <<EMPTY_NAME>>;
	}
}
