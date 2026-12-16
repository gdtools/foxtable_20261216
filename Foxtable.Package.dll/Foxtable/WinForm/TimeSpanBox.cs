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
	// Token: 0x020004FF RID: 1279
	[ComVisible(true)]
	public class TimeSpanBox : Control, O_OooOo0_
	{
		// Token: 0x06005235 RID: 21045 RVA: 0x0021C6A7 File Offset: 0x0021A8A7
		internal TimeSpanBox(o0_0 A_0) : base(A_0, ControlTypeEnum.TimeSpanBox)
		{
			this.Ooo_.o. = A_0;
		}

		// Token: 0x170012F5 RID: 4853
		// (get) Token: 0x06005236 RID: 21046 RVA: 0x0021C6B9 File Offset: 0x0021A8B9
		// (set) Token: 0x06005237 RID: 21047 RVA: 0x0021C6C6 File Offset: 0x0021A8C6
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

		// Token: 0x170012F6 RID: 4854
		// (get) Token: 0x06005238 RID: 21048 RVA: 0x0021C6D4 File Offset: 0x0021A8D4
		// (set) Token: 0x06005239 RID: 21049 RVA: 0x0021C70F File Offset: 0x0021A90F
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

		// Token: 0x170012F7 RID: 4855
		// (get) Token: 0x0600523A RID: 21050 RVA: 0x0021C722 File Offset: 0x0021A922
		// (set) Token: 0x0600523B RID: 21051 RVA: 0x0021C72F File Offset: 0x0021A92F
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

		// Token: 0x170012F8 RID: 4856
		// (get) Token: 0x0600523C RID: 21052 RVA: 0x0021C73D File Offset: 0x0021A93D
		// (set) Token: 0x0600523D RID: 21053 RVA: 0x0021C748 File Offset: 0x0021A948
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

		// Token: 0x170012F9 RID: 4857
		// (get) Token: 0x0600523E RID: 21054 RVA: 0x0021C8B1 File Offset: 0x0021AAB1
		// (set) Token: 0x0600523F RID: 21055 RVA: 0x0021C8BE File Offset: 0x0021AABE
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

		// Token: 0x170012FA RID: 4858
		// (get) Token: 0x06005240 RID: 21056 RVA: 0x0021C8CC File Offset: 0x0021AACC
		// (set) Token: 0x06005241 RID: 21057 RVA: 0x0021C8D9 File Offset: 0x0021AAD9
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

		// Token: 0x170012FB RID: 4859
		// (get) Token: 0x06005242 RID: 21058 RVA: 0x0021C8E7 File Offset: 0x0021AAE7
		// (set) Token: 0x06005243 RID: 21059 RVA: 0x0021C8F4 File Offset: 0x0021AAF4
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

		// Token: 0x170012FC RID: 4860
		// (get) Token: 0x06005244 RID: 21060 RVA: 0x0021C902 File Offset: 0x0021AB02
		// (set) Token: 0x06005245 RID: 21061 RVA: 0x0021C90F File Offset: 0x0021AB0F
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

		// Token: 0x170012FD RID: 4861
		// (get) Token: 0x06005246 RID: 21062 RVA: 0x0021C91D File Offset: 0x0021AB1D
		// (set) Token: 0x06005247 RID: 21063 RVA: 0x0021C92A File Offset: 0x0021AB2A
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

		// Token: 0x170012FE RID: 4862
		// (get) Token: 0x06005248 RID: 21064 RVA: 0x0021C938 File Offset: 0x0021AB38
		// (set) Token: 0x06005249 RID: 21065 RVA: 0x0021C945 File Offset: 0x0021AB45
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

		// Token: 0x170012FF RID: 4863
		// (get) Token: 0x0600524A RID: 21066 RVA: 0x0021C953 File Offset: 0x0021AB53
		// (set) Token: 0x0600524B RID: 21067 RVA: 0x0021C960 File Offset: 0x0021AB60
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

		// Token: 0x17001300 RID: 4864
		// (get) Token: 0x0600524C RID: 21068 RVA: 0x0021C970 File Offset: 0x0021AB70
		// (set) Token: 0x0600524D RID: 21069 RVA: 0x0021C97E File Offset: 0x0021AB7E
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

		// Token: 0x17001301 RID: 4865
		// (get) Token: 0x0600524E RID: 21070 RVA: 0x0021C980 File Offset: 0x0021AB80
		// (set) Token: 0x0600524F RID: 21071 RVA: 0x0021C98D File Offset: 0x0021AB8D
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

		// Token: 0x17001302 RID: 4866
		// (get) Token: 0x06005250 RID: 21072 RVA: 0x0021C99B File Offset: 0x0021AB9B
		// (set) Token: 0x06005251 RID: 21073 RVA: 0x0021C9A8 File Offset: 0x0021ABA8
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

		// Token: 0x17001303 RID: 4867
		// (get) Token: 0x06005252 RID: 21074 RVA: 0x0021C9B6 File Offset: 0x0021ABB6
		// (set) Token: 0x06005253 RID: 21075 RVA: 0x0021C9C3 File Offset: 0x0021ABC3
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

		// Token: 0x17001304 RID: 4868
		// (get) Token: 0x06005254 RID: 21076 RVA: 0x0021C9D1 File Offset: 0x0021ABD1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string[] Lines
		{
			get
			{
				return this.Ooo_.o..Lines;
			}
		}

		// Token: 0x06005255 RID: 21077 RVA: 0x0021C9DE File Offset: 0x0021ABDE
		public void SelectAll()
		{
			this.Ooo_.o..SelectAll();
		}

		// Token: 0x06005256 RID: 21078 RVA: 0x0021C9EB File Offset: 0x0021ABEB
		public void Copy()
		{
			this.Ooo_.o..Copy();
		}

		// Token: 0x06005257 RID: 21079 RVA: 0x0021C9F8 File Offset: 0x0021ABF8
		public void Cut()
		{
			this.Ooo_.o..Cut();
		}

		// Token: 0x06005258 RID: 21080 RVA: 0x0021CA05 File Offset: 0x0021AC05
		public void Paste()
		{
			this.Ooo_.o..Paste();
		}

		// Token: 0x06005259 RID: 21081 RVA: 0x0021CA12 File Offset: 0x0021AC12
		public void Undo()
		{
			this.Ooo_.o..Undo();
		}

		// Token: 0x0600525A RID: 21082 RVA: 0x0021CA1F File Offset: 0x0021AC1F
		public void ResetText()
		{
			this.Ooo_.o..ResetText();
		}

		// Token: 0x0600525B RID: 21083 RVA: 0x0021CA2C File Offset: 0x0021AC2C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x040021CE RID: 8654
		private o0_0 <<EMPTY_NAME>>;

		// Token: 0x040021CF RID: 8655
		private string <<EMPTY_NAME>>;
	}
}
