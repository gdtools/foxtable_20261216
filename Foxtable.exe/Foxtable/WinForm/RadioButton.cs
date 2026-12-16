using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 单选框
	/// </summary>
	// Token: 0x02000535 RID: 1333
	[ComVisible(true)]
	public class RadioButton : Control, O_OooOo0_
	{
		// Token: 0x06005924 RID: 22820 RVA: 0x00260062 File Offset: 0x0025E262
		internal RadioButton(O0o0oOooOo_ A_0) : base(A_0, ControlTypeEnum.RadioButton)
		{
			this.oO.000o_oOO. = A_0;
		}

		/// <summary>
		/// 绑定字段
		/// </summary>
		// Token: 0x170014D8 RID: 5336
		// (get) Token: 0x06005925 RID: 22821 RVA: 0x00260073 File Offset: 0x0025E273
		// (set) Token: 0x06005926 RID: 22822 RVA: 0x0026007C File Offset: 0x0025E27C
		[o_00__("1860")]
		public override string BindingField
		{
			get
			{
				return base.BindingField;
			}
			set
			{
				this.oO.000o_oOO..DataBindings.Clear();
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.Form.Pane.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.RadioButton, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.oO.000o_oOO..DataBindings.Add("Checked", OO_00oOO.Vars.VariableTable, text);
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("Checked", value);
							if (binding != null)
							{
								this.oO.000o_oOO..DataBindings.Add(binding);
							}
						}
					}
				}
			}
		}

		/// <summary>
		/// 单选框的标题
		/// </summary>
		// Token: 0x170014D9 RID: 5337
		// (get) Token: 0x06005927 RID: 22823 RVA: 0x00260151 File Offset: 0x0025E351
		// (set) Token: 0x06005928 RID: 22824 RVA: 0x0026015E File Offset: 0x0025E35E
		public string Text
		{
			get
			{
				return this.oO.000o_oOO..Text;
			}
			set
			{
				this.oO.000o_oOO..Text = value;
			}
		}

		/// <summary>
		/// 是否只读
		/// </summary>
		// Token: 0x170014DA RID: 5338
		// (get) Token: 0x06005929 RID: 22825 RVA: 0x0026016C File Offset: 0x0025E36C
		// (set) Token: 0x0600592A RID: 22826 RVA: 0x00260179 File Offset: 0x0025E379
		[o_00__("0749")]
		public override BooleanEnum ReadOnly
		{
			get
			{
				return this.oO.000o_oOO..o0.0o000o.();
			}
			set
			{
				this.oO.000o_oOO..o0.0o000o.(value);
			}
		}

		/// <summary>
		/// 设置单选框的外观样式
		/// </summary>
		// Token: 0x170014DB RID: 5339
		// (get) Token: 0x0600592B RID: 22827 RVA: 0x00260187 File Offset: 0x0025E387
		// (set) Token: 0x0600592C RID: 22828 RVA: 0x00260194 File Offset: 0x0025E394
		[o_00__("1883")]
		public Appearance Appearance
		{
			get
			{
				return this.oO.000o_oOO..Appearance;
			}
			set
			{
				this.oO.000o_oOO..Appearance = value;
			}
		}

		/// <summary>
		/// 返回或设置单选框的选中状态
		/// </summary>
		// Token: 0x170014DC RID: 5340
		// (get) Token: 0x0600592D RID: 22829 RVA: 0x002601A2 File Offset: 0x0025E3A2
		// (set) Token: 0x0600592E RID: 22830 RVA: 0x002601B4 File Offset: 0x0025E3B4
		public bool Checked
		{
			get
			{
				return Conversions.ToBoolean(this.oO.000o_oOO..Checked);
			}
			set
			{
				this.oO.000o_oOO..Checked = value;
			}
		}

		/// <summary>
		/// 标题对齐方式
		/// </summary>
		// Token: 0x170014DD RID: 5341
		// (get) Token: 0x0600592F RID: 22831 RVA: 0x002601C7 File Offset: 0x0025E3C7
		// (set) Token: 0x06005930 RID: 22832 RVA: 0x002601D4 File Offset: 0x0025E3D4
		[o_00__("1884")]
		public ContentAlignment TextAlign
		{
			get
			{
				return this.oO.000o_oOO..TextAlign;
			}
			set
			{
				this.oO.000o_oOO..TextAlign = value;
			}
		}

		/// <summary>
		/// 单选框的对齐方式
		/// </summary>
		// Token: 0x170014DE RID: 5342
		// (get) Token: 0x06005931 RID: 22833 RVA: 0x002601E2 File Offset: 0x0025E3E2
		// (set) Token: 0x06005932 RID: 22834 RVA: 0x002601EF File Offset: 0x0025E3EF
		[o_00__("1885")]
		public ContentAlignment CheckAlign
		{
			get
			{
				return this.oO.000o_oOO..CheckAlign;
			}
			set
			{
				this.oO.000o_oOO..CheckAlign = value;
			}
		}

		// Token: 0x170014DF RID: 5343
		// (get) Token: 0x06005933 RID: 22835 RVA: 0x002601FD File Offset: 0x0025E3FD
		// (set) Token: 0x06005934 RID: 22836 RVA: 0x00260200 File Offset: 0x0025E400
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string ImageFile
		{
			get
			{
				return null;
			}
			set
			{
				this.oO.000o_oOO..Image = OO_00oOO.GetImage(value);
			}
		}

		/// <summary>
		/// 图片对齐方式
		/// </summary>
		// Token: 0x170014E0 RID: 5344
		// (get) Token: 0x06005935 RID: 22837 RVA: 0x00260213 File Offset: 0x0025E413
		// (set) Token: 0x06005936 RID: 22838 RVA: 0x00260220 File Offset: 0x0025E420
		[o_00__("1886")]
		public ContentAlignment ImageAlign
		{
			get
			{
				return this.oO.000o_oOO..ImageAlign;
			}
			set
			{
				this.oO.000o_oOO..ImageAlign = value;
			}
		}

		/// <summary>
		/// 标题和图片的相对位置
		/// </summary>
		// Token: 0x170014E1 RID: 5345
		// (get) Token: 0x06005937 RID: 22839 RVA: 0x0026022E File Offset: 0x0025E42E
		// (set) Token: 0x06005938 RID: 22840 RVA: 0x0026023B File Offset: 0x0025E43B
		[o_00__("1887")]
		public TextImageRelation TextImageRelation
		{
			get
			{
				return this.oO.000o_oOO..TextImageRelation;
			}
			set
			{
				this.oO.000o_oOO..TextImageRelation = value;
			}
		}

		/// <summary>
		/// 返回或设置单选框的图标
		/// </summary>
		// Token: 0x170014E2 RID: 5346
		// (get) Token: 0x06005939 RID: 22841 RVA: 0x00260249 File Offset: 0x0025E449
		// (set) Token: 0x0600593A RID: 22842 RVA: 0x00260256 File Offset: 0x0025E456
		[o_00__("0786")]
		public Image Image
		{
			get
			{
				return this.oO.000o_oOO..Image;
			}
			set
			{
				this.oO.000o_oOO..Image = value;
			}
		}

		// Token: 0x0600593B RID: 22843 RVA: 0x00260264 File Offset: 0x0025E464
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x0400232A RID: 9002
		private O0o0oOooOo_ <<EMPTY_NAME>>;
	}
}
