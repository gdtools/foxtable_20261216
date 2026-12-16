using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 复选框
	/// </summary>
	// Token: 0x0200051A RID: 1306
	[ComVisible(true)]
	public class CheckBox : Control, O_OooOo0_
	{
		// Token: 0x060056B4 RID: 22196 RVA: 0x0025B81A File Offset: 0x00259A1A
		internal CheckBox(CustomCheckBox A_0) : base(A_0, ControlTypeEnum.CheckBox)
		{
			this.O_0.OoOOo0_. = A_0;
		}

		/// <summary>
		/// 绑定字段
		/// </summary>
		// Token: 0x170013BA RID: 5050
		// (get) Token: 0x060056B5 RID: 22197 RVA: 0x0025B82B File Offset: 0x00259A2B
		// (set) Token: 0x060056B6 RID: 22198 RVA: 0x0025B834 File Offset: 0x00259A34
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
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.CheckBox, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.O_0.OoOOo0_..DataBindings.Add("Checked", OO_00oOO.Vars.VariableTable, text);
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("Checked", value);
							if (binding != null)
							{
								this.O_0.OoOOo0_..DataBindings.Add(binding);
							}
						}
					}
				}
			}
		}

		/// <summary>
		/// 返回或设置复选框的标题
		/// </summary>
		// Token: 0x170013BB RID: 5051
		// (get) Token: 0x060056B7 RID: 22199 RVA: 0x0025B909 File Offset: 0x00259B09
		// (set) Token: 0x060056B8 RID: 22200 RVA: 0x0025B916 File Offset: 0x00259B16
		public string Text
		{
			get
			{
				return this.O_0.OoOOo0_..Text;
			}
			set
			{
				this.O_0.OoOOo0_..Text = value;
			}
		}

		/// <summary>
		/// 是否只读
		/// </summary>
		// Token: 0x170013BC RID: 5052
		// (get) Token: 0x060056B9 RID: 22201 RVA: 0x0025B924 File Offset: 0x00259B24
		// (set) Token: 0x060056BA RID: 22202 RVA: 0x0025B931 File Offset: 0x00259B31
		[o_00__("0749")]
		public override BooleanEnum ReadOnly
		{
			get
			{
				return this.O_0.OoOOo0_..ReadOnly;
			}
			set
			{
				this.O_0.OoOOo0_..ReadOnly = value;
			}
		}

		/// <summary>
		/// 设置复选框的外观样式
		/// </summary>
		// Token: 0x170013BD RID: 5053
		// (get) Token: 0x060056BB RID: 22203 RVA: 0x0025B93F File Offset: 0x00259B3F
		// (set) Token: 0x060056BC RID: 22204 RVA: 0x0025B94C File Offset: 0x00259B4C
		[o_00__("1882")]
		public Appearance Appearance
		{
			get
			{
				return this.O_0.OoOOo0_..Appearance;
			}
			set
			{
				this.O_0.OoOOo0_..Appearance = value;
			}
		}

		/// <summary>
		/// 是否已经勾选
		/// </summary>
		// Token: 0x170013BE RID: 5054
		// (get) Token: 0x060056BD RID: 22205 RVA: 0x0025B95A File Offset: 0x00259B5A
		// (set) Token: 0x060056BE RID: 22206 RVA: 0x0025B96C File Offset: 0x00259B6C
		[o_00__("0777")]
		public bool Checked
		{
			get
			{
				return Conversions.ToBoolean(this.O_0.OoOOo0_..Checked);
			}
			set
			{
				this.O_0.OoOOo0_..Checked = value;
			}
		}

		/// <summary>
		/// 样式
		/// </summary>
		// Token: 0x170013BF RID: 5055
		// (get) Token: 0x060056BF RID: 22207 RVA: 0x0025B97F File Offset: 0x00259B7F
		// (set) Token: 0x060056C0 RID: 22208 RVA: 0x0025B98C File Offset: 0x00259B8C
		public VisualStyle VisualStyle
		{
			get
			{
				return this.O_0.OoOOo0_..VisualStyleBaseStyle;
			}
			set
			{
				this.O_0.OoOOo0_..VisualStyle = value;
				this.O_0.OoOOo0_..VisualStyleBaseStyle = value;
			}
		}

		/// <summary>
		/// 复选框标题的对齐方式
		/// </summary>
		// Token: 0x170013C0 RID: 5056
		// (get) Token: 0x060056C1 RID: 22209 RVA: 0x0025B9A6 File Offset: 0x00259BA6
		// (set) Token: 0x060056C2 RID: 22210 RVA: 0x0025B9B3 File Offset: 0x00259BB3
		[o_00__("1878")]
		public ContentAlignment TextAlign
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
		/// 复选框的对齐方式
		/// </summary>
		// Token: 0x170013C1 RID: 5057
		// (get) Token: 0x060056C3 RID: 22211 RVA: 0x0025B9C1 File Offset: 0x00259BC1
		// (set) Token: 0x060056C4 RID: 22212 RVA: 0x0025B9CE File Offset: 0x00259BCE
		[o_00__("1879")]
		public ContentAlignment CheckAlign
		{
			get
			{
				return this.O_0.OoOOo0_..CheckAlign;
			}
			set
			{
				this.O_0.OoOOo0_..CheckAlign = value;
			}
		}

		// Token: 0x170013C2 RID: 5058
		// (get) Token: 0x060056C5 RID: 22213 RVA: 0x0025B9DC File Offset: 0x00259BDC
		// (set) Token: 0x060056C6 RID: 22214 RVA: 0x0025B9DF File Offset: 0x00259BDF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string ImageFile
		{
			get
			{
				return null;
			}
			set
			{
				this.O_0.OoOOo0_..Image = OO_00oOO.GetImage(value);
			}
		}

		/// <summary>
		/// 复选框图标的对齐方式
		/// </summary>
		// Token: 0x170013C3 RID: 5059
		// (get) Token: 0x060056C7 RID: 22215 RVA: 0x0025B9F2 File Offset: 0x00259BF2
		// (set) Token: 0x060056C8 RID: 22216 RVA: 0x0025B9FF File Offset: 0x00259BFF
		[o_00__("1880")]
		public ContentAlignment ImageAlign
		{
			get
			{
				return this.O_0.OoOOo0_..ImageAlign;
			}
			set
			{
				this.O_0.OoOOo0_..ImageAlign = value;
			}
		}

		/// <summary>
		/// 设置文本和图标的相对位置
		/// </summary>
		// Token: 0x170013C4 RID: 5060
		// (get) Token: 0x060056C9 RID: 22217 RVA: 0x0025BA0D File Offset: 0x00259C0D
		// (set) Token: 0x060056CA RID: 22218 RVA: 0x0025BA1A File Offset: 0x00259C1A
		[o_00__("1881")]
		public TextImageRelation TextImageRelation
		{
			get
			{
				return this.O_0.OoOOo0_..TextImageRelation;
			}
			set
			{
				this.O_0.OoOOo0_..TextImageRelation = value;
			}
		}

		/// <summary>
		/// 设置复选框的图标
		/// </summary>
		// Token: 0x170013C5 RID: 5061
		// (get) Token: 0x060056CB RID: 22219 RVA: 0x0025BA28 File Offset: 0x00259C28
		// (set) Token: 0x060056CC RID: 22220 RVA: 0x0025BA35 File Offset: 0x00259C35
		[o_00__("0780")]
		public Image Image
		{
			get
			{
				return this.O_0.OoOOo0_..Image;
			}
			set
			{
				this.O_0.OoOOo0_..Image = value;
			}
		}

		// Token: 0x060056CD RID: 22221 RVA: 0x0025BA43 File Offset: 0x00259C43
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x040022D0 RID: 8912
		private CustomCheckBox <<EMPTY_NAME>>;
	}
}
